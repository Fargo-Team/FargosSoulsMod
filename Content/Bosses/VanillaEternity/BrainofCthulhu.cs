using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class BrainofCthulhu : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BrainofCthulhu);

        public enum States
        {
            Idle,
            CreeperLance,
            CreeperScissor,
            CreeperEject,
            Confusion,
            BloodLimb,
            BigDash,
            CloneSpin, // spins around player, stops, removes clones, dashes, repeat 2 times and swapping places with clones during spins
            CloneShower // hovers above you and vibrates, raining blood projs, while sending clone to sides to dash horizontally at you
        }
        public List<int> P1Attacks = [(int)States.CreeperLance, (int)States.CreeperScissor, (int)States.CreeperEject];
        public List<int> P2Attacks = [(int)States.BigDash, (int)States.CloneSpin, (int)States.CloneShower];

        // ai vars
        public NPC NPC;
        public Player Player => Main.player[NPC.target];
        public List<int> AvailableStates = [];
        public bool PhaseTwo;
        public int State;
        public int Timer;
        public int P2Timer;
        public int AI2;
        public Vector2 LockVector1;
        public int Creepers;
        public bool HasCreepers;

        public int ConfusionCooldown;

        public static int TeleportTime => WorldSavingSystem.MasochistModeReal ? 30 : 50;
        public int LanceTelegraphTime => 35;

        // visual

        public float CloneFade = 0f;
        public bool ManuallyDrawing;
        public float GlowOpacity = 0f;

        // misc

        public int ForceDespawnTimer;
        public bool DroppedSummon;
        public bool KnockbackImmune;
        public bool SpawnCheck;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(Creepers);
            binaryWriter.Write(ConfusionCooldown);
            binaryWriter.Write(CloneFade);
            binaryWriter.Write(Timer);
            binaryWriter.Write(P2Timer);
            binaryWriter.Write(State);
            binaryWriter.Write(AI2);
            bitWriter.WriteBit(PhaseTwo);
            bitWriter.WriteBit(KnockbackImmune);
            bitWriter.WriteBit(HasCreepers);

            binaryWriter.WriteVector2(LockVector1);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            Creepers = binaryReader.ReadInt32();
            ConfusionCooldown = binaryReader.ReadInt32();
            CloneFade = binaryReader.ReadSingle();
            Timer = binaryReader.ReadInt32();
            P2Timer = binaryReader.ReadInt32();
            State = binaryReader.ReadInt32();
            AI2 = binaryReader.ReadInt32();
            PhaseTwo = bitReader.ReadBit();
            KnockbackImmune = bitReader.ReadBit();
            HasCreepers = bitReader.ReadBit();

            LockVector1 = binaryReader.ReadVector2();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            if (npc.damage < 37)
                npc.damage = 37;
            npc.lifeMax = (int)Math.Round(npc.lifeMax * 1.35);
            npc.scale += 0.25f;
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Ichor] = true;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int CooldownSlot)
        {
            return npc.alpha == 0;
        }
        #region AI stuff
        public override bool SafePreAI(NPC npc)
        {
            NPC = npc;
            NPC.crimsonBoss = npc.whoAmI;
            EModeGlobalNPC.brainBoss = npc.whoAmI;

            if (npc.DistanceSQ(Main.LocalPlayer.Center) < 3000 * 3000)
                Main.LocalPlayer.ZoneCrimson = true;

            bool underground = !Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneSkyHeight;

            if (Main.LocalPlayer.active && Main.LocalPlayer.Eternity().ShorterDebuffsTimer < 2)
                Main.LocalPlayer.Eternity().ShorterDebuffsTimer = 2;

            if (!npc.HasValidTarget || npc.DistanceSQ(Player.Center) > 3000f * 3000f)
            {
                if (++ForceDespawnTimer > 60)
                {
                    // Velocity didn't work anyway
                    //npc.velocity.Y += 0.75f;
                    if (ForceDespawnTimer > 60 * 2)
                        npc.active = false;
                }
            }
            else
            {
                ForceDespawnTimer = 0;
            }

            if (!SpawnCheck)
            {
                SpawnCheck = true;
                return true;
            }


            if (!PhaseTwo)
            {
                int i = 0;
                foreach (var otherNPC in Main.ActiveNPCs)
                {
                    if (otherNPC.TypeAlive(NPCID.Creeper) && otherNPC.GetGlobalNPC<Creeper>() is Creeper c && c.BrainIndex == NPC.whoAmI)
                    {
                        c.MyIndex = i;
                        i++;
                    }
                }
                Creepers = i;
            }

            if (PhaseTwo)
            {
                npc.dontTakeDamage = false;
                npc.knockBackResist = 0;

                if (ConfusionCooldown > 0)
                    ConfusionCooldown--;
            }


            switch ((States)State)
            {
                case States.Idle:
                    {
                        npc.velocity = npc.DirectionTo(Player.Center);
                        Teleport(0, TeleportTime, () => Player.Center + 400 * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi));

                        if (Creepers < 7)
                        {
                            if (npc.Opacity < 1)
                                npc.Opacity += 0.1f;
                            else
                                npc.Opacity = 1;

                            npc.velocity *= 0.95f;

                            if (Creepers <= 0 && HasCreepers)
                            {
                                if (P2Timer == 0)
                                {
                                    PhaseTwo = true;
                                    npc.ai[0] = -1; 
                                    AvailableStates.Clear();
                                    CloneFade = 1;

                                    SoundEngine.PlaySound(SoundID.Roar, npc.Center);
                                    npc.netUpdate = true;
                                }

                                P2Timer++;
                                if (P2Timer == 60)
                                {
                                    StateReset();
                                }
                            }
                            else
                                P2Timer = 0;

                            break;
                        }

                        Timer++;
                        if (Timer > 60 * 4)
                        {
                            StateReset();
                        }
                    }
                    break;
                case States.CreeperLance:
                    {
                        npc.velocity = npc.DirectionTo(Player.Center);
                        Timer++;

                        Teleport(0, TeleportTime, () => Player.Center + 400 * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi));
                        if (Timer < TeleportTime + LanceTelegraphTime)
                        {
                            LockVector1 = NPC.DirectionTo(Player.Center);
                        }
                        int endlag = WorldSavingSystem.MasochistModeReal ? 140 - 25 : 140;
                        if (Timer > TeleportTime + LanceTelegraphTime + endlag)
                        {
                            StateReset();
                        }
                    }
                    break;
                case States.CreeperScissor:
                    {
                        npc.velocity = npc.DirectionTo(Player.Center);

                        if (Timer == 0)
                        {
                            AI2 = Main.rand.NextBool() ? 1 : -1;
                        }
                        Timer++;

                        Teleport(0, TeleportTime, () => Player.Center + 400 * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi));

                        if (Timer < TeleportTime)
                        {
                            LockVector1 = NPC.DirectionTo(Player.Center);
                        }
                        int endlag = WorldSavingSystem.MasochistModeReal ? 100 : 125;
                        if (Timer > TeleportTime + 65 + endlag)
                        {
                            StateReset();
                        }
                    }

                    break;
                case States.CreeperEject:
                    {
                        npc.velocity = npc.DirectionTo(Player.Center);

                        Timer++;

                        Teleport(0, TeleportTime, () => Player.Center + 400 * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi));

                        if (Timer < TeleportTime)
                        {
                            LockVector1 = NPC.DirectionTo(Player.Center);
                        }
                        int endlag = WorldSavingSystem.MasochistModeReal ? 100 : 125;
                        if (Timer > TeleportTime + 65 + endlag)
                        {
                            StateReset();
                        }
                    }
                    break;
                case States.Confusion:
                    {
                        int teleTime = 40;
                        int teleEndTime = teleTime + 30;
                        int confusionTime = teleEndTime + (WorldSavingSystem.MasochistModeReal ? 50 : 80);
                        int lineupTime = confusionTime + 120;
                        int dashTime = lineupTime + 100;
                        int endTime = dashTime + 15;

                        Vector2 dest = Player.Center - Vector2.UnitY * 280;

                        Vector2 extra = WorldSavingSystem.MasochistModeReal ? Vector2.UnitX * AI2 * 1f : Vector2.Zero;
                        if (underground)
                            extra /= 3;

                        Timer++;

                        if (Timer == 5)
                        {
                            AI2 = Main.rand.NextBool() ? 2 : -2;
                            if (underground)
                                AI2 /= 2;
                            NPC.netUpdate = true;
                        }

                        if (Timer < teleTime)
                        {
                            NPC.Opacity -= 1f / teleTime;
                            NPC.velocity *= 0.9f;
                        }
                        else if (Timer == teleTime)
                        {
                            NPC.Center = dest;
                            NPC.netUpdate = true;
                        }
                        else if (Timer <= teleEndTime)
                        {
                            NPC.Opacity += 1f / (10);
                            if (NPC.Opacity >= 1)
                                NPC.Opacity = 1;
                        }
                        else if (Timer < confusionTime)
                        {
                            Vector2 vel = Main.rand.NextVector2CircularEdge(1, 1);
                            var p = new SmokeCloudParticle(NPC.Center - Vector2.UnitY * 35 + vel * 30, vel * 8, Color.Magenta, 20, 0.5f, 1f);
                            p.Spawn();

                            SoundEngine.PlaySound(SoundID.Item15 with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Main.LocalPlayer.Center);

                            foreach (var player in Main.ActivePlayers)
                            {
                                vel = Main.rand.NextVector2CircularEdge(1, 1);

                                p = new SmokeCloudParticle(player.Center - vel * 80, vel * 10, Color.Magenta, 20, 0.5f, 1f);
                                p.Spawn();
                            }

                        }
                        else if (Timer == confusionTime)
                        {

                            foreach (var player in Main.ActivePlayers)
                            {
                                FargoSoulsUtil.AddDebuffFixedDuration(player, BuffID.Confused, dashTime - confusionTime);
                                SoundEngine.PlaySound(SoundID.NPCDeath17, Main.LocalPlayer.Center);

                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectile(npc.GetSource_FromAI(), player.Center - Vector2.UnitY * 16f, Vector2.Zero, ProjectileID.BrainOfConfusion, 0, 0);

                                for (int i = 0; i < 24; i++)
                                {
                                    Vector2 vel = Main.rand.NextVector2CircularEdge(1, 1);
                                    var p = new SmokeCloudParticle(player.Center, vel * Main.rand.NextFloat(6, 10f), Color.Magenta, 40, 0.5f, 1f);
                                    p.Spawn();
                                }

                            }
                        }
                        else if (Timer < lineupTime)
                        {
                            NPC.velocity = Vector2.Lerp(NPC.velocity, -Vector2.UnitY * 1.5f + extra, 0.1f);

                            int amt = 8; // 4 on each side
                            int lineupTimer = Timer - confusionTime;
                            int freq = 4;
                            if (lineupTimer % freq == 0 && lineupTimer <= freq * amt)
                            {
                                int i = lineupTimer / freq;
                                int j = i % 2 == 0 ? (-i / 2) : (i + 1) / 2; // 1 2 3 4 -> 1 -1 2 -2 
                                if (FargoSoulsUtil.HostCheck && j != AI2)
                                {
                                    Vector2 pos = NPC.Center;
                                    pos.X += j * NPC.width * 1.2f;

                                    NPC.NewNPC(npc.GetSource_FromAI(), (int)pos.X, (int)pos.Y, ModContent.NPCType<BrainClone>(), npc.whoAmI, dashTime - Timer, ai2: 1);
                                }
                            }
                        }
                        else if (Timer < dashTime)
                        {
                            float dashDur = dashTime - lineupTime;
                            float dashTimer = Timer - lineupTime;

                            if (dashTimer == 5)
                                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);

                            if (dashTimer < dashDur / 2f)
                            {

                                NPC.velocity = Vector2.Lerp(NPC.velocity, Vector2.UnitY * 26 + extra, 0.1f);

                            }
                            else
                            {
                                NPC.velocity = Vector2.Lerp(NPC.velocity, Vector2.Zero + extra, 0.1f);
                            }
                        }
                        else
                        {
                            if (Timer >= endTime)
                            {
                                ConfusionCooldown = 60 * 18;
                                StateReset();
                                break;
                            }
                        }
                        if (Timer > teleTime && Timer <= confusionTime)
                        {
                            float strength = 0.4f;
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, dest, npc.velocity, strength, strength);
                        }
                    }
                    break;
                case States.BloodLimb:
                    StateReset();
                    break;
                case States.BigDash:
                    {
                        Timer++;

                        int startTime = 40;
                        int telegraphTime = startTime + 25;
                        int dashTime = telegraphTime + 75;
                        int endlagTime = 50;
                        if (Timer < telegraphTime) // rear back
                        {
                            Vector2 dest = Player.Center + Vector2.UnitX.RotateRandom(MathHelper.TwoPi) * 480;
                            if (Timer < startTime)
                            {
                                NPC.Opacity -= 1f / startTime;
                                NPC.velocity *= 0.9f;

                            }
                            else if (Timer == startTime)
                            {
                                NPC.Center = dest;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.Opacity += 1f / 10;
                                npc.velocity -= npc.DirectionTo(Player.Center) * 0.5f;
                                if (NPC.Opacity >= 1)
                                    NPC.Opacity = 1;
                            }
                        }
                        else if (Timer < telegraphTime + dashTime) // forward
                        {
                            npc.velocity += npc.DirectionTo(Player.Center) * 0.55f;
                            float maxSpeed = 25f;
                            if (npc.velocity.Length() > maxSpeed)
                                npc.velocity = npc.velocity.SafeNormalize(Vector2.Zero) * maxSpeed;
                        }
                        else
                        {
                            npc.velocity *= 0.97f;
                            npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(Player.Center), 0.1f);
                        }
                        if (Timer > telegraphTime + dashTime + endlagTime)
                        {
                            StateReset();
                            break;
                        }
                        // projs
                        int projStart = telegraphTime + 50;
                        if (Timer >= projStart && Timer < telegraphTime + dashTime)
                        {
                            int freq = 5;
                            if (Timer % freq == 0)
                            {
                                float i = (Timer - projStart) / freq;
                                i = (int)i;
                                SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.3f, MaxInstances = 5}, npc.Center);
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int side = Timer % (2 * freq) == 0 ? 1 : -1;
                                    Vector2 dir = (NPC.velocity.ToRotation() + side * MathHelper.PiOver2).ToRotationVector2();
                                    dir = dir.RotatedByRandom(MathHelper.PiOver2 * 0.1f);
                                    dir *= Main.rand.NextFloat(0.1f, 0.3f);
                                    dir *= 20;
                                    dir *= 1 + i % 3;

                                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, dir, ModContent.ProjectileType<BrainBomb>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0);

                                    if (WorldSavingSystem.MasochistModeReal && i % 4 == 0)
                                    {
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BrainBomb>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0);
                                    }
                                }
                            }
                        }
                    }
                    break;
                case States.CloneSpin:
                    {
                        float spinTime = 120;
                        float dashTime = 80;
                        float cycleTime = spinTime + dashTime;
                        float timer = Timer % cycleTime;
                        float cycles = 3;
                        float totalTime = cycleTime * cycles;
                        if (Timer < totalTime)
                        {
                            if (timer == 0)
                            {
                                if (AI2 == 0)
                                    AI2 = Main.rand.NextBool() ? 1 : -1;
                                else
                                    AI2 *= -1;
                                NPC.netUpdate = true;
                            }

                            if (timer < spinTime)
                            {

                                float startup = 40;
                                if (timer < startup)
                                {

                                }
                                else if (timer < startup + 20)
                                {
                                    npc.Opacity -= 0.05f;
                                }
                                else if (timer == startup + 20)
                                {
                                    Vector2 teleOffset = npc.Center - Player.Center;
                                    switch (Main.rand.Next(4))
                                    {
                                        case 0:
                                            break;
                                        case 1:
                                            teleOffset.X *= -1;
                                            break;
                                        case 2:
                                            teleOffset.Y *= -1;
                                            break;
                                        case 3:
                                            teleOffset *= -1;
                                            break;
                                    }
                                    npc.Center = Player.Center + teleOffset;
                                    npc.netUpdate = true;
                                }
                                else if (timer < startup + 40)
                                {
                                    CloneFade -= 0.1f;
                                    if (CloneFade < 0)
                                        CloneFade = 0;
                                    npc.Opacity += 0.05f;
                                }
                                Vector2 offset = NPC.Center - Player.Center;
                                offset.Normalize();
                                offset *= 420;
                                Vector2 dest = Player.Center + offset.RotatedBy(AI2 * MathHelper.TwoPi * 0.05f);
                                float strength = 1f;

                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, dest, npc.velocity, strength, strength);
                            }
                            else
                            {

                                if (timer - spinTime <= 9)
                                {
                                    npc.velocity *= 0.75f;
                                    npc.velocity -= NPC.DirectionTo(Player.Center) * 2f;
                                    LockVector1 = npc.DirectionTo(Player.Center);
                                    if (timer - spinTime == 1)
                                        SoundEngine.PlaySound(SoundID.ForceRoarPitched, npc.Center);
                                }
                                else
                                {
                                    CloneFade += 0.1f;
                                    if (CloneFade > 0.5f)
                                        CloneFade = 0.5f;

                                    npc.velocity += LockVector1 * 1.3f;
                                    if (npc.velocity.Length() > 28f)
                                        npc.velocity = npc.velocity.SafeNormalize(Vector2.Zero) * 28f;

                                    float dif = FargoSoulsUtil.RotationDifference(npc.velocity, npc.DirectionTo(Player.Center));
                                    dif = Math.Abs(dif);
                                    if (timer > spinTime + 30 && dif > MathHelper.PiOver2)
                                        Timer += (int)(cycleTime - timer);
                                }

                            }
                        }
                        else
                        {
                            CloneFade += 0.1f;
                            if (CloneFade > 1)
                                CloneFade = 1;
                        }
                        if (Timer > totalTime + 40)
                        {
                            CloneFade = 1;
                            StateReset();
                            break;
                        }

                        Timer++;
                    }
                    break;
                case States.CloneShower:
                    {
                        Timer++;
                        float totalTime = 440;

                        Vector2 dest = Player.Center - Vector2.UnitY * 260;

                        if (npc.Distance(Player.Center) < 160)
                            npc.velocity -= npc.DirectionTo(Player.Center) * 4f;


                        if (npc.velocity.Length() > 22f)
                            npc.velocity = npc.velocity.SafeNormalize(Vector2.Zero) * 22f;

                        int startTime = 50;
                        if (Timer < startTime)
                        {
                            int teleTime = 20;
                            if (Timer < teleTime)
                            {
                                NPC.Opacity -= 1f / teleTime;
                                NPC.velocity *= 0.96f;
                            }
                            else if (Timer == teleTime)
                            {
                                NPC.Center = dest;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.Opacity += 1f / 10;
                                if (NPC.Opacity > 1)
                                    NPC.Opacity = 1;

                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, dest, npc.velocity, 1f, 1f);
                            }
                        }
                        if (Timer > startTime)
                        {
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, dest, npc.velocity, 0.4f, 0.4f);

                            int brainFreq = 105;
                            if (Timer % brainFreq == 0)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int side = Timer % (brainFreq * 2) == 0 ? 1 : -1;

                                    Vector2 dir = Vector2.UnitX * side;
                                    NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<BrainClone>(), npc.whoAmI, side);
                                }
                            }
                            if (Timer % 12 == 0)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Vector2 dir = -Vector2.UnitY;
                                    dir *= 4.8f;
                                    float max = 6;
                                    dir.X += MathF.Sin(Timer * MathHelper.PiOver2 / 23f);
                                    dir.X = MathF.Sign(dir.X) * MathF.Pow(MathF.Abs(dir.X), 2f);
                                    dir.X *= max;
                                    int p = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center - Vector2.UnitY * npc.height / 3 + Vector2.UnitX * Main.rand.NextFloat(-1, 1) * npc.width * 0.4f, dir, ProjectileID.GoldenShowerHostile, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0);
                                    if (p.IsWithinBounds(Main.maxProjectiles))
                                        Main.projectile[p].tileCollide = false;
                                    if (WorldSavingSystem.MasochistModeReal)
                                    {
                                        p = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center - Vector2.UnitY * npc.height / 3 + Vector2.UnitX * Main.rand.NextFloat(-1, 1) * npc.width * 0.4f, Vector2.UnitX * dir.X * -1 + Vector2.UnitY * dir.Y, ProjectileID.GoldenShowerHostile, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0);
                                        if (p.IsWithinBounds(Main.maxProjectiles))
                                            Main.projectile[p].tileCollide = false;
                                    }

                                }
                            }
                        }


                        if (Timer > totalTime)
                        {
                            StateReset();
                        }
                    }
                    break;

            }


            EModeUtils.DropSummon(npc, ItemID.BloodySpine, NPC.downedBoss2, ref DroppedSummon);

            npc.defense = 0;
            npc.defDefense = 0;

            return false;
        }
        public void Teleport(int timerStart, int timerEnd, Func<Vector2> destination)
        {
            int teleTimer = Timer - timerStart;
            int teleDuration = timerEnd - timerStart;
            float fadeIncrement = 1f / (teleDuration / 2.5f);

            if (teleTimer < teleDuration / 2)
            {
                if (NPC.Opacity > 0f)
                    NPC.Opacity -= fadeIncrement;
                else
                    NPC.Opacity = 0f;
            }
            else if (teleTimer == teleDuration / 2)
            {
                for (int i = 0; i < 30; i++)
                {
                    NPC.Center = destination.Invoke();
                    if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                        break;
                }

                NPC.netUpdate = true;
                foreach (var otherNPC in Main.ActiveNPCs)
                {
                    if (otherNPC.TypeAlive(NPCID.Creeper) && otherNPC.GetGlobalNPC<Creeper>().BrainIndex == NPC.whoAmI)
                    {
                        otherNPC.Center = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                        otherNPC.velocity = otherNPC.velocity.SafeNormalize(Vector2.UnitX);
                        otherNPC.netUpdate = true;
                    }
                }
            }
            else
            {
                if (NPC.Opacity < 1f)
                    NPC.Opacity += fadeIncrement;
                else
                    NPC.Opacity = 1f;
            }
        }
        public void StateReset(bool randomize = true)
        {
            NPC.TargetClosest();
            Timer = 0;
            AI2 = 0;
            NPC.netUpdate = true;
            if (PhaseTwo && ConfusionCooldown <= 0)
                State = (int)States.Confusion;
            else if (randomize)
                RandomizeState();
        }
        void RandomizeState() // cycles between attacks in a random order: for increased variety
        {
            List<int> GetAttacks()
            {
                List<int> attacks = AvailableStates.ToArray().ToList(); // copy

                attacks.Remove((int)State); // just to make sure

                if (attacks.Count == 0)
                {
                    AvailableStates.Clear();
                    if (PhaseTwo)
                        AvailableStates.AddRange(P2Attacks);
                    else
                        AvailableStates.AddRange(P1Attacks);
                    AvailableStates.Remove(State); //avoid possible repeat after refilling list
                    attacks = GetAttacks();
                }

                return attacks;
            }

            int index;
            var attacks = GetAttacks();
            if (FargoSoulsUtil.HostCheck) //only run for host in mp, will sync to others
            {
                index = Main.rand.Next(attacks.Count);
                State = attacks[index];
                AvailableStates.Remove(State);
            }

            if (!PhaseTwo)
            {
                if (Creepers < 7)
                {
                    State = (int)States.Idle;
                }
            }
            NPC.netUpdate = true;
        }
        #endregion

        public override Color? GetAlpha(NPC npc, Color drawColor)
        {
            drawColor = Color.Lerp(drawColor, Color.White, 0.25f);
            if (!ManuallyDrawing)
                drawColor *= WorldSavingSystem.MasochistModeReal ? (1 - CloneFade) : 0;
            drawColor *= npc.Opacity;
            return drawColor;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[npc.type];
            ManuallyDrawing = true;
            Color color = npc.GetAlpha(drawColor);
            SpriteEffects effects = npc.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 halfSize = new(texture.Width() / 2, texture.Height() / Main.npcFrameCount[npc.type] / 2);
            float num35 = 50f * npc.scale;
            float num36 = Main.NPCAddHeight(npc);

            Vector2 drawPos = new(npc.position.X - screenPos.X + (float)(npc.width / 2) - (float)TextureAssets.Npc[npc.type].Width() * npc.scale / 2f + halfSize.X * npc.scale,
                npc.position.Y - screenPos.Y + (float)npc.height - (float)texture.Height() * npc.scale / (float)Main.npcFrameCount[npc.type] + 4f + halfSize.Y * npc.scale + num36 + num35 + npc.gfxOffY);

            // glow
            Vector2 screenCenter = Main.ScreenSize.ToVector2() / 2;
            bool vanillaStyle = false;
            if (PhaseTwo)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 diff = drawPos - screenCenter;
                    if (vanillaStyle)
                    {
                        switch (i)
                        {
                            case 0:
                                diff.X *= -1;
                                break;
                            case 1:
                                diff.Y *= -1;
                                break;
                            case 2:
                                diff *= -1;
                                break;
                        }
                    }
                    else
                    {
                        diff = diff.RotatedBy(MathHelper.PiOver2 * (i + 1));
                    }
                    float cloneOpacity = MathHelper.Lerp(0.95f, 0.7f, NPC.GetLifePercent());
                    if (WorldSavingSystem.MasochistModeReal)
                        cloneOpacity = 0.95f;
                    Color cloneColor = color * cloneOpacity * (1f - CloneFade);
                    spriteBatch.Draw(texture.Value, screenCenter + diff, npc.frame, cloneColor, npc.rotation, halfSize, npc.scale, effects, 0f);
                }
            }
            spriteBatch.Draw(texture.Value, drawPos, npc.frame, color, npc.rotation, halfSize, npc.scale, effects, 0f);
            ManuallyDrawing = false;
            //Main.EntitySpriteDraw(texture, npc.Center - screenPos + new Vector2(0f, npc.gfxOffY + Main.NPCAddHeight(npc)), npc.frame, color, npc.rotation, npc.frame.Size() / 2, npc.scale, effects, 0);
            return true;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.life > 0)
            {
                float resist = MathHelper.Lerp(1f, 0.3f, 1f - Math.Max(0.12f, (float)Math.Sqrt((double)npc.life / npc.lifeMax)));
                modifiers.FinalDamage *= resist;
            }


            if (KnockbackImmune)
            {
                modifiers.DisableKnockback();
            }


            base.ModifyIncomingHit(npc, ref modifiers);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);

            WorldSavingSystem.DownedBrain = true;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            return;
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
            LoadBossHeadSprite(recolor, 23);
            LoadGoreRange(recolor, 392, 402);
        }
    }

    public class Creeper : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Creeper);

        public int IchorAttackTimer;

        public int BrainIndex = -1;
        public int MyIndex;
        public int MyIndexCache;
        public int Creepers;
        public bool HasCreepers;
        public int State;

        public Vector2 LockVector1;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(IchorAttackTimer);
            binaryWriter.Write(BrainIndex);
            binaryWriter.Write(MyIndex);
            binaryWriter.Write(MyIndexCache);
            binaryWriter.Write(Creepers);
            binaryWriter.Write(State);

            binaryWriter.WriteVector2(LockVector1);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            IchorAttackTimer = binaryReader.ReadInt32();
            BrainIndex = binaryReader.ReadInt32();
            MyIndex = binaryReader.ReadInt32();
            MyIndexCache = binaryReader.ReadInt32();
            Creepers = binaryReader.ReadInt32();
            State = binaryReader.ReadInt32();

            LockVector1 = binaryReader.ReadVector2();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            if (npc.damage < 32)
                npc.damage = 32;
            npc.lifeMax = (int)Math.Round(npc.lifeMax * 1.5);
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Ichor] = true;
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            if (BrainIndex < 0)
            {
                if (NPC.AnyNPCs(NPCID.BrainofCthulhu))
                {
                    BrainIndex = Main.npc.Where(n => n.TypeAlive(NPCID.BrainofCthulhu)).OrderBy(n => n.DistanceSQ(npc.Center)).First().whoAmI;
                    Main.npc[BrainIndex].GetGlobalNPC<BrainofCthulhu>().HasCreepers = true;
                }
            }

            NPC brain = Main.npc[BrainIndex];
            if (!brain.active)
                npc.active = false;
            var brainAI = brain.GetGlobalNPC<BrainofCthulhu>();



            if (brain == null)
                return result;

            npc.Opacity = brain.Opacity;

            int teleportTime = BrainofCthulhu.TeleportTime;
            float indexFrac = 0f;
            if (Creepers > 0)
                indexFrac = (float)MyIndexCache / Creepers;
            int timer = brainAI.Timer;

            // update variables when selecting new state
            // this is so that positioning doesn't suddenly change when you kill another creeper; changing indexFrac
            int newState = brainAI.State;
            if (State != newState)
            {
                State = newState;
                npc.netUpdate = true;
                MyIndexCache = MyIndex;
                Creepers = brainAI.Creepers;
            }

            void IdleAI(float strength = 1f, float coreMult = 1f)
            {
                if (WorldSavingSystem.MasochistModeReal)
                    strength *= 1.5f;
                if (npc.Distance(brain.Center) > brain.width * 1f * coreMult)
                {
                    Vector2 dest = Main.rand.NextVector2FromRectangle(brain.Hitbox);
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, dest, npc.velocity, 0.6f * strength, 0.6f * strength);
                    npc.netUpdate = true;
                }
                else
                {
                    if (npc.velocity.Length() < 6f)
                        npc.velocity *= 1.01f;
                }
            }
            switch ((BrainofCthulhu.States)State)
            {
                case BrainofCthulhu.States.Idle:
                    {
                        if (brainAI.Creepers < 7)
                        {
                            IdleAI(1.25f, 0.25f);
                            if (timer < -80 && Main.rand.NextBool(10))
                            {

                                npc.StrikeInstantKill();
                            }
                        }
                        else
                            IdleAI();
                    }
                    break;
                case BrainofCthulhu.States.CreeperLance:
                    {
                        int side = MyIndex % 2 == 0 ? 1 : -1;

                        if (timer <= teleportTime * 0.6f)
                        {
                            IdleAI();
                        }
                        else
                        {
                            int telegraphTime = teleportTime + brainAI.LanceTelegraphTime;

                            Vector2 basePos = brain.Center;
                            Vector2 dir = brainAI.LockVector1;

                            float offset = brain.width * 1.2f;

                            basePos += dir.RotatedBy(side * MathHelper.PiOver2) * offset;
                            basePos += dir * offset * 0.3f;

                            Vector2 lanceDirection = basePos.DirectionTo(brainAI.Player.Center);

                            if (timer < telegraphTime)
                            {
                                Vector2 desiredPos = basePos + lanceDirection * (indexFrac - 0.6f) * 420f;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 0.75f, 0.75f);
                                LockVector1 = lanceDirection;
                            }
                            else
                            {
                                if (timer <= telegraphTime + 22)
                                {
                                    npc.velocity = Vector2.Lerp(npc.velocity, LockVector1 * 28f, 0.08f);
                                    if (brain.HasPlayerTarget)
                                    {
                                        npc.velocity = npc.velocity.RotateTowards(npc.DirectionTo(Main.player[brain.target].Center).ToRotation(), 0.01f);
                                    }

                                }

                                if (timer > telegraphTime + 44 - MyIndex)
                                {
                                    IdleAI(1.25f, 0.2f);
                                }
                            }
                        }
                    }
                    break;
                case BrainofCthulhu.States.CreeperScissor:
                    {

                        int startTime = (teleportTime / 2) + 2;


                        if (timer <= startTime)
                        {
                            IdleAI();
                        }
                        else
                        {
                            float max = 7;
                            float frac = indexFrac;
                            if (Creepers > max)
                            {
                                if (MyIndex >= max)
                                {
                                    IdleAI();
                                    break;
                                }
                                frac = MyIndexCache / max;
                            }
                            int side = brainAI.AI2;

                            float angle = -side * MathHelper.PiOver2 * 2.2f;

                            int attackTime = teleportTime + 120;

                            angle += side * MathHelper.TwoPi * 0.8f * timer / (float)attackTime;

                            Vector2 basePos = brain.Center;
                            Vector2 dir = brainAI.LockVector1.RotatedBy(angle);


                            float offset = npc.width / 2 + 1100f * frac;

                            if (timer < attackTime)
                            {
                                Vector2 desiredPos = basePos + dir * offset;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 0.9f, 0.9f);
                            }
                            else
                            {
                                IdleAI(1.25f, 0.2f);
                            }
                        }
                    }
                    break;
                case BrainofCthulhu.States.CreeperEject:
                    {
                        int side = (MyIndex % 3) switch { 1 => 1, 2 => -1, _ => 0 };

                        if (timer <= teleportTime * 0.55f)
                        {
                            IdleAI();
                        }
                        else
                        {
                            int attackTime = teleportTime + 42;
                            float angle = side * MathHelper.PiOver2 * 0.3f;
                            Vector2 basePos = brain.Center;
                            Vector2 dir = brainAI.LockVector1.RotatedBy(angle);
                            dir = dir.RotatedByRandom(MathHelper.PiOver2 * 0.15f);
                            float offset = brain.width * 0.64f;

                            if (timer < attackTime)
                            {
                                Vector2 desiredPos = basePos + dir * offset;
                                npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 0.9f, 0.9f);
                                npc.netUpdate = true;
                            }
                            else if (timer < attackTime + 35f)
                            {
                                npc.velocity += brain.DirectionTo(npc.Center) * 0.8f;
                            }
                            else
                            {
                                IdleAI(1.25f, 0.2f);
                            }
                        }
                    }
                    break;
            }
            return false;
        }
        public override void SafeModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (projectile.penetrate > 1 || projectile.penetrate < -1)
                modifiers.FinalDamage *= 0.75f;
        }
        public override void SafeModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 0.75f;
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Ichor, 60 * 3 + 30);
        }

        public override bool CheckDead(NPC npc)
        {
            if (npc.DeathSound != null)
                SoundEngine.PlaySound(npc.DeathSound.Value, npc.Center);
            npc.active = false;
            return false;
        }
        public override Color? GetAlpha(NPC npc, Color drawColor) => npc.IsABestiaryIconDummy ? null : Color.Lerp(drawColor, Color.White, 0.25f);

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
        }
    }
}
