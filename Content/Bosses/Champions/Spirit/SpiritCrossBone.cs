using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Spirit
{
    public class SpiritCrossBone : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.CoffinRandomStuff.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 11;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.GroundProjectile;
            AIType = ProjectileID.SpikyBallTrap;
            Projectile.hostile = true;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.alpha = 255;
            Projectile.timeLeft = 460;
        }

        public override void AI()
        {
            if (Projectile.frame == 0)
                Projectile.frame = Main.rand.Next(8, 11);

            if (Projectile.timeLeft < 10)
            {
                Projectile.damage = 0;
                Projectile.Opacity -= 0.1f;
            }
            else
            {
                Projectile.alpha -= 3;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {

        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.9f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.9f;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                Color glowColor = Color.White * Projectile.Opacity * Projectile.Opacity;
                Main.EntitySpriteDraw(t, Projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, glowColor, Projectile.rotation, frame.Size() / 2, Projectile.scale, effects);
            }
            Main.spriteBatch.ResetToDefault();

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color oldColor = Color.White * Projectile.Opacity * 0.75f * 0.5f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(frame), oldColor, num165, frame.Size() / 2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
    }
}