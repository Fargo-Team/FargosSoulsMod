using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.ID;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using FargowiltasSouls.Content.Patreon.DanielTheRobot;
using System.IO;
using Mono.Cecil;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories.SupremeDeathbringerFairy;
using FargowiltasSouls.Content.Items.Weapons.Misc;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{

    public class RuneWizardStaffHeld : ModProjectile
    {
        public bool Swinging = false;
        public bool FirstSwing = true;
        public float SlashOpacity = 0f;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", "RuneWizardStaff");
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 63;
            Projectile.height = 63;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.Magic;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float ProjectileCheck => ref Projectile.localAI[0];
        public override bool? CanDamage() =>  false;
        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }
        public override bool PreAI()
        {
            void Projs(Player player)
            {
                if (Main.myPlayer == Projectile.owner && Main.LocalPlayer.CheckMana(Main.LocalPlayer.HeldItem.mana, true, false))
                {
                    float spread = MathHelper.Lerp(0.15f, 0.035f, (float)Main.LocalPlayer.statMana / Main.LocalPlayer.statManaMax2);
                    for (int i = -2; i < 2; i++)
                    {
                        int j = i * Projectile.direction;
                        Vector2 vel = (Main.MouseWorld - player.RotatedRelativePoint(player.MountedCenter, true)).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver4 * spread * (i + Main.rand.NextFloat(-0.5f, 0.5f))) * (22f - Math.Abs(i) * 4f * Main.rand.NextFloat(0.6f, 1.4f));
                        int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), player.RotatedRelativePoint(player.MountedCenter, true) + Vector2.Normalize(vel) * Projectile.height * 1f, vel, ProjectileID.RuneBlast, Projectile.damage / 2, Projectile.knockBack, player.whoAmI);
                        if (p.IsWithinBounds(Main.maxProjectiles))
                        {
                            Main.projectile[p].friendly = true;
                            Main.projectile[p].hostile = false;
                            Main.projectile[p].DamageType = DamageClass.Magic;
                            Main.projectile[p].penetrate = 1;
                        }
                    }
                }
                ProjectileCheck = 1;
            }
            Player player = Main.player[Projectile.owner];
            const int SwingTime = 65;
            float progress = ItemTime / SwingTime;
            progress %= 1;

            const float swingDuration = 0.25f;
            const float pauseDuration = 0.25f;

            const float prepEnd = 1 - (2 * swingDuration + pauseDuration);
            const float firstSwingEnd = prepEnd + swingDuration;
            const float pauseEnd = firstSwingEnd + pauseDuration;

            float increment = player.FargoSouls().CachedAttackSpeed;
            ItemTime += increment;

            if (Projectile.frameCounter++ % RuneWizardStaff.FramesPerFrame == 0)
            {
                Projectile.frame++;
                Projectile.frame %= Main.projFrames[Type];
            }


            float maxAngle = MathHelper.PiOver2 * 1.5f;
            bool flip = false;

            if (progress < prepEnd)
            {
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
                        ProjectileCheck = 0;
                    }
                }
                if (swingProgress > 0.6f && ProjectileCheck == 0)
                    Projs(player);
                SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);
            }
            else if (progress < pauseEnd)
            {
                float animProgress = (progress - firstSwingEnd) / pauseDuration;
                SwingRotation = maxAngle;
                if (animProgress > 0.5f)
                    flip = true;
                Swinging = false;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
            }
            else
            {
                float swingProgress = (progress - pauseEnd) / swingDuration;
                if (swingProgress > 0.4f)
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
                        ProjectileCheck = 0;
                    }
                }
                if (swingProgress > 0.6f && ProjectileCheck == 0)
                    Projs(player);
                SwingRotation = MathHelper.SmoothStep(maxAngle, -maxAngle * 0.8f, swingProgress);
                flip = true;
                FirstSwing = false;
            }

            bool manualStop = progress > firstSwingEnd && progress < pauseEnd || progress < prepEnd && !FirstSwing;
            if (player.channel)
                manualStop = false;
            bool cancel = player.HeldItem == null || player.CannotUseItems() || Swinging == false && !player.CheckMana(player.HeldItem.mana, false);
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


            Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}
