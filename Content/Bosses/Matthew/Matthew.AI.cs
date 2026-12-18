using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Matthew
{
    public partial class Matthew
    {
        public override void AI()
        {
            // Switch to idling if there's nothing to target.
            if ((!NPC.HasValidTarget || !Main.player.IndexInRange(NPC.target)) && HasCompletedSpawnAnimation)
            {
                NPC.TargetClosest();
                if (AIState != (int)BehaviorStates.SearchForTarget)
                    SwitchBehaviorState(BehaviorStates.SearchForTarget);
            }

            // Switch to the spawn animation if it hasn't been done yet.
            if (!HasCompletedSpawnAnimation && !HasCompletedDeathAnimation)
            {
                if (AIState != (int)BehaviorStates.SpawnAnimation)
                    SwitchBehaviorState(BehaviorStates.SpawnAnimation);
            }

            // Stop chasing the current target if they're too far away.
            Player target = Main.player[NPC.target];
            if (NPC.Distance(target.Center) > 3500f)
            {
                if (AIState != (int)BehaviorStates.SearchForTarget)
                {
                    NPC.target = -1;
                    SwitchBehaviorState(BehaviorStates.SearchForTarget);
                }
            }

            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.damage = NPC.defDamage;
            NPC.rotation = NPC.rotation.AngleLerp(0f, 0.025f);
            ShakeVector = Vector2.Lerp(ShakeVector, Vector2.Zero, 0.08f);
            SquashVector = Vector2.Lerp(SquashVector, Vector2.One, 0.08f);
            SquashVector = SquashVector.ClampLength(1f, 3f);
            heartilleryParticleRenderer.Update();

            switch ((BehaviorStates)AIState)
            {
                case BehaviorStates.SearchForTarget:
                    BaseBehavior_SearchForTarget(ref NPC.localAI[0]);
                    break;

                case BehaviorStates.SpawnAnimation:
                    BaseBehavior_SpawnAnimation(target);
                    break;

                case BehaviorStates.DeathAnimation:
                    BaseBehavior_DeathAnimation(target);
                    break;

                case BehaviorStates.FlyTowardsPlayer:
                    BaseBehavior_FlyTowardsPlayer(target);
                    break;

                case BehaviorStates.Cooldown:
                    BaseBehavior_Cooldown(target);
                    break;

                case BehaviorStates.Dash:
                    AttackBehavior_Dash(target, ref NPC.localAI[0]);
                    break;

                case BehaviorStates.Heartillery:
                    AttackBehavior_Heartillery(target);
                    break;

                case BehaviorStates.HeartRainDash:
                    AttackBehavior_Dash(target, ref NPC.localAI[0], true);
                    break;
            }

            NPC.spriteDirection = NPC.direction;
            Lighting.AddLight(NPC.Center, Color.White.ToVector3() * NPC.scale * NPC.Opacity * 0.85f);
        }

        public void BaseBehavior_SearchForTarget(ref float despawnTimer)
        {
            if (LocalAIState == 0f)
            {
                // Switch if a new valid target has been obtained.
                if (NPC.HasValidTarget)
                {
                    SwitchBehaviorState(BehaviorStates.FlyTowardsPlayer, true);
                    return;
                }

                // Otherwise, despawn after 5 seconds.
                if (despawnTimer >= 300f)
                {
                    Timer = 0f;
                    LocalAIState = 1f;
                    SoundEngine.PlaySound(SoundID.Zombie79.WithPitchOffset(0.2f), NPC.Center);
                    NPC.netUpdate = true;
                }

                NPC.TargetClosest();
                NPC.velocity.X *= 0.92f;
                NPC.direction = (NPC.velocity.X > 0).ToDirectionInt();
                NPC.noGravity = true;
                NPC.noTileCollide = false;
                NPC.damage = 0;
                CurrentAnimation = (int)AnimationState.Idle;

                HoverAboveGround(Timer, 45f);
                despawnTimer++;
                Timer++;
            }

            // Despawn if nothing gets found.
            if (LocalAIState == 1f)
            {
                if (NPC.velocity.Y > -16f)
                    NPC.velocity.Y -= 0.08f;
                NPC.EncourageDespawn(2);
            }
        }

        public void BaseBehavior_SpawnAnimation(Player target)
        {
            NPC.damage = 0;

            // Lie flat on the ground when initially spawned in.
            if (LocalAIState == 0f)
            {
                CurrentAnimation = (int)AnimationState.Splat;
                NPC.noGravity = false;
                NPC.noTileCollide = false;

                bool randomShakeChance = Main.rand.NextBool(120);
                if (randomShakeChance)
                {
                    float shakeStrength = Main.rand.NextFloat(12f, 14f);
                    ShakeVector = Main.rand.NextVector2CircularEdge(shakeStrength, shakeStrength * 0.25f);
                }

                bool shakeParticlesChance = randomShakeChance && Main.rand.NextBool(5);
                if (Main.rand.NextBool(64) || shakeParticlesChance)
                {
                    int sparkleAmt = shakeParticlesChance ? Main.rand.Next(3, 5) : 1;
                    for (int i = 0; i < sparkleAmt; i++)
                    {
                        Vector2 sparkleVelocity = shakeParticlesChance ? new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-3f, -2f)) : Vector2.UnitY * -3f * Main.rand.NextFloat(0.5f, 1f);
                        int sparkleLifetime = shakeParticlesChance ? Main.rand.Next(30, 45) : Main.rand.Next(60, 75);
                        ParticleSpawnSettings sparkleSettings = new()
                        {
                            SpawnPosition = NPC.Bottom - Vector2.UnitY * 8f + Main.rand.NextVector2Circular(NPC.width, NPC.height * 0.5f),
                            Lifetime = sparkleLifetime,
                            Velocity = sparkleVelocity,
                            DrawColor = Color.LightPink,
                            Scale = Vector2.Zero,
                            Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                        };

                        DrawLayer sparkleLayer = Main.rand.NextBool() ? DrawLayer.BeforeNPCs : DrawLayer.AfterNPCs;
                        SpawnParticles_MatthewSparkles(sparkleSettings, drawLayer: sparkleLayer);
                    }
                }

                if (NPC.Distance(target.Center) <= 80f || NPC.GetLifePercent() < 1f)
                {
                    LocalAIState = 1f;
                    NPC.netUpdate = true;
                }
            }

            // Actual spawn animation sequence.
            if (LocalAIState == 1f)
            {
                if (Timer <= 60f)
                {
                    CurrentAnimation = (int)AnimationState.Splat;
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;
                    NPC.damage = 0;

                    float interpolant = Easing.InQuad(Timer / 60f);
                    ShakeVector = Vector2.Lerp(ShakeVector, new Vector2(6f, 4f), interpolant);

                    float particleInterpolant = MathHelper.Clamp(Easing.InQuad(Timer / 45f), 0f, 1f);
                    int particleSpawnRate = (int)MathHelper.Lerp(6, 3, particleInterpolant);
                    if (Main.rand.NextBool(particleSpawnRate))
                    {
                        ParticleSpawnSettings sparkleSettings = new()
                        {
                            SpawnPosition = NPC.Bottom - Vector2.UnitY * 8f + Main.rand.NextVector2Circular(NPC.width, NPC.height * 0.5f),
                            Lifetime = Main.rand.Next(30, 45),
                            Velocity = Vector2.UnitY * -7f * Main.rand.NextFloat(0.75f, 1f),
                            DrawColor = Color.LightPink,
                            Scale = Vector2.Zero,
                            Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                        };

                        SpawnParticles_MatthewSparkles(sparkleSettings, particleInterpolant);
                    }

                    if (Timer == 60f)
                    {
                        CurrentAnimation = (int)AnimationState.Idle;
                        NPC.velocity = -Vector2.UnitY * 14f;
                        SquashVector = new Vector2(0.5f, 1.5f);
                        ShakeVector = Vector2.Zero;
                        SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown.WithPitchOffset(0.25f), NPC.Center);
                        NPC.netUpdate = true;
                    }
                }
                else if (Timer <= 120f)
                {
                    if (Timer == 90f)
                        SoundEngine.PlaySound(SoundID.Zombie80, NPC.Center);

                    if (Timer >= 90f)
                        SpawnParticles_ScreamStreaks();

                    float interpolant = Utils.GetLerpValue(90f, 100f, Timer, true) * Utils.GetLerpValue(120f, 100f, Timer, true);
                    ShakeVector = Vector2.Lerp(ShakeVector, Vector2.One * 6f, interpolant);
                    NPC.rotation = Main.rand.NextFloat(MathHelper.ToRadians(30f) * interpolant);
                    NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    NPC.velocity *= 0.9f;
                }

                if (Timer >= 150f)
                {
                    NPC.rotation = 0f;
                    HasCompletedSpawnAnimation = true;
                    SwitchBehaviorState(BehaviorStates.FlyTowardsPlayer, targetClosest: true);
                }

                Timer++;
            }
        }

        public void BaseBehavior_DeathAnimation(Player target)
        {
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.damage = 0;

            if (LocalAIState == 0f)
            {
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.rotation += NPC.velocity.X * 0.1f;
                NPC.direction = (NPC.velocity.X > 0f).ToDirectionInt();
                CurrentAnimation = (int)AnimationState.SpinLoop;

                if (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) || NPC.collideY)
                {
                    LocalAIState = 1f;
                    NPC.rotation = 0f;
                    SoundEngine.PlaySound(FargosSoundRegistry.Splat.WithVolume(1.2f), NPC.Center);
                    NPC.netUpdate = true;
                }
            }

            if (LocalAIState == 1f)
            {
                // Lay on the ground for a bit before shaking and getting back up.
                if (Timer <= 240f)
                {
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;
                    NPC.velocity.X *= 0.96f;
                    CurrentAnimation = (int)AnimationState.Splat;

                    float interpolant = Easing.InQuad(Utils.GetLerpValue(150f, 240f, Timer, true));
                    ShakeVector = Vector2.Lerp(ShakeVector, new Vector2(6f, 4f), interpolant);

                    if (Timer == 240f)
                    {
                        CurrentAnimation = (int)AnimationState.Idle;
                        NPC.velocity = -Vector2.UnitY * 14f;
                        NPC.direction *= -1;
                        SquashVector = new Vector2(0.5f, 1.5f);
                        ShakeVector = Vector2.Zero;
                        SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown.WithPitchOffset(0.25f), NPC.Center);
                        NPC.netUpdate = true;
                    }
                }
                else
                {
                    if (Timer < 360f)
                        NPC.velocity *= 0.9f;

                    if (Timer >= 320f && Timer <= 340f)
                    {
                        SpawnParticles_ScreamStreaks();
                        if (Timer == 320f)
                            SoundEngine.PlaySound(SoundID.Zombie80.WithPitchOffset(0.2f), NPC.Center);

                        float interpolant = Utils.GetLerpValue(320f, 325f, Timer, true) * Utils.GetLerpValue(340f, 335f, Timer, true);
                        ShakeVector = Vector2.Lerp(ShakeVector, Vector2.One * 6f, interpolant);
                        NPC.rotation = Main.rand.NextFloat(MathHelper.ToRadians(30f) * interpolant);
                    }

                    NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    SpawnParticles_ExhaustedSparklesAndShit();
                }

                // Float away slowly.
                if (Timer >= 360f)
                {
                    NPC.velocity.X += 0.03f * NPC.direction;
                    NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -6f, 6f);
                    NPC.velocity.Y -= 0.08f;
                    NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -7f, 7f);

                    NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    NPC.EncourageDespawn(2);
                }

                Timer++;
            }
        }

        public void BaseBehavior_FlyTowardsPlayer(Player target)
        {
            NeutralMovement(target);
            if (Timer >= 240f)
                SwitchBehaviorState();

            NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
            CurrentAnimation = (int)AnimationState.Idle;
            Timer++;
        }

        public void BaseBehavior_Cooldown(Player target)
        {
            // Hover idly above the ground for 4 seconds before switching back to attacking.
            if (Timer >= 300f)
                SwitchBehaviorState(BehaviorStates.FlyTowardsPlayer, true);

            if (Timer <= 240f)
            {
                if (Timer == 1f)
                {
                    int smokeAmt = Main.rand.Next(7, 11);
                    for (int i = 0; i < smokeAmt; i++)
                    {
                        ParticleSpawnSettings smokeSettings = new()
                        {
                            SpawnPosition = NPC.Center,
                            Lifetime = Main.rand.Next(30, 45),
                            Velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi * i / smokeAmt) * Main.rand.NextFloat(2f, 4f),
                            DrawColor = Color.LightPink,
                            Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                            Scale = Vector2.One * Main.rand.NextFloat(1.2f, 1.6f),
                            Opacity = 0.7f,
                            DrawAdditively = false,
                            AdjustToLightColor = true,
                        };
                        SmokeParticleEmitter.SpawnSmoke(smokeSettings, true, 0.06f, pixelated: true);
                    }
                    SoundEngine.PlaySound(SoundID.NPCHit47.WithPitchOffset(0.12f).WithVolume(1.2f), NPC.Center);
                }

                SpawnParticles_ExhaustedSparklesAndShit();

                float idealRotationDegrees = MathHelper.Lerp(-20f, 20f, MathF.Sin(Timer / 15f) * 0.5f + 0.5f);
                NPC.rotation = NPC.rotation.AngleLerp(MathHelper.ToRadians(idealRotationDegrees), 0.18f);
                NPC.velocity.X *= 0.92f;
                NPC.damage = 0;
                CurrentAnimation = (int)AnimationState.Idle;

                HoverAboveGround(Timer, 30f);
                if (Timer == 240f)
                {
                    NPC.velocity = -Vector2.UnitY * 14f;
                    SquashVector = new Vector2(0.5f, 1.5f);
                    ShakeVector = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown.WithPitchOffset(0.25f), NPC.Center);
                    NPC.netUpdate = true;
                }
            }
            else
            {
                if (Timer >= 260f && Timer <= 290f)
                {
                    if (Timer == 260f)
                        SoundEngine.PlaySound(SoundID.Zombie80, NPC.Center);
                    SpawnParticles_ScreamStreaks();
                }
               
                float interpolant = Utils.GetLerpValue(260f, 270f, Timer, true) * Utils.GetLerpValue(290f, 280f, Timer, true);
                ShakeVector = Vector2.Lerp(ShakeVector, Vector2.One * 6f, interpolant);
                NPC.rotation = Main.rand.NextFloat(MathHelper.ToRadians(30f) * interpolant);
                NPC.velocity *= 0.92f;
                NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
            }

            Timer++;
        }

        public void AttackBehavior_Dash(Player target, ref float dashDirection, bool heartRain = false)
        {
            int windup = heartRain ? 120 : 75;
            int rearBack = 15;
            int dashTime = heartRain ? 60 : 45;
            int dashCooldown = 20;
            int endLag = 70;
            int timeBeforeAttackSwitch = 180;
            float dashSpeed = heartRain ? 0.6f : 0.72f;
            float attackSwitchDistance = 200f;
            Vector2 squashTarget_Windup = new Vector2(0.8f, 1.2f);
            Vector2 squashTarget_Dash = new Vector2(1.3f, 0.7f);

            // Spawn sparkles at the bottom of the hat to mimic them being twirled around itself as it dashes.
            if (Timer % 2f == 0f && Timer < windup + dashTime)
            {
                bool behind = Main.rand.NextBool();
                for (int i = 0; i < 2; i++)
                {
                    ParticleSpawnSettings sparkleSettings = new()
                    {
                        SpawnPosition = NPC.Bottom + Main.rand.NextVector2Circular(NPC.width * 0.5f, 12f).RotatedBy(NPC.rotation),
                        Lifetime = 45,
                        Velocity = Vector2.UnitX * Main.rand.NextFloat(3f, 5f) * behind.ToDirectionInt(),
                        DrawColor = Color.LightPink,
                        Scale = Vector2.Zero,
                        Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                    };

                    DrawLayer sparkleLayer = behind ? DrawLayer.BeforeNPCs : DrawLayer.AfterNPCs;
                    SpawnParticles_MatthewSparkles(sparkleSettings, 0.9f, 0.02f, sparkleLayer);
                }
            }

            if (Timer < windup)
            {
                if (Timer < AnimationSpeed * 4)
                    CurrentAnimation = (int)AnimationState.SpinStart;
                else
                    CurrentAnimation = (int)AnimationState.SpinLoop;

                if (Timer < windup - rearBack)
                {
                    int flyDirection = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    Vector2 setupPosition = heartRain ? target.Center - Vector2.UnitY * 160f : target.Center;
                    Movement(setupPosition + Vector2.UnitX * flyDirection * 200, 10f);
                    NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    NPC.rotation = NPC.velocity.X * -0.04f;
                }
                else
                {
                    if (Timer == windup - rearBack)
                    {
                        SoundEngine.PlaySound(SoundID.Item4.WithPitchOffset(0.25f), NPC.Center);
                        dashDirection = (NPC.Center.X <= target.Center.X).ToDirectionInt();
                    }

                    NPC.velocity.Y *= 0.6f;
                    NPC.velocity.X -= 0.64f * dashDirection;
                    NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.04f, 0.065f);
                    SquashVector = Vector2.Lerp(SquashVector, squashTarget_Windup, 0.175f);
                    TrailOpacity = MathHelper.Lerp(TrailOpacity, 1f, 0.13f);
                }
            }
            else if (Timer < windup + dashTime)
            {
                NPC.velocity.X += dashSpeed * dashDirection;
                NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.014f, 0.175f);
                SquashVector = Vector2.Lerp(SquashVector, squashTarget_Dash, 0.25f);
                TrailOpacity = MathHelper.Lerp(TrailOpacity, 1f, 0.13f);

                if (Timer == windup + (int)(dashTime * 0.15f))
                    SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown.WithPitchOffset(0.3f), NPC.Center);
            }
            else
            {
                TrailOpacity = MathHelper.Lerp(TrailOpacity, 0f, 0.125f);
                if (Timer < windup + dashTime + dashCooldown)
                {
                    CurrentAnimation = (int)AnimationState.SpinEnd;
                    NPC.velocity *= 0.92f;
                    NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.07f, 0.045f);
                }
                else
                {
                    NeutralMovement(target);
                    NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                    CurrentAnimation = (int)AnimationState.Idle;
                }

                bool canSwitchAttacks = NPC.Distance(target.Center) <= attackSwitchDistance && Timer >= windup + dashTime + dashCooldown + endLag;
                bool switchAfterToolLong = Timer >= windup + dashTime + dashCooldown + endLag + timeBeforeAttackSwitch;
                if (canSwitchAttacks || switchAfterToolLong)
                    SwitchBehaviorState();
            }

            if (Timer >= windup + (int)(dashTime * 0.4f) && Timer <= windup + dashTime + dashCooldown - 7)
            {
                if (FargoSoulsUtil.HostCheck && Timer % 7f == 0f && heartRain)
                {
                    Vector2 heartSpawnPosition = NPC.Top + Vector2.UnitY * 8f;
                    Vector2 heartVelocity = new Vector2(3f * -Math.Sign(NPC.velocity.X), Main.rand.NextFloat(-11f, -9f));
                    int heartDamage = FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 0.8f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), heartSpawnPosition, heartVelocity, ModContent.ProjectileType<MatthewHeart>(), heartDamage, 1f);

                    SoundEngine.PlaySound(SoundID.Item28.WithPitchOffset(0.2f), NPC.Center);
                    SpawnParticles_HeartShotParticles(heartSpawnPosition, 5, 7, 3, 5);
                    SquashVector = new Vector2(1.24f, 0.86f);
                }
            }

            Timer++;
        }

        public void AttackBehavior_Heartillery(Player target)
        {
            float windup = 50;
            float endlag = 40;

            if (Timer <= windup)
            {
                if (Timer < AnimationSpeed * 8)
                    CurrentAnimation = (int)AnimationState.HeartilleryStart;
                else
                    CurrentAnimation = (int)AnimationState.HeartilleryLoop;

                if (Timer == AnimationSpeed * 5)
                    SoundEngine.PlaySound(SoundID.Item4.WithPitchOffset(0.4f).WithVolume(1.2f), NPC.Center);
                SpawnParticles_HeartilleryChargeUpParticles();

                int flyDirection = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                Vector2 idlePosition = target.Center + new Vector2(200f * flyDirection, -100f);
                Movement(idlePosition, 8f, 0.6f);
                NPC.direction = (target.Center.X <= NPC.Center.X).ToDirectionInt();
                ShakeVector = new Vector2(Utils.Remap(Timer, 0f, windup, 0f, 6f, true));

                if (Timer == windup)
                {
                    NPC.velocity.Y += 4f;
                    NPC.velocity.X += NPC.SafeDirectionTo(target.Center).X * -3f;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 pos = NPC.Top;
                        for (int i = -1; i <= 1; i++)
                        {
                            const float gravity = 0.36f;
                            float time = 70f;
                            Vector2 distance = Main.player[NPC.target].Center + Vector2.UnitX * (i * 120 + Main.rand.NextFloat(-20f, 20f)) - pos;
                            int minDist = 100;
                            distance.X = Math.Max(Math.Abs(distance.X), minDist) * Math.Sign(distance.X);
                            distance *= 1.2f;
                            distance.X /= time;
                            distance.Y = distance.Y / time - 0.5f * gravity * time;

                            Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, distance, ModContent.ProjectileType<MatthewHeart>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer);
                        }
                    }

                    Vector2 hatTipPosition = NPC.Center + new Vector2(12f * NPC.spriteDirection, -16f);
                    SpawnParticles_HeartShotParticles(hatTipPosition);
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartCast.WithPitchOffset(0.15f), NPC.Center);
                    SquashVector = new Vector2(1.2f, 0.8f);
                    ShakeVector = Vector2.Zero;
                }
            }
            else
            {
                if (Timer - windup < AnimationSpeed * 4)
                    CurrentAnimation = (int)AnimationState.HeartilleryEnd;
                else
                    CurrentAnimation = (int)AnimationState.Idle;

                NPC.velocity *= 0.94f;
                if (Timer > windup + endlag)
                    SwitchBehaviorState();
            }

            Timer++;
        }
    }
}
