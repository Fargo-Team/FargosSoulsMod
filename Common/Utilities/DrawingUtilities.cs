using System;
using System.Collections.Generic;
using System.Reflection;
using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Primitives;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace FargowiltasSouls
{
    public static partial class FargoSoulsUtil
    {
        public static void CreatePerspectiveMatrixes(out Matrix view, out Matrix projection)
        {
            int height = Main.instance.GraphicsDevice.Viewport.Height;

            Vector2 zoom = Main.GameViewMatrix.Zoom;
            Matrix zoomScaleMatrix = Matrix.CreateScale(zoom.X, zoom.Y, 1f);

            // Get a matrix that aims towards the Z axis (these calculations are relative to a 2D world).
            view = Matrix.CreateLookAt(Vector3.Zero, Vector3.UnitZ, Vector3.Up);

            // Offset the matrix to the appropriate position.
            view *= Matrix.CreateTranslation(0f, -height, 0f);

            // Flip the matrix around 180 degrees.
            view *= Matrix.CreateRotationZ(MathHelper.Pi);

            if (Main.LocalPlayer.gravDir == -1f)
                view *= Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, height, 0f);

            // Account for the current zoom.
            view *= zoomScaleMatrix;

            projection = Matrix.CreateOrthographicOffCenter(0f, Main.screenWidth * zoom.X, 0f, Main.screenHeight * zoom.Y, 0f, 1f) * zoomScaleMatrix;
        }

        private static readonly FieldInfo shaderTextureField = typeof(MiscShaderData).GetField("_uImage1", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly FieldInfo shaderTextureField2 = typeof(MiscShaderData).GetField("_uImage2", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>
        /// Uses reflection to set uImage1. Its underlying data is private and the only way to change it publicly
        /// is via a method that only accepts paths to vanilla textures.
        /// </summary>
        /// <param name="shader">The shader</param>
        /// <param name="texture">The texture to set</param>
        public static void SetShaderTexture(this MiscShaderData shader, Asset<Texture2D> texture) => shaderTextureField.SetValue(shader, texture);

        /// <summary>
        /// Uses reflection to set uImage2. Its underlying data is private and the only way to change it publicly
        /// is via a method that only accepts paths to vanilla textures.
        /// </summary>
        /// <param name="shader">The shader</param>
        /// <param name="texture">The texture to set</param>
        public static void SetShaderTexture2(this MiscShaderData shader, Asset<Texture2D> texture) => shaderTextureField2.SetValue(shader, texture);

        public static void SetTexture1(this Texture2D texture) => Main.instance.GraphicsDevice.Textures[1] = texture;

        public static void SetTexture2(this Texture2D texture) => Main.instance.GraphicsDevice.Textures[2] = texture;

        public static Vector4 ToVector4(this Rectangle rectangle) => new(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);

        public static string VanillaTextureProjectile(int projectileID) => $"Terraria/Images/Projectile_{projectileID}";
        public static string VanillaTextureNPC(int npcID) => $"Terraria/Images/NPC_{npcID}";
        public static string VanillaTextureItem(int itemID) => $"Terraria/Images/Item_{itemID}";

        public static void GenericProjectileDraw(Projectile projectile, Color lightColor, Texture2D texture = null, Vector2? drawPos = null, float? rotation = null, Rectangle? frame = null, SpriteEffects? effects = null)
        {
            rotation ??= projectile.rotation;
            drawPos ??= projectile.Center;
            texture ??= TextureAssets.Projectile[projectile.type].Value;
            Rectangle rectangle;
            if (!frame.HasValue)
            {
                int sizeY = texture.Height / Main.projFrames[projectile.type]; //ypos of lower right corner of sprite to draw
                int frameY = projectile.frame * sizeY;
                rectangle = new(0, frameY, texture.Width, sizeY);
            }
            else
                rectangle = frame.Value;

            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects;
            if (effects == null)
            {
                spriteEffects = projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            } else
            {
                spriteEffects = (SpriteEffects)effects;
            }
            Main.EntitySpriteDraw(texture, drawPos.Value - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), rectangle, projectile.GetAlpha(lightColor),
                    rotation.Value, origin, projectile.scale, spriteEffects, 0);
        }
        public static void DrawGlow(Asset<Texture2D> texture, Vector2 position, float rotation, float scale, Color glowColor, float glowRadius, bool additiveGlow = true, Rectangle? source = null, Vector2? origin = null, int spriteDir = 1)
        {
            int sizeY = texture.Height();
            if (source != null) sizeY = source.Value.Height;
            Rectangle rectangle = new(0, source == null ? 0 : source.Value.Y, texture.Width(), sizeY);
            if (origin == null) origin = rectangle.Size() / 2;
            SpriteEffects effects = spriteDir > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (additiveGlow)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            }
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * glowRadius;

                Main.EntitySpriteDraw(texture.Value, position + afterimageOffset - Main.screenPosition, rectangle, glowColor,
                    rotation, origin.Value, scale, effects, 0);
            }
            if (additiveGlow)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
        }
        public static void ProjectileWithGlowDraw(Projectile projectile, Color lightColor, Color? glowColor, float glowRadius, Texture2D texture = null, bool additiveGlow = true, bool alsoAdditiveMainSprite = false)
        {
            texture ??= TextureAssets.Projectile[projectile.type].Value;
            glowColor ??= Color.White * 0.7f;

            int sizeY = texture.Height / Main.projFrames[projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = projectile.frame * sizeY;
            Rectangle rectangle = new(0, frameY, texture.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (additiveGlow)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            }

            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * glowRadius;

                Main.EntitySpriteDraw(texture, projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), rectangle, glowColor.Value,
                    projectile.rotation, origin, projectile.scale, spriteEffects, 0);
            }

            if (additiveGlow && !alsoAdditiveMainSprite)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
            GenericProjectileDraw(projectile, lightColor, texture);
            if (additiveGlow && alsoAdditiveMainSprite)
            {
                Main.spriteBatch.ResetToDefault();
            }
        }
        public static void ProjectileWithTrailDraw(Projectile projectile, Color lightColor, Texture2D texture = null, Vector2? drawPos = null, int? trailLength = null, bool additiveTrail = false, bool alsoAdditiveMainSprite = true, Rectangle? frame = null)
        {
            drawPos ??= projectile.Center;
            texture ??= TextureAssets.Projectile[projectile.type].Value;

            Rectangle rectangle;
            if (!frame.HasValue)
            {
                int sizeY = texture.Height / Main.projFrames[projectile.type]; //ypos of lower right corner of sprite to draw
                int frameY = projectile.frame * sizeY;
                rectangle = new(0, frameY, texture.Width, sizeY);
            }
            else
                rectangle = frame.Value;
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            trailLength ??= ProjectileID.Sets.TrailCacheLength[projectile.type];

            if (additiveTrail)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            }
            for (int i = 0; i < trailLength.Value; i++)
            {
                Color oldColor = lightColor * 0.75f;
                oldColor = (Color)(oldColor * ((float)(trailLength - i) / trailLength));
                Vector2 oldPos = projectile.oldPos[i] + projectile.Size / 2;
                float oldRot = projectile.oldRot[i];
                Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), rectangle, projectile.GetAlpha(oldColor),
                    oldRot, origin, projectile.scale, spriteEffects, 0);
            }
            if (additiveTrail && !alsoAdditiveMainSprite)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
            GenericProjectileDraw(projectile, lightColor, texture, drawPos, frame: rectangle);
            if (additiveTrail && alsoAdditiveMainSprite)
            {
                Main.spriteBatch.ResetToDefault();
            }
        }
        public static Vector3[] ToVector3s(Vector2[] v, Vector2 offset)
        {
            var v3 = new List<Vector3>();
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != Vector2.Zero)
                    v3.Add(new Vector3(v[i].X - Main.screenPosition.X + offset.X, v[i].Y - Main.screenPosition.Y + offset.Y, 0));
            }

            return v3.ToArray();
        }
        /// <summary>
        /// Render a shader effect trail with the primitive rendering system.
        /// </summary>
        public static void RenderTrail(Vector2[] positions, Func<float, float> widthFunction, Func<float, Color>  colorFunction, Vector2 offset, Effect shader, int smoothingSegments, BlendState? blendState = null)
        {
            //Rent a render target lease
            using var lease = RenderTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, Main.graphics.GraphicsDevice.PresentationParameters.BackBufferWidth / 2, Main.graphics.GraphicsDevice.PresentationParameters.BackBufferHeight / 2);

            //save the spritebatch settings in a variable to restore at the end of the draw
            Main.spriteBatch.End(out var ss);
            using (lease.Scope(clearColor: Color.Transparent))
            {
                //PointClamp or PointWrap samplerstates used for nearest neighbor scaling
                //0.5f matrix automatically adjusts draw positions to the right spot on the half-size target
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, Matrix.CreateScale(0.5f, 0.5f, 1.0f));

                // Actual trail rendering:

                Vector3[] trailPositions = ToVector3s(positions, offset);
                if (trailPositions.Length >= 2)
                {
                    Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -200f, 200f);

                    using var shaderScope = SanePrimitiveRenderer.BeginShaderScope(shader, Matrix.Identity, Matrix.Identity, projection, blendState: blendState);
                    using var trailMesh = TriangleStripBuilder.BuildStripPooled(trailPositions, widthFunction, colorFunction,
                        PrimitiveMeshCache.Shared, joinStyle: StripJoinStyle.Perpendicular,
                        textured: true, smoothingCurve: StripCurveType.Linear, smoothingSegments: smoothingSegments);
                    shaderScope.Draw(trailMesh.View);
                }
                // Actual rendering ends
                // The rest is just pixelation

                Main.spriteBatch.End();
            }
            //Main.Transform accounts for the game view level and such automatically
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, Main.Transform);
            //Draw the target at 2x scale, effectively making it match the screen again with larger pixel size
            Main.spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(ss);
            
        }
        public static string EmptyTexture => FargoTexture.Content.Projectiles.Empty.KEY;

        public static Vector2 MonitorResOffset(Texture2D texture)
        {
            Vector2 drawOffset = Vector2.Zero;
            float xScale = (float)Main.screenWidth / texture.Width;
            float yScale = (float)Main.screenHeight / texture.Height;
            float scale = xScale;

            if (xScale != yScale)
            {
                if (yScale > xScale)
                {
                    scale = yScale;
                    drawOffset.X -= (texture.Width * scale - Main.screenWidth) * 0.5f;
                }
                else
                {
                    drawOffset.Y -= (texture.Height * scale - Main.screenHeight) * 0.5f;
                }
            }

            return drawOffset;
        }

        public static float MonitorResScale(Texture2D texture) => MonitorResOffset(texture).X;

        public static void ResizeRenderTarget(ref RenderTarget2D target, Vector2 screenSize, bool dispose = true)
        {
            if (dispose)
            {
                target?.Dispose();
            }
            target = new RenderTarget2D(Main.graphics.GraphicsDevice, (int)screenSize.X, (int)screenSize.Y);
        }

        public static bool EModeRespritesActive => ModeHandler.EternityMode && SoulConfig.Instance.BossRecolors;
    }
}
