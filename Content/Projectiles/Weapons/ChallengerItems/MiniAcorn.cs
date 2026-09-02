using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class MiniAcorn : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.timeLeft = 600;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.usesIDStaticNPCImmunity = false;
        }

        public override void AI()
        {
            if (Projectile.alpha > 0)
            {
                Projectile.velocity.Y += 0.45f;
                Projectile.rotation += 0.2f * Projectile.direction;
                Projectile.alpha += 12;

                if (Projectile.alpha >= 255)
                    Projectile.Kill();

                return;
            }

            if (Projectile.ai[0]++ > 20 && Projectile.velocity.Y < 16)
                Projectile.velocity.Y += 0.2f;

            if (Projectile.velocity.Y > 16)
                Projectile.velocity.Y = 16;

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.penetrate++;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.velocity.X = -Projectile.velocity.X * 0.3f;
            Projectile.velocity.Y = -Main.rand.NextFloat(4f, 6f);
            Projectile.alpha = 1;
            Projectile.netUpdate = true;

            SoundEngine.PlaySound(SoundID.Item147 with { Pitch = 0.6f, Volume = 0.7f }, Projectile.Center);
        }


        public override void OnKill(int timeLeft)
        {
            if (Projectile.alpha > 0)
                return;

            Projectile.position += Projectile.velocity;
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, Alpha: 50, Scale: Main.rand.NextFloat(0.75f, 1.25f));
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
            Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BrownMoss, Alpha: 50, Scale: Main.rand.NextFloat(0.9f, 1.1f));
            l.velocity = -Projectile.oldVelocity.RotatedByRandom(MathHelper.Pi / 20) / 5;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.FlipVertically : SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, Projectile.GetDefaultFrame().Size() / 2, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }

    public class AcornLog : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.timeLeft = 600;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 9;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Projectile.ai[0]++ > 30 && Projectile.velocity.Y < 16)
                Projectile.velocity.Y += 0.2f;

            if (Projectile.velocity.Y > 16)
                Projectile.velocity.Y = 16;

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            if (Projectile.timeLeft % 10 == 0 && !Main.dedServ)
            {
                Gore l = Gore.NewGoreDirect(Projectile.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity, GoreID.TreeLeaf_Normal);
                l.timeLeft = 0;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + ((target.Center - Projectile.Center) / 2) + Main.rand.NextVector2Circular(5, 5), DustID.WoodFurniture, Alpha: 50, Scale: Main.rand.NextFloat(1.5f, 2f));
                d.velocity += Projectile.velocity / 3;
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //i am horizontal as fuck dawg
            float length = Math.Max(Projectile.width, Projectile.velocity.Length());
            float dummy = 0f;
            Vector2 offset = length * Projectile.scale * (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, Alpha: 50, Scale: Main.rand.NextFloat(1.5f, 2f));
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor);
            return false;
        }
    }
}