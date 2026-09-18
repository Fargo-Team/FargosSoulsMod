using Daybreak.Common.Rendering;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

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
                var rituals = LumUtils.AllProjectilesByID(ModContent.ProjectileType<AbomRitual>());
                if (rituals.Any())
                {
                    Projectile proj = rituals.First();
                    AbomRitual ritual = proj.As<AbomRitual>();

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
                //spriteBatch.Draw(ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/AbomSky", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White * intensity * 0.75f);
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
            return new Color(Vector4.Lerp(new Vector4(1f, 0.9f, 0.6f, 1f), inColor.ToVector4(), 1f - intensity));
        }
    }
}