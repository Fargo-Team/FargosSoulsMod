
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class CultistSky : CustomSky
    {
        private bool isActive = false;
        public float intensity = 0f;

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            MysteriousMonolithPlayer p = Main.LocalPlayer.GetModPlayer<MysteriousMonolithPlayer>();
            bool enable = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.cultBoss, NPCID.CultistBoss) || p.mysteriousMonolith > 0;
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
                    Deactivate();
                }
            }
        }
        private static WrapperShaderData<ShaderEffect.Sky.CultistSkyShader.Parameters> Shader;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth < float.MaxValue || minDepth >= float.MaxValue)
                return;

            Vector2 auraPos = Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight * 1.6f);
            float radius = Main.screenWidth * 3f / 2;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.BlurryPerlinNoise.Asset;
            var maxOpacity = intensity * 1f;

            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;

            Shader ??= ShaderEffect.Sky.CultistSkyShader.CreateAutoloadPass();

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = maxOpacity;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, default);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return;
        }

        public override float GetCloudAlpha()
        {
            return 1f - intensity;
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
            //return new Color(Vector4.Lerp(new Vector4(1f, 1f, 1f, 1f), inColor.ToVector4(), 1f - intensity));
        }
    }
    public class CultistSkySystem : ModSystem
    {
        public const string SkyName = "FargowiltasSouls:CultistSky";
        public static bool IsActive => SkyManager.Instance[SkyName] != null && SkyManager.Instance[SkyName].IsActive();
        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Main.gameMenu)
                return;

            if (!IsActive)
                return;

            CultistSky instance = (CultistSky)SkyManager.Instance[SkyName];
            Color newColor = Color.Lerp(Color.DarkCyan, Color.Black, 0.35f);
            float tileBrightness = 35f;

            backgroundColor = Color.Lerp(backgroundColor, newColor, instance.intensity);
            tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, instance.intensity);
            tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, instance.intensity);
            tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, instance.intensity);
        }
    }
}