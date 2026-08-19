using Daybreak.Common.Mathematics;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.Champions.Shadow;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Skeletron;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class SkeletronHead : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SkeletronHead);

        public int ReticleTarget;
        public int BabyGuardianTimer;
        public bool DGDaytime;
        public int DGSpeedRampup;
        public int MasoArmsTimer;

        public int Phase = 1;

        public bool DroppedSummon;
        public bool SpawnedArms;
        public bool HasSaidEndure;
        public bool FirstCycle;

        bool Skipped = false;

        public int SpawnGrace;
        public Vector2 VelocityOverride;
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            if (npc.damage < 34)
                npc.damage = 34;
            npc.lifeMax = (int)(npc.lifeMax * 0.85f);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(ReticleTarget);
            binaryWriter.Write(BabyGuardianTimer);
            binaryWriter.Write(DGSpeedRampup);
            binaryWriter.Write(Phase);
            binaryWriter.Write(SpawnGrace);

            // p1
            binaryWriter.Write(P1State);
            binaryWriter.Write(P1Timer);
            binaryWriter.Write(P1Variable);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            ReticleTarget = binaryReader.ReadInt32();
            BabyGuardianTimer = binaryReader.ReadInt32();
            DGSpeedRampup = binaryReader.ReadInt32();
            Phase = binaryReader.ReadInt32();
            SpawnGrace = binaryReader.ReadInt32();

            // p1
            P1State = binaryReader.ReadInt32();
            P1Timer = binaryReader.ReadInt32();
            P1Variable = binaryReader.ReadSingle();
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            SpawnGrace = 60 * 4;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => SpawnGrace > 0 ? false : base.CanHitPlayer(npc, target, ref cooldownSlot);
        static int BabyGuardianTimerRefresh(NPC npc)
        {
            return WorldSavingSystem.MasochistModeReal ? 100 : 70;
        }


        void GrowHands(NPC npc, bool secondSet = false)
        {
            for (int i = -1; i < 2; i += 2) //two hands: one -1 and one 1
            {
                int n = FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center, NPCID.SkeletronHand, npc.whoAmI, i, npc.whoAmI, 0f, 0f, npc.target);
                NPC hand = Main.npc[n];
                if (secondSet && n != Main.maxNPCs)
                {
                    hand.GetGlobalNPC<SkeletronHand>().secondSet = true;
                }
                if (npc.ai[1] == 1f || npc.ai[1] == 2f) //spinning or DG mode
                {

                    //make them go to minimum clap distance
                    hand.localAI[2] = hand.width + npc.width;
                    hand.GetGlobalNPC<SkeletronHand>().AttackTimer = SkeletronHand.GuardianTime + SkeletronHand.GuardianDelay;
                }
            }

            FargoSoulsUtil.PrintLocalization($"Mods.{Mod.Name}.NPCs.EMode.RegrowArms", new Color(175, 75, 255), npc.FullName);
        }

        public override bool SafePreAI(NPC npc)
        {
            NPC = npc;
            bool result = base.SafePreAI(npc);
            float lifeRatio = npc.GetLifePercent();
            bool noArms = !NPC.AnyNPCs(NPCID.SkeletronHand);
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Lighting.AddLight(npc.Center, recolor ? TorchID.Red : TorchID.White);

            EModeGlobalNPC.skeleBoss = npc.whoAmI;

            if (SpawnGrace > 0)
                SpawnGrace--;

            if (ArmDR(npc))
            {
                npc.HitSound = SoundID.NPCHit4;
                npc.chaseable = false;
            }
            else
            {
                npc.HitSound = SoundID.NPCHit2;
                npc.chaseable = true;
            }
            if (lifeRatio < .75 && Phase < 3)
            {
                if (!noArms) //don't go below if first arms are still alive
                {
                    npc.life = (int)Math.Round(npc.lifeMax * 0.75f) + 10;
                }
            }
            if (Phase < 3 && npc.ai[1] == 0f)
            {
                int telegraphTime = 60;
                if (npc.ai[2] < 800 && npc.ai[2] >= 800 - telegraphTime) //telegraph spin
                {
                    npc.velocity *= 0.84f;
                    if (Math.Abs(npc.Center.X - Target.Center.X) < 400)
                        npc.velocity.X -= npc.HorizontalDirectionTo(Target.Center) * 0.7f;
                    npc.rotation += npc.HorizontalDirectionTo(Target.Center) * MathF.Pow(Utils.GetLerpValue(800 - telegraphTime, 800, npc.ai[2], true), 1) * MathF.Tau / 20f;
                    npc.ai[2]++;
                    result = false;
                }
                /*
                if (npc.ai[2] == 800 - 90)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<TargetingReticle>(), 0, 0f, Main.myPlayer, npc.whoAmI, npc.type);
                }
                */
                if (npc.ai[2] < 800 - 5)
                {
                    ReticleTarget = npc.target;
                }
            }

            EModeUtils.DropSummon(npc, "SuspiciousSkull", NPC.downedBoss3, ref DroppedSummon);
            if (Phase == 1 && SpawnGrace <= 0 && noArms) // enter phase 2
            {
                Phase = 2;
                P1State = 0;
                P1Timer = 0;
                P1Variable = 0;
                NPC.netUpdate = true;
            }
            else if (Phase == 2 && lifeRatio < 0.5) // enter phase 3
            {
                Phase = 3;
                // enter grow arms state
                P1State = (int)State.RegrowArms;
                VelocityOverride = Vector2.Zero;
                P1Timer = 0;
                P1Variable = 0;
                NPC.netUpdate = true;
            }

            if (Phase == 4 || Main.IsItDay()) // dg phase
            {
                noArms = true;
            }

            if (Phase > 1)
            {
                var metaball = ModContent.GetInstance<SkeletronMetaball>();
                Vector2 metaPos = NPC.Center + Main.rand.NextVector2Circular(NPC.width / 3f, NPC.width / 3f);
                metaball.CreateParticle(metaPos, Main.rand.NextVector2Circular(1f, 1f) + NPC.velocity * 0.65f, NPC.width * 0.65f);
            }

            if (!noArms || Phase == 3) // phase 1 and 3
            {
                return ArmsPhaseAI();
            }


            if (npc.ai[1] == 1f || npc.ai[1] == 2f) //spinning or DG mode
            {
                //only runs once per spin
                if (ReticleTarget > -1 && ReticleTarget < Main.maxPlayers)
                {
                    //ensure consistency
                    int threshold = BabyGuardianTimerRefresh(npc);
                    if (BabyGuardianTimer > threshold)
                        BabyGuardianTimer = threshold;

                    //force targeted player back to the one i telegraphed with reticle (otherwise, may target another player when spin starts)
                    npc.target = ReticleTarget;
                    ReticleTarget = -1;

                    npc.netUpdate = true;
                    NetSync(npc);

                    if (!npc.HasValidTarget)
                        npc.TargetClosest(false);

                    if (npc.ai[1] == 1)
                    {
                        FirstCycle = true;
                        CrossGuardianAttack(npc);
                    }
                }

                if (P1State == 1)
                {
                    P1Timer++;
                    float dashStart = 55;
                    float dashWindup = 30;
                    float dashTime = 35;
                    float dashEndlag = 10;

                    float totalDashTime = dashStart + dashWindup + dashTime + dashEndlag;

                    float timer = P1Timer % totalDashTime;

                    if (timer < dashStart)
                    {
                        VelocityOverride = Vector2.Zero;
                    }
                    else if (timer == dashStart)
                    {
                        SoundEngine.PlaySound(SoundID.ForceRoarPitched, npc.Center);
                        VelocityOverride = npc.velocity;
                    }
                    else if (timer <= dashStart + dashWindup)
                    {
                        VelocityOverride *= 0.96f;
                    }
                    else if (timer <= dashStart + dashWindup + dashTime)
                    {
                        VelocityOverride += npc.DirectionTo(Target.Center) * 1.25f;

                        int freq = 10;
                        if (timer % freq == 0)
                        {
                            float speed = Main.rand.NextFloat(4f, 9f);
                            Vector2 velocity = speed * npc.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.PiOver2 * 0.4f);
                            float ai1 = speed / 60f;
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velocity, ModContent.ProjectileType<SkeletronGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer, 0f, ai1, ai2: npc.target);
                        }
                    }
                    else
                    {
                        float timer2 = timer - (dashStart + dashWindup + dashTime);
                        float lerp = MathHelper.Clamp(timer2 / dashEndlag, 0, 1);
                        VelocityOverride = Vector2.Lerp(VelocityOverride, npc.DirectionTo(Target.Center) * 6.5f, 0.06f);
                        if (lerp >= 1)
                            VelocityOverride = Vector2.Zero;
                    }

                }

                if (npc.ai[1] == 1f && --BabyGuardianTimer < 0)
                {
                    BabyGuardianTimer = BabyGuardianTimerRefresh(npc);
                    if (P1State == 0 && npc.ai[2] < 350) // skip the last one for fairer transition
                    {

                        SoundEngine.PlaySound(SoundID.ForceRoarPitched, npc.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            SprayHomingBabies(npc);

                            //if (WorldSavingSystem.MasochistModeReal && !NPC.AnyNPCs(NPCID.SkeletronHand) && !FirstCycle) //skip the first cycle so you never get fucked by Double Cross Guardian Attack
                            //    DungeonGuardianAttack(npc);
                        }
                    }

                    FirstCycle = false;
                }
            }
            else
            {
                VelocityOverride = Vector2.Zero;
                if (npc.ai[2] == 0)
                {
                    //compensate for not changing targets when beginning spin
                    npc.TargetClosest(false);

                    //prevent skeletron from firing his stupid tick 1 no telegraph skull right after finishing spin
                    //if (!WorldSavingSystem.MasochistModeReal)
                    npc.ai[2] = 1;

                    // flip attack
                    if (SpawnGrace <= 0)
                    {
                        if (P1State == 0)
                            P1State = 1;
                        else
                            P1State = 0;
                        P1Timer = 0;
                    }
                    npc.netUpdate = true;
                }

                if (SpawnGrace <= 0) //phase 2 (spawn grace check prevents spawning first frame)
                {
                    if (--BabyGuardianTimer < 0)
                    {
                        BabyGuardianTimer = BabyGuardianTimerRefresh(npc);
                        if (!WorldSavingSystem.MasochistModeReal)
                            BabyGuardianTimer += 60;

                        if (!Skipped)
                        {
                            Skipped = true;
                        }
                        else
                        {
                            SoundEngine.PlaySound(SoundID.ForceRoarPitched, npc.Center);

                            BigHeartFan(npc);
                        }
                    }
                }
            }

            if (npc.ai[1] == 2f)
            {
                npc.defense = 9999;
                npc.damage = npc.defDamage * 15;

                if (!Main.IsItDay() && !WorldSavingSystem.MasochistModeReal)
                {
                    if (++DGSpeedRampup < 120)
                    {
                        npc.position -= npc.velocity * (120 - DGSpeedRampup) / 120;
                    }
                }

                if (Main.IsItDay())
                {
                    //npc.Transform(NPCID.DungeonGuardian);
                    DGDaytime = true;
                }
                
                if (DGDaytime)
                {
                    npc.position += npc.velocity * DGSpeedRampup / 120;
                    if (DGSpeedRampup < 120)
                        DGSpeedRampup++;
                }
                
            }

            if (BabyGuardianTimer <= 28 && BabyGuardianTimer != 0)
                frameCounter++;
            else
            {
                currentFrame = 0;
                frameCounter = 0;
            }

            return result;
        }
        public override void SafePostAI(NPC npc)
        {
            if (!ArmDR(npc) && npc.ai[1] != 2f)
            {
                npc.defense = 10; //no giga defense during p2 hands
            }
            if (VelocityOverride != Vector2.Zero)
                npc.velocity = VelocityOverride;
            base.SafePostAI(npc);
        }
        void CrossGuardianAttack(NPC npc)
        {
            if (!WorldSavingSystem.MasochistModeReal)
            {
                for (int i = 0; i < Main.maxProjectiles; i++) //also clear leftover babies
                {
                    if (Main.projectile[i].active && Main.projectile[i].hostile && Main.projectile[i].type == ModContent.ProjectileType<SkeletronGuardian2>())
                        Main.projectile[i].Kill();
                }
            }

            if (WorldSavingSystem.MasochistModeReal && FargoSoulsUtil.HostCheck)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = -2; j <= 2; j++)
                    {
                        Vector2 spawnPos = new(1200, 80 * j);
                        Vector2 vel = -8 * Vector2.UnitX;
                        spawnPos = Main.player[npc.target].Center + spawnPos.RotatedBy(Math.PI / 2 * (i + 0.5));
                        vel = vel.RotatedBy(Math.PI / 2 * (i + 0.5));
                        int p = Projectile.NewProjectile(npc.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<ShadowGuardian>(),
                            FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                        if (p != Main.maxProjectiles)
                            Main.projectile[p].timeLeft = 1200 / 8 + 1;
                    }
                }
            }
        }

        void SprayHomingBabies(NPC npc)
        {
            float lerper = WorldSavingSystem.MasochistModeReal ? 0.5f : 0.25f;

            if (Phase == 3)
                lerper = WorldSavingSystem.MasochistModeReal ? 0.25f : 0.15f;

            if (!npc.HasPlayerTarget)
                return;
            const int max = 18;
            float modifier = lerper;
            modifier *= 4f / 3f; //scaling maxes at 25% life
            if (modifier > 1f) //cap it, or force it to cap in maso
                modifier = 1f;
            int actualNumberToSpawn = (int)(max * modifier);
            for (int i = 0; i < actualNumberToSpawn; i++)
            {
                float speed = Main.rand.NextFloat(3f, 9f);
                Vector2 velocity = speed * npc.DirectionFrom(Main.player[npc.target].Center).RotatedBy(Math.PI * (Main.rand.NextDouble() - 0.5));
                float ai1 = speed / (60f + Main.rand.NextFloat(actualNumberToSpawn * 2));
                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velocity, ModContent.ProjectileType<SkeletronGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer, 0f, ai1, ai2: npc.target);
            }
        }

        void BigHeartFan(NPC npc)
        {

            float lerper = WorldSavingSystem.MasochistModeReal ? 0.8f : 0.6f;
            if (Phase == 3)
                lerper = WorldSavingSystem.MasochistModeReal ? 0.6f : 0.4f;


            for (int j = -1; j <= 1; j++) //to both sides
            {
                if (j == 0)
                    continue;

                const int gap = 40;
                const int max = 14;
                float modifier = lerper;
                modifier *= 4f / 3f; //scaling maxes at 25% life
                if (modifier > 1f || WorldSavingSystem.MasochistModeReal) //cap it, or force it to cap in emode
                    modifier = 1f;
                int actualNumberToSpawn = (int)(max * modifier);
                Vector2 baseVel = npc.SafeDirectionTo(Main.player[npc.target].Center).RotatedBy(MathHelper.ToRadians(gap) * j);
                for (int k = 0; k < actualNumberToSpawn; k++) //a fan of skulls
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        float velModifier = 1f + 9f * k / max;
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velModifier * baseVel.RotatedBy(MathHelper.ToRadians(10) * j * k),
                            ModContent.ProjectileType<SkeletronGuardian2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer);
                    }
                }
            }

            if (FargoSoulsUtil.HostCheck) //one more shot straight behind skeletron
            {
                float velModifier = 10f;
                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velModifier * npc.DirectionFrom(Main.player[npc.target].Center),
                    ModContent.ProjectileType<SkeletronGuardian2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer);
            }
        }

        void DungeonGuardianAttack(NPC npc)
        {
            switch (Main.rand.Next(4))
            {
                case 0: //walls of guardians
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = -2; j <= 2; j++)
                        {
                            Vector2 spawnPos = new(1200, 80 * j);
                            Vector2 vel = -8 * Vector2.UnitX;
                            spawnPos = Main.player[npc.target].Center + spawnPos.RotatedBy(Math.PI / 2 * i);
                            vel = vel.RotatedBy(Math.PI / 2 * i);
                            Projectile.NewProjectile(npc.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<ShadowGuardian>(),
                                FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                        }
                    }
                    break;

                case 1: //ring of babies
                    {
                        const int max = 16;
                        Vector2 baseOffset = npc.SafeDirectionTo(Main.player[npc.target].Center);
                        for (int i = 0; i < max; i++)
                        {
                            int p = Projectile.NewProjectile(npc.GetSource_FromThis(), Main.player[npc.target].Center + 1000 * baseOffset.RotatedBy(2 * Math.PI / max * i),
                                -8f * baseOffset.RotatedBy(2 * Math.PI / max * i), ModContent.ProjectileType<DeviGuardian>(),
                                FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                            if (p != Main.maxProjectiles)
                            {
                                Main.projectile[p].light = 1;
                            }
                        }
                    }
                    break;

                case 2: //homing skulls
                    {
                        Vector2 speed = Main.player[npc.target].Center - npc.Center;
                        speed.X += Main.rand.Next(-20, 21);
                        speed.Y += Main.rand.Next(-20, 21);
                        speed.Normalize();
                        speed *= 3f;
                        for (int i = 0; i < 6; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, speed.RotatedBy(Math.PI / 3 * i),
                                ProjectileID.Skull, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0, Main.myPlayer, -1f, 0);
                        }
                    }
                    break;

                case 3:
                    CrossGuardianAttack(npc);
                    break;

                default:
                    SprayHomingBabies(npc);
                    break;
            }
        }

        static bool ArmDR(NPC npc) => npc.GetGlobalNPC<SkeletronHead>().Phase == 1 && Main.npc.Any(n => n.active && n.type == NPCID.SkeletronHand && n.ai[1] == npc.whoAmI);
        static float GetDR(NPC npc)
        {
            if (ArmDR(npc))
            {
                float percent = npc.GetLifePercent();
                return !npc.GetGlobalNPC<SkeletronHead>().SpawnedArms ? Math.Max(percent - 0.5f, 0) : percent;
            }
            return 1;
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= GetDR(npc);
        }
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen >= 0)
                return;
            float markiplier = GetDR(npc);
            npc.lifeRegen = (int)(npc.lifeRegen * markiplier);
            damage = (int)(damage * markiplier);
        }

        public override bool CheckDead(NPC npc)
        {
            if (npc.ai[1] != 2f && WorldSavingSystem.MasochistModeReal)
            {
                SoundEngine.PlaySound(SoundID.Roar, npc.Center);

                npc.life = npc.lifeMax / 176;
                if (npc.life < 50)
                    npc.life = 50;

                if (WorldSavingSystem.SwarmActive && npc.life > 333)
                    npc.life = 333;

                npc.defense = 9999;
                npc.damage = npc.defDamage * 15;

                npc.ai[1] = 2f;
                npc.netUpdate = true;
                NetSync(npc);

                if (!HasSaidEndure)
                {
                    HasSaidEndure = true;
                    FargoSoulsUtil.PrintLocalization($"Mods.{Mod.Name}.NPCs.EMode.GuardianForm", new Color(175, 75, 255), npc.FullName);
                }

                Phase = 4;
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void ModifyHoverBoundingBox(NPC npc, ref Rectangle boundingBox)
        {
            boundingBox = new((int)npc.position.X, (int)npc.position.Y - 18, 114, 132);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            //target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
            target.AddBuff(ModContent.BuffType<BoneFractureBuff>(), 300);
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
            LoadBossHeadSprite(recolor, 19);
            LoadGoreRange(recolor, 54, 57);
            LoadProjectile(recolor, ProjectileID.Skull);

            LoadSpecial(recolor, ref TextureAssets.BoneArm, ref FargowiltasSouls.TextureBuffer.BoneArm, "Arm_Bone");

            // Chippy Skeletron assets
            // Do not load these until 1.4.5 or bad things will happen!! probably
            //LoadGoreRange(recolor, 1399, 1402);
            //LoadSpecial(recolor, ref TextureAssets.BoneArm3, ref FargowiltasSouls.TextureBuffer.BoneArm3, "Arm_Bone_3"); 
        }

        public int frameCounter;
        public int currentFrame = 0;

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool recolor = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            bool chippyMode = false;
            if (!recolor)
                return true;

            Texture2D texture = TextureAssets.Npc[npc.type].Value;
            Texture2D glow = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/EModeResprites/NPC_{NPCID.SkeletronHead}_Glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            int maxFrame = 7;
            Rectangle rect = new(0, 132 * (currentFrame + (chippyMode ? 7 : 0)), 114, 132);

            if (frameCounter > 4)
            {
                frameCounter = 0;
                currentFrame++;
                if (currentFrame >= maxFrame)
                    currentFrame = maxFrame - 1;
            }

            spriteBatch.Draw(texture, npc.Center - screenPos, new Rectangle?(rect), drawColor, npc.rotation, rect.Size() / 2f, npc.scale, SpriteEffects.None, 1);
            spriteBatch.Draw(glow, npc.Center - screenPos, new Rectangle?(rect), Color.White, npc.rotation, rect.Size() / 2f, npc.scale, SpriteEffects.None, 1);
            return false;
        }


        // ARMS PHASE
        public enum State
        {
            NormalSlaps,
            Clap,
            WindupPunches,
            SlamDown,
            RegrowArms,
        }
        public int P1State;
        public int P1Timer;
        public float P1Variable;
        public NPC NPC;
        public List<int> AvailableStates = [];
        public Player Target => Main.player[NPC.target];
        public bool ArmsPhaseAI()
        {

            if (!NPC.target.IsWithinBounds(Main.maxPlayers) || Main.player[NPC.target] is not Player p1 || !p1.active || p1.dead || Vector2.Distance(NPC.Center, p1.Center) > 5000f)
            {
                NPC.TargetClosest();
                Player p = Main.player[NPC.target];
                if (!p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 5000f)
                {
                    NPC.noTileCollide = true;
                    if (NPC.timeLeft > 30)
                        NPC.timeLeft = 30;
                    NPC.velocity.Y += 1f;
                    return false;
                }
            }
            switch ((State)P1State)
            {
                case State.NormalSlaps:
                    return NormalSlaps();
                case State.Clap:
                    return Clap();
                case State.WindupPunches:
                    return WindupPunches();
                case State.SlamDown:
                    return SlamDown();
                case State.RegrowArms:
                    return RegrowArms();
            }
            return true;
        }
        public bool NormalSlaps()
        {
            int attackDuration = (int)((60 * 7 + 140) * (WorldSavingSystem.MasochistModeReal ? 1f : 1.12f));
            P1Timer++;
            // no dg mode
            NPC.ai[2] = 0;

            var idealPos = Target.Center + Vector2.Lerp(Vector2.UnitX * Target.HorizontalDirectionTo(NPC.Center) - Vector2.UnitY, Target.DirectionTo(NPC.Center), 0.75f).SafeNormalize(Vector2.UnitX) * 350;
            NPC.velocity = Vector2.Lerp(NPC.velocity, FargoSoulsUtil.SmartAccel(NPC.Center, idealPos, NPC.velocity, 0.5f, 0.5f), 0.5f);

            if (Phase == 3 && P1Timer % 240 == 180)
            {
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                BigHeartFan(NPC);
            }

            if (P1Timer >= attackDuration)
            {
                P1Reset();
            }
            NPC.rotation = NPC.velocity.X / 15f;
            return false;
        }

        public bool Clap()
        {
            // hover at constant distance to player
            // meanwhile, arms do clap
            // after small duration, stop moving
            float hoverTime = 80;
            float totalTime = hoverTime + 50;
            P1Timer++;
            if (P1Timer < hoverTime)
            {
                if (Phase == 3 && P1Timer == hoverTime / 2)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                        SprayHomingBabies(NPC);
                }
                var idealPos = Target.Center + Target.DirectionTo(NPC.Center) * 400; // tweak number
                float speed = 1f;
                Movement(idealPos, maxSpeed: 40, speedMultiplier: speed);

            }
            else
            {
                NPC.velocity *= 0.8f;
            }
            if (P1Timer >= totalTime)
                P1Reset();
            NPC.rotation = NPC.velocity.X / 15f;
            return false;
        }
        public bool WindupPunches()
        {
            // hover to player's side
            // arms individually wind up big side punches which release projs
            var totalTime = 60 * 6 + 50;
            P1Timer++;

            if (Phase == 3 && P1Timer % 240 == 180)
            {
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                BigHeartFan(NPC);
            }

            var idealPos = Target.Center + Vector2.UnitX * Target.HorizontalDirectionTo(NPC.Center) * 400;
            Vector2 newVel = NPC.velocity;
            newVel.X = MathHelper.Lerp(newVel.X, (idealPos.X - NPC.Center.X) * 0.08f, 0.08f);
            float yDiff = idealPos.Y - NPC.Center.Y;
            newVel.Y += Math.Sign(yDiff) * 0.3f;
            newVel.Y = MathHelper.Clamp(newVel.Y, -5, 5);
            NPC.velocity = Vector2.Lerp(NPC.velocity, newVel, 0.5f);
            /*
            float speed = 0.4f;
            Movement(idealPos, maxSpeed: 30, speedMultiplier: speed);
            */
            if (P1Timer >= totalTime)
            {
                P1Reset();
            }
            NPC.rotation = NPC.velocity.X / 15f;
            return false;
        }

        public bool SlamDown()
        {
            // hover over player then slam down
            float prepTime = 120;
            float waitTime = 40;
            float endlagTime = 100;


            P1Timer++;
            if (P1Timer < prepTime)
            {
                if (Phase == 3 && P1Timer == 60)
                {
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                        SprayHomingBabies(NPC);
                }



                if (P1Timer > prepTime - 10)
                {
                    NPC.velocity = Vector2.Lerp(NPC.velocity, Vector2.UnitY * 8, (P1Timer - (prepTime - 10)) / 10);
                }
                else if (P1Timer > prepTime - waitTime)
                {
                    NPC.velocity = Vector2.Lerp(NPC.velocity, Vector2.Zero, 0.12f);
                }
                else
                {
                    float offsetDist = 350;
                    var upRot = -Vector2.UnitY;
                    var myRot = Target.DirectionTo(NPC.Center);
                    var idealPos = Vector2.UnitY * Target.Center.Y + Vector2.UnitX * (Target.Center.X + Target.velocity.X * 6.2f) + Vector2.Lerp(myRot, upRot, 0.25f).SafeNormalize(Vector2.Zero) * offsetDist;
                    float speed = 3f;
                    Movement(idealPos, maxSpeed: 40, speedMultiplier: speed);


                    if (FargoSoulsUtil.RotationDifference(NPC.DirectionTo(Target.Center), Vector2.UnitY) > MathHelper.PiOver2 * 0.4f && P1Timer > prepTime - waitTime - 5)
                        P1Timer--;
                }
            }
            if (P1Timer == prepTime)
            {
                NPC.velocity = Vector2.UnitY * 8;
            }
            if (P1Timer > prepTime)
            {
                NPC.velocity *= 0.935f;
                if (P1Timer > prepTime + endlagTime)
                    P1Reset();
            }

            NPC.rotation = NPC.velocity.X / 15f;
            return false;
        }

        public bool RegrowArms()
        {
            // 
            float slowdownTime = 40;
            float idleTime = 90;
            float endlagTime = 40;

            float offsetDist = 350;
            var idealPos = Target.Center + Target.DirectionTo(NPC.Center) * offsetDist;
            float speed = 1.25f;
            Movement(idealPos, maxSpeed: 22, speedMultiplier: speed);

            P1Timer++;
            if (P1Timer < slowdownTime)
            {
                NPC.velocity *= 0.94f;
            }
            if (P1Timer < idleTime)
            {


            }
            else if (P1Timer == idleTime)
            {
                GrowHands(NPC, secondSet: false);
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                ScreenShakeSystem.StartShake(8, shakeStrengthDissipationIncrement: 10f / 30);

                for (int i = 0; i < 30; i++)
                {
                    var metaball = ModContent.GetInstance<SkeletronMetaball>();
                    Vector2 metaPos = NPC.Center + Main.rand.NextVector2Circular(NPC.width / 3f, NPC.width / 3f);
                    metaball.CreateParticle(metaPos, Main.rand.NextVector2Circular(20f, 20f) + NPC.velocity * 0.65f, NPC.width * 0.65f);
                }
            }
            else if (P1Timer < idleTime + endlagTime)
            {

            }
            else
            {
                P1Reset();
            }

            NPC.rotation = NPC.velocity.X / 15f;
            return false;
        }

        // help methods
        public void P1Reset()
        {
            // choose new attack
            P1Timer = 0;
            if (FargoSoulsUtil.HostCheck)
            {
                if (AvailableStates.Count == 0)
                {
                    List<int> states = [
                        (int)State.NormalSlaps,
                        (int)State.Clap,
                        (int)State.WindupPunches,
                        (int)State.SlamDown
                        ];
                    AvailableStates.AddRange(states);
                }
                AvailableStates.Remove(P1State);
                P1State = Main.rand.NextFromCollection(AvailableStates);
                AvailableStates.Remove(P1State);
            }
            NPC.netUpdate = true;
        }

        public void Movement(Vector2 target, float maxSpeed = 20f, float speedMultiplier = 1f)
        {
            float accel = 0.4f * speedMultiplier;
            float decel = 0.7f * speedMultiplier;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed * speedMultiplier);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }
    }

    public class SkeletronHand : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SkeletronHand);

        public int AttackTimer;
        public int AI_Timer;
        public Vector2 storedVel; //needed because vanilla ai fucks with velocity and we want to override it entirely
        public int collisionCooldown = 60;
        public bool secondSet = false;
        public bool HitPlayer = true;

        public int HeadState;
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            if (npc.damage < 30)
                npc.damage = 30;
            npc.lifeMax = (int)(npc.lifeMax * 1.75f);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
            binaryWriter.Write(AI_Timer);
            binaryWriter.Write(collisionCooldown);
            binaryWriter.Write(npc.localAI[0]);
            binaryWriter.Write(npc.localAI[1]);
            binaryWriter.Write(npc.localAI[2]);
            binaryWriter.Write(npc.localAI[3]);
            binaryWriter.WriteVector2(storedVel);
            binaryWriter.Write(secondSet);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
            AI_Timer = binaryReader.ReadInt32();
            collisionCooldown = binaryReader.ReadInt32();
            npc.localAI[0] = binaryReader.ReadSingle();
            npc.localAI[1] = binaryReader.ReadSingle();
            npc.localAI[2] = binaryReader.ReadSingle();
            npc.localAI[3] = binaryReader.ReadSingle();
            storedVel = binaryReader.ReadVector2();
            secondSet = binaryReader.ReadBoolean();
        }
        //arm ai notes: ai3 is attack timer, when 300 the arm attacks and it stays at 300
        public const int GuardianTime = 65;
        public const int GuardianDelay = 150;

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            NPC head = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.SkeletronHead);
            if (head == null)
                return result;

            if (npc.timeLeft < 60) //never despawn normally
                npc.timeLeft = 60;

            //vanilla ai sometimes throws hand too far away and self despawns
            //if too far, tp back and reset ai
            if (npc.Distance(head.Center) > 1600)
            {
                npc.Center = head.Center;
                npc.ai[2] = 0;
                npc.ai[3] = 0;
                npc.localAI[0] = 0;
                npc.localAI[1] = 0;
                npc.localAI[2] = 0;
                npc.localAI[3] = 0;
                npc.netUpdate = true;
            }

            return result;
        }
        public override void SafePostAI(NPC npc)
        {

            NPC head = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.SkeletronHead);
            if (head == null || head.ai[1] == 2) // dead or dungeon guardian
                return;
            var headAI = head.GetGlobalNPC<SkeletronHead>();
            Player player = Main.player[head.target];
            if (player == null || !player.active || player.dead)
                return;

            npc.ai[3] = 0; //no vanilla attacking

            if (headAI.Phase >= 3)
            {
                npc.dontTakeDamage = true;
                if (headAI.Phase == 4)
                    npc.active = false;
            }


            ref float handSide = ref npc.ai[0];

            NPC otherHand = Main.npc.First(n => n.type == npc.type && n.ai[0] != npc.ai[0] && npc.ai[1] == n.ai[1]);
            if (otherHand == null || !otherHand.active || otherHand.type != npc.type)
            {
                npc.realLife = -1;
                npc.StrikeInstantKill();
                return;
            }

            if (handSide != 1 && npc.realLife < 0)
                npc.realLife = otherHand.whoAmI;


            int restDistance = (head.width / 2) + (npc.width / 2) + 30;
            int rotwaveTime = WorldSavingSystem.MasochistModeReal ? 84 : 94;
            const int extraDistMult = 50;

            float restrot = (float)Math.Sin(handSide * ((float)AI_Timer / rotwaveTime) * MathHelper.Pi) * MathHelper.Pi / 3;
            if (secondSet)
            {
                restrot += handSide * MathHelper.PiOver2;
            }
            Vector2 restPos = head.Center - (Vector2.UnitX * (restDistance + extraDistMult * Math.Abs(restrot)) * handSide).RotatedBy(restrot);

            if (HeadState != headAI.P1State)
            {
                AI_Timer = 0;
                npc.localAI[1] = 0;
                npc.netUpdate = true;
            }
            HeadState = headAI.P1State;

            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Lighting.AddLight(npc.Center, recolor ? TorchID.Red : TorchID.White);

            switch ((SkeletronHead.State)HeadState)
            {
                case SkeletronHead.State.NormalSlaps:
                    NormalSlaps();
                    break;
                case SkeletronHead.State.Clap:
                    Clap();
                    break;
                case SkeletronHead.State.WindupPunches:
                    WindupPunches();
                    break;
                case SkeletronHead.State.SlamDown:
                    SlamDown();
                    break;
            }
            /*
            if (HeadSpinning(npc)) //during spin
            {
                SpinAttack();
            }
            else //outside of spin
            {
                NonSpinAI();
            }
            */
            void SpinAttack() // deprecated
            {
                ref float lockedRotation = ref npc.localAI[0];
                ref float lockedDistance = ref npc.localAI[2];
                ref float rotDir = ref npc.localAI[3];
                ref float handSide = ref npc.ai[0];
                if (AttackTimer == GuardianTime + 30) //lock rotation to player
                {
                    lockedRotation = (-head.SafeDirectionTo(player.Center)).ToRotation();
                    rotDir = -handSide;
                    if (secondSet)
                    {
                        lockedRotation += rotDir * MathHelper.Pi * 18f / 16;
                    }
                    else
                    {
                        lockedRotation += rotDir * MathHelper.Pi * 2f / 16f;
                    }
                    lockedDistance = Math.Max(head.Distance(player.Center), head.width + npc.width);

                    AI_Timer = rotwaveTime - 45; //no desyncing
                    collisionCooldown = 30 + 20;
                    NetSync(npc);
                }


                HitPlayer = (AttackTimer < GuardianTime - 15); //don't hit player until 15 ticks after attack starts
                if (AttackTimer < -30 && !WorldSavingSystem.MasochistModeReal || AttackTimer > GuardianTime + 30)
                {
                    Neutral();
                }
                else
                {
                    if (WorldSavingSystem.MasochistModeReal && head.life < head.lifeMax * 0.75f && AttackTimer < 0) //in maso, a bit after first clap in p2
                    {
                        lockedDistance += 1;
                    }
                    if (npc.Distance(head.Center) > (head.width + npc.width / 2)) //don't do collide thing if too close to head (means they just spam collide) (this happens if it's spinning when they spawn)
                    {
                        if (collisionCooldown <= 0)
                        {
                            if (CollidingWithOtherHand(npc))
                            {

                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                                collisionCooldown = 20;

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    for (int i = 0; i < 2; i++)
                                    {
                                        Vector2 vel = head.SafeDirectionTo(npc.Center) * 10;
                                        vel = vel.RotatedBy(i * rotDir * MathHelper.Pi / 22); //curve second slightly inward so you can't blindspot in center
                                        int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, vel, ModContent.ProjectileType<SkeletronGuardian2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                    }

                                }

                                rotDir = -rotDir;
                            }
                        }
                    }
                    int desiredDistance = restDistance * 3;
                    if (head.life < head.lifeMax / 2)
                    {
                        desiredDistance = (int)lockedDistance + 10;
                    }
                    float halfRotationTime = (GuardianTime + 10f);

                    //float rot = (float)AttackTimer / (GuardianTime + 10f) * MathHelper.Pi * rotDir;
                    float moveStrength = 0.2f;
                    if (AttackTimer > GuardianTime)
                    {
                        moveStrength /= 4;
                    }
                    else
                    {
                        lockedRotation += rotDir * MathHelper.Pi / halfRotationTime;
                    }
                    Vector2 desiredPos = head.Center + (lockedRotation.ToRotationVector2() * desiredDistance);

                    npc.velocity = (desiredPos - npc.Center) * moveStrength;
                    npc.velocity += head.velocity;
                }
            }
            void NormalSlaps()
            {
                const int LungeWindup = 30;
                const int ClapWindup = 60;
                ref float lockedRotation = ref npc.localAI[0];
                ref float Timer = ref npc.localAI[1];
                ref float handSide = ref npc.ai[0];
                if (headAI.SpawnGrace > 150)
                {
                    AI_Timer = 0;
                    headAI.P1Timer = 0;
                }

                if (AI_Timer < rotwaveTime * 5f)
                {
                    if (AI_Timer % rotwaveTime == rotwaveTime - 1 && head.ai[2] + LungeWindup < 800)
                    {
                        //telegraph lunge
                        int sideToLunge = AI_Timer % (rotwaveTime * 2) <= rotwaveTime ? 1 : -1;
                        if (WorldSavingSystem.MasochistModeReal)
                            sideToLunge = (int)handSide;
                        if (handSide == sideToLunge)
                        {
                            PrepareLunge();
                        }
                    }
                }
                void PrepareLunge()
                {
                    ref float Timer = ref npc.localAI[1];
                    SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 1.4f }, head.Center);
                    Timer = 1;

                    const int sparks = 5;
                    for (int i = 0; i < sparks; i++)
                    {
                        Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * (float)i / sparks).RotatedByRandom(MathHelper.Pi / sparks);
                        vel *= Main.rand.NextFloat(3, 8);
                        Particle p = new SparkParticle(npc.Center + vel * 4, vel, Color.Red, 1, LungeWindup);
                        p.Spawn();
                        Timer = 1;
                    }

                    NetSync(npc);
                }
                if (Timer == 0)
                {
                    Neutral();
                }
                if (Timer > 0) //lunge
                {

                    if (Timer < LungeWindup)
                    {
                        Metaballs();
                        float modifier = 1 - (float)(Timer / LungeWindup);
                        storedVel = -npc.SafeDirectionTo(player.Center) * modifier * 3;
                        lockedRotation = npc.SafeDirectionTo(player.Center).ToRotation();
                    }
                    if (Timer == LungeWindup)
                    {
                        storedVel = npc.SafeDirectionTo(player.Center) * 17.75f;
                        float mod = WorldSavingSystem.MasochistModeReal ? 0.3f : 0.5f; // compensate for both hands punching
                        head.velocity += storedVel * mod;
                    }
                    if (Timer > LungeWindup + 10 && Timer <= LungeWindup + 20)
                    {
                        if (Timer < LungeWindup + 16)
                            storedVel = storedVel.RotateTowards(npc.SafeDirectionTo(player.Center).ToRotation(), 0.05f);
                        storedVel *= 0.9675f;
                    }
                    if (Timer > LungeWindup + 20)
                    {
                        storedVel = FargoSoulsUtil.SmartAccel(npc.Center, restPos, storedVel, 1f, 1f);
                        if (Timer > LungeWindup + 90 || npc.Distance(restPos) < npc.width)
                        {
                            Timer = 0;
                            storedVel = Vector2.Zero;
                            NetSync(npc);
                        }
                    }

                }
                if (Timer != 0)
                {
                    Timer += Math.Sign(Timer);
                    npc.velocity = storedVel + head.velocity;
                }
            }
            void Clap()
            {
                int clapTime = 32;

                ref float lockedRotation = ref npc.localAI[0];
                ref float lockedDistance = ref npc.localAI[2];
                ref float rotDir = ref npc.localAI[3];
                ref float handSide = ref npc.ai[0];
                if (AI_Timer <= 1)
                    AttackTimer = clapTime + 60;
                AttackTimer--;
                if (AttackTimer > clapTime + 10) //lock rotation to player
                {
                    lockedRotation = (-head.SafeDirectionTo(player.Center)).ToRotation();
                    rotDir = -handSide;
                    if (secondSet)
                    {
                        lockedRotation += rotDir * MathHelper.Pi * 18f / 16;
                    }
                    else
                    {
                        lockedRotation += rotDir * MathHelper.Pi * 2f / 16f;
                    }

                    //AI_Timer = rotwaveTime - 45; //no desyncing
                    if (AttackTimer > clapTime + 55)
                        collisionCooldown = 30 + 20;
                    NetSync(npc);

                    if (AttackTimer < clapTime + 45)
                    {
                        Metaballs();
                    }
                }


                HitPlayer = (AttackTimer < clapTime - 15); //don't hit player until 15 ticks after attack starts
                if (AttackTimer < -30 || AttackTimer > clapTime + 55)
                {
                    Neutral();
                }
                else
                {
                    if (npc.Distance(head.Center) > (head.width + npc.width / 2)) //don't do collide thing if too close to head (means they just spam collide) (this happens if it's spinning when they spawn)
                    {
                        if (AttackTimer < clapTime && collisionCooldown <= 0)
                        {
                            if (CollidingWithOtherHand(npc))
                            {

                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                                collisionCooldown = 60;
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    for (int i = 0; i < 2; i++)
                                    {
                                        Vector2 vel = head.SafeDirectionTo(npc.Center) * 10;
                                        vel = vel.RotatedBy(i * rotDir * MathHelper.Pi / 22); //curve second slightly inward so you can't blindspot in center
                                        int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, vel, ModContent.ProjectileType<SkeletronGuardian2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                    }

                                }
                                rotDir = -rotDir;
                            }
                        }
                    }
                    int desiredDistance = (int)(restDistance * 3.5f);
                    float halfRotationTime = (clapTime + 10);

                    //float rot = (float)AttackTimer / (GuardianTime + 10f) * MathHelper.Pi * rotDir;
                    float moveStrength = 0.2f;
                    if (AttackTimer > clapTime)
                    {
                        moveStrength /= 4;
                    }
                    else
                    {
                        lockedRotation += rotDir * MathHelper.Pi / halfRotationTime;
                    }
                    Vector2 desiredPos = head.Center + (lockedRotation.ToRotationVector2() * desiredDistance);

                    npc.velocity = (desiredPos - npc.Center) * moveStrength;
                    npc.velocity += head.velocity;

                    int freq = WorldSavingSystem.MasochistModeReal ? 3 : 4;
                    if (collisionCooldown <= 0 && AttackTimer < clapTime && AttackTimer % freq == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = head.SafeDirectionTo(npc.Center);
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, vel, ModContent.ProjectileType<SkeletronGuardian2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                    }
                }
            }
            void WindupPunches()
            {
                const int LungeWindup = 65;
                ref float handSide = ref npc.ai[0];
                ref float lockedRotation = ref npc.localAI[0];
                ref float Timer = ref npc.localAI[1];

                float handSideToPlayer = handSide * head.HorizontalDirectionTo(player.Center) == 1 ? 1 : -1;
                float sqrt2 = MathF.Sqrt(2);
                var idleOffset = -Vector2.UnitX * restDistance / sqrt2 * handSide + Vector2.UnitY * handSideToPlayer * restDistance / sqrt2;
                Vector2 desiredPos = head.Center + idleOffset;

                int punchTime = 60 * 2;
                int activeHand = AI_Timer % (punchTime * 2) < punchTime ? 1 : -1;
                bool isActive = activeHand == handSideToPlayer;
                //if (WorldSavingSystem.MasochistModeReal) actually this is unfair
                //    isActive = true;
                int cycleTime = AI_Timer - 35;
                if (cycleTime % punchTime == (punchTime / 3 - 35) % punchTime) // start telegraph
                {
                    if (isActive)
                    {
                        PrepareLunge();
                    }
                }

                void PrepareLunge()
                {
                    ref float Timer = ref npc.localAI[1];
                    //SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 1.4f }, head.Center);
                    Timer = 1;

                    /*
                    const int sparks = 5;
                    for (int i = 0; i < sparks; i++)
                    {
                        Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * (float)i / sparks).RotatedByRandom(MathHelper.Pi / sparks);
                        vel *= Main.rand.NextFloat(3, 8);
                        Particle p = new SparkParticle(npc.Center + vel * 4, vel, Color.Red, 1, LungeWindup);
                        p.Spawn();
                        Timer = 1;
                    }
                    */

                    NetSync(npc);
                }
                if (Timer == 0)
                {
                    float moveStrength = 0.05f;
                    npc.velocity = (desiredPos - npc.Center) * moveStrength;
                    npc.velocity += head.velocity;
                }
                if (Timer > 0) //lunge
                {

                    if (Timer < LungeWindup)
                    {
                        Metaballs();
                        float modifier = 1 - (float)(Timer / LungeWindup);
                        float hDir = npc.HorizontalDirectionTo(player.Center);
                        storedVel = -Vector2.UnitX * hDir * modifier * 3;
                        lockedRotation = (Vector2.UnitX * hDir).ToRotation();

                        float lerp = Math.Clamp(Timer / (0.8f * LungeWindup), 0, 1);
                        Vector2 spinny = Vector2.UnitX.RotatedBy(-hDir * MathHelper.TwoPi * Timer * lerp / 17.7f) * 32 * lerp;
                        desiredPos = head.Center + idleOffset + spinny;
                        float moveStrength = 0.4f;
                        npc.velocity = (desiredPos - npc.Center) * moveStrength;

                        int freq = LungeWindup / 3;
                        if (Timer % freq == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                        }
                    }
                    if (Timer == LungeWindup)
                    {
                        storedVel = Vector2.UnitX * npc.HorizontalDirectionTo(player.Center) * 30;
                        head.velocity += storedVel / 2;
                    }
                    if (Timer > LungeWindup + 10 && Timer <= LungeWindup + 30)
                    {
                        storedVel *= 0.97f;

                    }
                    if (Timer > LungeWindup && Timer < LungeWindup + 40)
                    {
                        int freq = WorldSavingSystem.MasochistModeReal ? 9 : 18;
                        if (Timer % freq == 0)
                        {
                            float speed = Main.rand.NextFloat(4f, 9f);
                            Vector2 velocity = speed * npc.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.PiOver2 * 0.4f);
                            float ai1 = speed / 60f;
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velocity, ModContent.ProjectileType<SkeletronGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer, 0f, ai1, ai2: npc.target);
                        }
                    }
                    if (Timer > LungeWindup + 30)
                    {
                        storedVel = FargoSoulsUtil.SmartAccel(npc.Center, restPos, storedVel, 1f, 1f);
                        if (Timer > LungeWindup + 90 || npc.Distance(restPos) < npc.width)
                        {
                            Timer = 0;
                            storedVel = Vector2.Zero;
                            NetSync(npc);
                        }
                    }

                }
                if (Timer != 0)
                {
                    Timer += Math.Sign(Timer);
                    if (Timer >= LungeWindup)
                        npc.velocity = storedVel + head.velocity;
                }
            }
            void SlamDown()
            {
                ref float handSide = ref npc.ai[0];
                ref float Timer = ref npc.localAI[1];

                AI_Timer = headAI.P1Timer;

                float prepTime = 120;
                if (AI_Timer < prepTime)
                {
                    float sqrt2 = MathF.Sqrt(2);
                    var idleOffset = -Vector2.UnitX * restDistance * 0.7f * handSide - Vector2.UnitY * restDistance * 1.2f;
                    Vector2 desiredPos = head.Center + idleOffset;

                    float moveStrength = 0.05f;
                    npc.velocity = (desiredPos - npc.Center) * moveStrength;
                    npc.velocity += head.velocity;

                    Metaballs();
                    if (AI_Timer == prepTime - 40)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 1.4f }, npc.Center);
                        const int sparks = 5;
                        for (int i = 0; i < sparks; i++)
                        {
                            Vector2 vel = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * (float)i / sparks).RotatedByRandom(MathHelper.Pi / sparks);
                            vel *= Main.rand.NextFloat(3, 8);
                            Particle p = new SparkParticle(npc.Center + vel * 4, vel, Color.Red, 1, 30);
                            p.Spawn();
                            Timer = 1;
                        }
                    }
                    if (AI_Timer > prepTime - 10)
                    {
                        storedVel = Vector2.Lerp(Vector2.Zero, Vector2.UnitY * 30, (AI_Timer - (prepTime - 10)) / 10);
                    }
                }
                if (AI_Timer == prepTime)
                {
                    storedVel = Vector2.UnitY * 30;
                }
                if (AI_Timer > prepTime)
                {
                    if (AI_Timer < prepTime + 50)
                    {
                        storedVel *= 0.97f;
                        int frequency = WorldSavingSystem.MasochistModeReal ? 8 : 16;
                        if (AI_Timer < prepTime + 40 && AI_Timer % frequency == 0)
                        {
                            float speed = Main.rand.NextFloat(4f, 9f);
                            Vector2 velocity = speed * npc.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.PiOver2 * 0.4f);
                            float ai1 = speed / 60f;
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, velocity, ModContent.ProjectileType<SkeletronGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.8f), 0f, Main.myPlayer, 0f, ai1, ai2: npc.target);
                        }
                    }
                    else
                    {
                        storedVel = FargoSoulsUtil.SmartAccel(npc.Center, restPos, storedVel, 1f, 1f);
                    }

                }
                if (AI_Timer >= prepTime)
                {
                    npc.velocity = storedVel + head.velocity;
                }
            }
            void Neutral()
            {
                npc.velocity = (restPos - npc.Center) * 0.02f;
                npc.velocity += head.velocity;
            }

            void Metaballs()
            {
                var metaball = ModContent.GetInstance<SkeletronMetaball>();
                Vector2 metaPos = npc.Center + Main.rand.NextVector2Circular(npc.width / 4f, npc.width / 4f);
                metaball.CreateParticle(metaPos, Main.rand.NextVector2Circular(3f, 3f), npc.width * 1f);
            }
            if (collisionCooldown > 0)
            {
                collisionCooldown--;
            }
            AI_Timer++;
        }
        public static bool OtherHandAlive(NPC self, NPC other) => other != null && other.active && other.type == NPCID.SkeletronHand && other.ai[1] == self.ai[1] && other.whoAmI != self.whoAmI;
        private bool CollidingWithOtherHand(NPC npc) => Main.npc.Any(n => OtherHandAlive(npc, n) && npc.Hitbox.Intersects(n.Hitbox));
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            NPC head = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.SkeletronHead);
            if (head != null && head.type == NPCID.SkeletronHead)
                if (head.GetGlobalNPC<SkeletronHead>().SpawnGrace > 0)
                    return false;

            return HitPlayer;
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<BoneFractureBuff>(), 300);

            //not while spinning outside maso
            //if (!HeadSpinning(npc) || WorldSavingSystem.MasochistModeReal)
            //{
            //    target.AddBuff(BuffID.Dazed, 60);
            //}

        }
        public static bool HeadSpinning(NPC npc)
        {
            NPC head = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.SkeletronHead);
            if (head == null || !head.active)
            {
                return false;
            }
            return (head.ai[1] == 1f || head.ai[1] == 2f);
        }
        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
        }
        public override void Load()
        {
            base.Load(); // necessary for Matcher
            On_Main.DrawNPCDirect += DrawNPCDirect_Detour;
        }
        public static void DrawNPCDirect_Detour(On_Main.orig_DrawNPCDirect orig, Main self, SpriteBatch mySpriteBatch, NPC rCurrentNPC, bool behindTiles, Vector2 screenPos)
        {
            bool shouldGhost = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors && rCurrentNPC.type == NPCID.SkeletronHand && rCurrentNPC.TryGetGlobalNPC<SkeletronHand>(out var hand) && hand != null && rCurrentNPC.dontTakeDamage;
            bool resprite = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            bool chippyMode = false;
            NPC npc = rCurrentNPC;

            if (rCurrentNPC.type != NPCID.SkeletronHand)
            {
                orig(self, mySpriteBatch, rCurrentNPC, behindTiles, screenPos);
                return;
            }

            if (shouldGhost)
            {

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                var color = resprite ? Color.Red : Color.LightBlue;
                GameShaders.Misc["QueenSlime"].UseColor(color);
                GameShaders.Misc["QueenSlime"].UseSecondaryColor(color);
                GameShaders.Misc["QueenSlime"].Apply();
            }

            Vector2 vector5 = new Vector2(rCurrentNPC.position.X + (float)rCurrentNPC.width * 0.5f - 5f * rCurrentNPC.ai[0], rCurrentNPC.position.Y + 20f);
            for (int j = 0; j < 2; j++)
            {
                float num14 = Main.npc[(int)rCurrentNPC.ai[1]].position.X + (float)(Main.npc[(int)rCurrentNPC.ai[1]].width / 2) - vector5.X;
                float num15 = Main.npc[(int)rCurrentNPC.ai[1]].position.Y + (float)(Main.npc[(int)rCurrentNPC.ai[1]].height / 2) - vector5.Y;
                float num16;
                if (j == 0)
                {
                    num14 -= 200f * rCurrentNPC.ai[0];
                    num15 += 130f;
                    num16 = (float)Math.Sqrt((double)(num14 * num14 + num15 * num15));
                    num16 = 92f / num16;
                    vector5.X += num14 * num16;
                    vector5.Y += num15 * num16;
                }
                else
                {
                    num14 -= 50f * rCurrentNPC.ai[0];
                    num15 += 80f;
                    num16 = (float)Math.Sqrt((double)(num14 * num14 + num15 * num15));
                    num16 = 60f / num16;
                    vector5.X += num14 * num16;
                    vector5.Y += num15 * num16;
                }
                float rotation5 = (float)Math.Atan2((double)num15, (double)num14) - 1.57f;
                Color color5 = Lighting.GetColor((int)vector5.X / 16, (int)(vector5.Y / 16f));
                Texture2D bonetexture = chippyMode ? ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/EModeResprites/Arm_Bone_3", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value : TextureAssets.BoneArm.Value;
                Rectangle rect = new Rectangle(0, 0, TextureAssets.BoneArm.Width(), TextureAssets.BoneArm.Height());
                if (j == 1 && resprite)
                {
                    rect = new Rectangle(0, 100 * (chippyMode ? 1 : 0), 26, 100);
                    bonetexture = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/EModeResprites/Arm_Bone_Humerus", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                }
                mySpriteBatch.Draw(bonetexture, new Vector2(vector5.X - screenPos.X, vector5.Y - screenPos.Y), rect, color5, rotation5, new Vector2((float)TextureAssets.BoneArm.Width() * 0.5f, (float)TextureAssets.BoneArm.Height() * 0.5f), 1f, SpriteEffects.None, 0f);
                if (j == 0)
                {
                    vector5.X += num14 * num16 / 2f;
                    vector5.Y += num15 * num16 / 2f;
                }
                else if (rCurrentNPC.active)
                {
                    vector5.X += num14 * num16 - 16f;
                    vector5.Y += num15 * num16 - 6f;
                    int num17 = Dust.NewDust(new Vector2(vector5.X, vector5.Y), 30, 10, DustID.Blood, num14 * 0.02f, num15 * 0.02f, 0, default(Color), 2f);
                    Main.dust[num17].noGravity = true;
                }
            }

            Texture2D texture = TextureAssets.Npc[npc.type].Value;
            if (resprite)
            {
                Texture2D punchTexture = resprite ? FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Bosses/Skeletron", "SkeletronPunch_Recolor").Value : FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Bosses/Skeletron", "SkeletronPunch").Value;
                Color drawColor = Lighting.GetColor((int)npc.position.X / 16, (int)(npc.position.Y / 16f));
                NPC head = FargoSoulsUtil.NPCExists(npc.ai[1], NPCID.SkeletronHead);
                if (head == null || !head.active)
                {
                    return;
                }
                Rectangle rect = new Rectangle(0, 78 * (chippyMode ? 1 : 0), 58, 78); //npc.frame;
                var spef = SpriteEffects.None;
                bool punch = false;
                punch |= head.GetGlobalNPC<SkeletronHead>().P1State == (int)SkeletronHead.State.WindupPunches && npc.localAI[1] > 0;
                punch |= head.GetGlobalNPC<SkeletronHead>().P1State == (int)SkeletronHead.State.NormalSlaps && npc.localAI[1] > 0;
                if (punch)
                {
                    rect = new Rectangle(0, 54 * (chippyMode ? 1 : 0), 56, 54); ;
                    var rot = npc.localAI[0];
                    Vector2 rotDir = rot.ToRotationVector2();
                    if (rotDir.X < 0)
                        spef = SpriteEffects.FlipVertically;
                    Main.spriteBatch.Draw(punchTexture, npc.Center - screenPos + Vector2.UnitY * npc.gfxOffY, new Rectangle?(rect), drawColor, rot, rect.Size() / 2f, npc.scale, spef, 1);
                    return;
                }

                spef = npc.ai[0] == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                SpriteEffects effects = npc.rotation >= 2 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                if (npc.ai[0] == -1)
                    effects = npc.rotation >= 2 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

                Main.spriteBatch.Draw(texture, npc.Center - screenPos + Vector2.UnitY * npc.gfxOffY, new Rectangle?(rect), drawColor, npc.rotation, rect.Size() / 2f, npc.scale, effects, 1);
            }
            else
            {
                Color drawColor = Lighting.GetColor((int)npc.position.X / 16, (int)(npc.position.Y / 16f));
                Rectangle rect = npc.frame;
                SpriteEffects effects = npc.ai[0] == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                Main.spriteBatch.Draw(texture, npc.Center - screenPos + Vector2.UnitY * npc.gfxOffY, new Rectangle?(rect), drawColor, npc.rotation, rect.Size() / 2f, npc.scale, effects, 1);
            }

            if (shouldGhost)
            {
                Main.spriteBatch.ResetToDefault();
            }

        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool resprite = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors;
            return false;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.dontTakeDamage)
            {
                Main.spriteBatch.ResetToDefault();
            }
        }
    }
}
