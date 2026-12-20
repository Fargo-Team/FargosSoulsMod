using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Items
{
    public class AcornHammer : SoulsItem
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.AcornHammer.KEY;

        public override void SetDefaults()
        {
            Item.damage = 20;
            Item.DamageType = DamageClass.Melee;
            Item.width = 38;
            Item.height = 38;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 8;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;
            //Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ModContent.ProjectileType<AcornHammerProj>();
            Item.shootSpeed = 12f;
        }
    }

    public class AcornHammerProj : ModProjectile
    {
        public bool Swinging = false;
        public bool FirstSwing = true;
        public float SlashOpacity = 0f;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.AcornHammer.KEY;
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
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = true;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float FreezeTime => ref Projectile.ai[1];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float VisualScale => ref Projectile.localAI[0];
        public ref float HitsLeft => ref Projectile.localAI[2];

        public bool thrown = false;
        public bool hit = false;
        private float savedRotation;
        private bool spawnedVisual = false;
        public override bool? CanDamage() => thrown || Swinging ? base.CanDamage() : false;
        public override bool? CanHitNPC(NPC target)
        {
            if (HitsLeft <= 0)
                return false;
            return base.CanHitNPC(target);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            
        }
        public void OnThrowHit()
        {
            hit = true;

            if (Projectile.timeLeft > 20)
                Projectile.timeLeft = 20;
            savedRotation *= -0.6f;

            int width = Projectile.width / 2;
            Projectile.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * width;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(100 * Projectile.scale);
            Projectile.Center = Projectile.position;
            if (Main.myPlayer == Projectile.owner)
                Projectile.Damage();
            Projectile.tileCollide = false;

            if (!Main.dedServ)
            {
                for (int i = 0; i < 12; i++)
                {
                    Vector2 vel = Vector2.UnitX.RotatedBy(MathF.Tau * i / 12f).RotatedByRandom(MathHelper.PiOver2 / 40f) * 6f * Projectile.scale;
                    SmokeCloudParticle.EasySpawn(Projectile.Center + vel * 3, vel, Lighting.GetColor(Projectile.Center.ToTileCoordinates(), Color.SandyBrown * 0.7f), 15, 0.4f, 0.98f);
                }
            }

            Projectile.position -= Projectile.velocity.SafeNormalize(Vector2.Zero) * width;

            HitsLeft = 0;
            Projectile.velocity *= -0.25f;
            Projectile.velocity.Y -= 4f;
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hitInfo, int damageDone)
        {
            if (thrown && !hit)
            {
                OnThrowHit();
                
            }
            HitsLeft--;

            FreezeTime = 4;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (thrown && !hit)
            {
                OnThrowHit();
            }
            return false;
        }
        public override bool PreAI()
        {
            if (Main.rand.NextBool(8) && VisualScale >= 1f)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UnusedBrown, Scale: 0.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }

            if (thrown)
            {
                if (Projectile.timeLeft < 118)
                    Projectile.tileCollide = true;

                if (Projectile.timeLeft < 115)
                {
                    if (Projectile.velocity.Y < 30)
                        Projectile.velocity.Y += 0.5f;
                    else Projectile.velocity.Y = 30f;
                }

                savedRotation *= 0.97f;
                Projectile.rotation += savedRotation * Projectile.spriteDirection;
                if (Projectile.timeLeft < 20)
                    Projectile.Opacity -= 0.05f;

                return false;
            }

            Player player = Main.player[Projectile.owner];
            const int SwingTime = 75;
            float progress = ItemTime / SwingTime;
            progress %= 1;
            progress = Easing.InQuad(progress);

            if (VisualScale < 1f)
                VisualScale += 1f / 8f;

            const float prepDuration = 0.1f;
            const float swingDuration = 0.3f;
            const float pauseDuration = 0.3f;

            const float prepEnd = prepDuration;
            const float firstSwingEnd = prepEnd + swingDuration;
            const float pauseEnd = firstSwingEnd + pauseDuration;

            if (FreezeTime > 0)
                FreezeTime--;

            if (!Swinging) // reset hits
                HitsLeft = 4;

            float increment = player.GetAttackSpeed(DamageClass.Melee) + player.FargoSouls().CachedAttackSpeed - 1f;
            float delay = 32f;

            if (progress < prepEnd)
                increment *= 2;

            ItemTime += increment * (FreezeTime <= 0 ? 1f : 0.25f);

            float maxAngle = MathHelper.PiOver2 * 2f;

            SlashOpacity = 0; 

            if (progress < firstSwingEnd)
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
                    if (!Main.dedServ)
                    {
                        for (int i = 0; i < 1; i++)
                        {
                            SmokeCloudParticle.EasySpawn(Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.width * Projectile.scale * Main.rand.NextFloat(0f, 0.6f), (Projectile.rotation + MathHelper.PiOver2 * Projectile.direction).ToRotationVector2() * -2, Lighting.GetColor(Projectile.Center.ToTileCoordinates(), Color.SandyBrown * 0.7f), 25, 0.25f, 0.98f);
                        }
                    }
                }
                SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);

                SlashOpacity = 0.25f * MathF.Pow(FargoSoulsUtil.Convert01To010(swingProgress), 2);
            }
            else if (progress < pauseEnd)
            {
                float animProgress = (progress - firstSwingEnd) / pauseDuration;
                savedRotation = SwingRotation;
                SwingRotation = maxAngle + MathHelper.PiOver2 * MathF.Pow(animProgress, 4) * 1.5f;
                savedRotation = SwingRotation - savedRotation;
                Swinging = false;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);

                if (!player.channel || player.WillSwapItemNextUse())
                {
                    player.SetDummyItemTime((int)(delay / increment / 2)); //can afford to be nicer here
                    Projectile.Kill();
                    return false;
                }
            }
            else
            {
                Projectile.Center = Vector2.Lerp(Projectile.Center, player.Center, 0.5f); //to make it aim more accurately to the mouse
                if (Main.myPlayer == Projectile.owner)
                    Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * player.HeldItem.shootSpeed * player.GetAttackSpeed(DamageClass.Melee);
                thrown = true;
                Projectile.timeLeft = 120;
                Projectile.ownerHitCheck = false;
                Projectile.netUpdate = true;

                SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                player.SetDummyItemTime((int)(delay / increment));

                return false;
            }

            bool cancel = player.HeldItem == null || player.CannotUseItems();
            if (cancel)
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

            float offset = 44f * VisualScale * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            player.ChangeDir(Projectile.direction);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);


            Projectile.timeLeft = 2;

            //player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 4;
            height /= 4;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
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

            Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, VisualScale * Projectile.scale, effects, 0);
            return false;
        }
    }
}