using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class HallowReflectStar : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.SuperStar);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.scale = 1.2f;
            Projectile.timeLeft = 600;
        }

        public override void OnSpawn(IEntitySource source)
        {
            for (int i = 0; i < 16; i++)
            {
                Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver4) * Main.rand.NextFloat(0.5f, 1f);

                SparkParticleEmitter.SpawnSpark(new()
                {
                    SpawnPosition = Projectile.Center + vel,
                    Velocity = vel,
                    DrawColor = Color.Silver,
                    Scale = new(1.5f * Main.rand.NextFloat(0.8f, 1.2f)),
                    Lifetime = 60,
                });
            }
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X / 10;

            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1200, true, true));
            const float desiredFlySpeedInPixelsPerFrame = 20;
            const float amountOfFramesToLerpBy = 25; // minimum of 1, please keep in full numbers even though it's a float!
            if (Projectile.ai[0]++ >= 10 && target.Alive() && Projectile.numHits == 0)
            {
                Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * desiredFlySpeedInPixelsPerFrame;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            //super star cannon slash projectile
            Vector2 v = Main.rand.NextVector2CircularEdge(200f, 200f);
            if (v.Y < 0f)
                v.Y *= -1f;
            v.Y += 100f;
            Vector2 vector = v.SafeNormalize(Vector2.UnitY) * 10f;
            Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), target.Center - vector * 20f, vector, ProjectileID.SuperStarSlash, Projectile.damage, 0f, Projectile.owner, 0f, target.Center.Y);
            if (p != null)
            {
                p.DamageType = DamageClass.Summon;
                p.usesIDStaticNPCImmunity = false; //in the rare instance you are using super star cannon
                p.usesLocalNPCImmunity = true;
                p.localNPCHitCooldown = -1;
                p.Name = Projectile.Name;
                p.netUpdate = true;
            }

            Projectile.damage *= 0;
            Projectile.velocity *= 0;
            Projectile.hide = true;
            Projectile.timeLeft = 20; //allow afterimage to fade

            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.5f }, Projectile.Center);
            for (int i = 0; i < 10; i++)
            {
                ParticleSpawnSettings settings = new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = Main.rand.NextFloat(0f, 5f) * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi),
                    DrawColor = Color.Silver,
                    Scale = Vector2.One * Main.rand.NextFloat(1f, 1.6f),
                    Lifetime = 18,
                    Rotation = 0
                };
                SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);

            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.5f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Silver, Color.Transparent, completionRatio) * 0.7f;
        }


        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 10);

            Texture2D glow = FargoTexture.Content.Projectiles.GlowRing.Asset.Value;
            Main.EntitySpriteDraw(glow, Projectile.GetDrawPosition(), glow.Bounds, Projectile.GetAlpha(lightColor) * 0.7f, 0, glow.Size() / 2, Projectile.scale / 1.5f, SpriteEffects.None, 0);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}