using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.DragonSnatcher.Drops;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    [AutoloadBossHead]
    public class DragonSnatcher : ModNPC
    {
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_Bosses.KEY;
        public List<VerletSegment> VerletChain;
        public int ChainLength = 10;
        public Vector2 OriginPoint = Vector2.Zero;
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.width = NPC.height = 40;
            NPC.lifeMax = 2000;
            NPC.defense = 5;
            NPC.damage = 40;
            NPC.knockBackResist = 0;
            NPC.lavaImmune = true;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(gold: 3);
            NPC.rarity = 2;
            NPC.npcSlots = 3;
            NPC.chaseable = false;
            base.SetDefaults();
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            //spawn as a hornet when coin revenge so you can get your money back, but doesnt work if it respawns as itself
            NPCID.Sets.RespawnEnemyID[Type] = NPCID.HornetFatty; 
            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.TrailCacheLength[Type] = 12;

            base.SetStaticDefaults();
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundJungle,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], quickUnlock: true);
        }
        public Vector2 leafOffset = Vector2.Zero;
        public AttackState Attack { get { return (AttackState)NPC.ai[0]; } set { NPC.ai[0] = (float)value; } }
        public float AttackTimer { get { return NPC.ai[1]; } set { NPC.ai[1] = value; } }
        //sprite variant 0-2
        public float Variant { get { return NPC.localAI[0]; } set { NPC.localAI[0] = value; } }
        //0-100, 100 being closed leaves
        public float LeafCloseness { get { return NPC.localAI[1]; } set { NPC.localAI[1] = value; } }
        public float MouthOpenness { get { return NPC.localAI[2]; } set { NPC.localAI[2] = value; } }
        public bool HideMouth { get { return NPC.localAI[3] == 1; } set { NPC.localAI[3] = (value ? 1 : 0); } }
        public Vector2 StartPos = Vector2.Zero;
        public Vector2 EndPos = Vector2.Zero;
        public float Value = 0;
        public bool DidSeedAttack = false;
        public bool DidSeedAttack2 = false;
        public Vector2 DenPos = Vector2.Zero;
        public int DespawnTimer = 0;
        float TrailOpacity = 0f;
        public enum AttackState
        {
            Hiding,
            Launching,
            Idle,
            Burrow,
            UnBurrow,
            Grenade,
            FlameThrower,
            Bite,
            VenomShot,
            Seeds,
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_BossSpawn)
            {
                Attack = AttackState.Burrow;
            }
            OriginPoint = NPC.Center;
            Variant = Main.rand.Next(0, 3);
            NPC.netUpdate = true;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!Main.dedServ)
            {
                if (NPC.life <= 0)
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        Gore.NewGore(NPC.GetSource_Death(), OriginPoint, Vector2.Zero, ModContent.Find<ModGore>(Mod.Name, "DragonSnatcherGore4").Type);
                        Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"DragonSnatcherGore{i}").Type);
                    }
                    if (VerletChain != null && VerletChain.Count > 0)
                    {
                        for (int i = 0; i < VerletChain.Count; i++)
                        {
                            for (int j = 0; j < 5; j++)
                            {
                                Dust.NewDustDirect(VerletChain[i].Position, 0, 0, DustID.RedMoss);
                            }
                        }
                    }
                }
                for (int i = 0; i < 5; i++)
                {
                    Vector2 vel = new Vector2(5 * hit.HitDirection, 0);
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.JunglePlants, vel.X, vel.Y);
                }
            }
            base.HitEffect(hit);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(StartPos);
            writer.WriteVector2(EndPos);
            writer.Write(Value);
            writer.Write(DidSeedAttack);
            writer.Write(DidSeedAttack2);
            writer.WriteVector2(DenPos);
            writer.Write7BitEncodedInt(DespawnTimer);
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            StartPos = reader.ReadVector2();
            EndPos = reader.ReadVector2();
            Value = reader.ReadSingle();
            DidSeedAttack = reader.ReadBoolean();
            DidSeedAttack2 = reader.ReadBoolean();
            DenPos = reader.ReadVector2();
            DespawnTimer = reader.Read7BitEncodedInt();
            base.ReceiveExtraAI(reader);
        }
        public override void OnKill()
        {
            SnatcherWorldGeneration.SnatcherPos.Remove(DenPos);
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
            NPC.SetEventFlagCleared(ref WorldSavingSystem.downedDragonSnatcher, -1);
        
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DragonSnatcherMask>(), 7));

            npcLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 1, 10, 10));
            npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<JadeDragon>(), ModContent.ItemType<BurstingBulb>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<DragonSnatcherRelic>()));
            base.ModifyNPCLoot(npcLoot);
        }
        public override void AI()
        {
            if (TrailOpacity > 0f)
            {
                TrailOpacity -= 0.025f;
                if (TrailOpacity < 0f)
                    TrailOpacity = 0f;
            }
            float targetMouthOpenness = MathHelper.Lerp(10, -10, MathF.Sin((float)Main.GameUpdateCount / 20));
            Vector2 restingPos = OriginPoint - new Vector2(0, 200);
            if (!Main.dedServ)
            {
                int chainSegmenting = 2; //kinda fucks up when > 2 dont dot hat
                NPC.ai[3] = (int)(42 / chainSegmenting * NPC.scale);
                if (VerletChain == null || VerletChain.Count != ChainLength)
                {
                    List<Vector2> currentPoses = new();
                    if (VerletChain != null)
                    {
                        for (int i = 0; i < VerletChain.Count; i++)
                        {
                            currentPoses.Add(VerletChain[i].Position);
                        }
                    }
                    VerletChain = new List<VerletSegment>(ChainLength);
                    for (int i = 0; i < ChainLength; i++)
                    {
                        VerletSegment segment = new(NPC.Center + Vector2.UnitY * i);
                        if (currentPoses.Count > i)
                        {
                            segment.Position = currentPoses[i];
                            segment.oldPosition = currentPoses[i];
                        }
                        VerletChain.Add(segment);
                    }

                    VerletChain[0].Locked = true;
                    VerletChain[VerletChain.Count - 1].Locked = true;
                }
                VerletChain[^1].Position = NPC.Center + new Vector2(16, 0).RotatedBy(NPC.rotation);
                VerletChain[^1].oldPosition = VerletChain[^1].Position + new Vector2(16, 0).RotatedBy(NPC.rotation);

                VerletChain[0].Position = OriginPoint;
                VerletChain[0].oldPosition = VerletChain[VerletChain.Count - 1].Position;
            }
            
            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
            }
            Player target = FargoSoulsUtil.PlayerExists(NPC.target);
            Vector2 grav = new Vector2(-0.5f, -0.25f);
            if (target != null && !Main.dedServ)
            {
                if (target.Center.X < OriginPoint.X) grav.X *= -1;
                VerletChain = VerletSegment.VerletSimulation(VerletChain, (int)NPC.ai[3], 1, grav);
            }
            else if (target == null && Attack != AttackState.Burrow)
            {
                AttackTimer = 0;
                Attack = AttackState.Burrow;
            }

            if (target == null && !Main.dedServ)
            {
                VerletChain = VerletSegment.VerletSimulation(VerletChain, (int)NPC.ai[3], 1, grav);
            }

            if (DespawnTimer > 0 && Attack != AttackState.Idle && Attack != AttackState.Burrow && Attack != AttackState.UnBurrow) DespawnTimer--;

            Vector2 targetPos = OriginPoint + new Vector2(0, -200);
            int targetLength = 10;

            if (NPC.Distance(OriginPoint) > (NPC.ai[3]+5) * ChainLength)
            {
                targetLength = (int)(NPC.Distance(OriginPoint) / NPC.ai[3]);
            }
            if (AttackTimer == 0 && NPC.GetLifePercent() <= 0.7f && !DidSeedAttack && Attack != AttackState.Hiding && Attack != AttackState.Burrow && Attack != AttackState.UnBurrow)
            {
                Attack = AttackState.Seeds;
            }
            if (AttackTimer == 0 && NPC.GetLifePercent() <= 0.3f && !DidSeedAttack2 && Attack != AttackState.Hiding && Attack != AttackState.Burrow && Attack != AttackState.UnBurrow)
            {
                Attack = AttackState.Seeds;
            }
            if (AttackTimer == 0 && NPC.HasValidTarget && NPC.Distance(target.Center) > 800 && Attack != AttackState.Hiding)
            {
                if (Attack != AttackState.Burrow)
                    DespawnTimer += 300;
                Attack = AttackState.Burrow;
                
                Value = 15;
            }
            if (!NPC.chaseable && Attack != AttackState.Hiding)
            {
                NPC.chaseable = true;
            }
            switch (Attack)
            {
                case AttackState.Hiding:
                    targetLength = 2;
                    NPC.Center = OriginPoint + new Vector2(0,-48);
                    NPC.rotation = MathHelper.PiOver2;
                    NPC.ShowNameOnHover = false;
                    targetMouthOpenness = 80;

                    if (target.Distance(NPC.Center) < 200 || NPC.life < NPC.lifeMax*0.95f)
                    {
                        Attack = AttackState.Launching;
                        AttackTimer = -1; //fixes a despawn bug dont ask
                        NPC.ShowNameOnHover = true;
                    }
                    break;
                case AttackState.Launching:
                    AttackTimer++;
                    if (AttackTimer == 1 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                        for (int i = 0; i < 20; i++)
                        {
                            Dust.NewDustDirect(NPC.position + new Vector2(0, 30), NPC.width, NPC.height, DustID.JunglePlants, 0, -5);
                        }
                    }
                    if (AttackTimer > 15)
                    {
                        lookAtPlayer();
                    }
                    if (AttackTimer < 30)
                    {
                        float x = AttackTimer / 30f;
                        targetMouthOpenness = MathHelper.Lerp(100, 0, x * x * x);
                        
                        float launchVel = MathHelper.Lerp(12, 3, x);
                        NPC.velocity = new Vector2(0, -launchVel);
                        //increase chain length
                        targetLength = (int)(NPC.Distance(OriginPoint) / NPC.ai[3]) + 1;
                        //NPC.rotation = MathHelper.PiOver2;
                    }
                    else if (AttackTimer < 80)
                    {
                        float x = (AttackTimer - 30) / 50f;
                        if (x < 0.2f)
                        {
                            float l = Utils.Remap(x, 0, 0.2f, 0, 1);
                            MouthOpenness = MathHelper.Lerp(0, 80, l);
                        }
                        else
                        {
                            MouthOpenness = MathHelper.Lerp(70, 90, MathF.Sin(x*20));
                        }
                        if (AttackTimer == 35 && !Main.dedServ)
                        {
                            SoundEngine.PlaySound(FargosSoundRegistry.DragonSnatcherScream with { Pitch = -0.2f}, NPC.Center);
                            ScreamParticle.EasySpawn(NPC.Center, 30, 1, new ScreamParticle.BurstSettings(0.1f, 1, 0.3f));
                        }
                        NPC.velocity *= 0.95f;
                    }
                    else
                    {
                        AttackTimer = 0;
                        Attack = AttackState.Idle;
                    }
                    break;
                case AttackState.Idle:
                    movement(OriginPoint + new Vector2(0, -200), NPC.Distance(OriginPoint + new Vector2(0,-200))/30, 0.06f);
                    lookAtPlayer();
                    AttackTimer++;
                    if (AttackTimer >= 100)
                    {
                        AttackTimer = 0;
                        Attack = AttackState.VenomShot;
                        if (Value == 10) Attack = AttackState.Burrow;
                        if (Value == 20) Attack = AttackState.Grenade;
                        
                    }
                    break;
                case AttackState.Burrow:
                    Burrow();
                    break;
                case AttackState.UnBurrow:
                    Unburrow();
                    break;
                case AttackState.Grenade:
                    Bomb();
                    break;
                case AttackState.FlameThrower:
                    Flamethrower();
                    break;
                case AttackState.Bite:
                    Bite();
                    break;
                case AttackState.VenomShot:
                    VenomShot();
                    break;
                case AttackState.Seeds:
                    TheSeeder();
                    break;

            }


            if (targetLength < 2) targetLength = 2;
            if (ChainLength < targetLength) ChainLength++;
            if (ChainLength > targetLength) ChainLength--;
            
            MouthOpenness = MathHelper.Lerp(MouthOpenness, targetMouthOpenness, 0.05f);
            
            void lookAtPlayer(float maxDegreesChange = 5)
            {
                NPC.rotation = NPC.rotation.AngleTowards(NPC.AngleTo(target.Center) + MathHelper.Pi, MathHelper.ToRadians(maxDegreesChange));
            }
            void movement(Vector2 toPos, float speed, float strength = 0.08f)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(toPos) * speed, strength);
            }
            float inOutSine(float x)
            {
                return -(MathF.Cos(MathF.PI * x) - 1) / 2;
            }
            void Bomb(){
                AttackTimer++;
                if (AttackTimer < 20)
                {
                    if (AttackTimer == 1)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<PoisonFireball>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1, ai0: NPC.whoAmI);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                    }
                    float x = AttackTimer / 20f;
                    MouthOpenness = MathHelper.Lerp(0, 70, Easing.OutSine(x));
                }else if (AttackTimer < 220)
                {
                    lookAtPlayer();
                    float x = (AttackTimer - 20) / 200f;
                    
                    if (AttackTimer > 160) NPC.velocity *= 0.95f;
                    else
                    {
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(target.Center) * 5, 0.05f);
                    }

                    MouthOpenness = MathHelper.Lerp(60, 80, MathF.Sin(x * 20));
                }
                else if (AttackTimer < 260)
                {
                    float x = (AttackTimer - 220) / 40f;
                    NPC.velocity *= 0.95f;
                    MouthOpenness = MathHelper.Lerp(70, 100, Easing.OutSine(x));
                }
                else
                {
                    AttackTimer = 0;
                    Attack = AttackState.Idle;
                    Value = 0;
                }
            }
            void TheSeeder()
            {
                AttackTimer++;
                NPC.velocity *= 0.9f;
                if (AttackTimer < 30)
                {
                    if (AttackTimer == 1)
                    {
                        StartPos = NPC.Center;
                        EndPos = restingPos;
                        
                    }
                    float x = AttackTimer / 30f;
                    NPC.Center = Vector2.Lerp(StartPos, EndPos, Easing.InOutSine(x));
                    lookAtPlayer();
                }
                else if (AttackTimer < 60)
                {
                    lookAtPlayer();
                    float x = (AttackTimer - 30) / 30f;
                    if (AttackTimer == 30 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.DragonSnatcherScream, NPC.Center);
                        ScreamParticle.EasySpawn(NPC.Center, 30, 1, new ScreamParticle.BurstSettings(0.1f, 1, 0.3f));
                    }
                    if (AttackTimer < 35)
                    {
                        float l = Utils.Remap(x, 0, 5 / 30f, 0, 1);
                        MouthOpenness = MathHelper.Lerp(0, 100, l);
                    }
                    else
                    {
                        MouthOpenness = MathHelper.Lerp(100, 80, MathF.Sin(x * 20));
                    }
                }
                else if (AttackTimer < 70)
                {
                    if (AttackTimer == 60)
                    {
                        NPC.ai[2] = NPC.rotation;
                        Value = MathHelper.ToRadians(-20);
                    }
                    float x = (AttackTimer - 60) / 10f;
                    NPC.rotation = Utils.AngleLerp(NPC.ai[2], Value, Easing.OutSine(x));
                    MouthOpenness = 90;
                }
                else if (AttackTimer < 190)
                {
                    float x = (AttackTimer - 70) / 120f;
                    MouthOpenness = MathHelper.Lerp(100, 80, MathF.Sin(x * 20));
                    NPC.rotation = Utils.AngleLerp(MathHelper.ToRadians(-20), MathHelper.ToRadians(180 + 20+360), x);
                    if (AttackTimer % 15 == 0)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation + MathHelper.Pi).ToRotationVector2() * 10, ModContent.ProjectileType<SnatcherSeed>(), 0, 1);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                    }
                }
                else
                {
                    DidSeedAttack = true;
                    if (NPC.GetLifePercent() < 0.3f)
                        DidSeedAttack2 = true;
                    AttackTimer = 0;
                    Attack = AttackState.Idle;
                }
            }
            void Flamethrower()
            {
                float startTime = 90f;
                float flameEnd = startTime + 60f;
                float reset = flameEnd + 10f;
                AttackTimer++;
                if (AttackTimer == 1 && FargoSoulsUtil.HostCheck)
                {
                    StartPos = NPC.Center;
                    EndPos = target.Distance(restingPos) > 500 ?
                        restingPos + restingPos.DirectionTo(target.Center) * 400 :
                        target.Center + target.Center.DirectionTo(restingPos) * 100;
                    int i = 0;
                    while (Collision.SolidCollision(EndPos, 1, 150, true) && i < 20){
                        EndPos.Y -= 8;
                        i++;
                    }
                    NPC.ai[2] = Main.rand.NextBool() ? 1 : -1;
                    Value = NPC.rotation;
                    NPC.netUpdate = true;
                }
                else if (AttackTimer < startTime)
                {
                    float x = AttackTimer / startTime;
                    if (x < 0.1f)
                    {
                        float l = Utils.Remap(x, 0, 0.1f, 0, 1);
                        MouthOpenness = MathHelper.Lerp(MouthOpenness, 100, Easing.InOutSine(l));
                    }
                    else if (x < 0.3f)
                    {
                        float l = Utils.Remap(x, 0.1f, 0.3f, 0, 1);
                        MouthOpenness = MathHelper.Lerp(100, -20, Easing.InSine(l));
                    }
                    else
                    {
                        float l = Utils.Remap(x, 0.3f, 1, 0, 1);
                        MouthOpenness = MathHelper.Lerp(-20, 80, Easing.OutSine(l));
                    }
                    if (x > 0.5f)
                    {
                        if (AttackTimer % 10 == 0)
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation + MathF.PI).ToRotationVector2() * 3, ModContent.ProjectileType<PoisonFlamethrower>(), 0, 1, -1);
                    }
                    if (AttackTimer == 20 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit2, NPC.Center);
                        for (int i = 0; i < 15; i++)
                        {
                            Vector2 speed = (NPC.rotation + MathF.PI).ToRotationVector2().RotatedByRandom(MathHelper.ToRadians(15)) * Main.rand.NextFloat(2,5) + (NPC.oldPosition - NPC.position);
                            Dust d = Dust.NewDustDirect(NPC.Center, 0, 0, Main.rand.NextBool(3) ? DustID.Venom : DustID.Torch);
                            d.velocity = speed;
                        }
                    }
                    NPC.Center = Vector2.Lerp(StartPos, EndPos, Easing.OutSine(x));
                    NPC.rotation = Utils.AngleLerp(Value, NPC.AngleTo(target.Center) + MathHelper.ToRadians(60 * NPC.ai[2]) + MathHelper.Pi, Easing.OutSine(x));


                }
                else if (AttackTimer < flameEnd)
                {
                    if (AttackTimer == startTime)
                    {
                        Value = NPC.rotation;
                    }
                    float x = (AttackTimer - startTime) / (flameEnd - startTime);
                    MouthOpenness = MathHelper.Lerp(80, 100, MathF.Sin(x * 20));
                    
                    NPC.rotation = Utils.AngleLerp(Value, Value + MathHelper.ToRadians((180+360) * -NPC.ai[2]), x);
                    if (AttackTimer % 5 == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation + MathF.PI).ToRotationVector2() * 6, ModContent.ProjectileType<PoisonFlamethrower>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1, -1);
                    }
                }
                else if (AttackTimer >= reset)
                {
                    AttackTimer = 0;
                    Attack = AttackState.Bite;
                }
            }
            void VenomShot()
            {
                AttackTimer++;

                if (!Main.dedServ)
                    for (int i = 0; i < 2; i++)
                    {
                        Dust d = Dust.NewDustDirect(NPC.Center - new Vector2(4, 4), 1, 1, DustID.Venom, Alpha: 50);
                        d.velocity = (NPC.rotation + MathF.PI).ToRotationVector2().RotatedByRandom(MathHelper.ToRadians(60)) * 8 + (NPC.oldPosition - NPC.position);
                        d.noGravity = true;
                    }
                if (AttackTimer < 60)
                {
                    
                    if (AttackTimer == 1)
                    {
                        
                        StartPos = NPC.Center;
                        EndPos = restingPos + new Vector2(100 * MathF.Sign(target.Center.X - NPC.Center.X), 0);
                        int i = 0;
                        while (!Collision.SolidCollision(EndPos, 1, 60) && i < 30)
                        {
                            i++;
                            EndPos.Y += 8;
                        }
                        NPC.ai[2] = NPC.rotation;
                        Value = (target.Center.X - NPC.Center.X > 0) ? MathHelper.Pi - MathHelper.ToRadians(40) : MathHelper.ToRadians(40);
                    }
                    float x = AttackTimer / 60f;
                    if (x < 0.8f)
                    {
                        float l = Utils.Remap(x, 0, 0.8f, 0, 1);
                        MouthOpenness = MathHelper.Lerp(0, 60, Easing.InOutSine(l));
                    }
                    VenomJawStuff(x);
                    if (AttackTimer == 50)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            for (int i = -1; i <= 1; i++)
                            {
                                Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation - MathHelper.Pi + MathHelper.ToRadians(i * 30)).ToRotationVector2() * 10, ModContent.ProjectileType<VenomDrop>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1);
                            }
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                            SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.5f, Pitch = -0.3f }, NPC.Center);
                        }
                    }
                    NPC.rotation = Utils.AngleLerp(NPC.ai[2], Value, Easing.OutSine(x));
                    NPC.Center = Vector2.Lerp(StartPos, EndPos, Easing.OutSine(x));
                }
                else if (AttackTimer < 110)
                {
                    if (AttackTimer == 60)
                    {
                        StartPos = NPC.Center;
                        EndPos = restingPos + new Vector2(50 * MathF.Sign(target.Center.X - NPC.Center.X), -50);
                        NPC.ai[2] = NPC.rotation;
                        Value = (target.Center.X - NPC.Center.X > 0) ? MathHelper.Pi + MathHelper.ToRadians(40) : MathHelper.ToRadians(-40);
                    }
                    float x = (AttackTimer-60) / 50f;
                    MouthOpenness = 60;
                    VenomJawStuff(x);
                    NPC.rotation = Utils.AngleLerp(NPC.ai[2], Value, Easing.OutSine(x));
                    NPC.Center = Vector2.Lerp(StartPos, EndPos, Easing.OutSine(x));
                    if (AttackTimer == 102)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        for (int i = -1; i <= 1; i++)
                        {
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation - MathHelper.Pi + MathHelper.ToRadians(i * 30)).ToRotationVector2() * 10, ModContent.ProjectileType<VenomDrop>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1);
                        }
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                            SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.5f, Pitch = -0.3f }, NPC.Center);
                        }
                    }
                }else if (AttackTimer < 160)
                {
                    if (AttackTimer == 110)
                    {
                        StartPos = NPC.Center;
                        EndPos = restingPos;
                        NPC.ai[2] = NPC.rotation;
                    }
                    float x = (AttackTimer - 110) / 50f;
                    MouthOpenness = 60;
                    VenomJawStuff(x);
                    NPC.rotation = Utils.AngleLerp(NPC.ai[2], NPC.AngleTo(target.Center)+MathHelper.Pi, Easing.OutSine(x));
                    NPC.Center = Vector2.Lerp(StartPos, EndPos, Easing.OutSine(x));
                    if (AttackTimer == 152)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        for (int i = -1; i <= 1; i++)
                        {
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation - MathHelper.Pi + MathHelper.ToRadians(i * 30)).ToRotationVector2() * 10, ModContent.ProjectileType<VenomDrop>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1);
                        }
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                            SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.5f, Pitch = -0.3f }, NPC.Center);
                        }
                    }
                }
                else
                {
                    AttackTimer = 0;
                    Attack = AttackState.FlameThrower;
                }
                void VenomJawStuff(float x)
                {
                    if (x >= 0.8f && x < 0.9f)
                    {
                        float l = Utils.Remap(x, 0.8f, 0.9f, 0, 1);
                        MouthOpenness = MathHelper.Lerp(60, 100, Easing.OutSine(l));
                    }
                    else if (x >= 0.9f)
                    {
                        float l = Utils.Remap(x, 0.9f, 1, 0, 1);
                        MouthOpenness = MathHelper.Lerp(100, 60, Easing.InOutSine(l));
                    }
                }
            }
            void Bite()
            {
                AttackTimer++;
                int dashTime = 30;
                int timeBetweenDash = 10;
                int numDashes = 3;
                if (AttackTimer < 60)
                {
                    float x = AttackTimer / 60f;
                    MouthOpenness = MathHelper.Lerp(10, 100, x);
                    NPC.velocity = -NPC.DirectionTo(target.Center)*x;
                    NPC.rotation = NPC.AngleTo(target.Center) + MathHelper.Pi;
                }
                else if (AttackTimer < 60 + (dashTime+timeBetweenDash)*numDashes)
                {
                    float t = (AttackTimer - 60) % (dashTime + timeBetweenDash);
                    if (t  < dashTime)
                    {
                        float x = t / dashTime;
                        if (t == 0)
                        {
                            TrailOpacity = 1f;
                            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                            {
                                NPC.oldPos[i] = Vector2.Zero;
                            }

                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.Item18, NPC.Center);
                            
                            NPC.rotation = NPC.AngleTo(target.Center) + MathHelper.Pi;
                        }
                        NPC.velocity = (NPC.rotation + MathHelper.Pi).ToRotationVector2() * MathHelper.Lerp(20, 0, x);
                        if (x-0.5f > 0)
                            MouthOpenness = MathHelper.Lerp(100, -20, Easing.InSine((x-0.5f)*2));
                        targetMouthOpenness = MouthOpenness;

                    }
                    else if (t < dashTime + timeBetweenDash)
                    {
                        if (t == dashTime)
                        {

                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                        }
                            float x = (t - dashTime) / timeBetweenDash;
                        MouthOpenness = MathHelper.Lerp(-20, 100, Easing.InOutSine(x));
                        NPC.velocity = -NPC.DirectionTo(target.Center) * x;
                        NPC.rotation = NPC.AngleTo(target.Center) + MathHelper.Pi;
                    }
                    if ((AttackTimer-60)/(dashTime+timeBetweenDash) == numDashes)
                    {
                        AttackTimer = 0;
                        Attack = AttackState.Idle;
                    }
                }
                else
                {
                    AttackTimer = 0;
                    Value = 10;
                    Attack = AttackState.Idle;
                }
            }
            void Burrow()
            {
                movement(OriginPoint + new Vector2(0, -28 + leafOffset.Y), 4, 0.08f);
                targetLength = (int)(NPC.Distance(OriginPoint) / NPC.ai[3]) + 1; //shrink chain to whats needed
                NPC.rotation = Utils.AngleLerp(NPC.rotation, MathHelper.PiOver2, 0.03f);
                if (NPC.Distance(OriginPoint) < 40 || AttackTimer > 0)
                {
                    AttackTimer++;
                    if (AttackTimer < 50)//close leaves
                    {
                        LeafCloseness = MathHelper.Lerp(0, 100, inOutSine(AttackTimer / 50f));
                    }
                    if (AttackTimer > 30)//move leaves downward
                    {
                        if (leafOffset.Y < 20) leafOffset.Y++;
                    }
                    if (AttackTimer > 40 && NPC.Opacity > 0)//go invis
                    {
                        NPC.Opacity -= 0.1f;
                    }
                    if (AttackTimer == 45 && !Main.dedServ) //sound/dust
                    {
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                        for (int i = 0; i < 20; i++)
                        {
                            Dust.NewDustDirect(NPC.position + new Vector2(0, 30), NPC.width, NPC.height, DustID.Mud, 0, -5);
                        }
                    }
                    if (AttackTimer == 50)//teleport
                    {
                        NPC.netUpdate = true;
                        if (!NPC.HasValidTarget || DespawnTimer > 600)
                        {
                            NPC.active = false;
                            return;
                        }
                        HideMouth = true;
                        OriginPoint = FargoSoulsUtil.FindGround(target.Center.ToTileCoordinates()).ToWorldCoordinates() + new Vector2(0, 8);
                        NPC.dontTakeDamage = true;
                        NPC.damage = 0;
                        NPC.Center = OriginPoint - new Vector2(0,48);
                        Attack = AttackState.UnBurrow;
                        AttackTimer = 0;
                        Value = 0;
                        

                        
                    }

                }
            }
            void Unburrow()
            {
                AttackTimer++;
                
                if (AttackTimer < 10) //become visible
                {
                    NPC.Opacity += 0.1f;
                }
                if (AttackTimer < 50) //open leaves
                {
                    
                    LeafCloseness = MathHelper.Lerp(100, 0, inOutSine(AttackTimer / 50f));
                }
                if (leafOffset.Y > 0) leafOffset.Y--; //move leaves up

                if (AttackTimer > 20 && AttackTimer < 50 && !Main.dedServ) //dust erupting out of leaves
                {
                    Dust.NewDustDirect(OriginPoint, 0, 0, DustID.JungleGrass, 0, -8);
                }
                if (AttackTimer == 50)
                {
                    TrailOpacity = 1f;
                    for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                    {
                        NPC.oldPos[i] = Vector2.Zero;
                    }

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                    NPC.damage = NPC.defDamage;
                    NPC.dontTakeDamage = false;
                }
                if (AttackTimer > 50 && AttackTimer <= 120) //launch out, make mouth visible
                {
                    if (AttackTimer == 53 && NPC.GetLifePercent() < 1f)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -1; i <= 1; i += 1)
                            {
                                Vector2 vel = (NPC.rotation + MathHelper.Pi + MathHelper.PiOver2 * (0.4f * i + Main.rand.NextFloat(-0.1f, 0.1f))).ToRotationVector2() * 10;
                                Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center + vel, vel, ModContent.ProjectileType<SnatcherSeed>(), 0, 1);
                            }

                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
                    }
                    TrailOpacity = 1f;
                    HideMouth = false;
                    float x = (AttackTimer-50) / 60f;
                    //targetMouthOpenness = MathHelper.Lerp(100, 0, x * x * x);
                    targetMouthOpenness = 100;
                    if (AttackTimer <= 110)
                    {
                        float launchVel = MathHelper.Lerp(20, -20, x);
                        NPC.velocity = new Vector2(0, -launchVel);
                    }
                    //increase chain length
                    targetLength = (int)(NPC.Distance(OriginPoint) / NPC.ai[3]) + 1;
                    

                    if (AttackTimer > 90 && WorldGen.SolidTile2(Main.tile[(NPC.Bottom + new Vector2(0,8)).ToTileCoordinates()]))
                    {
                        NPC.Center = (NPC.Bottom + new Vector2(0, 8)).ToTileCoordinates().ToWorldCoordinates();
                        NPC.position.Y -= 10;
                        AttackTimer = 121;
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                            Collision.HitTiles(NPC.position, NPC.velocity, NPC.width, NPC.height);
                        }
                        NPC.velocity = Vector2.Zero;
                    }
                    if (AttackTimer == 120)
                    {
                        AttackTimer = 0;
                        Attack = AttackState.Idle;
                    }
                }
                if (AttackTimer > 60 && AttackTimer < 100)
                {
                    float maxDist = 400;
                    if (AttackTimer  < 85)
                    {
                        NPC.ai[2] = target.Center.X;
                    }
                    if (NPC.ai[2] - OriginPoint.X > maxDist) NPC.ai[2] = OriginPoint.X + maxDist;
                    else if (NPC.ai[2] - OriginPoint.X < -maxDist) NPC.ai[2] = OriginPoint.X - maxDist;
                    float x = (AttackTimer - 60) / 40f;
                    float targetX = MathHelper.Lerp(OriginPoint.X, NPC.ai[2], Easing.InOutSine(x));
                    NPC.velocity.X = targetX - NPC.Center.X;

                }
                NPC.rotation = NPC.velocity.ToRotation() + MathHelper.Pi;
                if (AttackTimer > 120)
                {
                    NPC.rotation = -MathHelper.PiOver2;
                    if (AttackTimer == 140)
                    {
                        NPC.velocity.Y = -4;
                    }
                    NPC.velocity.Y *= 0.95f;
                    if (AttackTimer > 140)
                    {
                        float x = (AttackTimer - 130) / 60f;
                        targetMouthOpenness = MathHelper.Lerp(100, 10, x);
                    }
                    if (AttackTimer >= 200)
                    {
                        AttackTimer = 0;
                        if (Value != 15) Value = 20;
                        Attack = AttackState.Idle;
                    }
                }
                if (AttackTimer < 50) //do not increase chain length
                {
                    targetLength = 2;
                }
            }
            base.AI();
        }
        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = new((int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height);
        }

        public override void BossHeadSlot(ref int index)
        {   
            // hide boss icon while hiding.
            if (Attack == AttackState.Hiding)
                index = -1;
        }
        public override void BossHeadRotation(ref float rotation)
        {
            rotation = NPC.rotation + MathHelper.ToRadians(90);
        }
        public override bool PreDraw(SpriteBatch sb, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> snatcher = TextureAssets.Npc[Type];
            Asset<Texture2D> vine = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_Vine.Asset;
            Asset<Texture2D> leafFront = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_LeafFront.Asset;
            Asset<Texture2D> leafBack = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_LeafBack.Asset;
            Color color = NPC.GetNPCColorTintedByBuffs(drawColor);
            if (NPC.IsABestiaryIconDummy)
            {
                bool preview = NPC.IsBestiaryDummy(true, out bool hover);

                NPC.position += new Vector2(7,-4);
                if (hover || !preview)
                    NPC.ai[2]++;
                else
                    NPC.ai[2] = 0;
                MouthOpenness = MathHelper.Lerp(-5, 5, MathF.Sin(NPC.ai[2]/40));
                NPC.rotation = MathHelper.ToRadians(-25);

                sb.Draw(vine.Value, NPC.Center - screenPos + new Vector2(vine.Height()-4,0).RotatedBy(NPC.rotation), null, drawColor, NPC.rotation + MathHelper.ToRadians(90), vine.Size() / 2, 1, SpriteEffects.None, 0);
                sb.Draw(vine.Value, NPC.Center - screenPos + new Vector2(vine.Height()*2-4, 0).RotatedBy(NPC.rotation), null, drawColor, NPC.rotation + MathHelper.ToRadians(90), vine.Size() / 2, 1, SpriteEffects.None, 0);
                sb.Draw(vine.Value, NPC.Center - screenPos + new Vector2(vine.Height() * 3 - 4, 0).RotatedBy(NPC.rotation), null, drawColor, NPC.rotation + MathHelper.ToRadians(90), vine.Size() / 2, 1, SpriteEffects.None, 0);
            }
            

            Rectangle jawSource1 = new(0, 60 * (int)Variant, 66, 28);
            Rectangle jawSource2 = new(0, 60 * (int)Variant + 30, 66, 28);
            Rectangle eyeSource = new(68, 20, 34, 18);
            Rectangle redPixel = new(34, 24, 2, 2);
            if (!HideMouth)
            {
                //vine
                int chainSegmenting = 2; //kinda fucks up when > 2 dont dot hat
                float chainSize = (int)(vine.Height() / chainSegmenting * NPC.scale);
                if (VerletChain != null)
                    for (int i = 0; i < VerletChain.Count; i++)
                    {
                        VerletSegment segment = VerletChain[i];
                        Color segmentColor = NPC.GetNPCColorTintedByBuffs(Lighting.GetColor(segment.Position.ToTileCoordinates()));
                        float rotation;
                        float sizeFactor;
                        //Main.NewText(i% 3);
                        Rectangle vineSource = new(0, vine.Height() / chainSegmenting * (i % chainSegmenting), vine.Width(), vine.Height() / chainSegmenting);
                        if (i == 0)
                        {
                            rotation = segment.Position.AngleFrom(VerletChain[i + 1].Position);
                            sizeFactor = segment.Position.Distance(VerletChain[i + 1].Position) / (vine.Height() / chainSegmenting - 2);
                        }
                        else
                        {
                            rotation = segment.Position.AngleFrom(VerletChain[i - 1].Position);
                            sizeFactor = segment.Position.Distance(VerletChain[i - 1].Position) / (vine.Height() / chainSegmenting - 2);
                        }

                        sb.Draw(vine.Value, segment.Position - screenPos, vineSource, segmentColor * NPC.Opacity, rotation + MathHelper.PiOver2, new Vector2(vine.Width() / 2, 0), new Vector2(NPC.scale, sizeFactor), SpriteEffects.None, 0);
                    }
                //jaw
                //MouthOpenness =100;
                if (TrailOpacity > 0f)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                    {
                        Color trailColor = color * TrailOpacity;
                        trailColor *= (float)(NPCID.Sets.TrailCacheLength[Type] - i) / NPCID.Sets.TrailCacheLength[Type];

                        Vector2 oldPos = NPC.oldPos[i];
                        oldPos += NPC.Size / 2;
                        float oldRot = NPC.oldRot[i];

                        Vector2 trailPosition = oldPos - screenPos;
                        sb.Draw(snatcher.Value, trailPosition + new Vector2(-10, 0).RotatedBy(oldRot), redPixel, trailColor, oldRot - MathHelper.ToRadians(210), new Vector2(2, 2), new Vector2(8, MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);
                        sb.Draw(snatcher.Value, trailPosition + new Vector2(-10, 0).RotatedBy(oldRot), redPixel, trailColor, oldRot - MathHelper.ToRadians(150), new Vector2(2, 0), new Vector2(8, MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);
                        sb.Draw(snatcher.Value, trailPosition + new Vector2(20, 0).RotatedBy(oldRot), redPixel, trailColor, oldRot, new Vector2(2, 1), new Vector2(8, MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);

                        sb.Draw(snatcher.Value, trailPosition + new Vector2(20, 0).RotatedBy(oldRot), jawSource1, NPC.GetAlpha(trailColor),
                            NPC.rotation + MathHelper.Lerp(0, MathHelper.ToRadians(50), MouthOpenness / 100f), jawSource1.Size(), NPC.scale, SpriteEffects.None, 0);
                        sb.Draw(snatcher.Value, trailPosition + new Vector2(20, 0).RotatedBy(oldRot), jawSource2, NPC.GetAlpha(trailColor),
                            NPC.rotation - MathHelper.Lerp(0, MathHelper.ToRadians(50), MouthOpenness / 100f), new Vector2(jawSource2.Width, 0), NPC.scale, SpriteEffects.None, 0);
                        sb.Draw(snatcher.Value, trailPosition + new Vector2(3, 0).RotatedBy(oldRot), eyeSource, NPC.GetAlpha(trailColor), oldRot, eyeSource.Size() / 2, NPC.scale, SpriteEffects.None, 0);
                    }
                    Main.spriteBatch.ResetToDefault();
                }
                Vector2 position = NPC.Center - screenPos;
                sb.Draw(snatcher.Value, position + new Vector2(-10,0).RotatedBy(NPC.rotation), redPixel, color, NPC.rotation - MathHelper.ToRadians(210), new Vector2(2, 2), new Vector2(8,MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);
                sb.Draw(snatcher.Value, position + new Vector2(-10, 0).RotatedBy(NPC.rotation), redPixel, color, NPC.rotation - MathHelper.ToRadians(150), new Vector2(2, 0), new Vector2(8, MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);
                sb.Draw(snatcher.Value, position + new Vector2(20, 0).RotatedBy(NPC.rotation), redPixel, color, NPC.rotation, new Vector2(2, 1), new Vector2(8, MouthOpenness > 50 ? 14 : 8), SpriteEffects.None, 0);

                sb.Draw(snatcher.Value, position + new Vector2(20, 0).RotatedBy(NPC.rotation), jawSource1, NPC.GetAlpha(color),
                    NPC.rotation + MathHelper.Lerp(0, MathHelper.ToRadians(50), MouthOpenness / 100f), jawSource1.Size(), NPC.scale, SpriteEffects.None, 0);
                sb.Draw(snatcher.Value, position + new Vector2(20, 0).RotatedBy(NPC.rotation), jawSource2, NPC.GetAlpha(color),
                    NPC.rotation - MathHelper.Lerp(0, MathHelper.ToRadians(50), MouthOpenness/100f), new Vector2(jawSource2.Width, 0), NPC.scale, SpriteEffects.None, 0);
                sb.Draw(snatcher.Value, position + new Vector2(3, 0).RotatedBy(NPC.rotation), eyeSource, NPC.GetAlpha(color), NPC.rotation, eyeSource.Size() / 2, NPC.scale, SpriteEffects.None, 0);
            }
            float leafx = LeafCloseness / 100f;
            Color leafColor = NPC.GetNPCColorTintedByBuffs(Lighting.GetColor(OriginPoint.ToTileCoordinates()));

            int frame = (int)MathHelper.Lerp(0, 4, leafx + 0.2f);
            frame = (int)MathHelper.Clamp(frame, 0, 4); // just in case
            Rectangle frontLeafRect = new(0, 38 * frame, 66, 38);
            Vector2 frontLeaforigin = frontLeafRect.Size() / 2f;
            Rectangle backLeafRect = new(0, 44 * frame, 86, 44);
            Vector2 backLeaforigin = backLeafRect.Size() / 2f;

            Vector2 leafPosition = OriginPoint - Main.screenPosition;

            sb.Draw(leafBack.Value, leafPosition - new Vector2(0, 16), backLeafRect, NPC.GetAlpha(leafColor),
                0, backLeaforigin, NPC.scale, SpriteEffects.FlipHorizontally, 0);

            sb.Draw(leafFront.Value, leafPosition - new Vector2(0, 10), frontLeafRect, NPC.GetAlpha(leafColor),
                0, frontLeaforigin, NPC.scale, SpriteEffects.FlipHorizontally, 0);


            return false;
        }
    }
}
