using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Life
{
    public class CactusMineNeedle : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RollingCactusSpike;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.PineNeedleHostile);
            AIType = ProjectileID.PineNeedleHostile;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                Color g = Color.LawnGreen;
                Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, g with { A = 20 } * MathHelper.Lerp(1f, 0.5f, (float)i / Projectile.oldPos.Length), Projectile.oldRot[i], t.Size() / 2, MathHelper.Lerp(1f, 0.5f, (float)i / Projectile.oldPos.Length), SpriteEffects.None);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2f;

                DrawData data = new(t.Value, Projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
                GameShaders.Misc["LCWingShader"].UseColor(Color.DeepPink).UseSecondaryColor(Color.Pink);
                GameShaders.Misc["LCWingShader"].Apply(data);
                data.Draw(Main.spriteBatch);
            }
            Main.spriteBatch.ResetToDefault();

            FargoSoulsUtil.GenericProjectileDraw(Projectile, Projectile.GetAlpha(lightColor));

            return false;
        }
    }
}