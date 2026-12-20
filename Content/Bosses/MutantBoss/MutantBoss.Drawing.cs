using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public partial class MutantBoss : ModNPC
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantBoss_Bosses.KEY;
        private static Asset<Texture2D>? MutantAura;
        private int auraFrameY;
        private int auraFrameCounter;
        private const int auraFrameMax = 19;
        private static Asset<Texture2D>? MutantTail;
        public float effectiveTime;
        public float rotationLerp;
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight)
                    NPC.frame.Y = 0;
            }
            if (++auraFrameCounter >= 5)
            {
                auraFrameCounter = 0;
                auraFrameY += 86;
                if (auraFrameY >= auraFrameMax * 86)
                    auraFrameY = 0;
            }
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.EnergyWings.Parameters>? Shader;
        public float WidthFunction(float x)
        {
            float baseWidth = NPC.width;
            if (x < 1.2f)
                return MathHelper.SmoothStep(baseWidth * 0.1f, baseWidth, x /1.3f);
            return baseWidth;
        }
        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Lime, Color.Transparent, completionRatio) * 0.7f;
        }
        public static Color ColorFunction2(float completionRatio)
        {
            return Color.Lerp(Color.Cyan, Color.Transparent, completionRatio) * 0.7f;
        }
        public static Color ColorFunction3(float completionRatio)
        {
            return Color.Lerp(Color.Orange, Color.Transparent, completionRatio) * 0.7f;
        }
        public static Color ColorFunction4(float completionRatio)
        {
            return Color.Lerp(Color.Purple, Color.Transparent, completionRatio) * 0.7f;
        }
        public static Color ColorFunction5(float completionRatio)
        {
            return Color.Lerp(new Color(7, 7, 74,255), Color.Transparent, completionRatio) * 0.7f;
        }
        public static List<Vector2> EnergyWingTrailPositions(NPC npc, Vector2 center, int samplesCount, float laserLength, Vector2 laserDirection) // modified from Projectile.GetLaserControlPoints()
        {
            Vector2 offset = npc.spriteDirection < 0 ? new(50, 60) : new(70, 60);
            center -= offset;
            Vector2 end = (center + laserDirection * laserLength);

            List<Vector2> list = new List<Vector2>();
            list.Add(center);
            for (int i = 1; i < samplesCount - 1 ; i++)
            {
                list.Add(Vector2.Lerp(center, end, (float)i / ((float)samplesCount - 1f)));
            }
            list.Add(end);

            return list;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {

            Vector2 auraPosition = AuraCenter;
            if (ShouldDrawAura)
                DrawAura(spriteBatch, auraPosition, AuraScale, Color.CadetBlue, NPC.Opacity);

            #region main mutant drawing
            Texture2D mutant = TextureAssets.Npc[Type].Value;
            Texture2D tail = MutantTail.Value;

            Rectangle mutantRectangle = new(72 * (NPC.spriteDirection < 0 ? 0 : 1), NPC.frame.Y, 72, 56);
            Vector2 mutantOrigin = mutantRectangle.Size() / 2f;
            Vector2 scale = new(1);
            Vector2 offset = NPC.spriteDirection < 0 ? new(10,0) : new(-10, 0);
            Vector2 position = NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY) + offset;

            #region afterimages
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.Cyan;
                color27 *= (float)(NPCID.Sets.TrailCacheLength[Type] - i) / NPCID.Sets.TrailCacheLength[Type];
                Vector2 mutantSize = new(60, 60);
                Vector2 afterimagePosition = NPC.oldPos[i] + mutantSize - screenPos + new Vector2(0, NPC.gfxOffY) + offset;
                float rot = NPC.oldRot[i];

                spriteBatch.Draw(tail, afterimagePosition, new Microsoft.Xna.Framework.Rectangle?(mutantRectangle), color27, rot, mutantOrigin, scale, SpriteEffects.None, 0);
                spriteBatch.Draw(mutant, afterimagePosition, new Microsoft.Xna.Framework.Rectangle?(mutantRectangle), color27, rot, mutantOrigin, scale, SpriteEffects.None, 0);
            }
            #endregion
            if (!NPC.IsABestiaryIconDummy)
                DrawRing(spriteBatch, screenPos);
            spriteBatch.Draw(tail, position, mutantRectangle, NPC.GetAlpha(drawColor), NPC.rotation, mutantOrigin, scale, SpriteEffects.None, 0);
            #region energy wings
            Shader ??= ShaderEffect.Trails.EnergyWings.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Vector2 direction = NPC.spriteDirection < 0 ? Vector2.UnitX : -Vector2.UnitX;
            Vector2 direction2 = NPC.spriteDirection < 0 ? -Vector2.UnitX * new Vector2(0.4f, 0): Vector2.UnitX * new Vector2(0.4f, 0);

            List<Vector2> laserPositions1 = EnergyWingTrailPositions(NPC, NPC.Center, 3, 100, direction.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? 15 : -15)));
            List<Vector2> laserPositions2 = EnergyWingTrailPositions(NPC, NPC.Center + new Vector2(0, -10), 3, 100, direction.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? -15 : 15)));
            List<Vector2> laserPositions3 = EnergyWingTrailPositions(NPC, NPC.Center + (NPC.spriteDirection < 0 ? new(-25, -10) : new(20, -10)), 3, 100, direction2.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? 15 : -15)));
            List<Vector2> laserPositions4 = EnergyWingTrailPositions(NPC, NPC.Center + (NPC.spriteDirection < 0 ? new(-25, 0) : new(20, 0)), 3, 100, direction2.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? -15 : 15)));

            FargoSoulsUtil.RenderTrail(laserPositions1.ToArray(), WidthFunction, 
                (AttackChoice <= -1 && NPC.life > 1) ? ColorFunction5 : NPC.spriteDirection > 0 ? ColorFunction : ColorFunction4, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions2.ToArray(), WidthFunction, 
                (AttackChoice <= -1 && NPC.life > 1) ? ColorFunction5 : NPC.spriteDirection > 0 ? ColorFunction2 : ColorFunction3, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions3.ToArray(), WidthFunction, 
                (AttackChoice <= -1 && NPC.life > 1) ? ColorFunction5 : NPC.spriteDirection > 0 ? ColorFunction3 : ColorFunction2, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions4.ToArray(), WidthFunction, 
                (AttackChoice <= -1 && NPC.life > 1) ? ColorFunction5 : NPC.spriteDirection > 0 ? ColorFunction4 : ColorFunction, NPC.Size / 2, Shader.Shader, 10);

            #endregion
            spriteBatch.Draw(mutant, position, mutantRectangle, NPC.GetAlpha(drawColor), NPC.rotation, mutantOrigin, scale, SpriteEffects.None, 0);

            Texture2D aura = MutantAura.Value;
            Rectangle auraRectangle = new(79 * (NPC.spriteDirection < 0 ? 0 : 1), auraFrameY, 79, 86);

            if (NPC.localAI[3] >= 3)
                spriteBatch.Draw(aura, position - new Vector2(0, 24), new Microsoft.Xna.Framework.Rectangle?(auraRectangle), Color.White, NPC.rotation, auraRectangle.Size() / 2f, (Main.mouseTextColor / 200f - 0.35f) * 0.4f + 0.9f, SpriteEffects.None, 0);

            #endregion

            #region eye glare
            bool eyeGlare =
                    (NPC.ai[0] == 10 && NPC.ai[1] > 150)
                    || (NPC.ai[0] == 12 && NPC.ai[1] > 370 && NPC.ai[1] < 460)
                    || (NPC.ai[0] == -5 && NPC.ai[2] > 420 - 90 && NPC.ai[2] < 420);

            bool forcedMasoEye = ModeHandler.MasochistMode;

            if (eyeGlare || forcedMasoEye)
            {

                bool stop = player.ownedProjectileCounts[ModContent.ProjectileType<MutantSpearAim>()] > 0
                    || player.ownedProjectileCounts[ModContent.ProjectileType<MutantSpearDash>()] > 0
                    || player.ownedProjectileCounts[ModContent.ProjectileType<MutantSpearSpin>()] > 0
                    || player.ownedProjectileCounts[ModContent.ProjectileType<MutantSlimeRain>()] > 0;

                if (stop)
                    return false;

                if (!Main.gamePaused)
                    effectiveTime++;

                Color color = new(51, 255, 191);

                const int maxTime = 120;
                effectiveTime = MathHelper.Clamp(effectiveTime, 0, maxTime);

                rotationLerp = MathHelper.Lerp(rotationLerp, 1f, 0.05f);
                float rotation = MathHelper.TwoPi * (forcedMasoEye ? 0 : rotationLerp);
                float modifier = Math.Min(1f, (float)Math.Sin(Math.PI * effectiveTime / maxTime) * 2f);

                float opacity =
                    forcedMasoEye
                    ? 1f
                    : Math.Min(1f, modifier * 2f);

                float glareScale =
                    forcedMasoEye
                    ? scale.X * Main.cursorScale * 0.8f * Main.rand.NextFloat(0.75f, 1.25f)
                    : scale.X * modifier * Main.cursorScale * 1.25f;

                Texture2D star = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Effects/LifeStar", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                Rectangle rect = new(0, 0, star.Width, star.Height);
                Vector2 origin = new(star.Width / 2 + glareScale, star.Height / 2 + glareScale);
                Vector2 offset3 = NPC.spriteDirection < 0 ? new(16, 3) : new(-16, 3);
                Vector2 drawPos = position - offset3;
                drawPos.X += 6 * NPC.spriteDirection;
                drawPos.Y -= 11;


                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);


                spriteBatch.Draw(star, drawPos, new Rectangle?(rect), color * opacity, rotation, origin, glareScale, SpriteEffects.None, 0);
                spriteBatch.Draw(star, drawPos, new Rectangle?(rect), Color.White * opacity * 0.75f, rotation, origin, glareScale, SpriteEffects.None, 0);
                spriteBatch.ResetToDefault();
            }
            else
            {
                effectiveTime = 0;
                rotationLerp = 0;
            }
            #endregion

            return false;
        }
        private static WrapperShaderData<ShaderEffect.Auras.MutantP1Aura.Parameters>? MutantP1Aura;
        public static void DrawAura(SpriteBatch spriteBatch, Vector2 position, float auraScale, Color outerColor, float Opacity = 1f)
        {
            outerColor.A = 0;

            Color darkColor = outerColor;
            Color mediumColor = Color.Lerp(outerColor, Color.White, 0.75f);
            Color lightColor = Color.Lerp(outerColor, Color.White, 0.5f);

            Vector2 auraPos = position;
            float radius = 2000f * auraScale;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;
            var maxOpacity = Opacity;

            MutantP1Aura ??= ShaderEffect.Auras.MutantP1Aura.CreateAutoloadPass();
            MutantP1Aura.Parameters.colorMult = 7.35f;
            MutantP1Aura.Parameters.time = Main.GlobalTimeWrappedHourly;
            MutantP1Aura.Parameters.radius = radius;
            MutantP1Aura.Parameters.anchorPoint = auraPos;
            MutantP1Aura.Parameters.screenPosition = Main.screenPosition;
            MutantP1Aura.Parameters.screenSize = Main.ScreenSize.ToVector2();
            MutantP1Aura.Parameters.playerPosition = target.Center;
            MutantP1Aura.Parameters.maxOpacity = maxOpacity;
            MutantP1Aura.Parameters.darkColor = darkColor.ToVector4();
            MutantP1Aura.Parameters.midColor = mediumColor.ToVector4();
            MutantP1Aura.Parameters.lightColor = lightColor.ToVector4();

            spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, MutantP1Aura.Shader, Main.GameViewMatrix.TransformationMatrix);

            MutantP1Aura.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        }
        private static Core.WrapperShaderData<ShaderEffect.EternalFlameShader.Parameters>? FlameShader;
        public void DrawRing(SpriteBatch spriteBatch, Vector2 screenPos)
        {
            FlameShader ??= ShaderEffect.EternalFlameShader.CreateAutoloadPass();
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.SmokyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            FlameShader.Parameters.time = Main.GlobalTimeWrappedHourly;
            FlameShader.Parameters.screenPosition = screenPos;
            FlameShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            FlameShader.Parameters.anchorPoint = NPC.Center;
            FlameShader.Parameters.scale = 1;
            FlameShader.Parameters.firstColor = (AttackChoice <= -1 && NPC.life > 1) ? new Vector4(0.043f, 0.149f, 0.42f, 1) : new Vector4(0.302f, 1, 0.835f, 1);
            FlameShader.Parameters.secondColor = (AttackChoice <= -1 && NPC.life > 1) ? new Vector4(0.082f, 0.125f, 0.31f, 1) : new Vector4(0.098f, 0.341f, 0.286f, 1);
            FlameShader.Parameters.altColor = (AttackChoice <= -1 && NPC.life > 1) ? new Vector4(0f, 0.145f, 0.51f, 1) : new Vector4(0.2f, 0.831f, 0.525f, 1);

            FlameShader.Apply();
            spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

        }
    }
}
