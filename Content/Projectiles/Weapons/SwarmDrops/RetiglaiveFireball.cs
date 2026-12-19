using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RetiglaiveFireball : ModProjectile
    {
        ref float TargetID => ref Projectile.ai[0];
        ref float Timer => ref Projectile.ai[1];
        NPC? Target;
        Vector2 OriginalVelocity;
        float maxSpeed;
        Vector2 GoalPos;
        bool init = false;

        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 360;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (!init)
            {
                Target = Main.npc[(int)TargetID];
                OriginalVelocity = Projectile.velocity;
                maxSpeed = OriginalVelocity.Length();
                init = true;
            }

            if (Timer < 0)
                Projectile.velocity = Vector2.Zero;
            else if (Target != null && Target.Alive() && Target.CanBeChasedBy())
            {
                float completion = Math.Clamp(Timer / 60f, 0, 1);
                GoalPos = Target!.Center;
                Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.DirectionTo(GoalPos) * maxSpeed * (Timer / 20f), completion);
            }
            else
            {
                Projectile.Kill();
                return;
            }

            maxSpeed++;

            if (Timer >= 0)
                Timer++;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 3; i++)
            {
                Color c = Color.Lerp(new Color(255, 100, 100), Color.Red, Main.rand.NextFloat()) * 1.5f;
                Vector2 s = new(Main.rand.NextFloat(0.4f, 1.2f));
                ParticleSpawnSettings spawninfo = new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.4f) * Main.rand.NextFloat(4f, 12f),
                    DrawColor = c,
                    Scale = s,
                    Lifetime = 40
                };
                SparkParticleEmitter.SpawnSpark(spawninfo);
            }

            Projectile.position += Projectile.velocity / 2;
            Projectile.noEnchantmentVisuals = true;
            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = 10;
            Projectile.damage = 0;
            Timer = -1;
            Projectile.netUpdate = true;
        }

        private static WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters>? Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Apply();
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.MutantStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;
            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2 + Projectile.velocity / 2, Shader.Shader, 20);

            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            Color c = new Color(255, 50, 50, 255);
            Color c2 = new Color(255, 200, 200) * 0.5f;

            return Color.Lerp(c, c2, completionRatio);
        }
    }
}
