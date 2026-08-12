using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static Fargowiltas.Common.Systems.InstaVisual;
using static FargowiltasSouls.Content.Projectiles.EffectVisual;

namespace FargowiltasSouls.Content.Items.Weapons.Tyrantlion
{
    public class MantisBlade : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Tyrantlion", Name);

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 44;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;

            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;

            //Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ModContent.ProjectileType<MantisBladeProj>();
            Item.shootSpeed = 1f;
        }

        public class MantisBladeProj : ModProjectile
        {
            public bool Swinging = false;
            public bool FirstSwing = true;
            public float SlashOpacity = 0f;
            public float Charge = 0f;
            public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Tyrantlion", "MantisBladeHandle");
            public override void SetStaticDefaults()
            {
                Main.projFrames[Projectile.type] = 1;
                ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
                ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            }
            public override void SetDefaults()
            {
                Projectile.width = 42;
                Projectile.height = 42;
                Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
                Projectile.tileCollide = false;
                Projectile.ignoreWater = true;
                //Projectile.light = 2f;
                Projectile.friendly = true;
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = -1;
                Projectile.penetrate = -1;
                Projectile.DamageType = DamageClass.Melee;

                Projectile.scale = 1.25f;

                Projectile.ownerHitCheck = true;
            }
            public ref float ItemTime => ref Projectile.ai[0];
            public ref float FreezeTime => ref Projectile.ai[1];
            public ref float SwingRotation => ref Projectile.ai[2];
            public ref float HitsLeft => ref Projectile.localAI[2];
            public override bool? CanDamage() => Swinging ? base.CanDamage() : false;
            public override bool? CanHitNPC(NPC target)
            {
                if (HitsLeft <= 0)
                    return false;
                return base.CanHitNPC(target);
            }
            public override void ModifyDamageHitbox(ref Rectangle hitbox)
            {
                float increase = 0.48f;
                hitbox.Inflate((int)(hitbox.Width * increase * Charge), (int)(hitbox.Height * increase * Charge));
                Vector2 change = Projectile.rotation.ToRotationVector2() * Charge * hitbox.Width * increase;

                hitbox.X += (int)change.X;
                hitbox.Y += (int)change.Y;
            }
            public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
            {
                modifiers.SourceDamage *= MathHelper.Lerp(1f, 1.5f, Charge);
            }
            public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            {
                HitsLeft--;

                FreezeTime = 4;
            }
            bool soundCheck = false;
            public override bool PreAI()
            {
                Player player = Main.player[Projectile.owner];
                const int SwingTime = 60;
                float progress = ItemTime / SwingTime;
                progress %= 1;

                const float swingDuration = 0.2f;
                const float pauseDuration = 0.15f;

                const float prepEnd = 1 - (2 * swingDuration + pauseDuration);
                const float firstSwingEnd = prepEnd + swingDuration;
                const float pauseEnd = firstSwingEnd + pauseDuration;

                if (FreezeTime > 0)
                    FreezeTime--;

                if (!Swinging) // reset hits
                    HitsLeft = 4;

                float increment = player.GetAttackSpeed(DamageClass.Melee) + player.FargoSouls().CachedAttackSpeed - 1f;
                if (progress < prepEnd)
                    increment *= 0.6f;

                if (progress + (increment / SwingTime) >= prepEnd && player.channel)
                    increment = 0;
                ItemTime += increment * (FreezeTime <= 0 ? 1f : 0.25f);

                if (progress >= prepEnd * 0.2f && progress < prepEnd)
                {
                    if (!player.channel)
                        ItemTime = SwingTime * prepEnd;

                    Charge = Utils.GetLerpValue(prepEnd * 0.2f, prepEnd, progress, true);
                    Charge = MathHelper.Clamp(Charge, 0, 1);
                    
                }
                if (Charge > 0.96f)
                    Charge = 1f;
                if (Charge > 0.9f && !soundCheck)
                {
                    soundCheck = true;
                    SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.4f}, Projectile.Center);
                }

                float maxAngle = MathHelper.PiOver2 * 1.5f;
                bool flip = false;

                if (progress < prepEnd)
                {

                    float lerp = 0.2f;
                    lerp *= increment;
                    SwingRotation = MathHelper.Lerp(SwingRotation, -maxAngle, 0.2f);
                    Swinging = false;

                    float animProgress = progress / prepEnd;
                    if (animProgress < 0.2f && !FirstSwing)
                        flip = true;
                    Projectile.ResetLocalNPCHitImmunity();

                    Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                    Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
                }
                else if (progress < firstSwingEnd)
                {
                    float swingProgress = (progress - prepEnd) / swingDuration;
                    if (swingProgress > 0.3f)
                    {
                        if (!Swinging)
                        {
                            Swinging = true;
                            Projectile.netUpdate = true;
                            SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                            {
                                Projectile.oldPos[i] = Vector2.Zero;
                            }
                        }
                    }
                    SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);
                }
                else if (progress < pauseEnd)
                {
                    float animProgress = (progress - firstSwingEnd) / pauseDuration;
                    SwingRotation = maxAngle;
                    Swinging = false;
                    Projectile.ResetLocalNPCHitImmunity();
                    Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                    Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
                }
                else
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

                Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

                float offset = 40f * Projectile.scale;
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
                return false;
            }
            public override bool PreDraw(ref Color lightColor)
            {
                Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
                int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
                int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
                Rectangle rectangle = new(0, y3, texture.Width, num156);
                Vector2 origin = rectangle.Size() / 2f;
                SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                Color color26 = lightColor;
                color26 = Projectile.GetAlpha(color26);
                Vector2 pos = Projectile.Center - Main.screenPosition;
                float rotation = Projectile.rotation + MathHelper.PiOver2 / 2f;
                if (effects != SpriteEffects.None)
                    rotation += MathHelper.PiOver2;


                Texture2D clawTexture = ModContent.Request<Texture2D>(Texture.Replace("Handle", "Claw")).Value;
                var clawOrigin = Vector2.UnitY * 16 + Vector2.UnitX * (Projectile.spriteDirection == -1 ? clawTexture.Width - 4 : 4);
                var clawPos = pos + new Vector2(Projectile.spriteDirection == -1 ? -14 : 14, Projectile.spriteDirection == -1 ? -24 : -24).RotatedBy(rotation) * Projectile.scale;
                var clawRotation = rotation + MathHelper.SmoothStep(MathHelper.Pi * 0.58f, -MathHelper.Pi * 0.3f, Charge) * Projectile.spriteDirection;
                Main.EntitySpriteDraw(clawTexture, clawPos, null, Projectile.GetAlpha(lightColor), clawRotation, clawOrigin, Projectile.scale, effects, 0);

                Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);

                return false;
            }
        }
    }
}