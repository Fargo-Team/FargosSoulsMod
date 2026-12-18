using Fargowiltas.Content.NPCs;
using Fargowiltas.Content.NPCs.AbominationnNPC;
using Fargowiltas.Content.NPCs.DevianttNPC;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.BossBars;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Placables.Furniture.Trophies;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Patreon.Phupperbat;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SkyAndRain;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Sky;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.ItemDropRules.Conditions;
using FargowiltasSouls.Core.Systems;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    [AutoloadBossHead]
    public class DeviBoss : ModNPC
    {
        #region Fields
        public override string Texture => FargoTexture.Content.Bosses.DeviBoss.DeviBoss_Bosses.KEY;
        public bool playerInvulTriggered;
        private bool droppedSummon = false;

        public int[] attackQueue = new int[4];
        public int lastStrongAttack;
        public bool ignoreMoney;
        public bool hatless;

        public int ringProj;

        public bool DrawRuneBorders;

        public int IntroTimer;

        public ref float AttackIndex => ref NPC.localAI[2];
        public ref float Phase => ref NPC.localAI[3];
        public ref float State => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float SubTimer => ref NPC.ai[2];

        public enum DevianttAttackTypes
        {
            Die = -2,
            Phase2Transition = -1,
            SpawnEffects,
            PaladinHammers,
            HeartBarrages,
            WyvernOrbSpiral,
            Mimics,
            FrostballsNados,
            RuneWizard,
            MothDustCharges,
            WhileDashing,
            MageSkeletonAttacks,
            BabyGuardians,
            GeyserRain,
            CrossRayHearts,
            Butterflies,
            MedusaRay,
            SparklingLove,
            Pause,
            Bribery
        }
        #endregion
        #region Standard Methods
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 12;
            NPCID.Sets.NoMultiplayerSmoothingByType[NPC.type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 2;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
                    BuffID.OnFire,
                    BuffID.Lovestruck
            ]);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.DeviBoss")
            ]);
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 120;
            NPC.damage = 40;
            NPC.defense = 10;
            NPC.lifeMax = 6250;
            if (ModeHandler.EternityMode)
            {
                NPC.lifeMax = (int)Math.Round(NPC.lifeMax * 1.1f);

                if (!Main.masterMode) //master mode is already long enough
                    NPC.lifeMax = (int)Math.Round(NPC.lifeMax * 1.4f);
            }
            NPC.HitSound = SoundID.NPCHit9;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.npcSlots = 50f;
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
            NPC.timeLeft = NPC.activeTime * 30;
            NPC.BossBar = ModContent.GetInstance<DevianttBossBar>();


            NPC.value = Item.buyPrice(0, 5);
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            //NPC.damage = (int)(NPC.damage * 0.5f);
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
            writer.Write(AttackIndex);
            writer.Write(Phase);
            writer.Write(attackQueue[0]);
            writer.Write(attackQueue[1]);
            writer.Write(attackQueue[2]);
            writer.Write(attackQueue[3]);
            writer.Write(ignoreMoney);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            AttackIndex = reader.ReadSingle();
            Phase = reader.ReadSingle();
            attackQueue[0] = reader.ReadInt32();
            attackQueue[1] = reader.ReadInt32();
            attackQueue[2] = reader.ReadInt32();
            attackQueue[3] = reader.ReadInt32();
            ignoreMoney = reader.ReadBoolean();
        }

        public override void OnSpawn(IEntitySource source)
        {
            int n = NPC.FindFirstNPC(ModContent.NPCType<Deviantt>());
            if (n != -1 && n != Main.maxNPCs)
            {
                NPC.Bottom = Main.npc[n].Bottom;

                Main.npc[n].life = 0;
                Main.npc[n].active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
            }
        }
        #endregion
        #region AI

        public override void AI()
        {
            EModeGlobalNPC.deviBoss = NPC.whoAmI;

            const int platinumToBribe = 10;

            if (!SkyManager.Instance["FargowiltasSouls:DeviSky"].IsActive())
                SkyManager.Instance.Activate("FargowiltasSouls:DeviSky");

            Main.dayTime = true;
            Main.time = 27000; // noon

            Main.raining = false; // disable rain
            Main.rainTime = 0;
            Main.maxRaining = 0;

            if (IntroTimer >= 0)
            {
                IntroTimer++;
                if (IntroTimer >= 90)
                    IntroTimer = -1;
            }

            if (FargoSoulsUtil.HostCheck)
            {
                if (!ProjectileExists(ringProj, ModContent.ProjectileType<DeviRitual2>()))
                    ringProj = Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviRitual2>(), 0, 0f, Main.myPlayer, 0f, NPC.whoAmI);
            }

            int projectileDamage = FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, Phase > 1 ? 1 : 0.8f);

            Player player = Main.player[NPC.target];
            NPC.direction = NPC.spriteDirection = NPC.Center.X < player.Center.X ? 1 : -1;
            Vector2 targetPos;

            void StrongAttackTeleport(Vector2 teleportTarget = default)
            {
                const float range = 450f;
                if (teleportTarget == default ? NPC.Distance(player.Center) < range : NPC.Distance(teleportTarget) < 80)
                    return;

                //TeleportDust();
                if (FargoSoulsUtil.HostCheck)
                {
                    if (teleportTarget != default)
                        NPC.Center = teleportTarget;
                    else if (player.velocity == Vector2.Zero)
                        NPC.Center = player.Center + range * Vector2.UnitX.RotatedByRandom(2 * Math.PI);
                    else
                        NPC.Center = player.Center + range * Vector2.Normalize(player.velocity);
                    NPC.velocity /= 2f;
                    NPC.netUpdate = true;
                }
                TeleportDust();
                SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Volume = 0.5f }, NPC.Center);
            }
            

            // Set this to false, it will be set to true below if needed.
            DrawRuneBorders = false;

            switch ((DevianttAttackTypes)State)
            {
                case DevianttAttackTypes.Die: //ACTUALLY dead
                    if (!AliveCheck(player))
                        break;
                    Die();
                    break;

                case DevianttAttackTypes.Phase2Transition: //phase 2 transition
                    Phase2Transition();
                    break;

                case DevianttAttackTypes.SpawnEffects: //track player, decide which attacks to use
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    SpawnEffects();
                    break;

                case DevianttAttackTypes.PaladinHammers: //teleport marx hammers
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    PaladinHammers();
                    break;

                case DevianttAttackTypes.HeartBarrages: //heart barrages
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    HeartBarrages();
                    break;

                case DevianttAttackTypes.WyvernOrbSpiral: //slow while shooting wyvern orb spirals
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    WyvernOrbSpiral();
                    break;

                case DevianttAttackTypes.Mimics: //mimics
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    Mimics();
                    break;

                case DevianttAttackTypes.FrostballsNados: //frostballs and nados
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    FrostballsNados();
                    break;

                case DevianttAttackTypes.RuneWizard: //rune wizard
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    RuneWizard();
                    break;

                case DevianttAttackTypes.MothDustCharges: //moth dust charges
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    MothDustCharges();
                    break;

                case DevianttAttackTypes.WhileDashing: //while dashing
                    if (Phase2Check())
                        break;
                    WhileDashing();
                    break;

                case DevianttAttackTypes.MageSkeletonAttacks: //mage skeleton attacks
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    MageSkeletonAttacks();
                    break;

                case DevianttAttackTypes.BabyGuardians: //baby guardians
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    BabyGuardians();
                    break;

                case DevianttAttackTypes.GeyserRain: //noah/irisu geyser rain
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    GeyserRain();
                    break;

                case DevianttAttackTypes.CrossRayHearts: //lilith cross ray hearts
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    CrossRayHearts();
                    break;

                case DevianttAttackTypes.Butterflies: //that one boss that was a bunch of gems burst rain but with butterflies
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    Butterflies();
                    break;

                case DevianttAttackTypes.MedusaRay: //medusa ray
                    if (Timer < 420 && !AliveCheck(player) || Phase2Check())
                        break;
                    MedusaRay();
                    break;

                case DevianttAttackTypes.SparklingLove: //sparkling love
                    SparklingLove();
                    break;

                case DevianttAttackTypes.Pause: //pause between attacks
                    if (!AliveCheck(player) || Phase2Check())
                        break;
                    Pause();
                    break;

                case DevianttAttackTypes.Bribery: //i got money
                    Bribery();
                    break;

                default:
                    Main.NewText("Deviantt: invalid state");
                    NPC.netUpdate = true;
                    State = 0;
                    goto case 0;
            }

            if (player.immune || player.hurtCooldowns[0] != 0 || player.hurtCooldowns[1] != 0)
                playerInvulTriggered = true;

            //drop summon
            EModeUtils.DropSummon(NPC, ModContent.ItemType<DevisCurse>(), WorldSavingSystem.DownedDevi, ref droppedSummon, ModeHandler.EternityMode);

            #region STATES
            void Die()
            {
                hatless = false;
                NPC.velocity *= 0.9f;
                NPC.dontTakeDamage = true;
                if (Timer % 6 == 0)
                {
                    for (int i = 0; i < 120f; i++)
                    {
                        float t = MathHelper.TwoPi * i / 120f;
                        float x = 16f * (float)Math.Pow(Math.Sin(t), 3);
                        float y = -(13f * (float)Math.Cos(t) - 5f * (float)Math.Cos(2f * t) - 2f * (float)Math.Cos(3f * t) - (float)Math.Cos(4f * t));

                        Vector2 position = NPC.Center + new Vector2(x, y);

                        int d = Dust.NewDust(position - Vector2.UnitY * 10, 0, 0, DustID.GemAmethyst, 0f, 0f, 0, default, 1f);
                        Main.dust[d].noGravity = true;
                        Main.dust[d].velocity = new Vector2(x, y);
                    }
                }
                if (++Timer > 180)
                {
                    Deviantt.defeatQuoteState = (int)DefeatQuote.Defeat;
                    if (ModeHandler.EternityMode)
                    {
                        Deviantt.defeatQuoteState = (int)DefeatQuote.Eternity;
                        if (!playerInvulTriggered)
                            Deviantt.defeatQuoteState = (int)DefeatQuote.EternityNohit;
                    }

                    if (ModeHandler.MasochistMode)
                    {
                        Deviantt.defeatQuoteState = (int)DefeatQuote.MasochistDefeat;
                        if (!playerInvulTriggered)
                            Deviantt.defeatQuoteState = (int)DefeatQuote.MasochistNohit;
                    }

                    int deviType = ModContent.NPCType<Deviantt>();
                    if (FargoSoulsUtil.HostCheck && !NPC.AnyNPCs(deviType))
                    {
                        int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, deviType);
                        if (n != Main.maxNPCs)
                        {
                            Main.npc[n].homeless = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                        }
                    }
                    NPC.life = 0;
                    NPC.dontTakeDamage = false;
                    NPC.checkDead();
                }
            }
            void Phase2Transition()
            {
                hatless = false;
                NPC.velocity *= 0.9f;
                NPC.dontTakeDamage = true;
                if (NPC.buffType[0] != 0)
                    NPC.DelBuff(0);
                if (++Timer > 120)
                {
                    if (Timer % 10 == 0)
                    {
                        for (int i = 0; i < 120f; i++)
                        {
                            float t = MathHelper.TwoPi * i / 120f;
                            float x = 16f * (float)Math.Pow(Math.Sin(t), 3);
                            float y = -(13f * (float)Math.Cos(t) - 5f * (float)Math.Cos(2f * t) - 2f * (float)Math.Cos(3f * t) - (float)Math.Cos(4f * t));

                            Vector2 position = NPC.Center + new Vector2(x, y);

                            int d = Dust.NewDust(position - Vector2.UnitY * 10, 0, 0, DustID.GemAmethyst, 0f, 0f, 0, default, 1f);
                            Main.dust[d].noGravity = true;
                            Main.dust[d].velocity = new Vector2(x, y);
                        }
                    }
                    
                    Phase = 2; //npc marks p2
                    if (ModeHandler.MasochistMode)
                    {
                        int heal = (int)(NPC.lifeMax / 90 * Main.rand.NextFloat(1f, 1.5f));
                        NPC.life += heal;
                        if (NPC.life > NPC.lifeMax)
                            NPC.life = NPC.lifeMax;
                        CombatText.NewText(NPC.Hitbox, CombatText.HealLife, heal);
                    }
                    if (Timer > 240)
                    {
                        RefreshAttackQueue();
                        attackQueue[3] = 15; //always do sparkling love
                        AttackIndex = Phase > 1 ? 1 : 0;
                        GetNextAttack();
                    }
                }
                else if (Timer == 120)
                {
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
            }
            void SpawnEffects()
            {
                Timer++;
                if (Phase == 0)
                {
                    NPC.TargetClosest();
                    if (NPC.timeLeft < 30)
                        NPC.timeLeft = 30;

                    
                    int intro = 90;
                    if (Timer < intro)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.Opacity = 0;
                        NPC.Center = player.Center - Vector2.UnitY * 300;
                    }
                    else if (Timer == intro)
                    {
                        NPC.Opacity = 1f;
                        NPC.dontTakeDamage = false;

                        TeleportDust();
                        SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Volume = 0.7f }, NPC.Center);

                        Phase = 1;
                        RefreshAttackQueue();
                        NPC.netUpdate = true;

                    }
                }

                if (Phase > 0 && Timer > 110) //in range, fight has begun, choose attacks
                {
                    NPC.netUpdate = true;
                    GetNextAttack();
                }
            }
            void PaladinHammers()
            {
                ref float TeleportCount = ref NPC.localAI[1]; // amount of teleports to do before each hammer
                ref float HammerCounter = ref NPC.localAI[0]; // amount of hammer attacks she's done

                if (TeleportCount == 0) //pick random number of teleports to do
                {
                    TeleportCount = Phase > 1 ? Main.rand.Next(3, 10) : Main.rand.Next(3, 6);
                    if (HammerCounter > 0)
                        TeleportCount = Main.rand.NextBool() ? 2 : 3;
                    NPC.netUpdate = true;
                }

                NPC.velocity = Vector2.Zero;
                if (++Timer > (Phase > 1 ? 10 : 20) && SubTimer < TeleportCount)
                {
                    //TeleportCount = 0;
                    Timer = 0;
                    SubTimer++;

                    //TeleportDust();
                    if (FargoSoulsUtil.HostCheck)
                    {
                        bool wasOnLeft = NPC.Center.X < player.Center.X;
                        NPC.Center = player.Center + 200 * Vector2.UnitX.RotatedBy(Main.rand.NextFloat(0, 2 * (float)Math.PI));
                        if (wasOnLeft ? NPC.Center.X < player.Center.X : NPC.Center.X > player.Center.X)
                        {
                            float x = player.Center.X - NPC.Center.X;
                            NPC.position.X += x * 2;
                        }
                        NPC.netUpdate = true;
                    }
                    TeleportDust();
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviPaladinTeleport, NPC.Center);

                    if (SubTimer == TeleportCount)
                    {
                        if (FargoSoulsUtil.HostCheck) //hold out hammers for visual display
                        {
                            for (int i = -1; i <= 1; i += 2)
                            {
                                for (int j = 0; j < 3; j++)
                                {
                                    float ai1 = MathHelper.ToRadians(90 + 15) - MathHelper.ToRadians(30) * j;
                                    ai1 *= i;
                                    ai1 = ai1 / 60 * 2;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, -Vector2.UnitY, ModContent.ProjectileType<DeviHammerHeld>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, NPC.whoAmI, ai1);
                                }
                            }
                        }
                    }
                }

                if (Timer == 60) //finished all the prior teleports, now attack
                {
                    NPC.netUpdate = true;

                    FargoSoulsUtil.DustRing(NPC.Center, 36, 246, 9f, default, 3f, true);

                    SoundEngine.PlaySound(FargosSoundRegistry.DeviPaladinThrow, NPC.Center);

                    if (FargoSoulsUtil.HostCheck) //hammers
                    {
                        void SpawnHammers(float rad, float angleOffset)
                        {
                            const int time = 45;
                            float speed = 2 * (float)Math.PI * rad / time;
                            float acc = speed * speed / rad * NPC.direction;

                            for (int i = 0; i < 4; i++)
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.UnitX.RotatedBy(Math.PI / 2 * i + angleOffset) * speed, ModContent.ProjectileType<DeviHammer>(), projectileDamage, 0f, Main.myPlayer, acc, time);
                        }
                        ;

                        SpawnHammers(100, MathHelper.PiOver4);
                        SpawnHammers(150, 0);
                        if (ModeHandler.EternityMode)
                            SpawnHammers(200, MathHelper.PiOver4);
                        if (ModeHandler.MasochistMode)
                            SpawnHammers(275, 0);
                    }
                }
                else if (Timer > 90)
                {
                    NPC.netUpdate = true;
                    if (Phase > 1 && ++HammerCounter < 3)
                    {
                        SubTimer = 0; //reset tp counter and attack again
                        TeleportCount = 0;
                    }
                    else
                    {
                        GetNextAttack();
                    }
                }
            }
            void HeartBarrages()
            {
                ref float FirstFrameCheck = ref NPC.localAI[0];

                targetPos = player.Center;
                targetPos.X += 400 * (NPC.Center.X < targetPos.X ? -1 : 1);
                if (NPC.Distance(targetPos) > 50)
                    Movement(targetPos, 0.1f);

                if (FirstFrameCheck == 0)
                {
                    FirstFrameCheck = 1;
                    Vector2 teleportTarget = new(player.Center.X, NPC.Center.Y);
                    teleportTarget.X += NPC.Center.X < teleportTarget.X ? -450 : 450;
                    //StrongAttackTeleport(teleportTarget);
                }

                if (Timer == 1)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviHeartStaff>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: 26);
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviHeartStaff>() && p.ai[0] == NPC.whoAmI))
                {
                    GetNextAttack();
                }

                
            }
            void WyvernOrbSpiral()
            {
                // summon staff which shoots wyvern blasts
                // hover back and forth above player
                Vector2 targetPos = player.Center + Vector2.UnitY * Math.Sign(NPC.Center.Y - player.Center.Y) * 280;
                targetPos.X += MathF.Sin(Timer * MathHelper.TwoPi / 210f) * 70f;

                if (Timer == 1)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviWyvernStaff>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: 0);
                }
                Timer++;

                Vector2 newVel = NPC.velocity;
                newVel.Y = MathHelper.Lerp(newVel.Y, (targetPos.Y - NPC.Center.Y) * 0.08f, 0.08f);
                float xDiff = targetPos.X - NPC.Center.X;
                newVel.X += Math.Sign(xDiff) * 0.9f;
                newVel.X = MathHelper.Clamp(newVel.X, -18, 18);
                NPC.velocity = Vector2.Lerp(NPC.velocity, newVel, 0.5f);

                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviWyvernStaff>() && p.ai[0] == NPC.whoAmI))
                {
                    GetNextAttack();
                }
            }
            void Mimics()
            {
                if (Timer == 1)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviMimicStaff>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: -20);
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviMimicStaff>() && p.ai[0] == NPC.whoAmI))
                {
                    GetNextAttack();
                }
            }
            void FrostballsNados()
            {
                if (Timer == 1)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviFrostStaff>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: -30);
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviFrostStaff>() && p.ai[0] == NPC.whoAmI))
                {
                    GetNextAttack();
                }
            }
            void RuneWizard()
            {

                int attackTime = ModeHandler.EternityMode ? 40 : 50;
                int attackDuration = 80;


                NPC.velocity = Vector2.Zero;

                if (ModeHandler.MasochistMode && SubTimer < 1)
                    SubTimer = 1;

                if (Timer == 0)
                {
                    Timer++;
                    //TeleportDust();
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            bool wasOnLeft = NPC.Center.X < player.Center.X;
                            NPC.Center = player.Center + 500 * Vector2.UnitX.RotatedBy(Main.rand.NextFloat(0, 2 * (float)Math.PI));
                            NPC.position.Y = Math.Max(NPC.position.Y, FargoSoulsUtil.FindGround(NPC.position - Vector2.UnitY * 680, true).Y - 340);
                            if (wasOnLeft ? NPC.Center.X < player.Center.X : NPC.Center.X > player.Center.X)
                            {
                                float x = player.Center.X - NPC.Center.X;
                                NPC.position.X += x * 2;
                            }

                            if (Collision.CanHitLine(NPC.Center, 1, 1, Main.player[NPC.target].Center, 1, 1))
                                break;
                        }
                        NPC.netUpdate = true;
                    }
                    TeleportDust();
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Volume = 0.7f }, NPC.Center);

                    if (SubTimer > 0 && FargoSoulsUtil.HostCheck) // spawn explosion
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<RuneWizardAura>(), (int)(projectileDamage * 1.25f), 0f, Main.myPlayer, NPC.whoAmI);

                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<RuneWizardStaffHostile>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI);
                    }
                }
                else if (Timer < attackTime) // minimum wait time
                {
                    Timer++;
                }
                else if (Timer == attackTime)
                {
                    if (SubTimer < 1)
                    {
                        SubTimer++;
                        Timer = 0;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        Projectile? proj = null;
                        foreach (var p in Main.ActiveProjectiles)
                        {
                            if (p.TypeAlive<RuneWizardAura>() && p.ai[0] == NPC.whoAmI)
                            {
                                proj = p;
                                break;
                            }

                        }
                        if (proj == null || proj.timeLeft == 30)
                        {
                            Timer++;
                        }
                    }
                }
                else
                {
                    Timer++;
                    int duration = Phase > 1 ? attackDuration : attackDuration / 2;
                    if (Timer > attackTime + duration)
                    {
                        SubTimer++;
                        if (++SubTimer > (Phase > 1 ? 5 : 3))
                        {
                            GetNextAttack();
                        }
                        else
                        {
                            NPC.netUpdate = true;
                            Timer = 0;
                        }
                    }
                }
            }
            void MothDustCharges()
            {
                if (Timer == 1)
                {
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Deviantt/DeviAxeSizeup" + Main.rand.Next(1, 3)) with { Pitch = 0.5f }, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviAxeDash>(), (int)(projectileDamage * 1.5f), 0f, Main.myPlayer, NPC.whoAmI);
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviAxeDash>() && p.ai[0] == NPC.whoAmI))
                {
                    hatless = false;
                    GetNextAttack();
                }
            }
            void WhileDashing() // unused
            {
                NPC.direction = NPC.spriteDirection = Math.Sign(NPC.velocity.X);

                ref float MothDustTimer = ref NPC.ai[3];

                if (++MothDustTimer > 10)
                {
                    MothDustTimer = 0;

                    if (FargoSoulsUtil.HostCheck) //make moth dust trail
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Main.rand.NextVector2Unit() * 2f, ModContent.ProjectileType<DeviDevilScythe>(), projectileDamage, 0f, Main.myPlayer);
                }
                if (Timer > 30)
                    NPC.velocity *= 0.9f;
                if (++Timer > 45)
                {
                    NPC.netUpdate = true;
                    State--;
                    Timer = 0;
                }
            }
            void MageSkeletonAttacks()
            {
                ref float AttackList = ref NPC.ai[3];
                if (Timer == 0) // get attack list
                {
                    Timer = 1;
                    List<int> atks = [1, 2, 3];
                    if (Phase > 1)
                        atks = [1, 1, 2, 2, 3, 3];
                    atks = atks.OrderBy(_ => Main.rand.NextFloat()).ToList();

                    // save attack list as number
                    AttackList = 0;
                    for (int i = 0; i < atks.Count; i++)
                    {
                        AttackList += atks[i] * MathF.Pow(10, i);
                    }

                    NPC.netUpdate = true;
                }
                SubTimer++;
                if (SubTimer == 30) // teleport
                {
                    List<int> atks = [];
                    int atkList = (int)AttackList;
                    while (atkList > 0)
                    {
                        atks.Add(atkList % 10);
                        atkList = (int)MathF.Floor(atkList / 10);
                    }
                    if (Timer >= atks.Count + 1)
                    {
                        GetNextAttack();
                        return;
                    }
                    Timer++;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            bool wasOnLeft = NPC.Center.X < player.Center.X;
                            NPC.Center = player.Center + 500 * Vector2.UnitX.RotatedBy(Main.rand.NextFloat(0, 2 * (float)Math.PI));
                            if (wasOnLeft ? NPC.Center.X < player.Center.X : NPC.Center.X > player.Center.X)
                            {
                                float x = player.Center.X - NPC.Center.X;
                                NPC.position.X += x * 2;
                            }

                            if (Collision.CanHitLine(NPC.Center, 1, 1, Main.player[NPC.target].Center, 1, 1))
                                break;
                        }
                        NPC.netUpdate = true;
                        NPC.velocity *= 0;
                    }
                    TeleportDust();
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Volume = 0.7f }, NPC.Center);

                    foreach (var p in Main.ActiveProjectiles)
                    {
                        if (p.TypeAlive<DeviMagesStaff>() && p.ai[0] == NPC.whoAmI)
                            p.Kill();
                    }

                    int atk = atks[(int)Timer % atks.Count];
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviMagesStaff>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: atk - 1);
                    }
                }
                int cycleTime = 70;
                if (ModeHandler.MasochistMode || Phase > 1)
                    cycleTime -= 20;
                if (ModeHandler.MasochistMode)
                    cycleTime -= 20;

                if (SubTimer == 100) // reset
                {
                    SubTimer = 0;
                    NPC.netUpdate = true;
                }
            }
            void BabyGuardians()
            {
                ref float WallDirection = ref NPC.ai[3];

                void BabyGuardianWall()
                {
                    ref float WallDirection = ref NPC.ai[3];

                    WallDirection *= -1;

                    bool flip = WallDirection > 0;

                    for (int i = -1; i <= 1; i++) //left and right sides
                    {
                        if (i == 0)
                            continue;

                        int min = 1;
                        int max = 1;
                        if (ModeHandler.EternityMode)
                        {
                            int shortSide = ModeHandler.MasochistMode ? 2 : 1;

                            min = flip ? shortSide : 12;
                            max = flip ? 12 : shortSide;
                        }

                        for (int j = -min; j <= max; j++)
                        {
                            Vector2 spawnPos = player.Center;
                            spawnPos.X += 1200 * i;
                            spawnPos.Y += 50 * j;
                            Vector2 vel = 10 * Vector2.UnitX * -i;

                            if (FargoSoulsUtil.HostCheck) //shoot guardians
                            {
                                int p = Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<DeviGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer);
                                if (p != Main.maxProjectiles)
                                    Main.projectile[p].timeLeft = 1200 / 10 + 2;
                            }
                        }
                    }
                }

                targetPos = player.Center;
                targetPos.Y -= 400;
                if (NPC.Distance(targetPos) > 50)
                    Movement(targetPos, 0.3f);

                if (Timer == 1) //tp above player
                {
                    //TeleportDust();
                    if (FargoSoulsUtil.HostCheck)
                    {
                        NPC.Center = player.Center;
                        NPC.position.X += 500 * (Main.rand.NextBool() ? -1 : 1);
                        NPC.position.Y -= Main.rand.NextFloat(300, 500);
                        NPC.netUpdate = true;
                    }
                    TeleportDust();

                    SoundEngine.PlaySound(FargosSoundRegistry.DeviTeleport with { Volume = 0.7f }, NPC.Center);

                    WallDirection = Main.rand.NextBool() ? -1 : 1; //randomly decide initial wall direction
                }

                if (++Timer < 180)
                {
                    if (Timer % 5 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 / 3f) * 20;
                        int p = Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<DeviGuardianHarmless>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer);
                        if (p != Main.maxProjectiles)
                            Main.projectile[p].timeLeft = 60;
                    }
                }
                else if (Timer == 180)
                {
                    NPC.netUpdate = true;

                    SoundEngine.PlaySound(SoundID.DD2_DarkMageSummonSkeleton, Main.LocalPlayer.Center);

                    BabyGuardianWall();
                }
                else
                {
                    if (++SubTimer > 3)
                    {
                        SubTimer = 0;
                        SoundEngine.PlaySound(SoundID.Item21, NPC.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 spawnPos = player.Center;
                            spawnPos.X += Main.rand.Next(-200, 201);
                            spawnPos.Y += 700;
                            Vector2 vel = Main.rand.NextFloat(12, 16f) * Vector2.Normalize(player.Center - spawnPos);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<DeviGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer);
                        }
                    }

                    if (Timer > 360)
                    {
                        if (Phase > 1 && ModeHandler.MasochistMode) //another wave in maso
                        {
                            SoundEngine.PlaySound(SoundID.DD2_DarkMageSummonSkeleton, NPC.Center); //eoc roar
                            BabyGuardianWall();
                        }

                        GetNextAttack();
                    }

                    if (Phase > 1 && Timer == 270) //surprise!
                    {
                        SoundEngine.PlaySound(SoundID.DD2_DarkMageSummonSkeleton, NPC.Center); //eoc roar

                        BabyGuardianWall();
                    }
                }
            }
            void GeyserRain()
            {
                ref float FirstFrameCheck = ref NPC.localAI[0];

                targetPos = player.Center;
                targetPos.X += 400 * (NPC.Center.X < targetPos.X ? -1 : 1);

                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, targetPos, NPC.velocity, 0.2f, 0.2f);

                if (FirstFrameCheck == 0)
                {
                    FirstFrameCheck = 1;
                    Vector2 teleportTarget = new(player.Center.X, NPC.Center.Y);
                    teleportTarget.X += NPC.Center.X < teleportTarget.X ? -450 : 450;
                    //StrongAttackTeleport(teleportTarget);
                }

                if (Timer == 1)
                {
                    hatless = true;
                    NPC.netUpdate = true;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center - Vector2.UnitY * 30, Vector2.Zero, ModContent.ProjectileType<HeartilleryHat>(), projectileDamage, 0f, Main.myPlayer, NPC.whoAmI, ai1: 0);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviRayStaff>(), (int)(1.25f * projectileDamage), 0f, Main.myPlayer, NPC.whoAmI, ai1: 80);
                    }
                        
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviRayStaff>() && p.ai[0] == NPC.whoAmI) && !Main.projectile.Any(p => p.TypeAlive<HeartilleryHat>() && p.ai[0] == NPC.whoAmI))
                {
                    hatless = false;
                    GetNextAttack();
                }
            }
            void CrossRayHearts()
            {
                ref float FirstFrameCheck = ref NPC.localAI[0];
                ref float DirectionRandom = ref NPC.localAI[1];
                ref float HeartTimer = ref NPC.ai[3];

                targetPos = player.Center + player.SafeDirectionTo(NPC.Center) * 400;
                if (NPC.Distance(targetPos) > 50)
                    Movement(targetPos, 0.3f);

                if (FirstFrameCheck == 0)
                {
                    StrongAttackTeleport();

                    if (ModeHandler.EternityMode && FargoSoulsUtil.HostCheck) //spawn ritual for strong attacks
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviRitual>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, NPC.whoAmI);

                    FirstFrameCheck = 1;
                    NPC.netUpdate = true;
                }

                if (SubTimer == 0)
                {
                    DirectionRandom = Main.rand.NextBool() ? -1 : 1;
                    NPC.netUpdate = true;
                }

                if (++SubTimer > (Phase > 1 ? 75 : 100))
                {
                    if (++HeartTimer > (ModeHandler.MasochistMode ? 3 : 5))
                    {
                        HeartTimer = 0;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 target = player.Center - NPC.Center;
                            target.X += Main.rand.Next(-75, 76);
                            target.Y += Main.rand.Next(-75, 76);

                            Vector2 speed = 2 * target / 90;
                            float acceleration = -speed.Length() / 90;

                            int damage = Phase > 1 ? FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3) : FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage);
                            float rotation = ModeHandler.MasochistMode ? MathHelper.ToRadians(Main.rand.NextFloat(-15, 15)) : 0;

                            if (ModeHandler.EternityMode && DirectionRandom > 0)
                                rotation += MathHelper.PiOver4 * (Main.rand.NextBool() ? -1 : 1);

                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, speed, ModContent.ProjectileType<DeviEnergyHeart>(),
                                damage, 0f, Main.myPlayer, rotation, acceleration);
                        }
                    }

                    if (SubTimer > 130)
                    {
                        NPC.netUpdate = true;
                        SubTimer = 0;
                    }
                }

                if (++Timer > (Phase > 1 ? 450 : 480))
                {
                    GetNextAttack();
                }
            }
            void Butterflies()
            {
                NPC.velocity = Vector2.Zero;

                if (SubTimer == 0)
                {
                    StrongAttackTeleport();

                    SubTimer = 1;
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);

                    if (FargoSoulsUtil.HostCheck)
                    {
                        float offset = Main.rand.NextFloat(600);
                        int damage = Phase > 1 ? FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3) : FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage);
                        int max = 8;
                        for (int i = 0; i < max; i++) //make butterflies
                        {
                            Vector2 speed = new(Main.rand.NextFloat(40f), Main.rand.NextFloat(-20f, 20f));
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, speed, ModContent.ProjectileType<DeviButterfly>(),
                               damage, 0f, Main.myPlayer, NPC.whoAmI, 300 / 4 * i + offset);
                        }
                    }

                    if (ModeHandler.EternityMode && FargoSoulsUtil.HostCheck) //spawn ritual for strong attacks
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviRitual>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, NPC.whoAmI);
                }

                //rainbow spike rain, pulses on and off
                if (ModeHandler.MasochistMode && Timer % 120 > 100 && Timer % 3 == 0)
                {
                    const int max = 3;
                    for (int i = -max; i <= max; i++)
                    {
                        float offset = i;
                        if (Timer % 240 > 120)
                            offset -= 0.5f * Math.Sign(i);

                        Vector2 target = NPC.Center + Main.rand.NextVector2Circular(32, 32);
                        target.X += 1000f / (max + 1f) * offset;

                        const float gravity = 0.15f;
                        const float time = 180f;
                        Vector2 distance = target - NPC.Center;
                        distance.X /= time;
                        distance.Y = distance.Y / time - 0.5f * gravity * time;

                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, distance, ModContent.ProjectileType<RainbowSlimeSpike>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 1f);
                    }
                }

                if (++Timer > 480)
                {
                    GetNextAttack();
                }
            }
            bool DeviCanPetrify(Player player)
            {
                if (ModeHandler.MasochistMode)
                    return CanPetrify(player);
                Projectile? proj = null;
                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.TypeAlive<DeviMedusaTelegraph>() && (p.ModProjectile as DeviMedusaTelegraph)?.npc == NPC.whoAmI)
                    {
                        proj = p;
                        break;
                    }

                }
                if (proj == null || Math.Abs(FargoSoulsUtil.RotationDifference(proj.rotation.ToRotationVector2(), NPC.DirectionTo(player.Center))) < MathF.PI * 0.8f)
                    return CanPetrify(player);
                return false;
            }
            void TryPetrify(Player player)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath17, NPC.Center);

                if (DeviCanPetrify(Main.LocalPlayer))
                {
                    for (int i = 0; i < 40; i++) //petrify dust
                    {
                        int d = Dust.NewDust(Main.LocalPlayer.Center, 0, 0, DustID.Stone, 0f, 0f, 0, default, 2f);
                        Main.dust[d].velocity *= 3f;
                    }

                    Main.LocalPlayer.AddBuff(BuffID.Stoned, 150);
                    if (Main.LocalPlayer.HasBuff(BuffID.Stoned))
                        Main.LocalPlayer.AddBuff(BuffID.Featherfall, 150);

                    Projectile.NewProjectile(NPC.GetSource_FromThis(), Main.LocalPlayer.Center, new Vector2(0, -1), ModContent.ProjectileType<DeviMedusa>(), 0, 0, Main.myPlayer);
                }
            }
            void MedusaRay()
            {
                ref float FirstFrameCheck = ref NPC.localAI[0];
                ref float StoredRotation = ref NPC.localAI[1];
                ref float PulseCounter = ref NPC.ai[3];

                if (FirstFrameCheck == 0)
                {
                    StrongAttackTeleport();

                    FirstFrameCheck = 1;
                    NPC.velocity = Vector2.Zero;

                    if (ModeHandler.EternityMode && FargoSoulsUtil.HostCheck) //spawn ritual for strong attacks
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviRitual>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, NPC.whoAmI);

                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviDeathrayStaff>(),
                                0, 0f, Main.myPlayer, NPC.whoAmI, -60 * 5);
                }

                if (PulseCounter < 7)
                {
                    if (ModeHandler.EternityMode)
                    {
                        float increment = 0.4f;
                        if (PulseCounter < 4 && !ModeHandler.MasochistMode)
                            increment = 0.2f;
                        Timer += increment;
                        SubTimer += increment;
                    }

                    if (ModeHandler.MasochistMode)
                    {
                        Timer += 0.6f;
                        SubTimer += 0.6f;
                    }
                }

                if (PulseCounter < 6)
                    StoredRotation = NPC.SafeDirectionTo(player.Center).ToRotation(); //store for aiming ray

                if (++SubTimer > 60)
                {
                    SubTimer = 0;
                    //only make rings in p2 and before firing ray
                    if (Phase > 1 && PulseCounter < 7)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartCast, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            const int max = 12;
                            int damage = FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage);
                            for (int i = 0; i < max; i++)
                            {
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, 6f * NPC.SafeDirectionTo(player.Center).RotatedBy(2 * Math.PI / max * i),
                                    ModContent.ProjectileType<DeviHeart>(), damage, 0f, Main.myPlayer);
                            }
                        }
                    }

                    if (++PulseCounter == 1)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.DeviDeathray with { Pitch = -0.2f}, NPC.Center);
                    }
                    if (PulseCounter < 4) //medusa warning
                    {
                        NPC.netUpdate = true;
                    }
                    else if (PulseCounter == 4) //petrify
                    {
                        //TryPetrify(player);
                    }
                    else if (PulseCounter < 7) //ray warning
                    {
                        NPC.netUpdate = true;

                        for (int i = 0; i < 40; i++)
                        {
                            Vector2 velocity = 10f * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 40 * i);
                            ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center, Velocity = velocity, DrawColor = Color.Lerp(Color.White, Color.DeepPink, Main.rand.NextFloat()) * 0.4f, Lifetime = 30, AdjustToLightColor = true, Scale = new(1.2f) };
                            SparkleParticleEmitter.SpawnSmallSparkleWithBloom(p, null, velocity.X * 0.1f, Color.Pink, 0.1f, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeNPCs);
                        }

                        if (PulseCounter == 5 && FargoSoulsUtil.HostCheck)
                        {
                            
                        }

                        if (PulseCounter == 6 && FargoSoulsUtil.HostCheck) //final warning
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.UnitX.RotatedBy(StoredRotation), ModContent.ProjectileType<DeviDeathraySmall>(),
                                0, 0f, Main.myPlayer, 0f, NPC.whoAmI);
                        }
                    }
                    else if (PulseCounter == 7) //fire deathray
                    {
                        NPC.velocity = -3f * Vector2.UnitX.RotatedBy(StoredRotation);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.UnitX.RotatedBy(StoredRotation), ModContent.ProjectileType<DeviBigDeathray>(),
                                FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, NPC.whoAmI);
                        }

                        const int ring = 160;
                        for (int i = 0; i < ring; ++i)
                        {
                            Vector2 vector2 = (-Vector2.UnitY.RotatedBy(i * 3.14159274101257 * 2 / ring) * new Vector2(8f, 16f)).RotatedBy(NPC.velocity.ToRotation());
                            ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center, Velocity = vector2 * 1.3f, DrawColor = Color.Lerp(Color.White, Color.DeepPink, Main.rand.NextFloat()) * 0.4f, Lifetime = 30, AdjustToLightColor = true, Scale = new(0.8f) };
                            SparkleParticleEmitter.SpawnBigSparkleWithBloom(p, null, vector2.X * 0.1f, Color.Pink, 0.1f, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeNPCs);
                            /*int index2 = Dust.NewDust(NPC.Center, 0, 0, DustID.CrystalPulse2, 0.0f, 0.0f, 0, new Color(), 1f);
                            Main.dust[index2].scale = 5f;
                            Main.dust[index2].noGravity = true;
                            Main.dust[index2].position = NPC.Center;
                            Main.dust[index2].velocity = vector2 * 3f;*/
                        }
                    }
                }

                if (PulseCounter < 7) //charge up dust
                {
                    float num1 = 0.99f;
                    if (PulseCounter >= 1f)
                        num1 = 0.79f;
                    if (PulseCounter >= 2f)
                        num1 = 0.58f;
                    if (PulseCounter >= 3f)
                        num1 = 0.43f;
                    if (PulseCounter >= 4f)
                        num1 = 0.33f;
                    for (int i = 0; i < 9; ++i)
                    {
                        if (Main.rand.NextFloat() >= num1)
                        {
                            float f = Main.rand.NextFloat() * 6.283185f;
                            float num2 = Main.rand.NextFloat();
                            ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center + f.ToRotationVector2() * (110 + 600 * num2), Velocity = (f - 3.141593f).ToRotationVector2() * (14 + 8 * num2), DrawColor = Color.Lerp(Color.White, Color.DeepPink, Main.rand.NextFloat()) * 0.4f, Lifetime = 40, AdjustToLightColor = true, Scale = new(0.33f, 1f)};
                            SparkParticleEmitter.SpawnSparkWithBloom(p, Color.DeepPink, 0.1f, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeNPCs);
                        }
                    }
                }

                if (StoredRotation != 0)
                    NPC.direction = NPC.spriteDirection = Math.Sign(StoredRotation.ToRotationVector2().X);

                if (++Timer > 600)//(Phase > 1 ? 540 : 600))
                {
                    GetNextAttack();
                }
            }
            void SparklingLove()
            {
                if (Timer == 1)
                {
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Deviantt/DeviAxeSizeup" + Main.rand.Next(1, 3)), NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DeviAxeSlam>(), (int)(projectileDamage * 1.5f), 0f, Main.myPlayer, NPC.whoAmI);
                }
                Timer++;
                if (Timer > 60 && !Main.projectile.Any(p => p.TypeAlive<DeviAxeSlam>() && p.ai[0] == NPC.whoAmI))
                {
                    hatless = false;
                    GetNextAttack();
                }
            }
            void Pause()
            {
                hatless = false;
                NPC.dontTakeDamage = false;

                targetPos = player.Center + player.SafeDirectionTo(NPC.Center) * 200;
                Movement(targetPos, 0.06f);
                if (NPC.Distance(player.Center) < 200)
                    Movement(targetPos, 0.02f);

                int delay = 180;
                if (ModeHandler.MasochistMode)
                    delay -= 40;
                if (ModeHandler.EternityMode)
                    delay -= 70;
                if (Phase <= 1)
                    delay -= 50;
                if (++Timer > delay)
                {
                    NPC.netUpdate = true;
                    State = 16; //placeholder
                    Timer = 0;
                    SubTimer = 0;
                    NPC.ai[3] = 0;
                    NPC.localAI[0] = 0;
                    NPC.localAI[1] = 0;

                    if (!ignoreMoney && NPC.extraValue > Item.buyPrice(platinumToBribe))
                    {
                        State = 17;
                    }
                    else
                    {
                        //if (State > 0)
                        //State = (float)DevianttAttackTypes.GeyserRain;
                        State = attackQueue[(int)AttackIndex];

                        int threshold = attackQueue.Length; //only do super attacks in emode p2
                        if (Phase <= 1 || !ModeHandler.EternityMode)
                            threshold -= 1;
                        if (++AttackIndex >= threshold)
                        {
                            AttackIndex = Phase > 1 ? 1 : 0;
                            RefreshAttackQueue();
                        }
                    }
                }
            }
            void Bribery()
            {
                NPC.dontTakeDamage = true;
                NPC.velocity *= 0.95f;
                if (NPC.timeLeft < 600)
                    NPC.timeLeft = 600;

                if (NPC.buffType[0] != 0)
                    NPC.DelBuff(0);

                Rectangle displayPoint = new(NPC.Hitbox.Center.X, NPC.Hitbox.Center.Y - NPC.height / 4, 2, 2);

                if (Timer == 0)
                {
                    if (FargoSoulsUtil.HostCheck) //clear my arena
                    {
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            if (Main.projectile[i].active && Main.projectile[i].type == ModContent.ProjectileType<DeviRitual>() && Main.projectile[i].ai[1] == NPC.whoAmI)
                            {
                                Main.projectile[i].Kill();
                            }
                        }
                    }
                }
                else if (Timer == 60)
                {
                    CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Line1"));
                }
                else if (Timer == 150)
                {
                    CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Line2"), true);
                }
                else if (Timer == 300)
                {
                    CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Line3"), true);
                }
                else if (Timer == 450)
                {
                    if (WorldSavingSystem.DownedDevi)
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Accept1"));
                    }
                    else
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Reject1"), true);
                    }
                }
                else if (Timer == 600)
                {
                    if (WorldSavingSystem.DownedDevi)
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Accept2"), true);
                    }
                    else
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Reject2"), true);

                        SoundEngine.PlaySound(SoundID.Item28, player.Center);
                        Vector2 spawnPos = NPC.Center + Vector2.UnitX * NPC.width * 2 * (player.Center.X < NPC.Center.X ? -1 : 1);
                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(spawnPos, 0, 0, DustID.RainbowTorch, 0, 0, 0, default, 1f);
                            Main.dust[d].noGravity = true;
                            Main.dust[d].velocity *= 6f;
                        }
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, -1, -21);

                            Item.NewItem(NPC.GetSource_Loot(), spawnPos, ItemID.PlatinumCoin, platinumToBribe);
                        }
                    }

                    NPC.extraValue -= Item.buyPrice(platinumToBribe);
                }
                else if (Timer == 900)
                {
                    if (ModeHandler.MasochistMode)
                    {
                        TryPetrify(player);
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Maso"), true);
                    }
                    else if (WorldSavingSystem.DownedDevi)
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Accept3"), true);
                    }
                    else
                    {
                        CombatText.NewText(displayPoint, Color.HotPink, Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DeviBoss.Bribe.Reject3"), true);
                    }
                }

                int endTime = 1050;
                if (ModeHandler.MasochistMode)
                {
                    if (Timer >= 960 && Timer <= endTime && Timer % 10 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.DirectionTo(player.Center).RotatedByRandom(MathHelper.ToRadians(45)), ModContent.ProjectileType<DeviBigDeathray>(),
                            FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, NPC.whoAmI);
                    }

                    endTime += 180;
                }

                if (++Timer > endTime)
                {
                    ignoreMoney = true;
                    if (WorldSavingSystem.DownedDevi && !ModeHandler.MasochistMode)
                    {
                        NPC.life = 0;
                        NPC.checkDead();
                    }
                    else
                    {
                        State = 16;
                        Timer = 0;
                        NPC.velocity = 20f * NPC.DirectionFrom(player.Center);
                    }
                    NPC.netUpdate = true;
                }
            }
            #endregion
        }
        public bool CanPetrify(Player player) =>
            player.active && !player.dead && !player.ghost &&
            NPC.Distance(player.Center) < 3000 && Collision.CanHitLine(NPC.Center, 0, 0, player.Center, 0, 0) &&
            Math.Sign(player.direction) == Math.Sign(NPC.Center.X - player.Center.X);
        #endregion
        #region Other Overrides

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            target.FargoSouls().HexedInflictor = NPC.whoAmI;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {

        }
        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            if (State != 8)
                return false;

            CooldownSlot = ImmunityCooldownID.Bosses;

            return NPC.Distance(FargoSoulsUtil.ClosestPointInHitbox(target, NPC.Center)) < Player.defaultHeight;
        }

        public override bool CanHitNPC(NPC target)
        {
            if (target.type == ModContent.NPCType<Deviantt>()
                || target.type == ModContent.NPCType<Abominationn>()
                || target.type == ModContent.NPCType<Deviantt>())
                return false;

            return base.CanHitNPC(target);
        }

        public override bool CheckDead()
        {
            if (State == -2 && Timer >= 180)
                return true;

            NPC.life = 1;
            NPC.active = true;

            if (Phase < 2)
            {
                Phase = 2;
            }
            if (FargoSoulsUtil.HostCheck && State > -2)
            {
                State = -2;
                Timer = 0;
                SubTimer = 0;
                NPC.ai[3] = 0;
                NPC.localAI[0] = 0;
                NPC.localAI[1] = 0;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
                FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);
            }
            return false;
        }

        public override void OnKill()
        {
            base.OnKill();

            if (!playerInvulTriggered && ModeHandler.EternityMode)
            {
                if (Main.bloodMoon && SoulConfig.Instance.PatreonTopHat)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox, ModContent.ItemType<VermillionTopHat>());
            }

            WorldSavingSystem.SetDeviDowned();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);

            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ModContent.ItemType<DeviatingEnergy>(), 1, 30, 30));
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<DeviBag>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DeviTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<DeviRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<ChibiHat>(), 4));

            LeadingConditionRule emodeRule = new(new EModeDropCondition());
            emodeRule.OnSuccess(FargoSoulsUtil.BossBagDropCustom(ModContent.ItemType<SparklingAdoration>()));
            npcLoot.Add(emodeRule);
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }

        public static int hatfulIndex, hatlessIndex;

        public static void LoadHeadIcon()
        {
            string hatfulPath = FargoTexture.Content.Bosses.DeviBoss.DeviBoss_Head_Boss.KEY;
            string hatlessPath = FargoTexture.Content.Bosses.DeviBoss.DeviBoss_Head_Boss_Hatless.KEY;
            FargowiltasSouls.Instance.AddBossHeadTexture(hatlessPath);
            hatfulIndex = ModContent.GetModBossHeadSlot(hatfulPath);
            hatlessIndex = ModContent.GetModBossHeadSlot(hatlessPath);
        }

        public override void BossHeadSlot(ref int index)
        {
            if (hatless)
                index = hatlessIndex;
            else
                index = hatfulIndex;

            base.BossHeadSlot(ref index);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[NPC.type] * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 position = NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY);
            //hatless = true;

            int frame = NPC.frame.Y / NPC.frame.Height;
            Rectangle rectangle = new(80 * RetrieveProperXFrame(), 64 * frame, 80, 64);

            Vector2 origin2 = rectangle.Size() / 2f;

            bool glowAura = NPC.localAI[3] > 0 && ModeHandler.EternityMode;

            if (glowAura)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);

                Terraria.Graphics.Shaders.ArmorShaderData shader = Terraria.Graphics.Shaders.GameShaders.Armor.GetShaderFromItemId(ItemID.PinkDye);
                shader.Apply(NPC, new Terraria.DataStructures.DrawData?());
            }

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = glowAura ? new Color(255, 255, 255, 75) : drawColor;
                color27 = NPC.GetAlpha(color27);
                color27 *= 0.75f;
                color27 *= (float)(NPCID.Sets.TrailCacheLength[Type] - i) / NPCID.Sets.TrailCacheLength[Type];
                Vector2 value4 = NPC.oldPos[i];
                float num165 = NPC.oldRot[i];
                Main.EntitySpriteDraw(texture, value4 + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, NPC.scale, SpriteEffects.None, 0);
            }

            if (glowAura)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
            
            //Main.NewText(NPC.GetAlpha(drawColor));
            Main.EntitySpriteDraw(texture, position, new Microsoft.Xna.Framework.Rectangle?(rectangle), NPC.GetAlpha(drawColor), NPC.rotation, origin2, NPC.scale, SpriteEffects.None, 0);
            if (!NPC.IsABestiaryIconDummy)
                DrawLightBeam(spriteBatch, position);

            // Draw borders if needed.
            if (!NPC.IsABestiaryIconDummy && DrawRuneBorders)
                DrawBorders(spriteBatch, position);

            return false;

            static void DrawBorders(SpriteBatch spriteBatch, Vector2 position)
            {
                // Inner ring.
                Color innerColor = Color.Red;
                innerColor.A = 0;
                float radius = FargoTexture.AdditiveTextures.HardEdgeRing.Asset.Width() / 2;
                int size = ModeHandler.MasochistMode ? 200 : 150;
                float scale = size / radius;

                spriteBatch.Draw(FargoTexture.AdditiveTextures.HardEdgeRing.Asset.Value, position, null, innerColor * 0.7f, 0f, FargoTexture.AdditiveTextures.HardEdgeRing.Asset.Value.Size() * 0.5f, scale, SpriteEffects.None, 0f);

                // Outer ring.
                Color outerColor = Color.Green;
                outerColor.A = 0;
                spriteBatch.Draw(FargoTexture.AdditiveTextures.SoftEdgeRing.Asset.Value, position, null, outerColor * 0.7f, 0f, FargoTexture.AdditiveTextures.SoftEdgeRing.Asset.Value.Size() * 0.5f, 2.05f, SpriteEffects.None, 0f);
            }

            void DrawLightBeam(SpriteBatch spriteBatch, Vector2 position)
            {
                DeviSky sky = (DeviSky)SkyManager.Instance["FargowiltasSouls:DeviSky"];
                if (!sky.IsLoaded)
                    return;

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

                if (IntroTimer >= 0)
                {
                    float introLerper = IntroTimer / 90f;

                    Vector2 endPos = Main.screenPosition + Vector2.UnitX * Main.screenWidth;
                    float distance = Vector2.Distance(position, endPos);
                    Color color = Color.White with { A = 0 } * 0.2f;

                    var texture = sky.Texture_Light.Value;
                    Vector2 origin = texture.Size() * 0.5f;
                    origin.Y += 125;

                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 offset = Vector2.UnitX * i;
                        offset *= 400f * MathF.Pow(1f - introLerper, 2f);
                        offset = offset.RotatedBy(MathHelper.PiOver2 * 4.7f * MathF.Pow(introLerper, 1f));

                        float rotation = position.DirectionTo(endPos - Main.screenPosition).ToRotation() + MathHelper.PiOver2;
                        spriteBatch.Draw(texture, position + offset, null, color * MathF.Pow(introLerper, 0.5f), rotation, origin, 1.7f, SpriteEffects.None, 0);
                    }

                    
                }
                else
                {
                    Vector2 endPos = Main.screenPosition + Vector2.UnitX * Main.screenWidth;
                    float distance = Vector2.Distance(position, endPos);
                    Color color = Color.White with { A = 0 } * 0.2f;

                    var texture = sky.Texture_Light.Value;
                    Vector2 origin = texture.Size() * 0.5f;
                    origin.Y += 125;

                    float rotation = position.DirectionTo(endPos - Main.screenPosition).ToRotation() + MathHelper.PiOver2;
                    spriteBatch.Draw(texture, position, null, color, rotation, origin, 1.7f, SpriteEffects.None, 0);
                }


                spriteBatch.ResetToDefault();
            }
        }
        #endregion
        #region Help Methods

        public int RetrieveProperXFrame(int frameX = 0)
        {
            int frame = frameX;
            bool faceRight = NPC.spriteDirection == 1;
            if (hatless)
                frame += 2;
            if (faceRight)
                frame += 1;
            return frame;
        }

        private void GetNextAttack()
        {
            NPC.TargetClosest();
            NPC.netUpdate = true;
            State = 16;
            Timer = 0;
            SubTimer = 0;
            NPC.ai[3] = 0;
            NPC.localAI[0] = 0;
            NPC.localAI[1] = 0;
        }
        public static List<int> AttacksSmall = [1, 2, 3, 4, 5, 6, 7, 8, 9]; // 10 is dg, removed
        public static List<int> AttacksBig = [11, 14, 15]; // 13 is moth rain, removed
        private void RefreshAttackQueue()
        {
            NPC.netUpdate = true;

            int[] newQueue = new int[4];
            for (int i = 0; i < 3; i++)
            {
                bool starter = false;
                if (i == 0)
                {
                    newQueue[i] = 2;
                    starter = true;
                }
                else
                    newQueue[i] = Main.rand.NextFromCollection(AttacksSmall);

                if (!starter)
                {
                    bool repeat = false;
                    if (newQueue[i] == 8) //npc is the middle of an attack pattern, dont pick it
                        repeat = true;
                    for (int j = 0; j < 3; j++) //cant pick attack that's queued in the previous set
                        if (newQueue[i] == attackQueue[j])
                            repeat = true;
                    for (int j = i; j >= 0; j--) //can't pick attack that's already queued in npc set
                        if (i != j && newQueue[i] == newQueue[j])
                            repeat = true;

                    if (repeat) //retry npc one if needed
                        i--;
                }
            }

            do
            {
                newQueue[3] = Main.rand.NextFromCollection(AttacksBig);
            }
            while (newQueue[3] == attackQueue[3] || newQueue[3] == lastStrongAttack || newQueue[3] == 15 && Phase <= 1);

            if (Phase > 1)
                lastStrongAttack = attackQueue[3]; //a strong attack can't be used again for the next 2 checks
            attackQueue = newQueue;

            /*Main.NewText("queue: "
                + attackQueue[0].ToString() + " "
                + attackQueue[1].ToString() + " "
                + attackQueue[2].ToString() + " "
                + attackQueue[3].ToString());*/
        }

        private bool AliveCheck(Player player)
        {
            if ((!player.active || player.dead || Vector2.Distance(NPC.Center, player.Center) > 5000f) && Phase > 0)
            {
                NPC.TargetClosest();
                player = Main.player[NPC.target];
                if (!player.active || player.dead || Vector2.Distance(NPC.Center, player.Center) > 5000f)
                {
                    if (NPC.timeLeft > 30)
                        NPC.timeLeft = 30;
                    NPC.velocity.Y -= 1f;
                    if (NPC.timeLeft == 1)
                    {
                        if (NPC.position.Y < 0)
                            NPC.position.Y = 0;
                        if (FargoSoulsUtil.HostCheck && !NPC.AnyNPCs(ModContent.NPCType<Deviantt>()))
                        {
                            FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);
                            int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<Deviantt>());
                            if (n != Main.maxNPCs)
                            {
                                Main.npc[n].homeless = true;
                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                            }
                        }
                    }
                    return false;
                }
            }
            if (NPC.timeLeft < 600)
                NPC.timeLeft = 600;
            return true;
        }

        private bool Phase2Check()
        {
            if (Phase > 1)
                return false;

            if (NPC.life < NPC.lifeMax * (ModeHandler.EternityMode && !ModeHandler.MasochistMode ? 0.66 : 0.5) && Main.expertMode)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    State = -1;
                    Timer = 0;
                    SubTimer = 0;
                    NPC.ai[3] = 0;
                    NPC.localAI[0] = 0;
                    NPC.localAI[1] = 0;
                    NPC.netUpdate = true;

                    FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);
                }
                return true;
            }
            return false;
        }

        private void Movement(Vector2 targetPos, float speedModifier, float cap = 12f)
        {
            if (Math.Abs(NPC.Center.X - targetPos.X) > 10)
            {
                if (NPC.Center.X < targetPos.X)
                {
                    NPC.velocity.X += speedModifier;
                    if (NPC.velocity.X < 0)
                        NPC.velocity.X += speedModifier * 2;
                }
                else
                {
                    NPC.velocity.X -= speedModifier;
                    if (NPC.velocity.X > 0)
                        NPC.velocity.X -= speedModifier * 2;
                }
            }
            if (NPC.Center.Y < targetPos.Y)
            {
                NPC.velocity.Y += speedModifier;
                if (NPC.velocity.Y < 0)
                    NPC.velocity.Y += speedModifier * 2;
            }
            else
            {
                NPC.velocity.Y -= speedModifier;
                if (NPC.velocity.Y > 0)
                    NPC.velocity.Y -= speedModifier * 2;
            }
            if (Math.Abs(NPC.velocity.X) > cap)
                NPC.velocity.X = cap * Math.Sign(NPC.velocity.X);
            if (Math.Abs(NPC.velocity.Y) > cap)
                NPC.velocity.Y = cap * Math.Sign(NPC.velocity.Y);
        }

        private void TeleportDust()
        {
            for (int index1 = 0; index1 < 25; ++index1)
            {
                ParticleSpawnSettings settings = new() { SpawnPosition = NPC.Center, Velocity = Main.rand.NextVector2Circular(8, 8), DrawColor = Color.Pink, Scale = Vector2.One, Lifetime = 50, Rotation = 0 };
                SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                HeartParticle.Spawn(NPC.Center, Main.rand.NextVector2Circular(12, 12), 0f, Color.Red, 1.5f, 35, false);
            }
        }

        private static bool ProjectileExists(int id, int type)
        {
            return id > -1 && id < Main.maxProjectiles && Main.projectile[id].active && Main.projectile[id].type == type;
        }
        #endregion
    }
}