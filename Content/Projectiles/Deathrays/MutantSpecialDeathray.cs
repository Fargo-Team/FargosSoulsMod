using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public abstract class MutantSpecialDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.MutantSpecialDeathray.KEY;
        public MutantSpecialDeathray(int maxTime) : base(maxTime) { }
        public MutantSpecialDeathray(int maxTime, int drawDistance) : base(maxTime, drawDistance: drawDistance) { }
        public MutantSpecialDeathray(int maxTime, float hitboxModifier) : base(maxTime, hitboxModifier: hitboxModifier) { }
        public float randomNumber;
        public float widthJitter;
        public float CountUp = 0;
        public float CountUpIncrement = 0.03f;
        public float decayFactor = 0;
        public Vector2 meshOffset = Vector2.Zero;
        public Vector4[] ShaderColors = [
            new Vector4(0.051f, 0.251f, 0.525f, 1),
            new Vector4(0.012f, 0.031f, 0.047f, 1),
            new Vector4(0.016f, 0.031f, 0.282f, 1),
            new Vector4(0.549f, 0.776f, 0.831f, 1),
            new Vector4(0, 1, 1, 1),
            new Vector4(0.004f, 1, 0.804f, 1)
            ];
        public float textureStretchX1 = 0.2f;
        public override void OnSpawn(IEntitySource source)
        {
            randomNumber = Main.rand.Next(6);
        }
        public override void AI()
        {
            ShaderVisuals();
            if (Projectile.width >= 0.8f)
                Particles();
        }
        public virtual void ShaderVisuals()
        {
            widthJitter += 0.01f;
            if (Projectile.localAI[0] > maxTime / 1.9f)
            {
                if (CountUpIncrement > 0)
                    CountUpIncrement -= 0.001f;
            }
            CountUp += CountUpIncrement;

            if (Projectile.localAI[0] > maxTime / 1.25f)
            {
                decayFactor += 0.1f;
            }
        }
        public virtual void Particles()
        {
            ParticleSpawnSettings spawninfo = new()
            {
                SpawnPosition = Projectile.Center + Vector2.Normalize(Projectile.velocity) * Main.rand.Next(drawDistance),
                Velocity = Vector2.Normalize(Projectile.velocity) * 5,
                DrawColor = Color.White,
                Scale = new Vector2(1.2f) * new Vector2(Projectile.scale, Projectile.scale),
                Lifetime = 10,
                Rotation = 0 + Main.rand.Next(10)
            };
            if (Main.rand.NextBool(3))
                SparkleParticleEmitter.SpawnBigSparkle(spawninfo);
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.MutantDeathray.Parameters>? Deathray;
        public virtual float WidthFunction(float x) 
        {
            float width = Projectile.width * Projectile.scale;
            float s = 0.03f;
            if (x < s)
                return MathHelper.SmoothStep(width * 0.1f, width, x / s) + (float.Sin(MathHelper.SmoothStep(width * widthJitter, width, x)) * -6);
            return width + (float.Sin(MathHelper.SmoothStep(width *widthJitter, width, x)) * -6);
        }
        public static Color ColorFunction(float x)
        {
            var col = Color.DodgerBlue;
            col.A = 150;
            return col;
        }
        public void DrawFunc(Projectile projectile)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.HoneycombNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Projectiles.MutantDeathray.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.scalingTime = CountUp;
            Deathray.Parameters.laserDirection = Projectile.velocity;
            Deathray.Parameters.screenPosition = Main.screenPosition;
            Deathray.Parameters.seed = randomNumber;
            Deathray.Parameters.decay = decayFactor;
            Deathray.Parameters.textureStretchX1 = textureStretchX1;
            Deathray.Parameters.navyBlue = ShaderColors[0];
            Deathray.Parameters.black = ShaderColors[1];
            Deathray.Parameters.navyBlue2 = ShaderColors[2];
            Deathray.Parameters.lightCyan = ShaderColors[3];
            Deathray.Parameters.brightCyan = ShaderColors[4];
            Deathray.Parameters.olo = ShaderColors[5];

            Deathray.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * drawDistance;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, meshOffset, Deathray.Shader, 30, BlendState.AlphaBlend);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawFunc(Projectile);
            return false;
        }
    }
}
