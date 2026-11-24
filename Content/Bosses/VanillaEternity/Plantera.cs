using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Plantera;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public abstract class PlanteraPart : EModeNPCBehaviour
    {
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Poisoned] = true;
            npc.buffImmune[BuffID.Venom] = true;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<IvyVenomBuff>(), 240);
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
        }
    }

    public class Plantera : PlanteraPart
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Plantera);

        // aiStyle = 51

        public int DicerTimer;
        public int RingTossTimer;
        public int TentacleTimer = 480; //line up first tentacles with ring toss lmao, 600

        public int CrystalRedirectTimer = 0;
        //public int TentacleTimerMaso;

        public float TentacleAttackAngleOffset;

        public bool IsVenomEnraged;
        public bool InPhase2;
        public bool EnteredPhase2;

        public bool DroppedSummon;

        public int AttackCycle;
        public int RingDirection = 1;

        public static readonly SoundStyle VineGrowth = new("FargowiltasSouls/Assets/Sounds/VanillaEternity/Plantera/PlanteraVineGrowth");


        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(DicerTimer);
            binaryWriter.Write(RingTossTimer);
            binaryWriter.Write(TentacleTimer);
            binaryWriter.Write(CrystalRedirectTimer);
            //binaryWriter.Write(TentacleTimerMaso);
            binaryWriter.Write(npc.localAI[0]);
            binaryWriter.Write(npc.localAI[1]);
            binaryWriter.Write(npc.localAI[2]);
            bitWriter.WriteBit(IsVenomEnraged);
            bitWriter.WriteBit(InPhase2);
            bitWriter.WriteBit(EnteredPhase2);

            binaryWriter.Write(AttackCycle);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            DicerTimer = binaryReader.ReadInt32();
            RingTossTimer = binaryReader.ReadInt32();
            TentacleTimer = binaryReader.ReadInt32();
            CrystalRedirectTimer = binaryReader.ReadInt32();
            //TentacleTimerMaso = binaryReader.ReadInt32();
            npc.localAI[0] = binaryReader.ReadSingle();
            npc.localAI[1] = binaryReader.ReadSingle();
            npc.localAI[2] = binaryReader.ReadSingle();
            IsVenomEnraged = bitReader.ReadBit();
            InPhase2 = bitReader.ReadBit();
            EnteredPhase2 = bitReader.ReadBit();

            AttackCycle = binaryReader.ReadInt32();
        }
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            npc.lifeMax = (int)Math.Round(npc.lifeMax * 2f);

            if (WorldSavingSystem.SwarmActive)
                npc.lifeMax /= 3;
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            IsVenomEnraged = false;

            if (npc.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                Main.LocalPlayer.ZoneJungle = true;

            if (!npc.HasValidTarget || npc.Distance(Main.player[npc.target].Center) > 3000)
            {
                npc.velocity.Y++;
                npc.TargetClosest(false);
                if (!npc.HasValidTarget || npc.Distance(Main.player[npc.target].Center) > 3000)
                {
                    if (npc.timeLeft > 60)
                        npc.timeLeft = 60;
                }
            }

            Player player = Main.player[npc.target];

            const float innerRingDistance = 130f;
            const int delayForRingToss = 360 + 120;

            void EnsureInnerRingSpawned()
            {
                if (FargoSoulsUtil.HostCheck && !Main.npc.Any(n => n.active && n.type == ModContent.NPCType<CrystalLeaf>() && n.ai[0] == npc.whoAmI && n.ai[1] == innerRingDistance))
                {
                    const int max = 5;
                    float rotation = 2f * (float)Math.PI / max;
                    for (int i = 0; i < max; i++)
                    {
                        Vector2 spawnPos = npc.Center + new Vector2(innerRingDistance, 0f).RotatedBy(rotation * i);
                        FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), spawnPos, ModContent.NPCType<CrystalLeaf>(), 0, npc.whoAmI, innerRingDistance, 1, rotation * i);
                    }
                }
            }

            void Vineburst()
            {
                // don't even joke with me lad
                SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                int areas = WorldSavingSystem.MasochistModeReal ? 4 : 3;
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < areas; i++)
                    {
                        Vector2 dir = npc.DirectionTo(player.Center).RotatedBy(MathF.Tau * i / areas);

                        int j = Main.rand.NextBool() ? 1 : -1;
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + dir, dir * 12,
                                ModContent.ProjectileType<PlanteraSpikevine>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, ai1: 0, ai2: j);
                    }
                }
            }
            void VineSpikes()
            {
                SoundEngine.PlaySound(VineGrowth with { Volume = 3 }, npc.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = -2; i <= 2; i++)
                    {
                        if (i == 0)
                            continue;
                        Vector2 dir = npc.DirectionTo(player.Center);
                        dir = dir.RotatedBy(MathHelper.PiOver2 * 1.2f * MathF.Sign(i));
                        dir = dir.RotatedBy(MathHelper.PiOver2 * 0.3f * i);

                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + dir, dir * 14,
                            ModContent.ProjectileType<PlanteraSpikevine>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, ai1: 1);
                    }
                }
            }

            if (--RingTossTimer < 0)
            {
                RingTossTimer = delayForRingToss;
                EnsureInnerRingSpawned();
            }
            else if (RingTossTimer == 120)
            {

                //if (WorldSavingSystem.MasochistModeReal)
                //    RingTossTimer = 0; //instantly spawn next set of crystals

                npc.netUpdate = true;
                NetSync(npc);

                if (FargoSoulsUtil.HostCheck) // do ring toss
                {
                    float speed = 8f;
                    Vector2 direction;
                    if (WorldSavingSystem.MasochistModeReal)
                    {
                        direction = FargoSoulsUtil.PredictiveAim(npc.Center, player.Center, player.velocity, speed * 2);
                        direction.Normalize();
                    }
                    else
                    {
                        direction = npc.SafeDirectionTo(player.Center);
                    }
                    int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, speed * direction, ModContent.ProjectileType<MutantMark2>(), npc.defDamage / 4, 0f, Main.myPlayer);
                    if (p != Main.maxProjectiles)
                    {
                        Main.projectile[p].timeLeft -= 300;

                        foreach (NPC n in Main.npc.Where(n => n.active && n.type == ModContent.NPCType<CrystalLeaf>() && n.ai[0] == npc.whoAmI && n.ai[1] == innerRingDistance)) //my crystal leaves
                        {
                            SoundEngine.PlaySound(SoundID.Grass, n.Center);
                            Projectile.NewProjectile(npc.GetSource_FromThis(), n.Center, Vector2.Zero, ModContent.ProjectileType<PlanteraCrystalLeafRing>(), npc.defDamage / 4, 0f, Main.myPlayer, Main.projectile[p].identity, n.ai[3]);

                            n.life = 0;
                            n.HitEffect();
                            n.checkDead();
                            n.active = false;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n.whoAmI);
                        }
                    }
                }

            }
            if (!InPhase2) // redirect attack
            {
                if (RingTossTimer == 120 && CrystalRedirectTimer == 1)
                {
                    Vineburst();
                }
                foreach (var projectile in Main.ActiveProjectiles)
                {
                    if (projectile.Alive() && projectile.type == ModContent.ProjectileType<PlanteraSpikevine>())
                    {
                        npc.velocity *= 0f;
                        if (npc.life < (int)(npc.lifeMax * 0.7f) && !WorldSavingSystem.MasochistModeReal) // Slightly nerfs seed fire rate during spikevines
                            npc.localAI[1] -= 1f;
                        break;
                    }
       
                }
                if (RingTossTimer == 360 + 60)
                {
                    if (CrystalRedirectTimer >= 2) // every 3 throws, redirect instead of throwing
                    {
                        SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = -0.3f }, npc.Center);
                        bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
                        Color color = recolor ? Color.DeepSkyBlue : Color.LimeGreen;
                        Color color2 = recolor ? Color.DarkBlue : Color.ForestGreen;
                        Particle particle = new ExpandingBloomParticle(npc.Center, Vector2.Zero, color, Vector2.Zero, Vector2.One * 100f, 20, true, color2);
                        particle.Spawn();

                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == ModContent.ProjectileType<CrystalLeafShot>() && p.ai[0] == npc.whoAmI)) //my crystal leaves
                        {
                            p.ai[1] = 1;
                            p.ai[2] = player.whoAmI;
                            p.netUpdate = true;
                        }
                        CrystalRedirectTimer = 0;
                        npc.netUpdate = true;
                    }
                    else
                    {
                        CrystalRedirectTimer++;
                        npc.netUpdate = true;
                    }

                }
                if (RingTossTimer.IsWithinBounds(360 - 60, 360 + 60) && CrystalRedirectTimer == 0 && !EnteredPhase2) // For 2 seconds after doing redirect
                {
                    npc.velocity *= 0.96f;
                    npc.localAI[1] = 0; // Don't fire vanilla projectiles
                }
            }

            if (npc.life > npc.lifeMax / 2)
            {
                if (--DicerTimer < 0)
                {
                    DicerTimer = 150 * 4 + 25;
                    if (WorldSavingSystem.MasochistModeReal && npc.HasValidTarget && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromThis(), Main.player[npc.target].Center, Vector2.Zero, ModContent.ProjectileType<DicerPlantera>(), npc.defDamage / 4, 0f, Main.myPlayer, 0, 0);
                        for (int i = 0; i < 3; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromThis(), Main.player[npc.target].Center, 30f * npc.SafeDirectionTo(Main.player[npc.target].Center).RotatedBy(2 * (float)Math.PI / 3 * i),
                              ModContent.ProjectileType<DicerPlantera>(), npc.defDamage / 4, 0f, Main.myPlayer, 1, 1);
                        }
                    }
                }
            }
            else
            {
                if (!InPhase2)
                {
                    InPhase2 = true;
                    DicerTimer = 0;

                    foreach (var p in Main.ActiveProjectiles)
                    {
                        if (p.TypeAlive<PlanteraSpikevine>())
                        {
                            if (p.ai[0] < 300)
                                p.ai[0] = 300; // fade now
                        }
                    }
                }

                void SpawnOuterLeafRing()
                {
                    int max = WorldSavingSystem.MasochistModeReal ? 10 : 8;
                    const float distance = 250;
                    float rotation = 2f * (float)Math.PI / max;
                    for (int i = 0; i < max; i++)
                    {
                        Vector2 spawnPos = npc.Center + new Vector2(distance, 0f).RotatedBy(rotation * i);
                        FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), spawnPos, ModContent.NPCType<CrystalLeaf>(), 0, npc.whoAmI, distance, RingDirection, rotation * i);
                    }
                    RingDirection *= -1;
                }
                if (!EnteredPhase2)
                {
                    EnteredPhase2 = true;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        if (!Main.npc.Any(n => n.active && n.type == ModContent.NPCType<CrystalLeaf>() && n.ai[0] == npc.whoAmI && n.ai[1] == innerRingDistance))
                        {
                            const int innerMax = 5;
                            float innerRotation = 2f * (float)Math.PI / innerMax;
                            for (int i = 0; i < innerMax; i++)
                            {
                                Vector2 spawnPos = npc.Center + new Vector2(innerRingDistance, 0f).RotatedBy(innerRotation * i);
                                FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), spawnPos, ModContent.NPCType<CrystalLeaf>(), 0, npc.whoAmI, innerRingDistance, 1, innerRotation * i);
                            }
                        }

                        SpawnOuterLeafRing();
                    }
                    DespawnProjs();
                }

                //explode time * explode repetitions + spread delay * propagations
                const int delayForDicers = 150 * 4 + 25 * 8;

                if (--DicerTimer < -120)
                {
                    DicerTimer = delayForDicers + delayForRingToss + 240;
                    //Counter3 = delayForDicers + 120; //extra compensation for the toss offset

                    npc.netUpdate = true;
                    NetSync(npc);

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<DicerPlantera>(), npc.defDamage / 4, 0f, Main.myPlayer);
                        for (int i = 0; i < 3; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, 25f * npc.SafeDirectionTo(Main.player[npc.target].Center).RotatedBy(2 * (float)Math.PI / 3 * i),
                              ModContent.ProjectileType<DicerPlantera>(), npc.defDamage / 4, 0f, Main.myPlayer, 1, 8);
                        }
                    }
                }

                if (DicerTimer > delayForDicers || DicerTimer < 0)
                {
                    if (RingTossTimer > 120) //to still respawn the leaf ring if it's missing but disable throwing it
                        RingTossTimer = 120;
                }
                else if (DicerTimer < delayForDicers)
                {
                    RingTossTimer -= 1;

                    if (RingTossTimer % 2 == 0) //make sure plantera can get the timing for its check
                        RingTossTimer--;
                }
                else if (DicerTimer == delayForDicers)
                {
                    RingTossTimer = 121; //activate it immediately as the mines fade
                }

                IsVenomEnraged = npc.HasPlayerTarget && Main.player[npc.target].venom;

                if (--TentacleTimer <= 0)
                {
                    if (AttackCycle == 0) // vine cone
                    {
                        float slowdown = Math.Min(0.9f, -TentacleTimer / 60f);
                        //if (WorldSavingSystem.MasochistModeReal && slowdown > 0.75f)
                        //    slowdown = 0.75f;
                        npc.position -= npc.velocity * slowdown;

                        if (TentacleTimer == 0)
                        {
                            TentacleAttackAngleOffset = Main.rand.NextFloat(MathHelper.TwoPi);

                            SoundEngine.PlaySound(SoundID.Roar, npc.Center);

                            npc.netUpdate = true;
                            NetSync(npc);

                            foreach (NPC n in Main.npc.Where(n => n.active && n.type == ModContent.NPCType<CrystalLeaf>() && n.ai[0] == npc.whoAmI && n.ai[1] > innerRingDistance)) //my crystal leaves
                            {
                                SoundEngine.PlaySound(SoundID.Grass, n.Center);

                                n.life = 0;
                                n.HitEffect();
                                n.checkDead();
                                n.active = false;
                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n.whoAmI);
                            }
                        }

                        const int maxTime = 30;
                        const int interval = 3;
                        float maxDegreeCoverage = 45f; //on either side of the middle, the full coverage of one side is x2 this
                        if (TentacleTimer >= -maxTime && TentacleTimer % interval == 0)
                        {
                            int tentacleSpawnOffset = Math.Abs(TentacleTimer) / interval;
                            for (int i = -tentacleSpawnOffset; i <= tentacleSpawnOffset; i += tentacleSpawnOffset * 2)
                            {
                                float attackAngle = MathHelper.WrapAngle(
                                    TentacleAttackAngleOffset
                                    + MathHelper.ToRadians(maxDegreeCoverage / (maxTime / interval)) * (i + Main.rand.NextFloat(-0.5f, 0.5f))
                                );

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Main.rand.NextVector2CircularEdge(24, 24),
                                        ModContent.ProjectileType<PlanteraTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.whoAmI, attackAngle);
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Main.rand.NextVector2CircularEdge(24, 24),
                                        ModContent.ProjectileType<PlanteraTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.whoAmI, attackAngle + MathHelper.Pi);
                                }

                                if (i == 0)
                                    break;
                            }
                        }

                        if (TentacleTimer < -390)
                        {
                            TentacleTimer = 260 + Main.rand.Next(120);
                            AttackCycle++;

                            if (!WorldSavingSystem.MasochistModeReal)
                                npc.velocity = Vector2.Zero;

                            npc.netUpdate = true;
                            NetSync(npc);

                            SpawnOuterLeafRing();
                        }
                    }
                    else // vine stab
                    {
                        npc.velocity *= 0;

                        if (TentacleTimer == 0)
                        {
                            //TentacleAttackAngleOffset = Main.rand.NextFloat(MathHelper.TwoPi);
                            //SoundEngine.PlaySound(SoundID.Roar, npc.Center);

                            int areas = 3;
                            // don't even joke with me lad
                            SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                            SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                            SoundEngine.PlaySound(SoundID.Item5, npc.Center);
                            if (FargoSoulsUtil.HostCheck)
                            {
                                for (int i = 0; i < areas; i++)
                                {
                                    Vector2 dir = player.DirectionTo(npc.Center).RotatedBy(MathF.Tau * i / areas);

                                    int j = Main.rand.NextBool() ? 1 : -1;
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + dir, dir * 12,
                                            ModContent.ProjectileType<PlanteraSpikevine>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, ai1: 2, ai2: j);
                                }
                            }

                            npc.netUpdate = true;
                            NetSync(npc);
                        }

                        int stabs = 2;
                        int stabStartup = 60;
                        int stabCycle = 100;
                        int stabEndlag = 40;

                        int totalTime = stabStartup + stabs * stabCycle + stabEndlag;

                        int subtimer = -TentacleTimer;
                        int stabtimer = subtimer - stabStartup;
                        if (stabtimer % stabCycle == 0 && subtimer < totalTime - stabEndlag)
                        {
                            VineSpikes();
                        }

                        if (subtimer >= totalTime)
                        {
                            TentacleTimer = 260 + Main.rand.Next(90);
                            AttackCycle++;
                            if (AttackCycle >= 3)
                                AttackCycle = 0;

                            if (!WorldSavingSystem.MasochistModeReal)
                                npc.velocity = Vector2.Zero;

                            npc.netUpdate = true;
                            NetSync(npc);
                        }
                    }
                    
                }
                else
                {
                    npc.position -= npc.velocity * (IsVenomEnraged ? 0.1f : 0.2f);
                }

                //if (WorldSavingSystem.MasochistModeReal && --TentacleTimerMaso < 0)
                //{
                //    TentacleTimerMaso = 420;
                //    if (FargoSoulsUtil.HostCheck)
                //    {
                //        float angle = npc.SafeDirectionTo(Main.player[npc.target].Center).ToRotation();
                //        for (int i = -1; i <= 1; i++)
                //        {
                //            float offset = MathHelper.ToRadians(6) * i;
                //            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Main.rand.NextVector2CircularEdge(24, 24),
                //              ModContent.ProjectileType<PlanteraTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, npc.whoAmI, angle + offset);
                //            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Main.rand.NextVector2CircularEdge(24, 24),
                //                ModContent.ProjectileType<PlanteraTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, npc.whoAmI, -angle + offset);
                //        }
                //    }

                //}
            }

            EModeUtils.DropSummon(npc, "PlanterasFruit", NPC.downedPlantBoss, ref DroppedSummon);

            void DespawnProjs()
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].hostile &&
                        (Main.projectile[i].type == ProjectileID.ThornBall
                        || Main.projectile[i].type == ModContent.ProjectileType<DicerPlantera>()
                        || Main.projectile[i].type == ModContent.ProjectileType<PlanteraCrystalLeafRing>()
                        || Main.projectile[i].type == ModContent.ProjectileType<CrystalLeafShot>()))
                    {
                        Main.projectile[i].Kill();
                    }
                }
            }

            return result;
        }

        public override void SafePostAI(NPC npc)
        {
            base.SafePostAI(npc);

            npc.defense = Math.Max(npc.defense, npc.defDefense);
        }

        public override Color? GetAlpha(NPC npc, Color drawColor)
        {
            return !IsVenomEnraged ? base.GetAlpha(npc, drawColor) : new Color(255, drawColor.G / 2, drawColor.B / 2);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public static float DR(NPC npc) =>
            npc.GetLifePercent() < 0.5f ? 0.2f // phase 2
            : 0f; // phase 1
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1 - DR(npc);
        }
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen >= 0)
                return;
            float markiplier = 1 - DR(npc);
            npc.lifeRegen = (int)Math.Round(npc.lifeRegen * markiplier);
            damage = (int)Math.Round(damage * markiplier);
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadBossHeadSprite(recolor, 11);
            LoadBossHeadSprite(recolor, 12);
            LoadGoreRange(recolor, 378, 391);
            LoadSpecial(recolor, ref TextureAssets.Chain26, ref FargowiltasSouls.TextureBuffer.Chain26, "Chain26");
            LoadSpecial(recolor, ref TextureAssets.Chain27, ref FargowiltasSouls.TextureBuffer.Chain27, "Chain27");
            LoadProjectile(recolor, ProjectileID.SeedPlantera);
            LoadProjectile(recolor, ProjectileID.PoisonSeedPlantera);
            LoadProjectile(recolor, ProjectileID.ThornBall);
        }
    }

    public class PlanterasHook : PlanteraPart
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PlanterasHook);

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            npc.damage = 0;
            npc.defDamage = 0;

            NPC plantera = FargoSoulsUtil.NPCExists(NPC.plantBoss, NPCID.Plantera);
            if (plantera != null && plantera.life < plantera.lifeMax / 2 && plantera.HasValidTarget)
            {
                if (npc.Distance(Main.player[plantera.target].Center) > 600)
                {
                    Vector2 targetPos = Main.player[plantera.target].Center / 16; //pick a new target pos near player
                    targetPos.X += Main.rand.Next(-25, 26);
                    targetPos.Y += Main.rand.Next(-25, 26);

                    Tile tile = Framing.GetTileSafely((int)targetPos.X, (int)targetPos.Y);
                    npc.localAI[0] = 600; //reset vanilla timer for picking new block
                    if (FargoSoulsUtil.HostCheck)
                        npc.netUpdate = true;

                    npc.ai[0] = targetPos.X;
                    npc.ai[1] = targetPos.Y;
                }

                if (npc.Distance(new Vector2(npc.ai[0] * 16 + 8, npc.ai[1] * 16 + 8)) > 32)
                    npc.position += npc.velocity;
            }

            return result;
        }
    }

    public class PlanterasTentacle : PlanteraPart
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PlanterasTentacle);

        public int ChangeDirectionTimer;
        public int RotationDirection;
        public int MaxDistanceFromPlantera;
        public int CanHitTimer;

        public bool DroppedSummon;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(ChangeDirectionTimer);
            binaryWriter.Write(RotationDirection);
            binaryWriter.Write(MaxDistanceFromPlantera);
            binaryWriter.Write(CanHitTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            ChangeDirectionTimer = binaryReader.ReadInt32();
            RotationDirection = binaryReader.ReadInt32();
            MaxDistanceFromPlantera = binaryReader.ReadInt32();
            CanHitTimer = binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            MaxDistanceFromPlantera = 200;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int CooldownSlot)
        {
            return base.CanHitPlayer(npc, target, ref CooldownSlot) && CanHitTimer > 60;
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            NPC plantera = FargoSoulsUtil.NPCExists(NPC.plantBoss, NPCID.Plantera);
            if (plantera != null)
            {
                npc.position += plantera.velocity / 3;
                if (npc.Distance(plantera.Center) > MaxDistanceFromPlantera) //snap back in really fast if too far
                {
                    Vector2 vel = plantera.Center - npc.Center;
                    vel += MaxDistanceFromPlantera * plantera.DirectionFrom(npc.Center).RotatedBy(MathHelper.ToRadians(45) * RotationDirection);
                    npc.velocity = Vector2.Lerp(npc.velocity, vel / 15, 0.05f);
                }
            }

            if (++ChangeDirectionTimer > 120)
            {
                ChangeDirectionTimer = Main.rand.Next(30);
                if (FargoSoulsUtil.HostCheck)
                {
                    RotationDirection = Main.rand.NextBool() ? -1 : 1;
                    MaxDistanceFromPlantera = 50 + Main.rand.Next(150);
                    npc.netUpdate = true;
                    NetSync(npc);
                }
            }

            ++CanHitTimer;

            return result;
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
        }
    }

    public class Spore : PlanteraPart
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Spore);
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (NPC.AnyNPCs(NPCID.Plantera))
            {
                npc.life = 0;
                npc.checkDead();
                npc.active = false;
            }
        }
    }
}