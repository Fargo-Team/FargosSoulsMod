using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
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
    public class Retiglaive : ModProjectile
    {
        // TODO: Add target here so it can be accessed anywhere outside specific functions

        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.Retiglaive.KEY;

        bool init = false;
        ref float Timer => ref Projectile.ai[0];
        int AfterShotTimer = 0;
        Vector2 AfterShotVelocity = Vector2.Zero;
        public ref float GlaiveIndex => ref Projectile.ai[1];
        ref float GlaiveTarget => ref Projectile.ai[2];     // For merging with spaz glaive
        bool Empowered
        {
            get => Projectile.localAI[0] > 0;
            set => Projectile.localAI[0] = value ? 1 : 0;
        }
        readonly int ReturnTime = RetiglaiveData.ReturnTime * RetiglaiveData.SpeedMultiplier;
        Player Owner => Main.player[Projectile.owner];
        Vector2 OriginalVelocity;
        Vector2 GoalPos;
        float maxSpeed;
        bool drawAfterImg = true;
        float curveDir;
        float curveStr;

        float orbitAngle;
        float FanGap = 0.6f;
        int targetWho = -1;
        NPC? Target;
        bool TargetExists => Target != null && Target.Alive();
        float visualTimeOffset => 0.5f * MathF.Cos(Main.GlobalTimeWrappedHourly * 5f) + 0.5f;

        Vector2 SlotOffset() => new Vector2(RetiglaiveData.OrbitDistance).RotatedBy((MathHelper.TwoPi / RetiglaiveData.OrbitingGlaiveCount * GlaiveIndex * 2) + MathHelper.PiOver4);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.light = 0.4f;
            Projectile.width = 90;
            Projectile.height = 90;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = RetiglaiveData.OrbitTime * 3;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.extraUpdates = RetiglaiveData.SpeedMultiplier - 1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(AfterShotTimer);
            writer.WriteVector2(AfterShotVelocity);
        }

        void Initialize()
        {
            if (GlaiveIndex == -1)
                return;

            OriginalVelocity = Projectile.velocity;
            maxSpeed = OriginalVelocity.Length();
            GoalPos = Owner.Center;
            curveDir = Main.rand.NextBool() ? 1 : -1;
            curveStr = Main.rand.NextFloat(0.04f, 0.07f);

            if (Main.myPlayer == Projectile.owner)
            {
                var glaives = (from x in Main.projectile
                               where x.active && x.type == Type && x.owner == Projectile.owner && x.timeLeft > 60 && x.whoAmI != Projectile.whoAmI && x.ai[1] != -1
                               orderby x.ai[1]
                               select x).ToArray();

                List<int> freeIndices = [.. Enumerable.Range(0, RetiglaiveData.OrbitingGlaiveCount)];

                for (int i = 0; i < glaives.Length; i++)
                {
                    var proj = glaives[i];
                    freeIndices.Remove((int)proj.ai[1]);
                }
                if (freeIndices.Count == 0)
                {
                    for (int i = 0; i < glaives.Length; i++)
                        glaives[i].localAI[0] = 1;  // Empower all existing glaives

                    Projectile.Kill();
                    return;
                }
                else
                    GlaiveIndex = freeIndices.Min();

            }

            orbitAngle = SlotOffset().ToRotation();
        }

        NPC? GetTarget()
        {
            NPC? target = null;
            float targetRadius = 1600;
            if (targetWho >= 0 && Main.npc[targetWho].Alive() && Main.npc[targetWho].CanBeChasedBy() && Projectile.Distance(Main.npc[targetWho].Center) < targetRadius)
                target = Main.npc[targetWho];
            else
            {
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, targetRadius, false, false));
                if (n.Alive())
                    target = n;
            }

            if (target == null)
            {
                targetWho = -1;
                Target = null;
                return null;
            }

            float angle = Owner.DirectionTo(target.Center).ToRotation();
            float mergeAngle = FanGap * RetiglaiveData.OrbitingGlaiveCount / 2f;

            foreach (Projectile p in Main.projectile)
            {
                if (!p.active || p.type != Type || p.owner != Projectile.owner || p.whoAmI == Projectile.whoAmI)
                    continue;
                if (p.ModProjectile is not Retiglaive g || g.GlaiveIndex < 0 || g.targetWho < 0)
                    continue;

                NPC other = Main.npc[g.targetWho];
                if (other == target || !other.Alive() || !other.CanBeChasedBy())
                    continue;

                float diff = MathHelper.WrapAngle(Owner.DirectionTo(other.Center).ToRotation() - angle);
                if (Math.Abs(diff) < mergeAngle && other.whoAmI < target.whoAmI)
                {
                    target = other;
                    angle = Owner.DirectionTo(target.Center).ToRotation();
                }
            }

            targetWho = target.whoAmI;
            Target = target;
            return target;
        }

        // why did i spend so much time on all this
        void UpdateOrbitAngle()
        {
            float desiredAngle;
            NPC? target = GetTarget();

            if (target == null)
                desiredAngle = SlotOffset().ToRotation();
            else
            {
                float targetAngle = Owner.DirectionTo(target.Center).ToRotation();

                var fan = Main.projectile
                    .Where(p => p.active && p.type == Type && p.owner == Projectile.owner
                             && p.ModProjectile is Retiglaive g && g.GlaiveIndex >= 0 && g.targetWho == targetWho)
                    .OrderBy(p => MathHelper.WrapAngle(((Retiglaive)p.ModProjectile).orbitAngle - targetAngle))
                    .ToList();

                int rank = fan.IndexOf(Projectile);
                desiredAngle = targetAngle + (rank - (fan.Count - 1) / 2f) * FanGap;
            }

            orbitAngle = Utils.AngleTowards(orbitAngle, desiredAngle, 0.1f);
        }

        public override void AI()
        {
            float afterShotTime = 15f;
            drawAfterImg = true;

            if (!init) {
                Initialize();
                init = true;
            }

            // Movement Logic
            float completion = Math.Clamp(Timer / ReturnTime, 0, 1);
            float dist;
            if (completion > 0.3f && GlaiveIndex >= 0)
                if (Timer > (RetiglaiveData.ReturnTime + RetiglaiveData.OrbitTime) * RetiglaiveData.SpeedMultiplier)
                {
                    GoalPos = Owner.Center;
                    maxSpeed += 0.2f;
                    dist = Projectile.Distance(GoalPos);
                    if (dist < 32)
                    {
                        Projectile.Kill();
                        return;
                    }
                }
                else
                {
                    UpdateOrbitAngle();
                    GoalPos = Owner.Center + orbitAngle.ToRotationVector2() * SlotOffset().Length();
                }

            // Merging with spazmaglaive
            if (GlaiveIndex <= -1)
            {
                Projectile spaz = Main.projectile[(int)GlaiveTarget];
                if (spaz.Alive() && Projectile.owner == spaz.owner)
                {
                    GoalPos = spaz.Center;
                    if (GlaiveIndex == -1)
                        OriginalVelocity = Projectile.velocity;

                    float mergeCompletion = Math.Clamp(-GlaiveIndex / 20f, 0f, 1f);
                    Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.DirectionTo(GoalPos) * maxSpeed, mergeCompletion);
                    Projectile.rotation += (0.4f + GlaiveIndex * GlaiveIndex * 0.001f) / RetiglaiveData.SpeedMultiplier;

                    GlaiveIndex--;

                    if (GlaiveIndex <= -40 * RetiglaiveData.SpeedMultiplier || Projectile.Distance(GoalPos) < 64)
                    {
                        spaz.ai[2] = 1;
                        SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.3f}, Projectile.Center);
                        Projectile.Kill();
                    }
                }
                else
                    Projectile.Kill();

                return;
            }

            // Movement
            dist = Projectile.Distance(GoalPos);
            if (completion < 1f)
                OriginalVelocity = OriginalVelocity.RotatedBy(MathHelper.Lerp(0f, curveStr, completion) * curveDir); // Gives it a bit of a curve
            if (dist > 0)
                Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.DirectionTo(GoalPos) * maxSpeed, completion);
            if (completion > 0.75f && Projectile.velocity.Length() > dist)
            {
                Projectile.velocity.Normalize();
                Projectile.velocity *= dist;
            }
            Projectile.velocity -= AfterShotVelocity * (AfterShotTimer / afterShotTime) / RetiglaiveData.SpeedMultiplier;
            if (!TargetExists && completion >= 1f)
                Projectile.velocity *= 0.3f + Math.Max(0, (dist / 50f) - 5);    // Fluid movement when idle

            Projectile.rotation += 0.3f / RetiglaiveData.SpeedMultiplier;

            // Shot logic
            if (completion >= 1f && Projectile.Distance(GoalPos) < 64)
            {
                Projectile.noEnchantmentVisuals = true;
                NPC? n = targetWho > -1 ? Main.npc[targetWho] : null;
                if (n != null && n.Alive())
                {
                    drawAfterImg = false;
                    Projectile.rotation = Projectile.SafeDirectionTo(n.Center).ToRotation() + MathHelper.Pi;

                    // Normal shot
                    if (Timer % (RetiglaiveData.FireballFireRate * RetiglaiveData.SpeedMultiplier) == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item75 with { Volume = 0.5f, Pitch = 0.5f}, Projectile.Center);
                        if (Projectile.owner == Main.myPlayer)
                        {
                            var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (n.Center - Projectile.Center).SafeNormalize(Vector2.One) * 30f,
                                ModContent.ProjectileType<RetiglaiveFireball>(), Projectile.damage, Projectile.knockBack, Projectile.owner, n.whoAmI);
                            p.DamageType = DamageClass.Melee;
                            p.tileCollide = false;
                        }

                        Projectile.velocity -= (n.Center - Projectile.Center).SafeNormalize(Vector2.One);

                        AfterShotTimer = (int)afterShotTime;
                        AfterShotVelocity = Projectile.SafeDirectionTo(n.Center) * 20;
                        Projectile.netUpdate = true;

                        for (var i = 0; i < 3; i++)
                        {
                            ParticleSpawnSettings spawninfo = new()
                            {
                                SpawnPosition = Projectile.Center,
                                Velocity = (n.Center - Projectile.Center) * 0.02f + Main.rand.NextVector2Circular(5, 0),
                                DrawColor = Color.Red,
                                Scale = new(0.75f),
                                Lifetime = 25
                            };
                            SparkParticleEmitter.SpawnSpark(spawninfo);
                            SparkParticleEmitter.SpawnSpark(spawninfo with { DrawColor = Color.White, Scale = new(0.3f) });
                        }
                    }

                    // Empowered shot
                    if (Empowered)
                    {
                        SoundEngine.PlaySound(SoundID.Item91 with { Pitch = 0.5f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Owner.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<RetiDeathray>(),
                                (int)(Projectile.damage * RetiglaiveData.EmpoweredShotMultiplier), RetiglaiveData.Knockback, Projectile.owner, ai1: Projectile.whoAmI, ai2: n.whoAmI);
                        }

                        Projectile.velocity -= (n.Center - Projectile.Center).SafeNormalize(Vector2.One);
                        AfterShotTimer += (int)(afterShotTime / 2f);
                        AfterShotVelocity += Projectile.SafeDirectionTo(n.Center) * 20;

                        for (var i = 0; i < 3; i++)
                        {
                            ParticleSpawnSettings spawninfo = new()
                            {
                                SpawnPosition = Projectile.Center,
                                Velocity = (n.Center - Projectile.Center) * 0.02f + Main.rand.NextVector2Circular(5, 0),
                                DrawColor = Color.Red,
                                Scale = new(0.75f),
                                Lifetime = 25
                            };
                            SparkParticleEmitter.SpawnSpark(spawninfo);
                            SparkParticleEmitter.SpawnSpark(spawninfo with { DrawColor = Color.White, Scale = new(0.3f) });
                        }
                    }
                }
            }

            Timer++;
            if (AfterShotTimer > 0)
                AfterShotTimer--;
            Empowered = false;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.6f, 0.6f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var tex = TextureAssets.Projectile[Projectile.type].Value;
            var origin = tex.Size() * 0.5f;
            Color glowColor = Color.Lerp(new Color(255, 0, 0), new Color(255, 200, 200), visualTimeOffset);

            if (drawAfterImg)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int i = ProjectileID.Sets.TrailCacheLength[Projectile.type] - 1; i >= 0; i--)
                {
                    float scaleFactor = ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Color trailColor = glowColor;
                    Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition,
                        null, trailColor * (scaleFactor / (i + scaleFactor)), Projectile.oldRot[i], origin, Projectile.scale * scaleFactor / (i + scaleFactor), SpriteEffects.None);
                }
                Main.spriteBatch.ResetToDefault();
            }

            FargoSoulsUtil.DrawGlow(TextureAssets.Projectile[Projectile.type], Projectile.Center, Projectile.rotation, 1f, glowColor * 0.5f, 5f);

            // Main sprite
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);

            return false;
        }
    }
}