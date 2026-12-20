using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;
using static Terraria.GameContent.Bestiary.IL_BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions;

namespace FargowiltasSouls.Content.Sky
{
    public class AbomSky : CustomSky
    {
        private bool isActive = false;
        private float intensity = 0f;

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.abomBoss, ModContent.NPCType<AbomBoss>()))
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
        private static WrapperShaderData<ShaderEffect.Auras.AbomRitualBackgroundShader.Parameters> AbomRitualBackgroundShader;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth >= 0 && minDepth < 0)
            {
                foreach (var proj in Main.ActiveProjectiles)
                {
                    if (proj.Alive() && proj.type == ModContent.ProjectileType<AbomRitual>())
                    {
                        AbomRitual? ritual = proj.ModProjectile as AbomRitual;

                        float leeway = proj.width / 2 * proj.scale;
                        leeway *= 0.75f;
                        float radius = ritual.threshold - leeway;
                        Vector2 auraPos = proj.Center;
                        var target = Main.LocalPlayer;
                        float scale = MathF.Sqrt(ritual.VisualScale);

                        var blackTile = TextureAssets.MagicPixel;

                        if (!blackTile.IsLoaded)
                            return;

                        AbomRitualBackgroundShader ??= ShaderEffect.Auras.AbomRitualBackgroundShader.CreateAutoloadPass();

                        AbomRitualBackgroundShader.Parameters.radius = radius * scale;
                        AbomRitualBackgroundShader.Parameters.anchorPoint = auraPos;
                        AbomRitualBackgroundShader.Parameters.screenPosition = Main.screenPosition;
                        AbomRitualBackgroundShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
                        AbomRitualBackgroundShader.Parameters.playerPosition = target.Center;
                        AbomRitualBackgroundShader.Parameters.maxOpacity = intensity;

                        spriteBatch.End();
                        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, AbomRitualBackgroundShader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

                        AbomRitualBackgroundShader.Apply();

                        Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
                        spriteBatch.Draw(blackTile.Value, rekt, default);
                        spriteBatch.End();
                        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
                    }
                }
            }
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
            return inColor;
            //return new Color(Vector4.Lerp(new Vector4(1f, 0.9f, 0.6f, 1f), inColor.ToVector4(), 1f - intensity));
        }
    }

    public class AbomLightingSystem : ModSystem
    {
        public float progress;
        public bool shouldFillProgress => Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.abomBoss, ModContent.NPCType<AbomBoss>()) && !Main.gameMenu;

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
                // Should be similar to Vanilla's eclipse BG colors.
                Vector3 backgroundLightingMult = new(0.075f, 0.4f, 0.1f);
                backgroundColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, 1f - backgroundLightingMult.X, progress);
                backgroundColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, 1f - backgroundLightingMult.Y, progress);
                backgroundColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, 1f - backgroundLightingMult.Z, progress);

                float tileBrightness = 170f;
                tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, progress);
                tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, progress);
                tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, progress);
            }
        }
    }
}