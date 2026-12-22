using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantRitual2 : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public override void SetDefaults()
        {
            Projectile.width = 92;
            Projectile.height = 92;
            Projectile.scale *= 1f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.FargoSouls().TimeFreezeImmune = true;
        }

        public override void AI()
        {
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<MutantBoss>());
            if (npc != null && npc.ai[0] == 10)
            {
                if (Projectile.alpha > 100)
                    Projectile.alpha -= 13;
                if (Projectile.alpha > -20 && Projectile.alpha < 100)
                    Projectile.alpha -= 1;
                if (Projectile.alpha < -20)
                    Projectile.alpha = 0;
                Projectile.Center = npc.Center;
            }
            else
            {
                if (npc != null)
                    Projectile.Center = npc.Center;

                Projectile.velocity = Vector2.Zero;
                Projectile.alpha += 17;
                if (Projectile.alpha > 255)
                {
                    Projectile.Kill();
                    return;
                }
            }
            Projectile.timeLeft = 2;
            Projectile.scale = 1f - Projectile.alpha / 255f;
        }
        public override bool? CanDamage()
        {
            return false;
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.WarpVortex.Parameters>? Vortex;
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        public override void Load()
        {
            DrawAtLayerSystem.OnAfterEverything += StartSpriteBatchDrawFunc;
        }

        private static void StartSpriteBatchDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is MutantRitual2 mproj)
                {
                    Main.spriteBatch.Begin();
                    mproj.DrawFunc(p);
                    Main.spriteBatch.End();
                }
            }
        }
        public void DrawFunc(Projectile projectile)
        {
            Vortex ??= ShaderEffect.Projectiles.WarpVortex.CreateAutoloadPass();

            Main.instance.GraphicsDevice.PresentationParameters.RenderTargetUsage = RenderTargetUsage.PreserveContents;

            var blackTile = TextureAssets.MagicPixel;

            if (!blackTile.IsLoaded)
                return;

            Main.spriteBatch.End();

            // this block is important
            using var lease = ScreenspaceTargetPool.Shared.Rent(Main.instance.GraphicsDevice);

            using (lease.Scope(clearColor: Color.Transparent))
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.Default, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
                Main.spriteBatch.Draw(Main.screenTarget, Vector2.Zero, Color.White);
                Main.spriteBatch.End();
            }

            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Vortex.Parameters.time = Main.GlobalTimeWrappedHourly;
            Vortex.Parameters.screenPosition = Main.screenPosition;
            Vortex.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Vortex.Parameters.anchorPoint = projectile.Center;
            Vortex.Parameters.scale = projectile.scale * 0.2f;

            Vortex.Apply();
            Main.spriteBatch.GraphicsDevice.Textures[1] = lease.Target;

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}