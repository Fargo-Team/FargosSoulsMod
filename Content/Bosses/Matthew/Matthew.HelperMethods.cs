using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.Bosses.Matthew
{
    public partial class Matthew
    {
        public void SwitchBehaviorState(BehaviorStates? specificBehaviorState = null, bool targetClosest = false)
        {
            if (specificBehaviorState.HasValue)
            {
                AIState = (int)specificBehaviorState.Value;
            }
            else
            {
                BehaviorStates previousAttack = (BehaviorStates)AIState;

                if (previousAttack >= BehaviorStates.Dash)
                    AttackCounter++;

                // Reset the attack weights and switch idling after 3 attacks.
                if (AttackCounter >= 4f)
                {
                    AttackCounter = 0f;
                    foreach (BehaviorStates state in AttackWeightMultipliers.Keys)
                        AttackWeightMultipliers[state] = 1f;

                    AIState = (int)BehaviorStates.Cooldown;
                }
                else
                {
                    // Decrease the weight of the previous attack and increase the weights of the others.
                    foreach (BehaviorStates state in AttackWeightMultipliers.Keys)
                    {
                        if (state == previousAttack)
                            AttackWeightMultipliers[state] -= 0.2f;
                        else
                            AttackWeightMultipliers[state] += 0.2f;
                    }

                    WeightedRandom<BehaviorStates> attackPool = new WeightedRandom<BehaviorStates>();
                    attackPool.Add(BehaviorStates.Dash, 1.2f);
                    attackPool.Add(BehaviorStates.Heartillery);
                    attackPool.Add(BehaviorStates.HeartRainDash);

                    // Apply weights to all attacks in the pool.
                    for (int i = 0; i < attackPool.elements.Count; i++)
                        attackPool.elements[i] = new Tuple<BehaviorStates, double>(attackPool.elements[i].Item1, attackPool.elements[i].Item2 * AttackWeightMultipliers[attackPool.elements[i].Item1]);

                    AIState = (int)attackPool.Get();
                }
            }

            if (targetClosest || AttackCounter >= 3)
                NPC.TargetClosest(false);

            Timer = 0f;
            LocalAIState = 0f;
            NPC.netUpdate = true;
        }

        private void Movement(Vector2 target, float maxSpeed = 35f, float speedMultiplier = 1f)
        {
            float accel = 0.4f * speedMultiplier;
            float decel = 0.7f * speedMultiplier;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed * speedMultiplier);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }

        private void NeutralMovement(Player target)
        {
            Vector2 desiredPos = target.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.15f, 0.15f), 0.5f);
            NPC.velocity += NPC.DirectionTo(target.Center) * 0.03f;
            float cap = ModeHandler.MasochistMode ? 5.5f : 4.5f;
            NPC.velocity = NPC.velocity.ClampLength(0, cap);
        }

        private void HoverAboveGround(float timer, float sineHoverInterval = 30, float maxVerticalSpeed = 3f)
        {
            Vector2 groundAtNPC = FindGroundPosition(NPC.Center.ToTileCoordinates());
            float sineWaveHeight = MathHelper.Lerp(-16f, 16f, MathF.Sin(timer / sineHoverInterval) * 0.5f + 0.5f);
            float heightAboveGround = groundAtNPC.Y - 64f + sineWaveHeight;
            if (MathF.Abs(NPC.Center.Y - heightAboveGround) <= 0.8f)
            {
                NPC.velocity.Y *= 0.8f;
                if (NPC.velocity.Y > 0.1f && NPC.velocity.Y < 0.1f)
                    NPC.velocity.Y = 0f;
            }
            else
            {
                NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, (heightAboveGround - NPC.Center.Y), 0.06f);
            }
            NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxVerticalSpeed, maxVerticalSpeed);
        }

        private Vector2 FindGroundPosition(Point basePoint, int maxAttempts = 200)
        {
            int counterAbove = 0;
            int counterBelow = 0;

            if (WorldGen.InWorld(basePoint.X, basePoint.Y))
            {
                // Tile is solid. Check to ensure the tile above is also isn't solid and move up if it is.
                if (WorldGen.SolidTile(basePoint.X, basePoint.Y))
                {
                    bool shouldStopSearching = counterAbove >= maxAttempts;
                    while (WorldGen.SolidTile(basePoint.X, basePoint.Y - 1) && basePoint.Y >= 1 && !shouldStopSearching)
                    {
                        basePoint.Y--;
                        counterAbove++;
                    }
                }
                // Tile isn't solid. Check to ensure the tile under it is solid and move down if it isn't.
                else
                {
                    bool shouldStopSearching = counterBelow >= maxAttempts;
                    while (!WorldGen.SolidTile(basePoint.X, basePoint.Y + 1) && basePoint.Y < Main.maxTilesY && !shouldStopSearching)
                    {
                        basePoint.Y++;
                        counterBelow++;
                    }
                }
            }

            return basePoint.ToWorldCoordinates();
        }

        private void SpawnParticles_MatthewSparkles(ParticleSpawnSettings settings, float scaleMultiplier = 1f, float bloomOpacity = 0.08f, DrawLayer drawLayer = DrawLayer.AfterNPCs)
        {
            ScaleUpDownBackglowParticle sparkleParticle = GlobalParticlePools.ScaleUpDownBackglowParticlePool.RequestParticle();
            sparkleParticle.SetBasicInfo(SmallSparkleTexture);
            sparkleParticle.MapSpawnSettings(settings);
            sparkleParticle.ShouldDrawAdditively = true;
            sparkleParticle.ShouldAdjustToLightingColor = false;
            sparkleParticle.NormalizedScaleUpTime = 0.125f;
            sparkleParticle.NormalizedScaleDownTime = 0.75f;
            sparkleParticle.MinScale = Vector2.Zero;
            sparkleParticle.MaxScale = Vector2.One * Main.rand.NextFloat(0.8f, 1f) * scaleMultiplier;
            sparkleParticle.ScaleEasingFunction = Easing.InOutSine;
            sparkleParticle.VelocityMultiplier = new Vector2(0.92f, 0.94f);
            sparkleParticle.RotationIncrement = 0.06f * Main.rand.NextBool().ToDirectionInt();
            sparkleParticle.BackingBloomDrawColor = Color.LightPink;
            sparkleParticle.BackingBloomOpacity = bloomOpacity;
            sparkleParticle.BackingBloomScale = Vector2.One;
            GlobalParticleSystem.AddParticleToSystem(sparkleParticle, drawLayer, true);
        }

        private void SpawnParticles_HeartShotParticles(Vector2 spawnPostion, int minDust = 10, int maxDust = 12, int minSparkles = 4, int maxSparkles = 6)
        {
            int dustAmt = Main.rand.Next(minDust, maxDust + 1);
            for (int i = 0; i < dustAmt; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(3f, 3f);
                Dust.NewDust(spawnPostion, 1, 1, DustID.TintableDustLighted, velocity.X, velocity.Y, 0, Color.HotPink, 0.6f);
            }

            int sparkleAmt = Main.rand.Next(minSparkles, maxSparkles + 1);
            for (int i = 0; i < sparkleAmt; i++)
            {
                float maxSpeed = Main.rand.NextFloat(3f, 5f);
                Vector2 velocity = Main.rand.NextVector2CircularEdge(maxSpeed, maxSpeed);

                ParticleSpawnSettings sparkleSettings = new()
                {
                    SpawnPosition = spawnPostion,
                    Lifetime = 45,
                    Velocity = velocity,
                    DrawColor = Color.LightPink,
                    Scale = Vector2.Zero,
                    Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                };

                SpawnParticles_MatthewSparkles(sparkleSettings);
            }
        }

        private void SpawnParticles_HeartilleryChargeUpParticles()
        {
            float chargeInterpolant = Utils.GetLerpValue(0f, AnimationSpeed * 5f, Timer, true);

            float maxXSpeed = Main.rand.NextFloat(0.6f, 1.2f) * NPC.direction;
            float maxYSpeed = Main.rand.NextFloat(-3f, -1f);
            Vector2 velocity = new Vector2(maxXSpeed, maxYSpeed).RotatedByRandom(MathHelper.ToRadians(20f));
            Vector2 scale = Vector2.One * Main.rand.NextFloat(0.6f, 0.8f) * MathHelper.Lerp(0.5f, 1f, chargeInterpolant);

            ParticleSpawnSettings smokeSettings = new()
            {
                SpawnPosition = Vector2.Zero,
                Lifetime = 30,
                Velocity = velocity,
                DrawColor = Color.LightPink,
                Scale = scale,
                Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                Opacity = 0.8f * MathHelper.Lerp(0.3f, 1f, chargeInterpolant),
                DrawAdditively = false,
                AdjustToLightColor = false,
            };

            SmokeParticle heartMist = GlobalParticlePools.SmokeParticlePool.RequestParticle();
            heartMist.MapSpawnSettings(smokeSettings);
            heartMist.FrameY = Main.rand.Next(8);
            heartMist.ScaleChangeRate = 0.12f;
            heartilleryParticleRenderer.Add(heartMist);

            if (Main.rand.NextBool(12))
            {
                int sparkleAmt = Main.rand.Next(1, 3);
                for (int i = 0; i < sparkleAmt; i++)
                {
                    maxXSpeed = Main.rand.NextFloat(1f, 2f) * NPC.direction;
                    maxYSpeed = Main.rand.NextFloat(-4f, -2f);
                    velocity = new Vector2(maxXSpeed, maxYSpeed).RotatedByRandom(MathHelper.ToRadians(30f));

                    ParticleSpawnSettings sparkleSettings = new()
                    {
                        SpawnPosition = Vector2.Zero,
                        Lifetime = 25,
                        Velocity = velocity,
                        DrawColor = Color.LightPink,
                        Scale = Vector2.Zero,
                        Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                    };

                    float scaleMultiplier = MathHelper.Lerp(0.3f, 1f, chargeInterpolant);
                    ScaleUpDownBackglowParticle sparkleParticle = GlobalParticlePools.ScaleUpDownBackglowParticlePool.RequestParticle();
                    sparkleParticle.SetBasicInfo(SmallSparkleTexture);
                    sparkleParticle.MapSpawnSettings(sparkleSettings);
                    sparkleParticle.ShouldDrawAdditively = true;
                    sparkleParticle.ShouldAdjustToLightingColor = false;
                    sparkleParticle.NormalizedScaleUpTime = 0.125f;
                    sparkleParticle.NormalizedScaleDownTime = 0.75f;
                    sparkleParticle.MinScale = Vector2.Zero;
                    sparkleParticle.MaxScale = Vector2.One * Main.rand.NextFloat(0.8f, 1f) * scaleMultiplier;
                    sparkleParticle.ScaleEasingFunction = Easing.InOutSine;
                    sparkleParticle.VelocityMultiplier = new Vector2(0.92f, 0.94f);
                    sparkleParticle.RotationIncrement = 0.06f * Main.rand.NextBool().ToDirectionInt();
                    sparkleParticle.BackingBloomDrawColor = Color.LightPink;
                    sparkleParticle.BackingBloomOpacity = 0.08f;
                    sparkleParticle.BackingBloomScale = Vector2.One;
                    heartilleryParticleRenderer.Add(sparkleParticle);
                }
            }
        }

        private void SpawnParticles_ExhaustedSparklesAndShit()
        {
            if (Main.rand.NextBool(8))
            {
                ParticleSpawnSettings sparkSettings = new()
                {
                    SpawnPosition = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height),
                    Lifetime = 25,
                    DrawColor = Color.LightPink,
                    Scale = Vector2.One * 0.4f,
                    Opacity = 0.4f,
                    Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                    AdjustToLightColor = false
                };

                DrawLayer layer = Main.rand.NextBool() ? DrawLayer.BeforeNPCs : DrawLayer.AfterNPCs;
                SparkParticleEmitter.SpawnGravitySpark(sparkSettings, 0.3f, Easing.InOutSine, true, layer);
            }

            if (Main.rand.NextBool(20))
            {
                ParticleSpawnSettings sparkleSettings = new()
                {
                    SpawnPosition = NPC.Center + Main.rand.NextVector2Circular(NPC.width, NPC.height),
                    Lifetime = Main.rand.Next(30, 45),
                    Velocity = Vector2.UnitY * 3f * Main.rand.NextFloat(0.75f, 1f),
                    DrawColor = Color.LightPink,
                    Scale = Vector2.Zero,
                    Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                };

                SpawnParticles_MatthewSparkles(sparkleSettings);
            }
        }

        private void SpawnParticles_ScreamStreaks()
        {
            Vector2 directionOut = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi);
            ParticleSpawnSettings sparkSettings = new()
            {
                SpawnPosition = NPC.Center + directionOut * 18f,
                Lifetime = 15,
                Velocity = directionOut * Main.rand.NextFloat(4f, 6f),
                DrawColor = Color.LightPink,
                Scale = Vector2.One * 0.4f,
                Opacity = 0.4f,
                Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                AdjustToLightColor = false
            };
            SparkParticleEmitter.SpawnSpark(sparkSettings, Easing.InOutSine, true);
        }
    }
}
