using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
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
        public static bool isActive = false;
        private float intensity = 0f;
        public static Vector2 ScrollVector;

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            CosmosMonolithPlayer p = Main.LocalPlayer.GetModPlayer<CosmosMonolithPlayer>();
            bool enable = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<CosmosChampion>()) || p.cosmosMonolith > 0;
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

        private static WrapperShaderData<ShaderEffect.Sky.EridanusBackgroundShader.Parameters> Shader;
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

            Shader ??= ShaderEffect.Sky.EridanusBackgroundShader.CreateAutoloadPass();
            Shader.Parameters.radius = radius;
            Shader.Parameters.scrollVector = ScrollVector;
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = intensity;

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();
            Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(blackTile.Value, rekt, default);
            spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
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

    public class EridanusAffectLighting : ModSystem
    {
        public float progress;
        public bool shouldFillProgress => Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<CosmosChampion>()) && !Main.gameMenu;

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (!shouldFillProgress && progress <= 0)
                return;

            if (shouldFillProgress)
                progress += 0.05f;
            else 
                progress -= 0.05f;
            progress = MathHelper.Clamp(progress, 0, 1);

            if (progress > 0f)
            {
                backgroundColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, Color.White.R * 0.035f, progress);
                backgroundColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, Color.White.G * 0.035f, progress);
                backgroundColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, Color.White.B * 0.035f, progress);

                float tileBrightness = 80f;
                tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, progress);
                tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, progress);
                tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, progress);
            }
        }
    }
}