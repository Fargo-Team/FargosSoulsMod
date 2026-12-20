using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell
{
    public class DemonFireball : ModProjectile
    {
        public const int TrailLength = 10;

        public ref float StartingY => ref Projectile.ai[2];

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flamelash;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 5;
            Projectile.scale = 0f;
        }

        public override void AI()
        {
            if (StartingY == 0)
                StartingY = Projectile.Center.Y;

            Projectile.scale = MathHelper.Lerp(Projectile.scale, 1f, 0.22f);
            Projectile.Resize((int)(32 * Projectile.scale), (int)(32 * Projectile.scale));
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            Projectile.velocity.Y += 0.6f;
            if (Projectile.velocity.Y > 0 && Projectile.Center.Y > StartingY)
                Projectile.tileCollide = true;

            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frame++;
                Projectile.frame %= 6;
                Projectile.frameCounter = 0;
            }

            Vector2 pos = Projectile.Center + (Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f);
            Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale * Main.rand.NextFloat(1.2f, 1.6f));
            if (Main.rand.NextBool(3))
                d = Dust.NewDustPerfect(pos, DustID.Smoke, newColor: new Color(120, 120, 120), Alpha: 100, Scale: Projectile.scale * Main.rand.NextFloat(0.8f, 1.2f));
            d.velocity -= Projectile.velocity * 0.3f;
            d.noGravity = true;
        }

        public override bool? CanDamage()
        {
            return Projectile.scale >= 0.35f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                Vector2 pos = Projectile.Center + (Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f);
                Vector2 velocity = Main.rand.NextVector2Circular(5f, 5f);
                Dust d = Dust.NewDustPerfect(pos, DustID.Torch, velocity, Scale: Projectile.scale * Main.rand.NextFloat(1.2f, 1.6f));
                if (Main.rand.NextBool(3))
                    d = Dust.NewDustPerfect(pos, DustID.Smoke, velocity, newColor: new Color(120, 120, 120), Alpha: 100, Scale: Projectile.scale * Main.rand.NextFloat(0.8f, 1.2f));
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle source = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 origin = source.Size() * 0.5f;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;

            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float afterimageInterpolant = 1f - (i / (float)Projectile.oldPos.Length);
                Vector2 afterimageDrawPosition = Projectile.oldPos[i] + Projectile.Size * 0.5f - Main.screenPosition;
                float afterimageScale = MathHelper.Lerp(Projectile.scale, Projectile.scale * 0.2f, 1f - afterimageInterpolant);
                Color afterimageColor = Projectile.GetAlpha(Color.Orange) * 0.86f * afterimageInterpolant;
                Main.spriteBatch.Draw(texture, afterimageDrawPosition, source, afterimageColor, Projectile.oldRot[i], origin, afterimageScale, 0, 0f);
            }

            Main.spriteBatch.Draw(texture, drawPosition, source, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, 0, 0f);
            return false;
        }
    }
}