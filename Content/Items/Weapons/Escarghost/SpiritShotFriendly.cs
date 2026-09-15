using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Primitives;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow
{
    public class SpiritShotFriendly : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(FargosSoundRegistry.DeviIceOrb, Projectile.Center);
            }

            int maxSpd = 12;
            Player player = Main.player[Projectile.owner];

            if (--Projectile.ai[1] > -90f && Projectile.ai[1] < 0f && --Projectile.ai[2] <= 0)
            {
                Vector2 mouse = player.FargoSouls().GetLocalMousePosition();
                Vector2 dist = mouse - Projectile.Center;
                dist.Normalize();
                dist *= maxSpd;
                int str = 20;
                if (Projectile.Distance(mouse) > 30)
                    Projectile.velocity = (Projectile.velocity * str + dist) / (str + 1);
            }
            if (Projectile.ai[1] < 0)
            {
                if (Projectile.velocity.Length() < maxSpd)
                {
                    Projectile.velocity *= 1.03f;
                }
                else
                {
                    Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * maxSpd;
                }
            }

            Lighting.AddLight(Projectile.Center, 0.625f, 0.3f, 0.6f);
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            Projectile.rotation += 0.3f * Projectile.direction;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.numHits + 1 > 0)
                modifiers.SourceDamage *= (1f + 2f) / (Projectile.numHits + 1 + 2f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[1] -= 10;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 2;
            height /= 2;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[1] > -120)
            {
                if (Projectile.ai[2] <= 0)
                    Projectile.penetrate -= 1;
                Projectile.ai[2] = 10;
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X / 2;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y / 2;
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.oldPos[i] + Projectile.Size / 2 + Projectile.velocity, DustID.HallowedTorch);
                d.scale = MathHelper.Lerp(0.3f, 1.5f, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]);
                d.noGravity = true;
                if (i != 1)
                    d.noLight = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 25);

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 0.85f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {
                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio) * 4;
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.HotPink, Color.Transparent, completionRatio) * 0.7f;
        }
        
        public static Vector3[] ToVector3s(Projectile p)
        {
            var v = p.oldPos;

            var v3 = new List<Vector3>();
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != Vector2.Zero)
                    v3.Add(new Vector3(v[i].X - Main.screenPosition.X + p.width / 2, v[i].Y - Main.screenPosition.Y + p.height / 2, 0));
            }

            if (v3.Count < 2)
                return [Vector3.Zero, Vector3.Zero];

            return v3.ToArray();
        }
        private static WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -200f, 200f);

            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            using var shaderScope = SanePrimitiveRenderer.BeginShaderScope(Shader.Shader, Matrix.Identity, Matrix.Identity, projection);
            using var trailMesh = TriangleStripBuilder.BuildStripPooled(ToVector3s(Projectile), WidthFunction, ColorFunction, PrimitiveMeshCache.Shared, textured: true, smoothingCurve: StripCurveType.Hermite);
            shaderScope.Draw(trailMesh.View);



            using var strip = TriangleStripBuilder.BuildStripPooled(ToVector3s(Projectile), widthFunc: WidthFunction, colorFunc: ColorFunction,
                cache: PrimitiveMeshCache.Shared, smoothingSegments: 0, joinStyle: StripJoinStyle.Miter, textured: true);
            SanePrimitiveRenderer.DrawMesh(Matrix.Identity, Matrix.Identity, projection, strip.View);
            return false;
        }
        
        /*
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoTexture.Trails.FadedStreak.Asset.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
        */
    }
}