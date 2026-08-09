using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Corruption;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SolarEclipse;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EaterOfWorlds;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.KingSlime;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Humanizer;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json.Linq;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static FargowiltasSouls.Content.Bosses.MutantBoss.MutantBoss;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class EaterofWorlds : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.EaterofWorldsHead, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail);

        // when segments become head, these variables exist to make them retain their velocity
        static Dictionary<int, int> oldType = []; // indexed by whoami, since the npc loses this instance when it becomes head
        static Dictionary<int, Vector2> oldVelocity = [];
        Vector2 oldPos = Vector2.Zero;
        

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.CursedInferno] = true;
        }

        public static void CheckReset()
        {
            if (!NPC.AnyNPCs(NPCID.EaterofWorldsHead))
            {
                oldType = [];
                oldVelocity = [];
                //EaterofWorldsHead.Attack = 0;
                //EaterofWorldsHead.OldAttack = 0;
                //EaterofWorldsHead.Timer = 0;
                //EaterofWorldsHead.AvailableAttacks = [];
            }
        }

        public override bool SafePreAI(NPC npc)
        {
            if (oldType.TryGetValue(npc.whoAmI, out int value) && npc.type != value && npc.type == NPCID.EaterofWorldsHead)
            {
                npc.velocity = oldVelocity[npc.whoAmI];
                if (npc.TryGetGlobalNPC<EaterofWorldsHead>(out var head)) // skip the spawn timer, go straight to attack AI
                {
                    head.SpawnTimer = 60;
                }
                npc.netUpdate = true;
            }

            oldType[npc.whoAmI] = npc.type;
            oldVelocity[npc.whoAmI] = npc.Center - oldPos;
            oldPos = npc.Center;

            return base.SafePreAI(npc);
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {

            base.ModifyIncomingHit(npc, ref modifiers);
        }


        public override bool CheckDead(NPC npc)
        {

            int count = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].active && i != npc.whoAmI && (Main.npc[i].type == NPCID.EaterofWorldsHead || Main.npc[i].type == NPCID.EaterofWorldsBody || Main.npc[i].type == NPCID.EaterofWorldsTail))
                    count++;
            }

            if (count > 2)
                return false;

            return base.CheckDead(npc);
        }
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen >= 0)
                return;
            npc.lifeRegen /= 2;
            damage /= 2;
        }

        public override void SafeModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            base.SafeModifyHitByItem(npc, player, item, ref modifiers);

            if (EaterofWorldsHead.HaveSpawnDR > 0)
                modifiers.FinalDamage /= 10;
        }

        public override void SafeModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            base.SafeModifyHitByProjectile(npc, projectile, ref modifiers);

            if (EaterofWorldsHead.HaveSpawnDR > 0)
                modifiers.FinalDamage /= projectile.numHits + 1;

            //if (projectile.FargoSouls().IsAHeldProj)
            //    modifiers.FinalDamage *= 0.8f;
        }

        public override void SafeOnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            base.SafeOnHitByProjectile(npc, projectile, hit, damageDone);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<RottingBuff>(), 60 * 3);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
            if (npc.boss)
                WorldSavingSystem.DownedEater = true;
        }
        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadNPCSprite(recolor, npc.type);
        }
    }

    public class EaterofWorldsHead : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.EaterofWorldsHead);

        // default
        public NPC? NPC = null; // who am i
        public int MyIndex; // which head am i
        public int HeadCount; // how many head
        public bool firstEater;
        public Player? Target => Main.player[NPC.target];
        public bool DroppedSummon;
        public static int HaveSpawnDR;
        public int NoSelfDestructTimer = 15;
        public static int SpecialCountdownTimer;

        public static int UndergroundLength = 600;

        public int SpawnTimer = 0;

        public bool NoDespawn = false;

        // attack stuff
        public int Attack;
        public int OldAttack;
        public int Timer;
        public List<Attacks> AvailableAttacks = [];
        public int AttackTimer;
        public Vector2 TargetPos;
        public bool AdjustSegments;
        public float AdjustSegmentsSpeed;
        public static int SmallAttack;
        public static int SmallsInAttack;
        public bool IsSmall = false;
        public int GroundTelegraphTime;

        public int UTurnTotalSpacingDistance;
        public int UTurnIndividualSpacingPosition;
        public int UTurnStoredTargetX;

        public enum Attacks
        {
            DefaultMovement, //gonna try not to use
            Burrow, //hide underground (or off screen whichever closest) and bring segments with
            Wall, //straight up near the edge of the screen, shoot vile spits horizontally
            LongSlam, // straight up from under player, predictive slam down
            ArcingMotion, //arc to ~players level and shoot vile spits
            SmallWait, //like burrow but for small worms waiting for the next attack
            OrbTeleport, //become invis, teleport near player, shadow orb visual, break out and charge toward player
            RandomLeapOut, //choose a random offset from the player and leap straight up out of the ground
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            int firstEater = NPC.FindFirstNPC(npc.type);
            if (npc.whoAmI == firstEater)
            {
                binaryWriter.Write(Attack);
                binaryWriter.Write(OldAttack);
            }
            binaryWriter.Write(SpawnTimer);
            binaryWriter.Write(AttackTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            int firstEater = NPC.FindFirstNPC(npc.type);
            if (npc.whoAmI == firstEater)
            {
                Attack = binaryReader.ReadInt32();
                OldAttack = binaryReader.ReadInt32();
            }
            SpawnTimer = binaryReader.ReadInt32();
            AttackTimer = binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.damage = (int)(npc.damage * 4.0 / 3.0);
        }
        public override void OnKill(NPC npc)
        {
            if (IsSmall && Attack != (int)Attacks.SmallWait) SmallsInAttack--;
            base.OnKill(npc);
        }
        public override bool CheckActive(NPC npc)
        {
            return !NoDespawn;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (Main.getGoodWorld)
                cooldownSlot = ImmunityCooldownID.Bosses;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }

        public override bool SafePreAI(NPC npc)
        {
            
            EModeGlobalNPC.eaterBoss = npc.whoAmI;
            //FargoSoulsGlobalNPC.boss = npc.whoAmI;
            NoDespawn = false;
            if (GroundTelegraphTime > 0) GroundTelegraphTime--;
            //if (Main.LocalPlayer.active && !Main.LocalPlayer.ghost && !Main.LocalPlayer.dead && npc.Distance(Main.LocalPlayer.Center) < 2000)
            //{
            //Main.LocalPlayer.AddBuff(ModContent.BuffType<LowGroundBuff>(), 2);
            //}

            if (!npc.HasValidTarget || npc.Distance(Main.player[npc.target].Center) > 3500)
            {
                npc.TargetClosest(false);
                if (!npc.HasValidTarget || npc.Distance(Main.player[npc.target].Center) > 3500)
                {
                    // check for other eater heads. if all eater heads have no target or are out of range...
                    if (!Main.npc.Any(otherNpc => otherNpc.active && otherNpc.type == npc.type && otherNpc.HasValidTarget && otherNpc.Distance(Main.player[otherNpc.target].Center) < 3500))
                    {
                        // then try to sync despawn
                        npc.velocity.Y += 0.25f;
                        if (npc.timeLeft > 30)
                            npc.timeLeft = 30;
                    }
                    else if (npc.timeLeft < 30) //otherwise, ensure dont despawn
                    {
                        npc.timeLeft = 30;
                    }
                }
            }

            firstEater = NPC.FindFirstNPC(npc.type) == npc.whoAmI;

            if (firstEater)
            {
                
                // synced timer
                SpecialCountdownTimer++;
                if (HaveSpawnDR > 0)
                    HaveSpawnDR--;

                int num = 2;
                int num2 = NPC.GetEaterOfWorldsSegmentsCount() + num;
                int hp = 0;
                int max = npc.lifeMax * num2;
                for (int i = 0; i < 200; i++)
                {
                    NPC nPC2 = Main.npc[i];
                    if (nPC2.active && nPC2.type >= NPCID.EaterofWorldsHead && nPC2.type <= NPCID.EaterofWorldsTail)
                    {
                        hp += nPC2.life;
                    }
                }
                float fraction = (float)hp / max;
            }
            if (NoSelfDestructTimer <= 0)
            {
                if (FargoSoulsUtil.HostCheck && SpecialCountdownTimer % 6 == 3) //chose this number at random to avoid edge case
                {
                    //die if segment behind me is invalid
                    int ai0 = (int)npc.ai[0];
                    if (!(ai0 > -1 && ai0 < Main.maxNPCs && Main.npc[ai0].active && Main.npc[ai0].ai[1] == npc.whoAmI
                        && (Main.npc[ai0].type == NPCID.EaterofWorldsBody || Main.npc[ai0].type == NPCID.EaterofWorldsTail)))
                    {
                        //Main.NewText("ai0 npc invalid");
                        npc.life = 0;
                        npc.HitEffect();
                        npc.checkDead();
                        npc.active = false;
                        npc.netUpdate = false;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                        return false;
                    }
                }
            }
            else
            {
                NoSelfDestructTimer--;
            }
            

            bool ret = false;

            NPC = npc;
            int index = 0;
            foreach (NPC head in Main.ActiveNPCs)
            {
                if (head.TypeAlive(NPCID.EaterofWorldsHead))
                {
                    if (head.whoAmI == npc.whoAmI)
                        break;
                    index++;
                }
            }
            MyIndex = index;
            HeadCount = NPC.CountNPCS(NPCID.EaterofWorldsHead);

            if (!NPC.HasPlayerTarget)
                return true;
            NPC next = Main.npc[(int)NPC.ai[0]];
            for (int i = 0; i < 15; i++)
            {
                
                
                if (next.type == NPCID.EaterofWorldsTail)
                {
                    
                    IsSmall = true;
                    break;
                }
                next = Main.npc[(int)next.ai[0]];
            }
            if (IsSmall && Attack <= (int)Attacks.ArcingMotion)
            {
                AttackTimer = 0;
                Timer = 0;
                Attack = (int)Attacks.SmallWait;
            }
            //if (Attack == (int)Attacks.LongSlam) Attack = (int)Attacks.Wall;
            switch ((Attacks)Attack)
            {
                case Attacks.DefaultMovement:
                    if (SpawnTimer < 30)
                    {
                        ret = true;
                        SpawnTimer++;
                    }
                    else
                        DefaultMovement();
                    break;
                case Attacks.Burrow:
                    if (SpawnTimer < 30)
                    {
                        ret = true;
                        SpawnTimer++;
                    }
                    else
                        BurrowMovement();
                    return false;
                    break;
                case Attacks.LongSlam:
                    LongSlam();
                    return false;
                    break;
                case Attacks.Wall:
                    Wall();
                    return false;
                    break;
                case Attacks.ArcingMotion:
                    ArcingMotion();
                    return false;
                    break;
                case Attacks.SmallWait:
                    SmallWait();
                    return false;
                    break;
                case Attacks.OrbTeleport:
                    OrbTeleport();
                    return false;
                    break;
                case Attacks.RandomLeapOut:
                    RandomLeapOut();
                    return false;
                    break;
                default:
                    ret = true;
                    break;
            }
            if (AdjustSegments && AdjustSegmentsSpeed < 0.2f) AdjustSegmentsSpeed += 0.01f;
            else if (!AdjustSegments) AdjustSegmentsSpeed = 0;

            EModeUtils.DropSummon(npc, ItemID.WormFood, NPC.downedBoss2, ref DroppedSummon);

            if (!ret) // default stuff that has to happen anyway
            {
                if (NPC.velocity != Vector2.Zero)
                    NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            }

            return ret;
        }
        public void RandomLeapOut()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            AttackTimer++;
            if (Timer == 0)
            {
                TargetPos = Target.Center + new Vector2(Main.rand.Next(-800, 800), 600);
                Timer = 1;
            }
            if (Timer == 1)
            {
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, TargetPos, NPC.velocity, 0.6f, 0.6f);
                if (AttackTimer >= 200 || NPC.Distance(TargetPos) < 100)
                {
                    Timer = 2;
                    AttackTimer = 0;
                }
            }
            if (Timer == 2)
            {
                if (AttackTimer == 1)
                    NPC.velocity = new Vector2(0, -17);
                if (AttackTimer > 60)
                {
                    if (NPC.velocity.Y < 30)
                        NPC.velocity.Y += 1;
                    NPC.velocity.X *= 0.95f;
                }
                if (AttackTimer == 70) NPC.velocity.X = 5 * (Main.rand.NextBool() ? 1 : -1);
                if (AttackTimer > 120 || (CheckTiles() && NPC.velocity.Y > 10))
                {
                    if (CheckTiles() && NPC.velocity.Y >= 25)
                    {
                        SpikesFromSlam();
                    }
                    AttackTimer = 0;
                    Attack = (int)Attacks.SmallWait;
                    Timer = 0;
                    SmallsInAttack--;
                    if (SmallsInAttack == 0)
                    {
                        ChooseNewSmallAttack();
                    }
                }
            }
        }
        public void OrbTeleport()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            AttackTimer++;
            if (Timer == 0)
            {
                AttackTimer = Main.rand.Next(-60, 0);
                Timer = 1;
                //NPC.velocity = Vector2.Zero;
            }
            
            if (Timer == 1)
            {
                
                if (AttackTimer == 0)
                {
                    NPC.Opacity = 0;
                    NPC.Center = Target.Center + new Vector2(Main.rand.Next(-500, 500), Main.rand.Next(-500, -200));
                    NPC next = Main.npc[(int)NPC.ai[0]];
                    for (int i = 0; i < 20; i++)
                    {
                        if (next != null && next.active && (next.type == NPCID.EaterofWorldsBody || next.type == NPCID.EaterofWorldsTail))
                        {
                            next.Center = NPC.Center;
                            next.Opacity = 0;
                        }
                        next = Main.npc[(int)next.ai[0]];
                    }
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                }
                if (AttackTimer == 100)
                {
                    NPC.velocity = NPC.DirectionTo(Target.Center) * 15;
                    NPC next = Main.npc[(int)NPC.ai[0]];
                    NPC.Opacity = 1;
                    for (int i = 0; i < 20; i++)
                    {
                        if (next != null && next.active && (next.type == NPCID.EaterofWorldsBody || next.type == NPCID.EaterofWorldsTail))
                        {
                            next.Opacity = 1;
                            next.Center = NPC.Center + new Vector2(0,i).RotatedBy(NPC.velocity.ToRotation());
                        }
                        next = Main.npc[(int)next.ai[0]];
                    }
                    SoundEngine.PlaySound(SoundID.Shatter, NPC.Center);
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustDirect(NPC.Center, 1, 1, DustID.Corruption, Alpha: 100, Scale: 2);
                        d.velocity = new Vector2(0, Main.rand.NextFloat(0,5)).RotatedByRandom(MathHelper.TwoPi);
                        Gore.NewGoreDirect(NPC.GetSource_FromAI(), NPC.Center, new Vector2(0, -5).RotatedByRandom(MathHelper.TwoPi), Main.rand.Next(GoreID.Balloon_Purple_1, GoreID.Balloon_Purple_3 + 1));
                    }
                }
                if (AttackTimer > 100)
                {
                    NPC.velocity.Y += 0.1f;
                }
                if (AttackTimer >= 160)
                {
                    Attack = (int)Attacks.SmallWait;
                    SmallsInAttack -= 1;
                    AttackTimer = 0;
                    Timer = 0;
                    if (SmallsInAttack == 0)
                    {
                        ChooseNewSmallAttack();
                    }
                }
            }
        }
        public void ChooseNewSmallAttack()
        {
            SmallAttack = (int)Main.rand.Next([Attacks.RandomLeapOut, Attacks.OrbTeleport]);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].active && Main.npc[i].type == NPCID.EaterofWorldsHead && Main.npc[i].TryGetGlobalNPC<EaterofWorldsHead>(out EaterofWorldsHead head) && head.IsSmall && head.Attack == (int)Attacks.SmallWait)
                {
                    head.Attack = SmallAttack;
                    head.AttackTimer = 0;
                    head.Timer = 0;
                    SmallsInAttack += 1;
                }
            }
            
        }
        public void SmallWait()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            NoDespawn = true;
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, Target.Center + new Vector2(0, 1200), NPC.velocity, 0.6f, 0.6f);
            //SmallsInAttack = 0;
            AttackTimer++;
            if (SmallsInAttack == 0 || AttackTimer >= 200)
            {
                SmallsInAttack = 0;
                ChooseNewSmallAttack();
            }
        }
        public void ArcingMotion()
        {
            AttackTimer++;
            if (Timer == 0)
            {
                if (AttackTimer == 70) GroundTelegraphTime = 120;
                NoDespawn = true;
                int side = NPC.Center.X > Target.Center.X ? 1 : -1;
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, Target.Center, NPC.velocity, 0.5f, 0.4f);
                if (NPC.Distance(Target.Center) < 500 || AttackTimer >= 200)
                {
                    Timer = 1;
                    AttackTimer = 0;
                    
                }
            }
            if (Timer ==1)
            {
                if (!CheckTiles())
                {
                    NPC.velocity.Y += 0.3f;
                    if (NPC.velocity.Y > 0 || AttackTimer >= 200)
                    {
                        Timer = 2;
                        AttackTimer = 0;
                        if (CheckTiles())
                        {
                            Timer = 3;
                        }
                    }
                }
                
            }
            if (Timer == 2)
            {
                if (NPC.velocity.Y < 30)
                    NPC.velocity.Y += 1.5f;
                if (NPC.Distance(Target.Center) > 1000 || CheckTiles() || AttackTimer > 300)
                {
                    AttackTimer = 0;
                    if (CheckTiles())
                    {
                        SpikesFromSlam();
                    }
                    Timer = 3;
                }
            }
            if (Timer == 3)
            {
                if (NPC.velocity.Length() > 0.5f)
                NPC.velocity *= 0.9f;

                NPC next = Main.npc[(int)NPC.ai[0]];
                int segToShoot = Main.rand.Next(10, 50);
                for (int i = 0; i < 200; i++)
                {
                    
                    if (next != null && next.active && next.type == NPCID.EaterofWorldsBody)
                    {
                        if (!Collision.SolidCollision(next.Center, 5, 5) && i == segToShoot && Main.rand.NextBool(8))
                        {
                            NPC spit = NPC.NewNPCDirect(next.GetSource_FromAI(), next.Center, NPCID.VileSpit, 0, 0);
                            spit.velocity = next.DirectionTo(Target.Center) * Main.rand.NextFloat(7, 8);
                            spit.target = 0;
                        }
                        //next.Center += new Vector2(10 * (Main.rand.NextBool() ? 1 : -1), 0);
                        next = Main.npc[(int)next.ai[0]];
                    }
                    else if (!(next != null && next.active && next.type == NPCID.EaterofWorldsBody))
                    {
                        break;
                    }
                }
                    if (AttackTimer >= 200)
                {
                    Attack = (int)Attacks.Burrow;
                    Timer = 0;
                    AttackTimer = 0;
                }


            }
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
        }
        public void LongSlam()
        {
            
            AttackTimer++;
            if (Timer == 0)
            {
                if (AttackTimer == 50) GroundTelegraphTime = 120;
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, Target.Center + new Vector2(0,800), NPC.velocity, 0.6f, 0.6f);
                if (AttackTimer >= 300 || NPC.Distance(Target.Center + new Vector2(0, 800)) < 100)
                {
                    AttackTimer = 0;
                    Timer = 1;
                    
                }
                NoDespawn = true;
            }
            if (Timer == 1)
            {
                
                if (NPC.velocity.Y > -20)
                    NPC.velocity.Y -= 1;
                if (NPC.Distance(Target.Center) > 600)
                {
                    if (Target.Center.X > NPC.Center.X)
                    {
                        NPC.velocity.X += 0.5f;
                        if (NPC.velocity.X < 0) NPC.velocity.X += 1;
                    }
                    if (Target.Center.X < NPC.Center.X)
                    {
                        NPC.velocity.X -= 0.5f;
                        if (NPC.velocity.X > 0) NPC.velocity.X -= 1;
                    }
                }
                NPC.velocity.X *= 0.95f;
                if (NPC.Center.Y < Target.Center.Y || AttackTimer > 300)
                {
                    AttackTimer = 0;
                    Timer = 2;
                }
            }
            if (Timer == 2)
            {
               
                if (AttackTimer == 1) NPC.velocity.Y = -30;
                
                if (NPC.Distance(Target.Center) > 500 && NPC.velocity.Y > 0)
                {
                    NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, Target.Center + Target.velocity*3, NPC.velocity, 0.6f, 0.6f);
                }
                else
                {
                    if (NPC.velocity.Y <= -5)
                        NPC.velocity.Y *= 0.98f;
                    if (NPC.velocity.Y > -5 && NPC.velocity.Y < 30)
                        NPC.velocity.Y += 2;
                }
                 if (((CheckTiles() && NPC.Bottom.Y > Target.Top.Y) || AttackTimer > 200 || NPC.Center.Y > Target.Center.Y + 300) && AttackTimer > 60 && NPC.velocity.Y > 0)
                {
                    if (CheckTiles())
                    {
                        SpikesFromSlam();
                    }
                    AttackTimer = 0;
                    Timer = 0;
                    Attack = (int)Attacks.Burrow;
                }
            }
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
        }
        public void SpikesFromSlam()
        {
            PunchCameraModifier modifier = new PunchCameraModifier(NPC.Center, (((float)MathHelper.PiOver2)).ToRotationVector2(), 10f, 6f, 20, 500f, FullName);
            Main.instance.CameraModifiers.Add(modifier);
            SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Right, Vector2.Zero, ModContent.ProjectileType<EbonstoneSpike>(), 0, 0, -1, MathHelper.ToRadians(10) + NPC.rotation + MathHelper.PiOver2, 1.3f, 1);
            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Left, Vector2.Zero, ModContent.ProjectileType<EbonstoneSpike>(), 0, 0, -1, MathHelper.ToRadians(-10) + NPC.rotation + MathHelper.PiOver2, 1.3f, -1);
            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Right, Vector2.Zero, ModContent.ProjectileType<EbonstoneSpike>(), 0, 0, -1, MathHelper.ToRadians(20) + NPC.rotation + MathHelper.PiOver2, 1f, 1);
            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Left, Vector2.Zero, ModContent.ProjectileType<EbonstoneSpike>(), 0, 0, -1, MathHelper.ToRadians(-20) + NPC.rotation + MathHelper.PiOver2, 1f, -1);
        }
        public void Wall()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

            if (AttackTimer == 0)
            {
                if (Timer == 0)
                    TargetPos = new Vector2(Target.Center.X + 500 * (Main.rand.NextBool() ? 1 : -1), NPC.Center.Y);
                else if (Timer == 1)
                {
                    TargetPos = new Vector2(NPC.Center.X, Target.Center.Y - 300);
                    NPC.velocity.Y = -10;
                }
                AttackTimer++;
            }
            if (Timer < 2) NoDespawn = true;
            if (Timer == 0 && NPC.Distance(TargetPos) < 20)
            {
                GroundTelegraphTime = 120;
                Timer = 1;
                AttackTimer = 0;

            }
            else if (Timer == 1 && NPC.Distance(TargetPos) < 20)
            {
                NPC.rotation = 0;
                AttackTimer++;
                if ((AttackTimer-2) % 80 == 0)
                {
                    
                    NPC next = Main.npc[(int)NPC.ai[0]];
                    for(int i = 0; i < 200; i++)
                    {
                        if (next != null && next.active && next.type == NPCID.EaterofWorldsBody && !Collision.SolidCollision(next.Center, 5, 5))
                        {
                            int dir = Target.Center.X > NPC.Center.X ? 1 : -1;
                            if (!Collision.SolidCollision(next.Center, 5, 5))
                            {
                                NPC spit = NPC.NewNPCDirect(next.GetSource_FromAI(), next.Center, NPCID.VileSpit, 0, 0);
                                spit.velocity = new Vector2(Main.rand.NextFloat(7,8) * dir, Main.rand.NextFloat(-0.2f,0.2f));
                                spit.target = 0;
                            }
                            next.Center += new Vector2(10 * (Main.rand.NextBool() ? 1 : -1), 0);
                            next = Main.npc[(int)next.ai[0]];
                        }
                        else
                            break;
                    }
                    NPC.Center += new Vector2(10 * (Main.rand.NextBool() ? 1 : -1), 0);
                }
                if (AttackTimer > 162)
                {
                    AttackTimer = 0;
                    Timer = 2;
                }
            }else if (Timer == 2)
            {
                if (AttackTimer == 1)
                {
                    NPC.velocity = new Vector2(3 * (NPC.Center.X > Target.Center.X ? -1 : 1), -10);
                }
                if (NPC.velocity.Y < 13) NPC.velocity.Y += 0.5f;
                NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
                AttackTimer++;
                //NPC.rotation -= 0.01f;
                //if (NPC.velocity.Length() < 1) NPC.velocity = (NPC.rotation-MathHelper.PiOver2).ToRotationVector2();
                //if (NPC.velocity.Length() < 7) NPC.velocity *= 1.1f;
                //int dir = Target.Center.X > NPC.Center.X ? 1 : -1;
                //NPC.velocity = NPC.velocity.RotatedBy(dir * 3);
                if (AttackTimer > 70)
                {
                    AttackTimer = 0;
                    Timer = 0;
                    Attack = (int)Attacks.Burrow;
                }
            }
            if (Timer != 2)
            {
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, TargetPos, NPC.velocity, 1f, 0.4f);
            }
        }
        public void BurrowMovement()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            Timer++;
            NoDespawn = true;
            NPC.velocity.X *= 0.95f;
            if (NPC.velocity.Y < 20)
            {
                NPC.velocity.Y += 1;
            }
            if (Target == null)
            {
                return;
            }
            if ((NPC.Center.Y > Target.Center.Y && NPC.Center.Y - Target.Center.Y > 1500) || Timer > 300)
            {
                Attack = (int)Main.rand.Next([Attacks.ArcingMotion, Attacks.Wall, Attacks.LongSlam]);
                Timer = 0;
                
            }
            
            return;

        }
        public void TheMovementPart()
        {
            Vector2 targetPos = FindGround(NPC.Center.ToTileCoordinates()).ToWorldCoordinates();
            targetPos = UnevenGroundFix(targetPos, Target);
            int maxDistX = 150;
            targetPos.X = MathHelper.Clamp(targetPos.X, Target.Center.X - maxDistX, Target.Center.X + maxDistX);
            targetPos.X += Math.Abs(Target.Center.X - NPC.Center.X) * 0.4f; // inch slightly towards player
            targetPos.Y += UndergroundLength;

            targetPos.Y -= 500;
            Movement(targetPos, 0.5f, 0.2f, 0.2f, 1f);
        }
        public void DefaultMovement()
        {
            TheMovementPart();

            AttackTimer = 0;

            if (true)
            {
                int waitTime;
                int heads = HeadCount;
                if (WorldSavingSystem.MasochistModeReal)
                {
                    waitTime = 200;
                }
                else
                {
                    waitTime = 200;
                }

                Timer++;
                if (Timer > waitTime)
                {
                    
                    Attack = (int)Attacks.Burrow;
                    NPC.netUpdate = true;
                    Timer = 0;
                    return;
                }
            }
        }
        
        #region Help Methods
        public bool CheckTiles()
        {
            for (int i = 0; i < NPC.width/16; i++)
            {
                for (int j = 0; j < NPC.height/16; j++)
                {
                    Point pos = NPC.position.ToTileCoordinates() + new Point(i, j);
                    if (WorldGen.SolidOrSlopedTile(Main.tile[pos])) return true;
                }
            }
            return false;
        }
        public void EndAttack()
        {
            Timer = 0;
            Attack = (int)Attacks.DefaultMovement;
            NPC.netUpdate = true;
        }
        void Movement(Vector2 target, float speedMultiplier = 1f, float accelMultiplier = 1f, float decelMultiplier = 1f, float turnMultiplier = 1f)
        {
            float defaultSpeed = 16f * speedMultiplier;
            float accel = 0.3f * accelMultiplier;
            float decel = 0.3f * decelMultiplier;
            Vector2 desiredDir = NPC.DirectionTo(target);
            float diff = FargoSoulsUtil.RotationDifference(NPC.velocity, desiredDir);
            defaultSpeed = MathHelper.Lerp(defaultSpeed, 0, Math.Abs(diff) / MathHelper.Pi);
            if (NPC.velocity == Vector2.Zero)
                NPC.velocity = desiredDir * 0.01f;

            float speed = NPC.velocity.Length();
            if (speed < defaultSpeed)
            {
                speed += accel;
                if (speed > defaultSpeed)
                    speed = defaultSpeed;
            }
            else if (speed > defaultSpeed)
            {
                speed -= decel;
                if (speed < defaultSpeed)
                    speed = defaultSpeed;
            }

            NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitX) * speed;

            NPC.velocity = NPC.velocity.RotateTowards(desiredDir.ToRotation(), 0.05f * turnMultiplier);

            //NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }
        public int CountSegments()
        {
            int c = 0;
            NPC me = NPC;
            for (int safety = 0; safety < Main.maxNPCs; safety++)
            {
                int ai0 = (int)me.ai[0];
                if (me.type == NPCID.EaterofWorldsTail || !ai0.IsWithinBounds(Main.maxNPCs))
                    return c;
                me = Main.npc[ai0];
                c++;
            }
            return c;
        }
        public NPC? GetTail()
        {
            int c = 0;
            NPC me = NPC;
            for (int safety = 0; safety < Main.maxNPCs; safety++)
            {
                int ai0 = (int)me.ai[0];
                if (me.type == NPCID.EaterofWorldsTail || !ai0.IsWithinBounds(Main.maxNPCs))
                    return me;
                me = Main.npc[ai0];
                c++;
            }
            return me;
        }
        public static Point FindGround(Point p)
        {
            if (p.X > 0 && p.Y > 0 && WorldGen.InWorld(p.X, p.Y, 2))
            {
                Point result = LumUtils.FindGroundVertical(p);
                if (result.X > 0 && result.Y > 0 && WorldGen.InWorld(result.X, result.Y, 2))
                    return result;
            }
            return p;
        }
        public static Vector2 UnevenGroundFix(Vector2 p, Player target)
        {
            for (int i = 0; i < 50; i++)
            {
                if (p.Y < target.Bottom.Y || Collision.CanHitLine(p, 1, 1, target.Center, 1, 1))
                    break;
                p.Y -= 16;
            }
            return p;
        }
        #endregion
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            LocalizedText DeathText = Language.GetText("Mods.FargowiltasSouls.DeathMessage.EOW");
            if (Main.getGoodWorld)
            {
                target.KillMe(PlayerDeathReason.ByCustomReason(DeathText.ToNetworkText(target.name)), 999999, 0);
            }
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadBossHeadSprite(recolor, 2);
            LoadGoreRange(recolor, 24, 29);
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC == null || NPC.IsABestiaryIconDummy)
                return true;
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            SpriteEffects spriteEffects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 origin = new(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]);

            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, drawColor * NPC.Opacity, NPC.rotation, origin, NPC.scale, spriteEffects, 0f);

            Asset<Texture2D> orb = TextureAssets.Projectile[ProjectileID.ShadowOrb];
            if (Attack == (int)Attacks.OrbTeleport)
            {
                if (AttackTimer < 100 && Timer > 0)
                {
                    float x = AttackTimer / 100f;

                    spriteBatch.Draw(orb.Value, npc.Center - Main.screenPosition, null, drawColor with { A =  150} * (1 - MathF.Pow(1 - x, 3)), 0, orb.Size() / 2, 1.9f, SpriteEffects.None, 1);

                    float y = AttackTimer / 80f;
                    if (y > 1) y = 1;
                    for (int i = 0; i < 4; i++)
                    {
                        spriteBatch.Draw(orb.Value, npc.Center - Main.screenPosition + new Vector2(0, -80 * (1 - (MathF.Sin((y * MathF.PI) / 2)))).RotatedBy(MathHelper.PiOver2*i + MathHelper.TwoPi*x), null, drawColor with { A = 150 } * (1 - MathF.Pow(1 - y, 3)) * 0.5f, 0, orb.Size() / 2, 1.8f, SpriteEffects.None, 1);
                    }
                    
                }
            }
            if (GroundTelegraphTime > 0)
            {
                Asset<Texture2D> tele = FargoAssets.GetTexture2D("Misc", "EoWTelegraph");
                float x = GroundTelegraphTime / 120f;
                Vector2 pos = new Vector2(NPC.position.X, Target.position.Y);
                bool ground = Collision.SolidTiles(pos, 1, 1, false);
                for (int i = 0; i < 20; i++)
                {
                    if (ground)
                    {
                        pos.Y -= 16;
                    }
                    else pos.Y += 16;
                    if (Collision.SolidTiles(pos, 1, 1, false) != ground)
                    {
                        break;
                    }
                }
                NPCID.Sets.MustAlwaysDraw[NPC.type] = true;
                pos.Y = (int)pos.Y / 16 * 16;
                float opacity = x;
                if (x < 0.95f)
                {
                    float y = Utils.Remap(x, 0, 0.95f, 0, 1f);
                    opacity = y;
                }
                else
                {
                    float y = Utils.Remap(x, 0.95f, 1, 0, 1);
                    opacity = 1 - y;
                }
                spriteBatch.Draw(tele.Value, pos - Main.screenPosition + new Vector2(MathF.Sin(x * 100) * 5, -20*(1-x) - 16), null, new Color(136, 148, 75) * opacity*0.5f, -MathHelper.PiOver2, tele.Size() / 2, 2f, SpriteEffects.None, 1);
                spriteBatch.Draw(tele.Value, pos - Main.screenPosition + new Vector2(MathF.Sin(x*100)*2, -16), null, new Color(136, 148, 75) * opacity, -MathHelper.PiOver2, tele.Size() / 2, 1.5f, SpriteEffects.None, 1);
            }

            return false;
        }
    }

    public class EaterofWorldsSegment : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail);
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.damage *= 2;
        }
        public override bool SafePreAI(NPC npc)
        {
            //FargoSoulsUtil.PrintAI(npc);
            NPC head = null;
            int headID = (int)npc.ai[1];
            int headDist = 1;
            for (int i = 0; i < 200; i++)
            {
                if (headID.IsWithinBounds(Main.maxNPCs) && Main.npc[headID] is NPC ahead)
                {
                    if (ahead.type == NPCID.EaterofWorldsHead)
                    {
                        break;
                    }
                    headID = (int)ahead.ai[1];
                    headDist++;
                }
                else
                    break; // how
            }
            if (headID.IsWithinBounds(Main.maxNPCs))
                head = Main.npc[headID];
            if (head != null && head.Alive())
            {
                npc.timeLeft = 60 * 60;
                EaterofWorldsHead ehead = head.GetGlobalNPC<EaterofWorldsHead>();
                if (ehead.AdjustSegments)
                {

                    NPC prev = Main.npc[(int)npc.ai[1]];
                    float dist = npc.Distance(prev.Center);
                    //float angle = Utils.AngleLerp(npc.AngleTo(prev.Center), 0, 0.03f);

                    //npc.Center = prev.Center + new Vector2(dist, 0).RotatedBy(angle);
                    if (prev.whoAmI == head.whoAmI)
                    {
                        npc.Center = Vector2.Lerp(npc.Center, prev.Center + new Vector2(0, npc.height), ehead.AdjustSegmentsSpeed);
                    }
                    else npc.Center = Vector2.Lerp(npc.Center, prev.Center + new Vector2(0, npc.height), ehead.AdjustSegmentsSpeed / (headDist / 5f));

                    //return false;

                }
            }
            return base.SafePreAI(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
        public override bool CheckDead(NPC npc)
        {
            //no loot unless every other segment is dead (doesn't apply during swarms - if swarm, die and drop loot normally)
            if (!WorldSavingSystem.SwarmActive && Main.npc.Any(n => n.active && n.whoAmI != npc.whoAmI && (n.type == NPCID.EaterofWorldsBody || n.type == NPCID.EaterofWorldsHead || n.type == NPCID.EaterofWorldsTail)))
            {
                npc.active = false;
                if (npc.DeathSound != null)
                    SoundEngine.PlaySound(npc.DeathSound.Value, npc.Center);
                return false;
            }

            return base.CheckDead(npc);
        }
    }

    public class VileSpitEaterofWorlds : VileSpit
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.VileSpitEaterOfWorlds);

        public int SuicideCounter;

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.scale *= 2;

            if (WorldSavingSystem.MasochistModeReal)
                npc.dontTakeDamage = true;
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

            if (++SuicideCounter > 600 || Main.npc.Any(n => n.TypeAlive(NPCID.EaterofWorldsHead) && n.TryGetGlobalNPC(out EaterofWorldsHead eowHead)))
                npc.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
            /*
            if (WorldSavingSystem.MasochistModeReal && Main.getGoodWorld && FargoSoulsUtil.HostCheck)
            {
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.UnitY.RotatedBy(2 * Math.PI / 8 * i) * 2f, ProjectileID.CorruptSpray, 0, 0f, Main.myPlayer, 8f);
            }
            */
        }
    }
}
