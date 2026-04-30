using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class EridanusSky : CustomSky
    {
        private bool isActive = false;
        private float intensity = 0f;
        public static Vector2 ScrollVector;

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            CosmosMonolithPlayer p = Main.LocalPlayer.GetModPlayer<CosmosMonolithPlayer>();
            bool enable = FargoSoulsUtil.BossIsAlive(ref EModeGlobalNPC.championBoss, ModContent.NPCType<CosmosChampion>()) || p.cosmosMonolith > 0;
            if (enable)
            {
                intensity += increment;
                if (intensity > 1f)
                {
                    intensity = 1f;
                }
            }
            else
            {
                intensity -= increment;
                if (intensity < 0f)
                {
                    intensity = 0f;
                    ScrollVector = Vector2.Zero;
                    Deactivate();
                }
            }
        }

        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth < float.MaxValue || minDepth >= float.MaxValue)
                return;

            NPC eridanus = FargoSoulsUtil.NPCExists(EModeGlobalNPC.championBoss, ModContent.NPCType<CosmosChampion>());
            Vector2 position = eridanus != null ? eridanus.Center : Main.LocalPlayer.Center;
            float radius = 4500;
            Vector2 auraPos = position;

            var blackTile = TextureAssets.MagicPixel;
            var noise = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/deepspace");
            if (!blackTile.IsLoaded)
                return;
            if (!noise.IsLoaded)
                return;
            float timeIncrement = 1f / 60;
            if (Main.LocalPlayer.HasBuff<TimeFrozenBuff>())
                timeIncrement = 0;
            ScrollVector += timeIncrement * new Vector2(0.7f, 0.3f) * 0.0035f;

            ManagedShader blackShader = ShaderManager.GetShader("FargowiltasSouls.EridanusBackgroundShader");
            blackShader.TrySetParameter("radius", radius);
            blackShader.TrySetParameter("scrollVector", ScrollVector);
            blackShader.TrySetParameter("anchorPoint", auraPos);
            blackShader.TrySetParameter("screenPosition", Main.screenPosition);
            blackShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            blackShader.TrySetParameter("maxOpacity", intensity);

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, blackShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        }

        public override float GetCloudAlpha()
        {
            return base.GetCloudAlpha();
        }

        public override void Activate(Vector2 position, params object[] args)
        {
            isActive = true;
        }

        public override void Deactivate(params object[] args)
        {
            isActive = false;
        }

        public override void Reset()
        {
            isActive = false;
        }

        public override bool IsActive()
        {
            return isActive;
        }

        public override Color OnTileColor(Color inColor)
        {
            return base.OnTileColor(inColor);
            //return new Color(Vector4.Lerp(new Vector4(1f, 0.9f, 0.6f, 1f), inColor.ToVector4(), 1f - intensity));
        }
    }
}