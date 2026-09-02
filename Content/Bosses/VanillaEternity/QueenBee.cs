using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.Champions.Will;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Placables.Furniture.Paintings;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class QueenBee : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.QueenBee);

        public int EnrageFactor;

        public bool InPhase2;

        public bool DroppedSummon;

        public Vector2 LockVector1;


        public int Animation = 0;

        public NPC NPC;

        public List<int> AvailableStates = [];
        public List<int> AvailableStatesSetup = [];

        public ref float State => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float AI2 => ref NPC.ai[2];

        public int AttackCycle;
        public bool SpawnCheck;

        public enum States
        {
            // normal attacks
            FastDash,
            DiagonalDash,
            BeeRainDash,
            StingerBarrage,
            SubjectDash,
            // ZoC attacks
            BeeZoneDash,
            HiveThrow,
            BeeZoneDashVertical,
            // other
            PhaseTransition,
        }
        public List<int> Attacks => InPhase2 ?
            [
            (int)States.FastDash,
            (int)States.DiagonalDash,
            (int)States.BeeRainDash,
            (int)States.StingerBarrage,
            (int)States.SubjectDash,
            ] 
                :
            [
            (int)States.FastDash,
            (int)States.DiagonalDash,
            (int)States.BeeRainDash,
            (int)States.StingerBarrage,
            (int)States.HiveThrow,
            ];

        public List<int> SetupAttacks =>
            [
                (int)States.HiveThrow,
                (int)States.BeeZoneDash,
                (int)States.BeeZoneDashVertical,
            ];

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.WriteVector2(LockVector1);
            bitWriter.WriteBit(InPhase2);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            LockVector1 = binaryReader.ReadVector2();
            InPhase2 = bitReader.ReadBit();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            if (npc.damage < 36)
                npc.damage = 36;
            npc.lifeMax = (int)Math.Round(npc.lifeMax * 1f);
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Poisoned] = true;
        }

        public override bool SafePreAI(NPC npc)
        {
            NPC = npc;
            //FargoSoulsUtil.PrintAI(npc);

            EModeGlobalNPC.beeBoss = npc.whoAmI;
            Main.LocalPlayer.buffImmune[ModContent.BuffType<SwarmingBuff>()] = true;

            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                if (!npc.HasValidTarget)
                {
                    npc.active = false;
                }
                else if (npc.HasPlayerTarget && Main.player[npc.target].Center.Distance(npc.Center) >= 3000f)
                {
                    npc.active = false;
                }
            }
            else if (npc.HasPlayerTarget && Main.player[npc.target].Center.Distance(npc.Center) >= 3000f)
            {
                npc.active = false;
            }

            if (npc.HasPlayerTarget && npc.HasValidTarget && (!Main.player[npc.target].ZoneJungle
                || Main.player[npc.target].position.Y < Main.worldSurface * 16))
            {
                if (++EnrageFactor == 300)
                {
                    FargoSoulsUtil.PrintLocalization($"Mods.{Mod.Name}.NPCs.EMode.QueenBeeEnrage", new Color(175, 75, 255));
                }

                if (EnrageFactor > 300)
                {
                    float rotation = Main.rand.NextFloat(0.03f, 0.18f);
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + new Vector2(3 * npc.direction, 15), Main.rand.NextFloat(8f, 24f) * Main.rand.NextVector2Unit(),
                        ModContent.ProjectileType<Bee>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 1.5f), 0f, Main.myPlayer, npc.target, Main.rand.NextBool() ? -rotation : rotation);
                }
            }
            else
            {
                EnrageFactor = 0;
            }

            if (!npc.HasPlayerTarget)
            {
                return false;
            }

            Player player = Main.player[npc.target];
            Animation = 0;

            Lighting.AddLight(npc.Center, TorchID.Yellow);

            switch ((States)State)
            {
                case States.FastDash:
                    {
                        if (Timer == 0)
                        {
                            var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 380;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                            }

                        }
                        else
                        {
                            int telegraphTime = WorldSavingSystem.MasochistModeReal ? 22 : 30;
                            int dashTime = AI2 > 0 ? 17 : 14;
                            int endTime = AI2 > 1 ? WorldSavingSystem.MasochistModeReal ? 30 : 60 : 15;
                            Timer++;
                            if (Timer < telegraphTime)
                            {
                                if (AI2 == 0)
                                {
                                    float rot = MathHelper.PiOver2 * 0.22f;
                                    npc.rotation = MathHelper.Lerp(npc.rotation, rot * -npc.direction, 0.1f);
                                    npc.velocity.X = -npc.direction * 2;
                                    npc.velocity.Y *= 0.8f;
                                }
                                else
                                {
                                    float rot = MathHelper.PiOver2 * 0.22f;
                                    npc.rotation = MathHelper.Lerp(npc.rotation, rot * -npc.direction, 0.1f);
                                    npc.velocity = -npc.DirectionTo(player.Center) * 2;
                                    LockVector1 = -npc.velocity.SafeNormalize(Vector2.Zero);
                                }
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                if (AI2 == 0)
                                {
                                    Animation = 1;
                                    npc.velocity.X = npc.direction * 34;
                                    npc.rotation = 0;
                                    npc.velocity.Y = 0;

                                    if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                        new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                                }
                                else
                                {
                                    Animation = 1;
                                    Vector2 dashDir = LockVector1 * NPC.direction;
                                    npc.velocity = LockVector1 * 34;
                                    npc.rotation = dashDir.ToRotation();

                                    if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                        new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                                }
                            }
                            else
                            {
                                npc.velocity *= 0.9f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    AI2++;
                                    if (AI2 < 3)
                                    {
                                        NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(player.Center).NonZeroSign();
                                        Timer = 1;
                                        SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        StateReset();
                                    }
                                }
                            }
                        }
                    }
                    break;
                case States.DiagonalDash:
                    {
                        if (Timer == 0)
                        {

                            var desiredPos = player.Center;
                            desiredPos.X += player.HorizontalDirectionTo(npc.Center) * 500;
                            LockVector1 = Vector2.UnitY * Math.Sign(npc.Center.Y - player.Center.Y);
                            desiredPos.Y += LockVector1.Y * 260;
                            
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                                NPC.netUpdate = true;
                                
                            }

                        }
                        else
                        {
                            int dashes = 2;
                            int telegraphTime = AI2 == 0 ? (WorldSavingSystem.MasochistModeReal ? 35 : 45) : (WorldSavingSystem.MasochistModeReal ? 0 : 10);
                            int dashTime = 20;
                            int endTime = AI2 > dashes ? WorldSavingSystem.MasochistModeReal ? 30 : 60 : 0;
                            Timer++;

                            var dashDir = LockVector1 * -0.15f + Vector2.UnitX * npc.direction;

                            if (Timer < telegraphTime)
                            {

                                dashDir.Normalize();
                                float rot = MathHelper.PiOver2 * 0.22f;
                                npc.rotation = MathHelper.Lerp(npc.rotation, (dashDir * NPC.direction).ToRotation() + rot * -npc.direction, 0.1f);
                                npc.velocity = -dashDir * 2;
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                Animation = 1;
                                npc.velocity = dashDir * 44;
                                npc.rotation = (dashDir * NPC.direction).ToRotation();

                                if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                    new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                            }
                            else
                            {
                                npc.velocity *= 0.8f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    if (AI2 <= dashes)
                                    {
                                        Timer = 1;
                                        SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                                        NPC.direction = NPC.spriteDirection = NPC.direction * -1;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        StateReset();
                                        break;
                                    }
                                    AI2++;
                                }
                            }
                        }
                    }
                    break;
                case States.BeeRainDash:
                    {
                        if (Timer == 0)
                        {
                            var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 400 - Vector2.UnitY * 400;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                            }

                        }
                        else
                        {
                            int telegraphTime = 20;
                            int dashTime = 50;
                            int endTime = 20;
                            Timer++;
                            if (Timer < telegraphTime)
                            {
                                float rot = MathHelper.PiOver2 * 0.22f;
                                npc.rotation = MathHelper.Lerp(npc.rotation, rot * -npc.direction, 0.1f);
                                npc.velocity.X = -npc.direction * 2;
                                npc.velocity.Y *= 0.8f;
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                Animation = 1;
                                npc.velocity.X = npc.direction * 34 / 2;
                                npc.rotation = 0;
                                npc.velocity.Y = 0;

                                if (Timer > telegraphTime + 2 && Main.rand.NextBool(4))
                                    new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();

                                int freq = WorldSavingSystem.MasochistModeReal ? 6 : 8;
                                if (Timer % freq == 0)
                                {
                                    Vector2 pos = npc.Center;
                                    int n = FargoSoulsUtil.NewNPCEasy(NPC.GetSource_FromThis(), pos, NPCID.Bee, velocity: Vector2.UnitY * 4 + Vector2.UnitX * Main.rand.NextFloat(-3, 3));
                                    if (n.IsWithinBounds(Main.maxNPCs))
                                    {
                                        Main.npc[n].noTileCollide = true;
                                    }
  
                                }
                            }
                            else
                            {
                                npc.velocity *= 0.9f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    StateReset();
                                }
                            }
                        }
                    }
                    break;
                case States.StingerBarrage:
                    {
                        var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 300 - Vector2.UnitY * 330;
                        if (Timer == 0)
                        {
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                            }

                        }
                        else
                        {
                            int telegraphTime = 60;
                            var projPos = npc.Center + Vector2.UnitY * npc.height * 0.4f;
                            var dir = new Vector2(npc.direction, 1).SafeNormalize(Vector2.Zero);
                            if (Timer < telegraphTime)
                            {
                                Movement(npc, desiredPos, 1, 15);
                                npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                                new SmokeCloudParticle(projPos + Main.rand.NextVector2Circular(16, 16), dir.RotatedByRandom(MathHelper.PiOver2 * 0.22f), Color.Goldenrod, 20, 0.25f, 1f).Spawn();
                            }
                            if (Timer == telegraphTime)
                            {
                                SoundEngine.PlaySound(SoundID.Item97, npc.position);
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int max = WorldSavingSystem.MasochistModeReal ? 4 : 2;
                                    for (int i = -max; i <= max; i++)
                                    {
                                        var vel = dir.RotatedBy(i * MathHelper.PiOver2 * 0.14f);
                                        if (Math.Abs(i) % 2 == 1)
                                            vel *= 0.8f;
                                        int p = Projectile.NewProjectile(npc.GetSource_FromAI(), projPos + vel * 4, vel * 10, ProjectileID.QueenBeeStinger, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                        if (p.IsWithinBounds(Main.maxProjectiles))
                                            Main.projectile[p].tileCollide = false;
                                    }
                                }
                                npc.velocity -= dir * 12;
                            }
                            else
                            {
                                if (Timer > telegraphTime + 5 && AI2 == 0)
                                {
                                    AI2 = 1;
                                    Timer = 1;
                                }
                                npc.velocity *= 0.9f;
                                int time = 80;
                                
                                if (Timer > telegraphTime + time)
                                {
                                    StateReset();
                                    break;
                                }
                            }
                            Timer++;
                        }
                    }
                    
                    break;
                case States.SubjectDash:
                    {
                        if (Timer == 0)
                        {
                            if (!SpawnCheck)
                            {
                                SpawnCheck = true;
                                NPC.netUpdate = true;

                                int side = Main.rand.NextBool() ? 1 : -1;
                                for (int i = -1; i <= 1; i += 2)
                                {
                                    var dir = npc.HorizontalDirectionTo(player.Center);
                                    float xOffset = (i == 1 ? 450 : 50) + Main.rand.NextFloat(80);
                                    float yOffset = i * side * Main.rand.NextFloat(150, 250);

                                    NPC.NewNPC(NPC.GetSource_FromThis(), (int)(npc.Center.X - dir * (700 + xOffset)), (int)(npc.Center.Y + yOffset), ModContent.NPCType<RoyalSubject>(), ai0: NPC.whoAmI, ai1: xOffset, ai2: yOffset, Target: npc.target);
                                }

                            }
                            var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 380;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                                SpawnCheck = false;
                            }

                        }
                        else
                        {
                            int telegraphTime = WorldSavingSystem.MasochistModeReal ? 28 : 38;
                            int dashTime = 17;
                            int endTime = AI2 > 0 ? WorldSavingSystem.MasochistModeReal ? 40 : 55 : 55;
                            Timer++;
                            if (Timer < telegraphTime)
                            {
                                float rot = MathHelper.PiOver2 * 0.22f;
                                npc.rotation = MathHelper.Lerp(npc.rotation, rot * -npc.direction, 0.1f);
                                npc.velocity.X = -npc.direction * 2;
                                npc.velocity.Y *= 0.8f;
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                Animation = 1;
                                npc.velocity.X = npc.direction * 34;
                                npc.rotation = 0;
                                npc.velocity.Y = 0;

                                if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                    new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                            }
                            else
                            {
                                npc.velocity *= 0.9f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    AI2++;
                                    if (AI2 < 2)
                                    {
                                        Timer = 0;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        StateReset();
                                    }
                                }
                            }
                        }
                    }
                    break;
                // ZoC attacks
                case States.BeeZoneDash:
                    {
                        if (Timer == 0)
                        {
                            var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 500;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                            }

                        }
                        else
                        {
                            int telegraphTime = 50;
                            int dashTime = 45;
                            int endTime = 60;
                            Timer++;
                            if (Timer < telegraphTime)
                            {
                                var desiredPos = player.Center - Vector2.UnitX * npc.direction * 500;
                                Movement(npc, desiredPos, 1, 15);

                                new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Main.rand.NextVector2Circular(4, 4), Color.Goldenrod, 30, 0.5f, 1f).Spawn();

                                float rot = MathHelper.PiOver2 * 0.22f;
                                npc.rotation = MathHelper.Lerp(npc.rotation, rot * -npc.direction, 0.1f);
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                Animation = 1;
                                npc.velocity.X = npc.direction * 22;
                                npc.rotation = 0;
                                npc.velocity.Y = 0;

                                if (InPhase2 && Timer % 6 == 0 && FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BeeField>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer, 60 * 8);
                                }

                                if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                    new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                            }
                            else
                            {
                                npc.velocity *= 0.9f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    StateReset();
                                }
                            }
                        }
                    }
                    break;
                case States.HiveThrow:
                    {
                        if (Timer == 0)
                        {
                            var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 350;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                foreach (var p in Main.ActiveNPCs)
                                {
                                    if (p.TypeAlive<Beehive>())
                                        p.StrikeInstantKill();
                                }
                                Timer = 1;

                                float gravity = Beehive.Gravity;
                                float time = 75f;
                                Vector2 distance = Main.player[npc.target].Center - Vector2.UnitY * 16 - npc.Center + Main.player[npc.target].velocity * 30f;
                                distance.X /= time;
                                distance.Y = distance.Y / time - 0.5f * gravity * time;
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromThis(), npc.Center, ModContent.NPCType<Beehive>(), ai0: time - 5, velocity: distance);
                                }
                            }

                        }
                        else
                        {
                            npc.velocity *= 0.9f;
                            int time = 50;
                            Timer++;
                            if (Timer > time)
                            {
                                StateReset();
                            }
                        }
                    }
                    break;
                case States.BeeZoneDashVertical:
                    {
                        var desiredPos = player.Center + Vector2.UnitX * player.HorizontalDirectionTo(npc.Center) * 60 + Vector2.UnitY * Math.Sign(NPC.Center.Y - player.Center.Y) * 500;
                        if (Timer == 0)
                        {
                            
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                            }

                        }
                        else
                        {
                            int telegraphTime = 50;
                            int dashTime = 38;
                            int endTime = 60;
                            Timer++;
                            if (Timer < telegraphTime)
                            {
                                Movement(npc, desiredPos, 1, 15);

                                new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Main.rand.NextVector2Circular(4, 4), Color.Goldenrod, 30, 0.5f, 1f).Spawn();

                                float rot = MathHelper.PiOver2 * 0.22f;
                                npc.rotation = MathHelper.Lerp(npc.rotation, (NPC.DirectionTo(player.Center) * NPC.direction).ToRotation() + rot * -npc.direction, 0.1f);

                                LockVector1 = NPC.DirectionTo(player.Center);
                            }
                            else if (Timer < telegraphTime + dashTime)
                            {
                                Animation = 1;

                                Vector2 dashDir = LockVector1 * NPC.direction;
                                npc.velocity = LockVector1 * 22;
                                npc.rotation = dashDir.ToRotation();

                                if (InPhase2 && Timer % 6 == 0 && FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BeeField>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer, 60 * 8);
                                }

                                if (Timer > telegraphTime + 2 && Main.rand.NextBool(2))
                                    new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.Goldenrod, 0.5f, 14).Spawn();
                            }
                            else
                            {
                                npc.velocity *= 0.9f;
                                if (Timer == telegraphTime + dashTime)
                                    npc.rotation = MathHelper.PiOver2 * npc.direction;
                                npc.rotation = MathHelper.Lerp(npc.rotation, 0, 0.1f);
                                if (Timer >= telegraphTime + dashTime + endTime)
                                {
                                    StateReset();
                                }
                            }
                        }
                    }

                    break;
                // other
                case States.PhaseTransition:
                    {
                        if (Timer == 0)
                        {
                            var desiredPos = player.Center + Vector2.UnitY * Math.Sign(NPC.Center.Y - player.Center.Y) * 300;
                            Movement(npc, desiredPos, 1, 15);

                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(player.Center).NonZeroSign();

                            if (npc.Distance(desiredPos) < 30)
                            {
                                Timer = 1;
                                InPhase2 = true;
                                SoundEngine.PlaySound(SoundID.Zombie125, npc.Center);
                                new ScreamParticle(NPC.Top, 90, 5, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f)).Spawn();

                                AvailableStates.Clear();
                            }

                        }
                        else
                        {
                            npc.velocity *= 0f;
                            int time = 90;
                            Timer++;
                            if (Timer > time)
                            {
                                StateReset();
                            }
                        }
                    }
                    break;
            }


            EModeUtils.DropSummon(npc, ItemID.Abeemination, NPC.downedQueenBee, ref DroppedSummon);

            return false;
        }
        int frameCounter;
        int Frame;
        public override void FindFrame(NPC npc, int frameHeight)
        {
            int minFrame = 0;
            int maxFrame = 0;
            switch (Animation)
            {
                case 0: // normal hover
                    minFrame = 4;
                    maxFrame = 11;
                    break;
                case 1: // dash
                    minFrame = 0;
                    maxFrame = 3;
                    break;

            }

            if (Frame < minFrame)
                Frame = minFrame;

            frameCounter++;
            if (frameCounter >= 5)
            {
                frameCounter = 0;
                Frame++;
            }
            if (Frame > maxFrame)
                Frame = minFrame;

            NPC.frame.Y = frameHeight * Frame;
        }
        void StateReset(bool randomizeState = true)
        {
            NPC.rotation = 0;
            NPC.TargetClosest(false);
            if (!InPhase2 && NPC.GetLifePercent() < 0.7f)
            {
                State = (int)States.PhaseTransition;
            }
            else if (randomizeState)
            {
                RandomizeState();
            }

            Timer = 0;
            AI2 = 0;
            LockVector1 = Vector2.Zero;
            NPC.netUpdate = true;
            NetSync(NPC);
        }
        void RandomizeState() // cycles between attacks in a random order: for increased variety
        {
            List<int> GetAttacks()
            {
                if (InPhase2 && AttackCycle == 0)
                {
                    List<int> attacks = [.. AvailableStatesSetup]; // copy

                    attacks.Remove((int)State); // just to make sure

                    if (attacks.Count == 0)
                    {
                        AvailableStatesSetup.Clear();
                        AvailableStatesSetup.AddRange(SetupAttacks);

                        AvailableStatesSetup.Remove((int)State); //avoid possible repeat after refilling list
                        attacks = GetAttacks();
                    }
                    return attacks;
                }
                else
                {
                    List<int> attacks = [.. AvailableStates]; // copy

                    attacks.Remove((int)State); // just to make sure

                    if (attacks.Count == 0)
                    {
                        AvailableStates.Clear();
                        AvailableStates.AddRange(Attacks);

                        AvailableStates.Remove((int)State); //avoid possible repeat after refilling list
                        attacks = GetAttacks();
                    }
                    return attacks;
                }
                    
            }

            int index;
            var attacks = GetAttacks();
            if (FargoSoulsUtil.HostCheck) //only run for host in mp, will sync to others
            {
                index = Main.rand.Next(attacks.Count);
                State = attacks[index];
                if (InPhase2 && AttackCycle == 0)
                    AvailableStatesSetup.Remove((int)State);
                else
                    AvailableStates.Remove((int)State);
                
                if (InPhase2)
                {
                    AttackCycle++;
                    AttackCycle %= 3;
                }
            }
            NPC.netUpdate = true;
        }
        public static void Movement(NPC npc, Vector2 desiredPos, float speedMod, int maxMovementSpeed)
        {
            float Acceleration = 0.25f;

            speedMod *= 2f;
            float accel = Acceleration * speedMod;
            float decel = Acceleration * 5 * speedMod;
            float max = maxMovementSpeed * speedMod;
            float resistance = npc.velocity.Length() * accel / max;
            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, accel - resistance, decel + resistance);
        }
        public override void SafePostAI(NPC npc)
        {
            base.SafePostAI(npc);

            if (!npc.HasValidTarget || npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) > 3000)
            {
                if (npc.timeLeft > 60)
                    npc.timeLeft = 60;
            }
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);

            if ((int)(Main.time / 60 - 30) % 60 == 22) //COOMEDY
                Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<TwentyTwoPainting>());

            foreach (NPC subject in Main.ActiveNPCs)
            {
                if (subject.type == ModContent.NPCType<RoyalSubject>())
                {
                    subject.life = 0;
                    subject.HitEffect();
                    subject.checkDead();
                }
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, Main.rand.Next(120, 181));
        }
        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
            LoadBossHeadSprite(recolor, 14);
            LoadGoreRange(recolor, 303, 308);
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return true;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {

        }
    }
}
