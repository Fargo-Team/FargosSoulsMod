using System;
using System.Linq;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Weapons.SwarmDrops.GeminiGlaives;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class Spazmaglaive : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.Spazmaglaive.KEY;

        bool init = false;
        ref float Timer => ref Projectile.ai[0];
        bool Empowered
        {
            get => Projectile.ai[1] > 0;
            set => Projectile.ai[1] = value ? 1 : 0;
        }

        ref float Combined => ref Projectile.ai[2];
        ref float RendTimer => ref Projectile.localAI[0];
        Player Owner => Main.player[Projectile.owner];
        Vector2 OriginalVelocity;
        Vector2 GoalPos;
        Vector2 targetOffset;
        float maxSpeed;
        float ReturnTime = SpazmaglaiveData.ReturnTime * SpazmaglaiveData.SpeedMultiplier;
        NPC? Target;
        bool targetHit = false;
        bool TargetExists => Target != null && Target.Alive();
        bool LatchedToTarget => TargetExists && targetHit && RendTimer < SpazmaglaiveData.RendTime * (Empowered ? SpazmaglaiveData.EmpoweredRendTimeMultiplier : 1f) * SpazmaglaiveData.SpeedMultiplier;
        float empowering = -1f;
        float visualTimeOffset => 0.5f * MathF.Cos(Main.GlobalTimeWrappedHourly * 5f) + 0.5f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 18;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.light = 0.4f;
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = SpazmaglaiveData.ImmunityFrames * SpazmaglaiveData.SpeedMultiplier;
            Projectile.timeLeft = (int)(SpazmaglaiveData.ReturnTime + SpazmaglaiveData.RendTime * SpazmaglaiveData.EmpoweredRendTimeMultiplier + 60) * SpazmaglaiveData.SpeedMultiplier;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.extraUpdates = SpazmaglaiveData.SpeedMultiplier - 1;
            Projectile.rotation = MathHelper.PiOver2;
        }

        void Initialize()
        {
            OriginalVelocity = Projectile.velocity;
            maxSpeed = OriginalVelocity.Length();
            GoalPos = Owner.Center;
        }

        public override void AI()
        {
            if (!init)
            {
                Initialize();
                init = true;
            }

            // Combined with retiglaive, reset some values
            if (Combined > 0)
            {
                OriginalVelocity = Projectile.velocity;
                Timer = 0;
                Empowered = true;
                Combined = 0;
            }

            if (Empowered)
                Lighting.AddLight(Projectile.Center, 0.4f + 0.3f * visualTimeOffset, 0.7f - 0.3f * visualTimeOffset, 0.4f);
            else
                Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 0.4f);

            // Movement logic
            float completion = Math.Clamp(Timer * (Empowered ? 3f : 1f) / ReturnTime, 0, 1);
            GoalPos = Owner.Center;
            if (LatchedToTarget)
                GoalPos = Target!.Center + targetOffset;
            else if (TargetExists && !targetHit)
                GoalPos = Target!.Center;
            float dist = Projectile.Distance(GoalPos);
            if (completion >= 0.8f && (!LatchedToTarget))
            {
                maxSpeed += 0.1f;
                if (dist < 32)
                {
                    Projectile.Kill();
                    return;
                }
            }

            // Movement (special movement for when it's being combined with retiglaive)
            if (empowering >= 0f && !Empowered)
            {
                float c = Math.Clamp(empowering / 60f, 0f, 1f);
                Projectile.velocity = Vector2.Lerp(OriginalVelocity, Vector2.Zero, MathF.Sqrt(c));
                empowering++;
            }
            else
            {
                Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.SafeDirectionTo(GoalPos) * maxSpeed, targetHit ? 1f : completion);
                if (completion >= 1 && Projectile.velocity.Length() > dist)
                {
                    Projectile.velocity.Normalize();
                    Projectile.velocity *= dist;
                }
            }
            
            // 
            if (!Empowered && !LatchedToTarget && empowering < 0 && RendTimer <= 0)
            {
                var retiglaives = (from r in Main.projectile
                                   where r.active && r.type == RetiglaiveData.ID && r.owner == Projectile.owner && r.ai[1] > -1 && r.ai[0] >= 1
                                   orderby r.timeLeft
                                   select r).ToArray();

                if (retiglaives.Count() > 0)
                {
                    empowering = 0;
                    retiglaives[0].ai[1] = -1f;     // GlaiveIndex
                    retiglaives[0].ai[2] = Projectile.whoAmI;   // Set retiglaive to fly towards my position
                    OriginalVelocity = Projectile.velocity;

                    NPC? n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 2000, false, false));
                    if (n != null && n.Alive())
                    {
                        Target = n!;
                        GoalPos = n!.Center;
                    }
                }
            }


            if (LatchedToTarget)
                RendTimer++;
            Timer++;
            Projectile.rotation -= (Empowered ? 0.5f : 0.4f) / SpazmaglaiveData.SpeedMultiplier;

            /* Visuals */
            if (LatchedToTarget)
            {
                Color color = Empowered ? Main.hslToRgb(MathHelper.Lerp(0f, 120f, visualTimeOffset) / 360f, 0.9f, 0.5f) : Main.hslToRgb(Main.rand.NextFloat(70f, 140f) / 360f, 0.9f, 0.5f); ;

                // Flung spark particles
                if (Main.rand.NextFloat() < 0.21f)
                {
                    float randomRot = Main.rand.NextFloat(MathHelper.PiOver4 * 0.5f) - MathHelper.PiOver4 * 0.5f;
                    Vector2 dir = Projectile.DirectionTo(Target!.Center).RotatedBy(randomRot);
                    Vector2 pos = Projectile.Center + dir * 45f;
                    Vector2 vel = dir.RotatedBy(-MathHelper.PiOver2) * Main.rand.NextFloat(5f, 30f);

                    SparkParticleEmitter.SpawnGravitySpark(new()
                    {
                        SpawnPosition = pos,
                        Lifetime = 15,
                        DrawColor = color,
                        Scale = new(Main.rand.NextFloat(0.4f, 0.6f)),
                        Velocity = vel + Projectile.velocity,
                    }, 0.7f);
                }
            }
            else
            {
                Color color = Empowered ? Main.hslToRgb(MathHelper.Lerp(0f, 120f, visualTimeOffset) / 360f, 0.9f, 0.5f) : Main.hslToRgb(Main.rand.NextFloat(70f, 140f) / 360f, 0.9f, 0.5f); ;

                // Emit sparks as it flies
                if (Main.rand.NextFloat() < 0.4f)
                {
                    Vector2 pos = Projectile.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi) * 30f;
                    Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 6f);

                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = pos,
                        Lifetime = 20,
                        DrawColor = color,
                        Scale = new(Main.rand.NextFloat(0.3f, 0.6f)),
                        Velocity = vel,
                    });
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Initiate sawing behavior. If not empowered, set hit NPC as target
            if (!targetHit && (Target == null || target == Target))
            {
                Projectile.velocity = Vector2.Zero;
                Target = target;
                targetOffset = Projectile.Center - target.Center;
                targetHit = true;
            }
            SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.3f}, Projectile.Center);

            base.OnHitNPC(target, hit, damageDone);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var tex = TextureAssets.Projectile[Projectile.type].Value;
            var origin = tex.Size() * 0.5f;
            Color glowColor = Empowered
                ? Color.Lerp(new Color(255, 0, 0), new Color(0, 255, 0), visualTimeOffset)
                : Color.Lerp(new Color(0, 200, 0), new Color(200, 255, 200), visualTimeOffset);

            // Afterimages
            if (!LatchedToTarget)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int i = ProjectileID.Sets.TrailCacheLength[Projectile.type] - 1; i >= 0; i--)
                {
                    float scaleFactor = ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Color trailColor = glowColor;
                    Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition,
                        null, trailColor * ((scaleFactor - i) / scaleFactor), Projectile.oldRot[i], origin, Projectile.scale * ((scaleFactor - i) / scaleFactor), SpriteEffects.None);
                }
                Main.spriteBatch.ResetToDefault();
            }

            FargoSoulsUtil.DrawGlow(TextureAssets.Projectile[Projectile.type], Projectile.Center, Projectile.rotation, 1f, glowColor * 0.7f, 5f);

            // Sawblade effect
            if (LatchedToTarget)
            {
                Texture2D bTex = TextureAssets.Projectile[ProjectileID.TerraBlade2].Value;
                Rectangle bFrame = bTex.Frame(1, 4);
                Vector2 bOrigin = bFrame.Size() * 0.5f;
                float bSize = Projectile.scale * (Empowered ? 0.8f : 0.7f);
                Vector2 bPos = Projectile.Center - Main.screenPosition;
                float bRot = Projectile.rotation + 1f - Main.GlobalTimeWrappedHourly * 5f;

                // Inner Blades
                Main.EntitySpriteDraw(bTex, bPos, bFrame, glowColor * 0.1f, bRot + 6f, bOrigin, bSize, SpriteEffects.FlipVertically);
                Main.EntitySpriteDraw(bTex, bPos, bFrame, glowColor * 0.2f, bRot + 4f, bOrigin, bSize, SpriteEffects.FlipVertically);
                Main.EntitySpriteDraw(bTex, bPos, bFrame, glowColor * 0.4f, bRot + 1.5f, bOrigin, bSize, SpriteEffects.FlipVertically);

                // Blade Edges
                Main.EntitySpriteDraw(bTex, bPos, bTex.Frame(1, 4, 0, 3), Color.White * 0.25f, bRot + 4f, bOrigin, bSize, SpriteEffects.FlipVertically);
                Main.EntitySpriteDraw(bTex, bPos, bTex.Frame(1, 4, 0, 3), Color.White * 0.5f, bRot + 1.5f, bOrigin, bSize, SpriteEffects.FlipVertically);
            }

            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);

            return false;
        }
    }
}