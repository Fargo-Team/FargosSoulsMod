using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EyeOfCthulhu;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Diagnostics.Metrics;
using System.IO;
using System.Reflection.Metadata;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static System.TimeZoneInfo;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class EyeofCthulhu : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.EyeofCthulhu);

        public static bool recolor => SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;

        public bool DroppedSummon;

        public int ServantAttackCounter;

        public int FinalPhaseAttackCounter;
        Vector2 targetCenter = Vector2.Zero;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(ServantAttackCounter);

            binaryWriter.Write(FinalPhaseAttackCounter);

            binaryWriter.WriteVector2(targetCenter);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            ServantAttackCounter = binaryReader.ReadInt32();

            FinalPhaseAttackCounter = binaryReader.ReadInt32();
            targetCenter = binaryReader.ReadVector2();
    }
        public enum States
        {
            EyeShots,
            EyeShots2,
            Dashes,
            Servants,
            // p2
            SpinScytheDashes,
            HorizontalDashes,
            ServantSpin,
            ZigZag
        }
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            if (npc.damage < 28)
                npc.damage = 28;
        }
        public NPC NPC;
        public Player Target => Main.player[NPC.target];
        public ref float Phase => ref NPC.ai[0];
        public ref float AttackState => ref NPC.ai[1];
        public ref float Timer => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];
        public void Movement(Vector2 target, float maxSpeed = 20f, float speedMultiplier = 1f)
        {
            float accel = 0.4f * speedMultiplier;
            float decel = 0.7f * speedMultiplier;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed * speedMultiplier);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }
        public void GoToState(States state, bool forceState = false)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                AttackState = (int)state;
                if (Phase == 0 && NPC.GetLifePercent() <= 0.6f)
                {
                    AttackState = (int)States.SpinScytheDashes;
                }
                if (Phase > 0)
                {
                    if (ServantAttackCounter <= 0 && !forceState)
                    {
                        AttackState = (int)States.ServantSpin;
                    }

                    if (NPC.GetLifePercent() <= 0.22f && !forceState)
                        AttackState = (int)States.ZigZag;
                }
            }
                
            Timer = 0;
            AI3 = 0;
            NPC.TargetClosest(false);
            NPC.netUpdate = true;
            NetSync(NPC);
        }
        public Vector2 Forward => (NPC.rotation + MathHelper.PiOver2).ToRotationVector2();
        public Vector2 EyeCenter => NPC.Center + Forward * NPC.height * 0.5f;
        public static int XAmount => WorldSavingSystem.MasochistModeReal ? 8 : 8;
        public static int DustType => recolor ? DustID.Vortex : DustID.RedTorch;
        public void DefaultRotation(Vector2? direction = null, float rotLerp = 0.05f)
        {
            if (direction == null)
                direction = NPC.DirectionTo(Target.Center);
            NPC.rotation = NPC.rotation.ToRotationVector2().RotateTowards(direction.Value.ToRotation() - MathHelper.PiOver2, rotLerp).ToRotation();
        }
        public override bool SafePreAI(NPC npc)
        {
            EModeGlobalNPC.eyeBoss = npc.whoAmI;
            NPC = npc;

            // Get a target
            if (NPC.target < 0 || NPC.target == Main.maxPlayers || Target.dead || !Target.active)
                NPC.TargetClosest();


            // Despawn
            if (!Target.active || Target.dead || Main.IsItDay())
            {
                NPC.TargetClosest(false);
                if (!Target.active || Target.dead || Main.IsItDay())
                {
                    NPC.velocity *= 0.95f;
                    NPC.velocity.Y -= 1f;

                    if (NPC.timeLeft > 60)
                        NPC.timeLeft = 60;

                    return false;
                }
            }
            else if (NPC.timeLeft < 1800)
                NPC.timeLeft = 1800;
            switch ((States)AttackState)
            {
                case States.EyeShots:
                    EyeShots();
                    break;
                case States.EyeShots2:
                    EyeShots2();
                    break;
                case States.Dashes:
                    Dashes();
                    break;
                case States.Servants:
                    Servants();
                    break;
                // p2
                case States.SpinScytheDashes:
                    SpinScytheDashes();
                    break;
                case States.HorizontalDashes:
                    HorizontalDashes();
                    break;
                case States.ServantSpin:
                    ServantSpin();
                    break;
                case States.ZigZag:
                    ZigZag();
                    break;
            }


            Lighting.AddLight(npc.Center, 0.75f / 3, 1.35f / 3, 1.5f / 3);

            EModeUtils.DropSummon(npc, ItemID.SuspiciousLookingEye, NPC.downedBoss1, ref DroppedSummon);

            return false;
        }
        public void EyeShots()
        {
            DefaultRotation();

            float distance = 380;


            Vector2 pos = Target.Center;
            float offsetDir = Target.DirectionTo(NPC.Center).ToRotation();
            Vector2 offset = offsetDir.ToRotationVector2() * distance;

            if (Math.Abs(FargoSoulsUtil.RotationDifference(offset, -Vector2.UnitY)) > MathHelper.PiOver2 * 0.7f)
                offset = offset.RotateTowards(-Vector2.UnitY.ToRotation(), 0.07f);
            pos += offset;
            float speed = 0.55f;
            if (Target.Distance(NPC.Center) < distance)
                speed /= 3;
            Movement(pos, maxSpeed: 90, speedMultiplier: speed);



            float shotTime = WorldSavingSystem.MasochistModeReal ? 60 * 1f : 60 * 2.5f;
            if (NPC.Distance(Target.Center) > distance + 400 && Timer < shotTime)
                Timer--;
            if (Timer >= shotTime - 60 && Timer < shotTime)
            {
                int index = Dust.NewDust(EyeCenter, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                Main.dust[index].noLight = true;
                Main.dust[index].noGravity = true;
                Main.dust[index].velocity = Forward.RotatedByRandom(MathHelper.PiOver2 * 0.3f) * Main.rand.NextFloat(5, 10);
            }
            float spread = WorldSavingSystem.MasochistModeReal ? 1f : 1.2f;
            if (Timer == (int)shotTime)
            {
                Vector2 projCenter = EyeCenter;
                SoundEngine.PlaySound(SoundID.Item124, projCenter);
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 vel = Forward;
                    for (int i = -1; i <= 1; i++)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), projCenter,
                            1.5f * vel.RotatedBy(spread * Math.PI / 2 / 2 * i),
                            ModContent.ProjectileType<PhantasmalBoltEoC>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                    }
                }
            }
            if (Timer == (int)shotTime + 4)
            {
                Vector2 projCenter = EyeCenter;
                SoundEngine.PlaySound(SoundID.Item125, projCenter);
                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 vel = Forward;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), projCenter,
                        1.25f * vel.RotatedBy(spread * 0.5f * Math.PI / 2 / 2 * i),
                        ModContent.ProjectileType<PhantasmalBoltEoC>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                }
            }
            float endTime = WorldSavingSystem.MasochistModeReal ? 60 * 2f : 60 * 3.5f;
            if (++Timer > (int)endTime)
            {
                GoToState(States.Dashes);
                return;
            }
        }
        public void EyeShots2()
        {
            float shotTime = 60 * 1.5f;
            if (Timer == (int)shotTime)
            {
                Vector2 projCenter = EyeCenter;
                SoundEngine.PlaySound(SoundID.Item124, projCenter);


            }
        }
        public void Dashes()
        {

            int dashTime = WorldSavingSystem.MasochistModeReal ? 52 : 60;
            int dashes = WorldSavingSystem.MasochistModeReal ? 4 : 3;
            float endTime = dashTime * dashes - 2;

            if (Timer % dashTime == 0)
            {
                int counter = (int)(Timer / dashTime);
                counter = (int)MathHelper.Clamp(counter, 0, 2);
                NPC.velocity = Forward * (11 + 4f * counter);
                NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
            }
            else
            {
                if (Timer % dashTime <= 25)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                        Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                        Main.dust[index].noLight = true;
                        Main.dust[index].noGravity = true;
                        Main.dust[index].velocity = -NPC.velocity / 2;
                    }
                }
                else
                {
                    DefaultRotation(rotLerp: 0.22f);
                    Movement(Target.Center + Target.DirectionTo(NPC.Center) * 240, maxSpeed: 30, speedMultiplier: 0.18f);
                }
                NPC.velocity *= 0.984f;
            }

            if (++Timer > endTime)
            {
                States state = States.EyeShots;
                if (++ServantAttackCounter >= 2)
                {
                    state = States.Servants;
                    ServantAttackCounter = 0;
                }
                GoToState(state);
            }
        }
        public void Servants()
        {
            DefaultRotation();
            if (AI3 == 0)
            {
                AI3 = Main.rand.NextBool() ? 1 : -1;
                NPC.netUpdate = true;
                NetSync(NPC);
            }
                

            float distance = 380;

            Vector2 pos = Target.Center;
            Vector2 offset = Target.DirectionTo(NPC.Center) * distance;
            offset = offset.RotatedBy(MathF.Tau * 0.05f * AI3);
            pos += offset;
            float speed = 0.32f;
            Movement(pos, maxSpeed: 32, speedMultiplier: speed);

            int freq = WorldSavingSystem.MasochistModeReal ? 52 : 65;
            if (Timer % freq == freq - 5)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCID.ServantofCthulhu);
                    if (n != Main.maxNPCs)
                    {
                        Main.npc[n].velocity = Forward.RotatedByRandom(MathHelper.PiOver2 * 0.8f);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                    }
                }
            }


            float endTime = 60 * 4.5f;
            if (++Timer > endTime)
            {
                States state = States.EyeShots;
                GoToState(state);
                return;
            }
        }
        // p2
        public void SpinScytheDashes()
        {
            // phase transition spin
            int transitionTime = 170;
            if (Timer < transitionTime)
            {
                for (int i = 0; i < 3; i++)
                {
                    int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                    Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                    Main.dust[index].noLight = true;
                    Main.dust[index].noGravity = true;
                    Main.dust[index].velocity = (Main.dust[index].position - NPC.Center) / 8;
                }

                float distance = 420;

                Vector2 pos = Target.Center;
                float offsetDir = Target.DirectionTo(NPC.Center).ToRotation();
                Vector2 offset = offsetDir.ToRotationVector2() * distance;

                offset = offset.RotateTowards(-Vector2.UnitY.ToRotation(), 0.09f);
                pos += offset;
                float speed = 1.3f;
                float maxSpeed = 35;

                if (NPC.Center.Y < Target.Center.Y && Math.Abs(NPC.Center.X - Target.Center.X) < distance)
                {
                    speed = 0.28f;
                    maxSpeed = 28;
                }
                    

                Movement(pos, maxSpeed: maxSpeed, speedMultiplier: speed);

                float rotationSpeed = MathHelper.Lerp(0, 0.53f, Timer / transitionTime);
                int phaser = 4;
                if (WorldSavingSystem.MasochistModeReal)
                    phaser = 3;
                if (Timer >= 20 && Timer % 20 == 0)
                {
                    if (Phase < 2)
                        Phase++;
                }
                if (Timer >= 60 && Timer % (phaser * 4) == phaser - 1)
                    SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                if (Timer >= 60 && Timer % phaser == phaser - 1)
                {

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = (Forward * 3).RotatedByRandom(MathHelper.PiOver2 * 0.19f);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.UnitX) * NPC.width / 1.6f, vel, ModContent.ProjectileType<BloodyTeeth>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0);
                    }
                        
                }
                NPC.rotation += rotationSpeed;
            }
            else
            {
                int dashTime = WorldSavingSystem.MasochistModeReal ? 65 : 82;
                int dashes = WorldSavingSystem.MasochistModeReal ? 4 : 3;
                int endlag = 32;

                int endlagStart = transitionTime + dashTime * dashes - 2;
                if (Timer < endlagStart)
                {
                    if ((Timer - transitionTime) % dashTime == 0)
                    {
                        int counter = (int)((Timer - transitionTime) / dashTime);
                        counter = (int)MathHelper.Clamp(counter, 0, 2);
                        NPC.velocity = NPC.DirectionTo(Target.Center) * (16 + 5 * counter);
                        SoundEngine.PlaySound(SoundID.ForceRoar);
                        NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
                    }
                    NPC.velocity *= 0.98f;
                    if ((Timer - transitionTime) % dashTime < 25)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                            Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                            Main.dust[index].noLight = true;
                            Main.dust[index].noGravity = true;
                            Main.dust[index].velocity = -NPC.velocity / 2;
                        }
                    }
                    else
                    {
                        DefaultRotation(rotLerp: 0.22f);
                        Movement(Target.Center + Target.DirectionTo(NPC.Center) * 240, maxSpeed: 30, speedMultiplier: 0.18f);
                    }
                }
                else
                {
                    DefaultRotation(rotLerp: 0.22f);
                    Movement(Target.Center + Target.DirectionTo(NPC.Center) * 300, maxSpeed: 30, speedMultiplier: 0.32f);
                    if (Timer > endlagStart + endlag)
                    {
                        ServantAttackCounter--;
                        GoToState(States.HorizontalDashes);
                        return;
                    }
                }
            }
            Timer++;
        }
        public void HorizontalDashes()
        {
            int dashStart = 50;
            int dashDuration = 40;
            int dashTime = dashStart + dashDuration;
            int extraStartup = 15;
            int extraEndlag = 32;
            int finalDashTime = dashTime + extraStartup + extraEndlag;

            int distance = 500;
            if (AI3 == 0)
            {
                AI3 = Main.rand.Next(2, 5);
                NPC.netUpdate = true;
                NetSync(NPC);
            }
            int dashes = (int)AI3;
            if (Timer < dashTime * dashes)
            {
                int subTimer = (int)(Timer % dashTime);
                if (subTimer < dashStart)
                {
                    Vector2 pos = Target.Center;
                    Vector2 offset = Target.HorizontalDirectionTo(NPC.Center) * Vector2.UnitX * distance;
                    float speed = 2f;
                    Movement(pos + offset, maxSpeed: 32, speedMultiplier: speed);

                    DefaultRotation(rotLerp: 0.22f);
                }
                else if (subTimer == dashStart)
                {
                    NPC.velocity = Forward * 18;
                    NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched);

                    if (NPC.CountNPCS(NPCID.ServantofCthulhu) < 2 && FargoSoulsUtil.HostCheck)
                    {
                        int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCID.ServantofCthulhu);
                        if (n != Main.maxNPCs)
                        {
                            Main.npc[n].velocity = -NPC.DirectionTo(Target.Center).RotatedByRandom(MathHelper.PiOver2 * 0.8f) * 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                        }
                    }

                    if (WorldSavingSystem.MasochistModeReal)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -2; i <= 2; i++)
                            {
                                if (i == 0)
                                    continue;
                                Vector2 vel = (Forward * 3).RotatedBy(i * MathHelper.PiOver2 * 0.25f);
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.UnitX) * NPC.width / 1.6f, vel, ModContent.ProjectileType<BloodyTeeth>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0);
                            }
                        }
                    }
                }
                else if (subTimer <= dashStart + 25)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                        Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                        Main.dust[index].noLight = true;
                        Main.dust[index].noGravity = true;
                        Main.dust[index].velocity = -NPC.velocity / 2;
                    }
                }
                else
                {
                    DefaultRotation(rotLerp: 0.22f);
                }

                if (subTimer > dashTime - 5 && Math.Abs(FargoSoulsUtil.RotationDifference(NPC.velocity, NPC.DirectionTo(Target.Center))) < MathHelper.PiOver2)
                {
                    Timer--;
                    if (NPC.velocity.LengthSquared() < 35 * 35)
                        NPC.velocity *= 1.03f;
                }
            }
            else // final dash
            {
                int subTimer = (int)(Timer - (dashTime * dashes));
                if (subTimer < dashStart + extraStartup)
                {
                    Vector2 pos = Target.Center;
                    Vector2 offset = -Vector2.UnitY * distance;
                    float speed = 3f;
                    Movement(pos + offset, maxSpeed: 36, speedMultiplier: speed);
                    DefaultRotation(rotLerp: 0.3f);
                }
                else if (subTimer == dashStart + extraStartup)
                {
                    NPC.velocity = Forward * 18;
                    NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched);

                    for (int i = -1; i <= 1; i += 2)
                    {
                        int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCID.ServantofCthulhu);
                        if (n != Main.maxNPCs)
                        {
                            Main.npc[n].velocity = NPC.DirectionTo(Target.Center).RotatedBy(MathHelper.PiOver2 * 0.8f * i) * 5;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                        }
                    }

                    if (WorldSavingSystem.MasochistModeReal)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -2; i <= 2; i++)
                            {
                                if (i == 0)
                                    continue;
                                Vector2 vel = (Forward * 3).RotatedBy(i * MathHelper.PiOver2 * 0.25f);
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.UnitX) * NPC.width / 1.6f, vel, ModContent.ProjectileType<BloodyTeeth>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0);
                            }
                        }
                    }
                }
                else
                {
                    if (subTimer <= dashStart + extraStartup + 25)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                            Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                            Main.dust[index].noLight = true;
                            Main.dust[index].noGravity = true;
                            Main.dust[index].velocity = -NPC.velocity / 2;
                        }
                        NPC.velocity *= 0.99f;
                    }
                    else
                    {
                        DefaultRotation(rotLerp: 0.22f);
                        Movement(Target.Center + Target.DirectionTo(NPC.Center) * 360, maxSpeed: 30, speedMultiplier: 0.32f);

                    }
                }
                if (subTimer > finalDashTime - extraEndlag)
                    NPC.velocity *= 0.96f;
                if (subTimer > finalDashTime)
                {
                    ServantAttackCounter--;
                    GoToState(States.SpinScytheDashes);
                    return;
                }
            }
            Timer++;
        }
        public void ServantSpin()
        {
            if (AI3 == 0)
            {
                AI3 = Main.rand.NextBool() ? 1 : -1;
                NPC.netUpdate = true;
                NetSync(NPC);
            }
            Vector2 dir = Vector2.Lerp(Forward, NPC.velocity, LumUtils.Saturate(Timer / 120));
            DefaultRotation(dir, 0.2f);

            float spd = MathHelper.Lerp(0.5f, 12f, LumUtils.Saturate(Timer / 70));
            if (Timer == 70)
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            Vector2 pos = Target.Center;
            Vector2 offset = Target.DirectionTo(NPC.Center) * 450;
            offset = offset.RotatedBy(MathF.Tau * 0.05f * AI3);
            pos += offset;

            int maxTime = 60 * 3;
            int endTime = 60;
            int endStart = maxTime - endTime;
            if (Timer > endStart)
            {
                spd *= MathHelper.Lerp(1, 0, (Timer - endStart) / endTime);
            }
            if (spd > 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    int index = Dust.NewDust(NPC.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                    Main.dust[index].position += Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2);
                    Main.dust[index].noLight = true;
                    Main.dust[index].noGravity = true;
                    Main.dust[index].velocity = -NPC.velocity / 2;
                }
            }
            if (Timer < maxTime)
            {
                Movement(pos, maxSpeed: 32, speedMultiplier: spd);

                int freq = WorldSavingSystem.MasochistModeReal ? 24 : 32;
                if (Timer % freq == freq - 3)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCID.ServantofCthulhu);
                        if (n != Main.maxNPCs)
                        {
                            Main.npc[n].velocity = -NPC.DirectionTo(Target.Center).RotatedByRandom(MathHelper.PiOver2 * 0.8f) * 3;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                        }
                    }
                }
            }
            else
            {
                ServantAttackCounter = Main.rand.Next(2, 5);
                GoToState(States.HorizontalDashes);
                return;
            }

            Timer++;
        }
        public void ZigZag()
        {

            int prepTime = 45;
            int startupTime = 90;
            int dashTime = 20;
            int dashes = 4;
            int endTime = 40;
            NPC npc = NPC;

            if (Timer <= prepTime + startupTime - 20)
            {
                targetCenter = Target.Center;
            }
            if (Timer == prepTime + startupTime - 20)
            {
                if (npc.HasValidTarget) //1.6.1 change: telegraph with spectral EoC clone
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<SpectralEoC>(), 0, 0, Main.myPlayer, Timer + 20, npc.target);
            }
            Timer++;
            if (Timer < prepTime + startupTime) // positioning
            {
                DefaultRotation(direction: NPC.DirectionTo(targetCenter - Vector2.UnitY * 180f), rotLerp: 0.22f);

                Vector2 startPos = targetCenter - NPC.HorizontalDirectionTo(targetCenter) * Vector2.UnitX * 400 - Vector2.UnitY * 400;
                float speed = 2f;
                Movement(startPos, maxSpeed: 32, speedMultiplier: speed);

                if (Timer >= prepTime)
                {
                    int freq = 24;
                    if (Timer % freq == 0 && Timer < prepTime + startupTime - freq)
                    {
                        float spitNumber = Timer / freq - 3;
                        SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                        NPC.velocity -= Forward * 6;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            float rand = 0.5f - Main.rand.NextFloat(1f);
                            float amt = 5 + spitNumber * 1.7f;
                            float spd = 7f - spitNumber * 1.4f;
                            for (float i = -amt / 2; i < amt / 2; i++)
                            {
                                float maxI = amt / 2;
                                float ix = i + rand * 0.3f;
                                float outI = Math.Abs(ix) / maxI;
                                Vector2 vel = (Forward * spd * MathHelper.Lerp(1.2f, 0.8f, outI)).RotatedBy(MathHelper.PiOver2 * 0.155f * ix);
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.UnitX) * NPC.width / 1.6f, vel, ModContent.ProjectileType<BloodyTeeth>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0);
                            }
                        }

                        for (int i = 0; i < 32; i++)
                        {
                            Vector2 vel = Forward.RotatedByRandom(MathHelper.PiOver2 * 0.4f) * Main.rand.NextFloat(3, 24);
                            int index = Dust.NewDust(NPC.Center + vel.SafeNormalize(Vector2.UnitX) * NPC.width / 1.6f, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
                            Main.dust[index].noLight = true;
                            Main.dust[index].noGravity = true;
                            Main.dust[index].velocity = vel;
                        }
                    }
                }
            }
            else if (Timer < prepTime + startupTime + dashTime * dashes - 8) // dashes
            {
                NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
                float dashTimer = Timer - prepTime - startupTime;
                int dash = (int)(dashTimer / dashTime);
                dashTimer %= dashTime;
                if (dashTimer == 0)
                {
                    int dashDirY = dash % 2 == 0 ? 1 : -1;
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched, targetCenter);

                    const float xSpeed = 18f;
                    const float ySpeed = 40f;

                    if (dash == 0) //only set this on the first dash of each set
                    {
                        npc.velocity.X = npc.Center.X < targetCenter.X ? xSpeed : -xSpeed;
                    }

                    npc.velocity.Y = dash % 2 == 0 ? ySpeed : -ySpeed; //alternate this every dash
                }
            }
            else
            {
                DefaultRotation(rotLerp: 0.22f);
                Movement(Target.Center + Target.DirectionTo(NPC.Center) * 400, speedMultiplier: 1.4f);

                if (Timer >= prepTime + startupTime + dashTime * dashes + endTime)
                {
                    FinalPhaseAttackCounter++;
                    if (FinalPhaseAttackCounter >= 3)
                    {
                        GoToState(States.SpinScytheDashes, true);
                        FinalPhaseAttackCounter = 0;
                    }
                    else
                        GoToState(States.ZigZag);
                    return;
                }
            }
            if (npc.netUpdate)
            {
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                    NetSync(npc);
                }
                npc.netUpdate = false;
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<BerserkedBuff>(), 120);
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
            LoadBossHeadSprite(recolor, 0);
            LoadBossHeadSprite(recolor, 1);
            LoadGoreRange(recolor, 6, 10);
        }
    }
    /*
    public class Servants : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.ServantofCthulhu);

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            base.OnSpawn(npc, source);
            npc.life = npc.lifeMax = 6;
        }
    }
    */
}
