using System;
using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{

    public class TerrorclawProj : ModProjectile
    {
        public bool Swinging = false;
        public bool FirstSwing = true;
        public float SlashOpacity = 0f;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", "Terrorclaw");
        int TrailLength = 20;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = TrailLength;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;

            Projectile.ownerHitCheck = true;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float FreezeTime => ref Projectile.ai[1];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float HitsLeft => ref Projectile.localAI[2];
        public const int HitCap = 10;

        float[] OldRotations = null;
        public override bool? CanDamage() => Swinging ? base.CanDamage() : false;
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            Point p = (Projectile.rotation.ToRotationVector2() * 250 * Projectile.scale).ToPoint();
            hitbox.Offset(p);
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (HitsLeft <= 0)
                return false;
            return base.CanHitNPC(target);
        }
        public override bool CanHitPvp(Player target)
        {
            if (HitsLeft <= 0)
                return false;
            return base.CanHitPvp(target);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (HitsLeft != HitCap)
            {
                modifiers.FinalDamage *= (float)Math.Pow(0.95d, (double)(HitCap - HitsLeft));
            }
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (HitsLeft != HitCap)
            {
                modifiers.FinalDamage *= (float)Math.Pow(0.95d, (double)(HitCap - HitsLeft));
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitsLeft--;

            target.AddBuff(BuffID.Frostburn, 120);
            // Flask debuff support is abysmal so here's what I could best gather.
            /*Player player = Main.player[Projectile.owner];
            if (player != null && player.active && player.meleeEnchant != 0)
            {
                int type = (player.meleeEnchant switch
                {
                    1 => BuffID.Venom,
                    2 => BuffID.CursedInferno,
                    3 => BuffID.OnFire,
                    4 => BuffID.Midas,
                    5 => BuffID.Ichor,
                    6 => BuffID.Confused,
                    7 => -1,
                    8 => BuffID.Poisoned,
                    _ => -1
                });
                int duration = (type switch
                {
                    -1 => -1,
                    BuffID.Venom => 60 * Main.rand.Next(5, 10),
                    BuffID.CursedInferno => 60 * Main.rand.Next(3, 7),
                    BuffID.OnFire => 60 * Main.rand.Next(3, 7),
                    BuffID.Midas => 60 * 2,
                    BuffID.Ichor => 60 * Main.rand.Next(10, 20),
                    BuffID.Confused => 60 * Main.rand.Next(1, 4),
                    BuffID.Poisoned => 60 * Main.rand.Next(5, 10),
                    _ => -1
                });
                if (type != -1 && duration != -1)
                {
                    target.AddBuff(type, duration);
                }
            }*/
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            HitsLeft--;

            target.AddBuff(BuffID.Frostburn, 120);
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            const int SwingTime = 50;
            float progress = ItemTime / SwingTime;
            progress %= 1;

            const float swingDuration = 0.2f;
            const float pauseDuration = 0.3f;

            const float prepEnd = 1 - (2 * swingDuration + pauseDuration);
            const float firstSwingEnd = prepEnd + swingDuration;
            const float pauseEnd = firstSwingEnd + pauseDuration;

            if (FreezeTime > 0)
                FreezeTime--;

            if (!Swinging) // reset hits
                HitsLeft = HitCap;

            float increment = player.FargoSouls().CachedAttackSpeed;

            ItemTime += increment * (FreezeTime <= 0 ? 1f : 0.25f);


            float maxAngle = MathHelper.PiOver2 * 0.88f;
            bool flip = false;

            OldRotations ??= new float[TrailLength];
            float oldRotation = 0f;
            float maxDif = 0.6f;

            if (progress < prepEnd) // prep
            {
                float lerp = 0.2f;
                lerp *= increment;
                SwingRotation = MathHelper.Lerp(SwingRotation, -maxAngle, 0.2f);
                Swinging = false;

                float animProgress = progress / prepEnd;
                if (!FirstSwing)
                    flip = true;
                Projectile.ResetLocalNPCHitImmunity();

                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
            }
            else if (progress < firstSwingEnd) // first swing
            {
                float swingProgress = (progress - prepEnd) / swingDuration;
                if (swingProgress > 0.3f)
                {
                    if (!Swinging)
                    {
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f, PitchVariance = 0.3f}, Projectile.Center);
                        player.CheckMana(player.HeldItem, -1, true, false);
                    }
                }
                SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);

                float difMult = MathF.Sin(swingProgress * MathHelper.Pi);
                float oldProgress = swingProgress - maxDif * difMult;
                oldRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, oldProgress);

            }
            else if (progress < pauseEnd) // pause
            {
                float animProgress = (progress - firstSwingEnd) / pauseDuration;
                SwingRotation = maxAngle;
                //if (animProgress > 0.5f)
                    //flip = true;
                Swinging = false;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
            }
            else // second swing
            {
                float swingProgress = (progress - pauseEnd) / swingDuration;
                if (swingProgress > 0.3f)
                {
                    if (!Swinging)
                    {
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f, PitchVariance = 0.3f }, Projectile.Center);
                        player.CheckMana(player.HeldItem, -1, true, false);
                    }
                }
                SwingRotation = MathHelper.SmoothStep(maxAngle, -maxAngle * 0.8f, swingProgress);
                flip = true;
                FirstSwing = false;

                float difMult = MathF.Sin(swingProgress * MathHelper.Pi);
                float oldProgress = swingProgress - maxDif * difMult;
                oldRotation = MathHelper.SmoothStep(maxAngle, -maxAngle, oldProgress);
            }

            bool manualStop = progress > firstSwingEnd && progress < pauseEnd || progress < prepEnd && !FirstSwing;
            if (player.channel)
                manualStop = false;
            bool cancel = player.HeldItem == null || player.CannotUseItems() || Swinging == false && !player.CheckMana(player.HeldItem, -1, false);
            if (cancel || manualStop)
            {
                Projectile.Kill();
                return false;
            }
            Vector2 playerRotatedPoint = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.velocity = player.DirectionTo(Main.MouseWorld);
            }

            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;
            Projectile.rotation += SwingRotation * Projectile.direction;

            if (oldRotation == 0)
                oldRotation = SwingRotation;

            for (int i = OldRotations.Length - 1; i > 0; i--)
            {
                OldRotations[i] = OldRotations[i - 1];
            }

            OldRotations[0] = oldRotation;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            float offset = 32f * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            player.ChangeDir(Projectile.direction);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;

            //player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            if (Swinging) //dust
            {
                int start = 200;
                int end = 355;
                int slashes = 4;
                for (int i = 0; i < slashes; i++)
                {
                    float dist = MathHelper.Lerp(start, end, (float)i / slashes) * Projectile.scale;
                    dist += Main.rand.Next(-3, 3);
                    float oldRot = OldRotations[i] * Projectile.direction + Projectile.velocity.ToRotation();
                    float rot = MathHelper.Lerp(Projectile.rotation, oldRot, 0);
                    Vector2 dustpos = Projectile.Center + rot.ToRotationVector2() * dist + player.velocity;

                    if (Main.rand.NextBool(4))
                    {
                        Dust d = Dust.NewDustPerfect(dustpos, DustID.FireworksRGB, newColor: Color.Lerp(Color.DarkSlateBlue, Color.Black, 0.2f));
                        d.velocity = new Vector2(2, 0).RotatedBy(oldRot) + Main.rand.NextVector2Circular(1, 1);
                        //d.noLight = true;
                        if (Main.rand.NextBool(3))
                            d.scale *= 0.7f;
                        else d.noGravity = true;
                        break;
                    }
                }
            }

            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * 12f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            Color color = Color.Lerp(Color.DarkSlateBlue, Color.Black, 0.2f);
            return Color.Lerp(color, Color.Black, completionRatio) * 0.7f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture.Width, num156);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.rotation + MathHelper.PiOver2 / 2f;
            if (effects != SpriteEffects.None)
                rotation += MathHelper.PiOver2;


            Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            if (Swinging)
            {
                SlashOpacity = MathHelper.Lerp(SlashOpacity, 1f, 0.1f);
            }
            else
            {
                if (SlashOpacity > 0f)
                    SlashOpacity -= 0.08f;
                else
                    SlashOpacity = 0f;
            }

            int start = 200;
            int end = 355;
            int slashes = 4;
            for (int i = 0; i < slashes; i++)
            {
                var positions = (Vector2[])Projectile.oldPos.Clone();
                for (int j = 0; j < positions.Length; j++)
                {
                    float dist = MathHelper.Lerp(start, end, (float)i / slashes) * Projectile.scale;
                    dist += Main.rand.Next(-3, 3);
                    float oldRot = OldRotations[i] * Projectile.direction + Projectile.velocity.ToRotation();
                    float rot = MathHelper.Lerp(Projectile.rotation, oldRot, (float)j / positions.Length);
                    positions[j] = Projectile.Center + rot.ToRotationVector2() * dist;
                }
                ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
                FargoAssets.FadedStreak.Value.SetTexture1();
                PrimitiveRenderer.RenderTrail(positions, new(WidthFunction, ratio => ColorFunction(ratio) * SlashOpacity, _ => Vector2.Zero, Pixelate: false, Shader: shader), 44);
            }
        }
    }
}