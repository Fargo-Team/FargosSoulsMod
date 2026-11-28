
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
        public float healthRatio;

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            MysteriousMonolithPlayer p = Main.LocalPlayer.GetModPlayer<MysteriousMonolithPlayer>();
            bool alive = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.cultBoss, NPCID.CultistBoss);

            bool enable = alive || p.mysteriousMonolith > 0;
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

            if (alive)
            {
                var n = Main.npc[EModeGlobalNPC.cultBoss];
                healthRatio = float.Lerp(healthRatio, n.life / (float)n.lifeMax, 0.1f);
            }
            else
            {
                healthRatio = float.Lerp(healthRatio, 0, 0.1f);
            }
        }
        private static WrapperShaderData<ShaderEffect.Sky.CultistSkyShader.Parameters> Shader;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth < float.MaxValue || minDepth >= float.MaxValue)
                return;

            bool monolith = !Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.cultBoss, NPCID.CultistBoss);

            Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
            var pixel = TextureAssets.MagicPixel.Value;
            var color = Color.Lerp(Color.SkyBlue, Color.PaleTurquoise, float.Sin(Main.GlobalTimeWrappedHourly)).ToVector4();

            Shader ??= ShaderEffect.Sky.CultistSkyShader.CreateAutoloadPass();

            spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.DottedNoise.Asset.Value;
            spriteBatch.GraphicsDevice.Textures[2] = FargoTexture.Noise.CracksNoise.Asset.Value;
            spriteBatch.GraphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.opacity = intensity;
            Shader.Parameters.mainColor = color;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.wind = 0.05f;
            Shader.Parameters.cracking = monolith ? 0 : 1 - healthRatio;

            spriteBatch.Draw(pixel, rekt, Color.Lerp(Color.RoyalBlue, Color.Black, 0.85f) * intensity);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();
            spriteBatch.Draw(pixel, rekt, default);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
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
            Color newColor = Color.Lerp(Color.DeepSkyBlue, Color.Black, 0.65f);
            float tileBrightness = 35f;

            backgroundColor = Color.Lerp(backgroundColor, newColor, instance.intensity);
            tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, instance.intensity);
            tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, instance.intensity);
            tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, instance.intensity);
        }
    }
}