using System.Collections.Generic;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class BaronTuskShrapnel : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/BanishedBaron/BaronShrapnel";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 40;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;

            Projectile.FargoSouls().CanSplit = false;
        }

        public NPC EmbeddedNPC = null;
        public Vector2 embedOffset = Vector2.Zero;

        public override bool? CanDamage() => Projectile.ai[1] == 1 ? false : base.CanDamage();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ref float State = ref Projectile.ai[1];
            if (State == 0)
            {
                EmbeddedNPC = target;
                embedOffset = Projectile.Center - target.Center;
                Projectile.velocity = Vector2.Zero;
                State = 1;
                Projectile.netUpdate = true;
            }

            for (int i = 0; i < 5; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UnusedBrown, Scale: 0.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }

            if (Main.player[Projectile.owner] != null)
            {
                IEnumerable<Projectile> embeddedShrapnel = Main.projectile.Where(p => p.TypeAlive<BaronTuskShrapnel>() && p.owner == Main.player[Projectile.owner].whoAmI && (p.ModProjectile as BaronTuskShrapnel)?.EmbeddedNPC == target);
                int shrapnel = embeddedShrapnel.Count();
                if (shrapnel >= 15 && hit.Damage > 2)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronHit with { Volume = 0.6f, PitchVariance = 0.4f }, Projectile.Center);
                    for (int i = 0; i <= 4; i++)
                    {
                        ParticleSpawnSettings p = new() { SpawnPosition = target.Center, Velocity = -Projectile.oldVelocity + Main.rand.NextVector2Circular(10, 10), DrawColor = Color.DarkRed, Lifetime = 45, Scale = new Vector2(0.33f, 1f), AdjustToLightColor = true };
                        SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);
                    }
                }
            }
        }
        public override void AI()
        {
            ref float State = ref Projectile.ai[1];
            Projectile.rotation = Projectile.velocity.RotatedBy(MathHelper.Pi).ToRotation();

            const float gravity = 0.25f;
            switch (State)
            {
                case 0:
                    {
                        Projectile.velocity.Y += gravity;
                        break;
                    }
                case 1:
                    {
                        Projectile.tileCollide = false;
                        Projectile.noEnchantmentVisuals = true;
                        if (EmbeddedNPC != null && EmbeddedNPC.Alive())
                        {
                            Projectile.Center = EmbeddedNPC.Center + embedOffset;
                            Projectile.rotation = embedOffset.ToRotation();
                        }
                        else
                        {
                            State = 2;
                        }
                        break;
                    }
                case 2:
                    {
                        Projectile.noEnchantmentVisuals = false;
                        Projectile.velocity = Vector2.Normalize(embedOffset) * Main.rand.NextFloat(15f, 25f);
                        Projectile.tileCollide = true;
                        Projectile.penetrate = 2;
                        EmbeddedNPC = null;
                        embedOffset = Vector2.Zero;
                        State = 3;
                        break;
                    }
                case 3:
                    {
                        Projectile.velocity.Y += gravity;
                        break;
                    }
            }

            if (Main.rand.NextBool(State == 1 ? 80 : 20))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UnusedBrown, Scale: 0.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UnusedBrown, Scale: 0.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }
        }

        public float WidthFunction(float completionRatio) => MathHelper.SmoothStep(Projectile.width * 1.2f, 2.5f, completionRatio);
        public Color ColorFunction(float completionRatio)
        {
            Color lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;

            return Color.Lerp(Color.Tan * 0.5f, Color.Brown * 0.5f, completionRatio) * 0.5f * lightLevel;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[1] != 1)
            {
                Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
                Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

                Shader.Apply();

                Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
                Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.CrustyNoise.Asset.Value;
                Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

                FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 25);
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
