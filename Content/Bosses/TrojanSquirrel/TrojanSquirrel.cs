using Fargowiltas.Content.Items.Weapons;
using Fargowiltas.Content.NPCs.SquirrelNPC;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.BossBars;
using FargowiltasSouls.Content.Bosses.Escarghost;
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Placables.Furniture.Trophies;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public abstract class TrojanSquirrelPart : ModNPC
    {

        protected int baseWidth;
        protected int baseHeight;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 3;

            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
            ]);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            NPC.damage = 24;
            NPC.defense = 2;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f };
            NPC.DeathSound = FargosSoundRegistry.TrojanDeath;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            //NPC.damage = (int)(NPC.damage * 0.5f);
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            writer.Write(NPC.scale);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            NPC.scale = reader.ReadSingle();
        }

        public override void PostAI()
        {
            base.PostAI();

            if (this is TrojanSquirrel)
                NPC.position = NPC.Bottom;
            NPC.width = (int)(baseWidth * NPC.scale);
            NPC.height = (int)(baseHeight * NPC.scale);
            if (this is TrojanSquirrel)
                NPC.Bottom = NPC.position;
        }
    }

    public abstract class TrojanSquirrelLimb : TrojanSquirrelPart
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            NPCID.Sets.NoMultiplayerSmoothingByType[NPC.type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            NPC.hide = true;
        }

        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCProjectiles.Add(index);
        }

        public NPC body;

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);

            if (source is EntitySource_Parent parent && parent.Entity is NPC sourceNPC)
                body = sourceNPC;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            writer.Write(body is NPC ? body.whoAmI : -1);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            body = FargoSoulsUtil.NPCExists(reader.ReadInt32());
        }

        public override bool PreAI()
        {
            if (body != null)
                body = FargoSoulsUtil.NPCExists(body.whoAmI, ModContent.NPCType<TrojanSquirrel>());

            if (body == null)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    NPC.life = 0;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
                    NPC.active = false;
                }
                return false;
            }

            return base.PreAI();
        }

        public override bool CheckActive() => false;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);

            npcLoot.Add(ItemDropRule.DropNothing());
        }

        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return true;
        }
    }

    [AutoloadBossHead]
    public class TrojanSquirrel : TrojanSquirrelPart
    {
        public Vector2 bodyOffset { get; private set; }
        public static float BaseWalkSpeed => 4f;
        string TownNPCName;
        bool hasplayedbreaksound;

        public static Asset<Texture2D> ArmTexture;
        public static Asset<Texture2D> LegTexture;
        public const int LegFrameMax = 7;
        public int LegFrameType;
        public int LegFrameX, LegFrameY;
        public int LegFrameAltX, LegFrameAltY;
        public float LegFramecounter;
        public int LegAltFramecounter;
        public int AnimationLengthOverride;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Main.npcFrameCount[Type] = 5;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                CustomTexturePath = $"FargowiltasSouls/Content/Bosses/TrojanSquirrel/{Name}_Still",
                Position = new Vector2(16 * 4, 16 * 4),
                PortraitPositionXOverride = 16 * 1.5f,
                PortraitPositionYOverride = 16 * 3
            });

            if (!Main.dedServ)
            {
                ArmTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanSquirrelArms", ReLogic.Content.AssetRequestMode.ImmediateLoad);
                LegTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanSquirrelLegs", ReLogic.Content.AssetRequestMode.ImmediateLoad);
            }
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            NPC.lifeMax = 800;

            NPC.width = baseWidth = 100;
            NPC.height = baseHeight = 147; //234

            NPC.value = Item.buyPrice(silver: 75);
            NPC.boss = true;

            NPC.BossBar = ModContent.GetInstance<TrojanSquirrelBossBar>();
        }

        public NPC head;
        public NPC arms;
        public int lifeMaxHead;
        public int lifeMaxArms;

        private bool spawned = false;
        private bool introJump;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            writer.Write(LegFrameType);
            writer.Write(LegFramecounter);
            writer.Write(LegAltFramecounter);

            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
            writer.Write(NPC.localAI[2]);
            writer.Write(NPC.localAI[3]);
            writer.Write(head is NPC ? head.whoAmI : -1);
            writer.Write(arms is NPC ? arms.whoAmI : -1);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            LegFrameType = reader.ReadInt32();
            LegFramecounter = reader.ReadSingle();
            LegAltFramecounter = reader.ReadInt32();

            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
            head = FargoSoulsUtil.NPCExists(reader.ReadInt32());
            arms = FargoSoulsUtil.NPCExists(reader.ReadInt32());
        }

        public override void OnSpawn(IEntitySource source)
        {
            int n = NPC.FindFirstNPC(ModContent.NPCType<Squirrel>());
            if (n != -1 && n != Main.maxNPCs)
            {
                NPC.Bottom = Main.npc[n].Bottom;
                TownNPCName = Main.npc[n].GivenName;

                Main.npc[n].life = 0;
                Main.npc[n].active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
            }

            //spawnfrag fix
            int p = Player.FindClosest(NPC.Center, 0, 0);
            if (p.IsWithinBounds(Main.maxPlayers))
            {
                Player player = Main.player[p];
                if (player != null && player.active && !player.dead)
                {
                    if (NPC.Distance(player.Center) < 400)
                    {
                        NPC.Center = player.Center - Vector2.UnitX * 1000 * player.direction;
                    }
                }
                ;
            }

        }

        private void TileCollision(bool fallthrough = false, bool dropDown = false)
        {
            bool onPlatforms = false;
            for (int i = (int)NPC.position.X; i <= NPC.position.X + NPC.width; i += 16)
            {
                if (Framing.GetTileSafely(new Vector2(i, NPC.Bottom.Y + 2)).TileType == TileID.Platforms)
                {
                    onPlatforms = true;
                    break;
                }
            }

            bool onCollision = Collision.SolidCollision(NPC.position, NPC.width, NPC.height);

            if (dropDown)
            {
                NPC.velocity.Y += 0.5f;
            }
            else if (onCollision || onPlatforms && !fallthrough)
            {
                if (NPC.velocity.Y > 0f)
                    NPC.velocity.Y = 0f;

                if (NPC.velocity.Y > -0.2f)
                    NPC.velocity.Y -= 0.025f;
                else
                    NPC.velocity.Y -= 0.2f;

                if (NPC.velocity.Y < -4f)
                    NPC.velocity.Y = -4f;

                if (Jumping) //landing effects
                {
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJump") with { Variants = [1, 2] }, NPC.Bottom);
                    for (int i = 0; i < 16; i++)
                    {
                        int side = i % 2 == 0 ? 1 : -1;
                        float speed = Main.rand.NextFloat(4, 24);
                        Vector2 vel = (Vector2.UnitX * side * speed).RotatedByRandom(MathHelper.Pi / 11);
                        Vector2 pos = NPC.Bottom - Vector2.UnitY * 10;
                        Particle p = new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 90, 0.75f, 0.98f);
                        p.Spawn();
                    }
                    Jumping = false;
                }
            }
            else
            {
                if (NPC.velocity.Y < 0f)
                    NPC.velocity.Y = 0f;

                if (NPC.velocity.Y < 0.1f)
                    NPC.velocity.Y += 0.025f;
                else
                    NPC.velocity.Y += 0.5f;
            }

            if (NPC.velocity.Y > 10f)
                NPC.velocity.Y = 10f;

            Player target = Main.player[NPC.target];
            //anti-leaving soon when terrain above you
            if (onCollision && target != null && target.active && !target.dead && target.Center.Y > NPC.Center.Y + NPC.height * 1.5f && Math.Abs(target.Center.X - NPC.Center.X) < 400)
            {
                NPC.velocity.Y += 3f;
            }
        }
        private void Movement(Vector2 target, bool goFast = false)
        {
            NPC.direction = NPC.spriteDirection = NPC.Center.X < target.X ? 1 : -1;

            if (Math.Abs(target.X - NPC.Center.X) < NPC.width / 2)
            {
                NPC.velocity.X *= 0.9f;
                if (Math.Abs(NPC.velocity.X) < 0.1f)
                    NPC.velocity.X = 0f;
            }
            else
            {
                float maxwalkSpeed = BaseWalkSpeed * NPC.scale;

                if (head == null)
                    maxwalkSpeed *= 1.2f;
                if (arms == null)
                    maxwalkSpeed *= 1.2f;

                if (goFast)
                {
                    maxwalkSpeed *= 3f;
                    if (!WorldSavingSystem.EternityMode)
                        maxwalkSpeed *= 0.75f;
                }
                else if (!WorldSavingSystem.MasochistModeReal)
                {
                    maxwalkSpeed *= 0.75f;

                    if (head != null && head.ai[0] != 0 || arms != null && arms.ai[0] != 0)
                        maxwalkSpeed *= 0.5f;
                }

                if (NPC.dontTakeDamage)
                    maxwalkSpeed *= 0.75f;

                int walkModifier = WorldSavingSystem.EternityMode ? 30 : 40;
                if (WorldSavingSystem.MasochistModeReal || arms == null || head == null)
                    walkModifier = 20;

                NPC.velocity.X = (NPC.velocity.X * walkModifier + (maxwalkSpeed * NPC.direction)) / (walkModifier + 1);
            }

            TileCollision(target.Y > NPC.Bottom.Y, Math.Abs(target.X - NPC.Center.X) < NPC.width / 2 && NPC.Bottom.Y < target.Y);
        }
        public bool Jumping = false;
        public bool playedLoop = false;
        public bool Grappling = false;

        public bool Running;

        public bool StopTreadingCache = false;

        #region AI

        public ref float State => ref NPC.ai[0];
        public enum StateEnum
        {
            Walking,
            TelegraphAttack,
            Jumping,
            Running,
        }
        public override void AI()
        {
            if (!spawned)
            {
                spawned = true;
                introJump = true;

                NPC.TargetClosest(false);

                if (FargoSoulsUtil.HostCheck)
                {
                    head = FargoSoulsUtil.NPCExists(FargoSoulsUtil.NewNPCEasy(NPC.GetSource_FromThis(), NPC.Center, ModContent.NPCType<TrojanSquirrelHead>(), NPC.whoAmI, 0, target: NPC.target), ModContent.NPCType<TrojanSquirrelHead>());
                    arms = FargoSoulsUtil.NPCExists(FargoSoulsUtil.NewNPCEasy(NPC.GetSource_FromThis(), NPC.Center, ModContent.NPCType<TrojanSquirrelArms>(), NPC.whoAmI, 0, target: NPC.target), ModContent.NPCType<TrojanSquirrelArms>());
                }
                //drop summon
                EModeUtils.DropSummon(NPC, ModContent.ItemType<SquirrelCoatofArms>(), WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel], ref spawned);

                //start by jumping
                State = (int)StateEnum.TelegraphAttack;
                NPC.ai[3] = 1f;

                LegFrameType = (int)LegAnimationType.Preparing;

                for (int i = 0; i < 80; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, NPC.velocity.X, NPC.velocity.Y, 50, default, 4f);
                    Main.dust[d].velocity.Y -= 1.5f;
                    Main.dust[d].velocity *= 1.5f;
                    Main.dust[d].noGravity = true;
                }

                FargoSoulsUtil.GrossVanillaDodgeDust(NPC);

                //SoundEngine.PlaySound(SoundID.Roar, Main.player[NPC.target].Center);
            }

            Player player = Main.player[NPC.target];
            NPC.direction = NPC.spriteDirection = NPC.Center.X < player.Center.X ? 1 : -1;

            if (arms == null && Grappling)
                Grappling = false;

            if (LegFrameType == (int)LegAnimationType.Walking && (LegFrameAltY == (LegFrameMax - 1) || LegFrameY == (LegFrameMax - 1)) && (LegFramecounter >= 2.5f || LegFramecounter <= 0f))
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TrojanStep with { Volume = 0.6f, Pitch = 0, PitchVariance = 1 }, NPC.Bottom);
            }

            bool despawn = false;
            switch ((int)State)
            {
                case (int)StateEnum.Walking: //mourning wood movement
                    {

                        Vector2 target = player.Bottom - Vector2.UnitY;
                        if (Math.Abs(NPC.velocity.Y) < 0.05f && NPC.localAI[3] >= 2)
                        {
                            if (NPC.localAI[3] == 2)
                            {
                                NPC.localAI[3] = 0f;
                            }
                            else
                            {
                                NPC.localAI[3] -= 1;
                                State = (int)StateEnum.TelegraphAttack;
                                NPC.ai[3] = 1f;
                            }

                            if (WorldSavingSystem.MasochistModeReal)
                            {
                                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJump") with { Variants = [1, 2] }, NPC.Bottom);

                                ExplodeAttack();
                            }
                        }

                        bool goFast = despawn;
                        if (!Grappling)
                            Movement(target, goFast);
                        else               
                            LegFrameType = (int)LegAnimationType.Jumping;
                        

                        if (arms != null && (NPC.localAI[3] == -1 || NPC.localAI[3] == 1)) //from arms
                            NPC.direction = NPC.spriteDirection = (int)NPC.localAI[3];

                        bool canDoAttacks = WorldSavingSystem.EternityMode && !goFast;
                        if (canDoAttacks) //decide next action
                        {
                            float increment = 1f;
                            if (head == null)
                                increment += 0.75f;
                            if (arms == null)
                                increment += 0.75f;
                            if (WorldSavingSystem.MasochistModeReal)
                                increment += 1f;
                            if (NPC.dontTakeDamage)
                                increment /= 2;

                            if (target.Y > NPC.Top.Y)
                                NPC.ai[1] += increment;
                            else
                                NPC.ai[2] += increment;

                            if (Math.Abs(NPC.velocity.Y) < 0.05f)
                            {
                                //its structured like this to ensure body picks the right attack for the situation after being delayed by head/arms
                                bool canProceed = !(head != null && head.ai[0] != 0) && !(arms != null && arms.ai[0] != 0);

                                int threshold = 300;
                                if (NPC.ai[1] > threshold)
                                {
                                    if (canProceed)
                                    {
                                        State = (int)StateEnum.TelegraphAttack;
                                        NPC.ai[1] = 0f;
                                        //NPC.ai[2] = 0f;
                                        NPC.ai[3] = 0f;
                                        NPC.localAI[0] = 0f;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        NPC.ai[1] -= 10f;
                                    }
                                }

                                if (NPC.ai[2] > threshold)
                                {
                                    if (canProceed)
                                    {
                                        State = (int)StateEnum.TelegraphAttack;
                                        //NPC.ai[1] = 0f;
                                        NPC.ai[2] = 0f;
                                        NPC.ai[3] = 1f;
                                        NPC.localAI[0] = 0f;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        NPC.ai[2] -= 10f;
                                    }
                                }
                            }
                        }
                    }
                    break;

                case (int)StateEnum.Running:
                    {
                        Main.NewText(LegFrameType);
                        Vector2 target = player.Bottom - Vector2.UnitY;
                        float distance = NPC.Center.X - target.X;
                        bool passedTarget = Math.Sign(distance) == NPC.localAI[1];
                        bool stopTreading = StopTreadingCache || passedTarget && Math.Abs(distance) > 300;
                        if (stopTreading)
                            StopTreadingCache = true;
                        if (LegFrameType == (int)LegAnimationType.Walking && !passedTarget && !stopTreading)
                            LegFrameType = (int)LegAnimationType.Running;
                        NPC.localAI[0] -= 1f;

                        if (!playedLoop)
                        {
                            playedLoop = true;
                            SoundEngine.PlaySound(FargosSoundRegistry.TrojanTreads with { IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center, delegate (ActiveSound s)
                            {
                                s.Position = NPC.Center;
                                s.Volume = 0.8f;
                                if (Main.gameMenu || !NPC.active || State != (int)StateEnum.Running || LegFrameType != (int)LegAnimationType.Running)
                                {
                                    playedLoop = false;
                                    return false;
                                }
                        
                                return true;
                            });
                        }
                        
                        if (NPC.localAI[0] % 2 == 0 && !stopTreading)
                        {
                            Vector2 vel = (-NPC.velocity).RotatedByRandom(MathHelper.Pi / 11f);
                            vel /= 2;
                        
                            Vector2 pos = NPC.Bottom - Vector2.UnitY * 15;
                        
                            Particle p = new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 60, 0.3f, 1f);
                            p.Spawn();
                        }
                        
                        if (stopTreading)
                        {
                            //float larp = 0;
                            NPC.velocity *= 0.9f;
                            if (LegFrameType == (int)LegAnimationType.Running)
                            {
                                Running = false;
                                LegFrameType = (int)LegAnimationType.StopRunning;
                            }
                            if (LegFrameType == (int)LegAnimationType.Walking)
                                NPC.localAI[0] = 0f;

                        }

                        if (LegFrameType == (int)LegAnimationType.StopRunning)
                            NPC.direction = NPC.oldDirection;
                        
                        target = new Vector2(NPC.Center.X + 256f * NPC.localAI[1], target.Y);
                        
                        if (NPC.localAI[0] == 0f)
                            NPC.TargetClosest(false);
                        
                        if (WorldSavingSystem.EternityMode && head == null && NPC.localAI[0] % 5 == 0 && Math.Abs(NPC.velocity.X) > 1)
                        {
                            SoundEngine.PlaySound(SoundID.Item13, NPC.Top);
                            if (FargoSoulsUtil.HostCheck)
                            {
                                int p = Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Top.X, NPC.Top.Y, Main.rand.NextFloat(-3, 1) * 0.4f * NPC.direction, Main.rand.NextFloat(-8, -12),
                                ModContent.ProjectileType<TrojanEmber>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, ai0: 0.2f);
                            }
                            
                        }
                        
                        if (!NPC.HasValidTarget || NPC.Distance(player.Center) > 2400)
                        {
                            target = NPC.Center + new Vector2(256f * Math.Sign(NPC.Center.X - player.Center.X), -128);

                            NPC.TargetClosest(false);

                            despawn = true;
                        }
                        
                        if (Running)
                            Movement(target, true);

                        if (NPC.localAI[0] <= 0)
                        {
                            NPC.TargetClosest(false);

                            NPC.velocity.X = Utils.Clamp(NPC.velocity.X, -20, 20);
                            NPC.velocity.Y = Utils.Clamp(NPC.velocity.Y, -10, 10);

                            StopTreadingCache = false;

                            State = (int)StateEnum.Walking;
                            NPC.localAI[0] = 0f;
                            NPC.netUpdate = true;
                        }
                    }
                    break;

                case (int)StateEnum.TelegraphAttack: //telegraph something
                    {
                        NPC.velocity.X = 0;

                        if (LegFrameType == (int)LegAnimationType.Walking)
                        {
                            LegFrameType = (int)LegAnimationType.Preparing;
                            LegFrameY = 0;
                        }


                        TileCollision(player.Bottom.Y - 1 > NPC.Bottom.Y, Math.Abs(player.Center.X - NPC.Center.X) < NPC.width / 2 && NPC.Bottom.Y < player.Bottom.Y - 1);

                        int threshold = 105;
                        if (WorldSavingSystem.EternityMode)
                        {
                            if (head == null)
                                threshold -= WorldSavingSystem.MasochistModeReal ? 15 : 10;
                            if (arms == null)
                                threshold -= WorldSavingSystem.MasochistModeReal ? 15 : 10;
                            if (head == null && arms == null)
                                threshold -= WorldSavingSystem.MasochistModeReal ? 35 : 35;
                        }
                        if (WorldSavingSystem.MasochistModeReal || NPC.localAI[3] >= 2)
                            threshold -= 20;

                        AnimationLengthOverride = threshold;
                        AnimationLengthOverride -= 45;
                        AnimationLengthOverride = Math.Max(WorldSavingSystem.MasochistModeReal ? 25 : 35, AnimationLengthOverride);

                        if (NPC.ai[3] != 0f) //telegraphing jump
                        {
                            int dir = NPC.localAI[0] % 2 == 0 ? 1 : -1;
                            int maxShake = 3;
                            float shake = dir * maxShake * (NPC.localAI[0] / threshold);
                            NPC.position.X += shake;

                            if (LegFrameType == (int)LegAnimationType.Running) // run frame; incorrect, can happen on transition sometimes
                            {
                                LegFrameType = (int)LegAnimationType.Preparing;
                                LegFrameY = 0;
                            }
                        }
                        else // telegraphing run
                        {
                            if (LegFrameType == (int)LegAnimationType.Jumping) // jump frame; incorrect
                            {
                                LegFrameType = (int)LegAnimationType.Preparing;
                                LegFrameY = 0;
                            }
                        }

                        if (++NPC.localAI[0] > threshold)
                        {
                            NPC.localAI[0] = 0f;
                            NPC.netUpdate = true;

                            if (NPC.ai[3] == 0f)
                            {
                                State = (int)StateEnum.Running;
                                Running = true;

                                NPC.localAI[0] = 300f;
                                NPC.localAI[1] = Math.Sign(player.Center.X - NPC.Center.X);
                                NPC.localAI[2] = player.Center.X;
                            }
                            else
                            {
                                State = (int)StateEnum.Jumping;
                            }
                        }
                    }
                    break;

                case (int)StateEnum.Jumping: //jump
                    {

                        const float gravity = 0.4f;
                        float time = WorldSavingSystem.EternityMode && arms == null ? 60f : 90f;

                        if (NPC.localAI[0]++ == 0)
                        {
                            if (LegFrameType == (int)LegAnimationType.Walking)
                                LegFrameType = (int)LegAnimationType.Preparing;
                            Vector2 distance = player.Top - NPC.Bottom;

                            if (introJump)
                            {
                                distance.X /= 2;
                                introJump = false;
                            }


                            if (WorldSavingSystem.EternityMode && arms == null)
                            {
                                distance.X += NPC.width * Math.Sign(player.Center.X - NPC.Center.X);

                                if (NPC.localAI[3] < 2)
                                {
                                    NPC.localAI[3] = 2; //flag to stomp again on landing
                                    if (head == null)
                                        NPC.localAI[3] += 2; //flag to do more stomps
                                }

                                ExplodeAttack();
                            }

                            distance.X /= time;
                            distance.Y = distance.Y / time - 0.5f * gravity * time;
                            NPC.velocity = distance;

                            NPC.netUpdate = true;

                            if (arms != null)
                            {
                                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJump") with { Variants = [1, 2] }, NPC.Bottom);
                            }
                            else
                            {
                                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanJumpExplosive") with { Variants = [1, 2] }, NPC.Bottom);
                            }


                            for (int i = 0; i < 12; i++)
                            {
                                int side = i % 2 == 0 ? 1 : -1;
                                float speed = Main.rand.NextFloat(1, 2);
                                Vector2 vel = (Vector2.UnitX * side * speed).RotatedByRandom(MathHelper.Pi / 11);
                                Vector2 pos = NPC.Bottom - Vector2.UnitY * 10 + Vector2.UnitX * Main.rand.NextFloat(-1, 1) * NPC.width * 0.7f;
                                Particle p = new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 160, 0.65f, 0.98f);
                                p.Spawn();
                            }

                            Jumping = true;
                        }
                        else
                        {
                            NPC.velocity.Y += gravity;
                        }

                        if (NPC.localAI[0] > time)
                        {
                            NPC.TargetClosest(false);

                            NPC.velocity.X = Utils.Clamp(NPC.velocity.X, -20, 20);
                            NPC.velocity.Y = Utils.Clamp(NPC.velocity.Y, -10, 10);

                            State = (int)StateEnum.Walking;
                            NPC.localAI[0] = 0f;
                            NPC.netUpdate = true;
                        }
                    }
                    break;

                default:
                    State = (int)StateEnum.Walking;
                    goto case 0;
            }

            if (despawn)
            {
                if (NPC.timeLeft > 60)
                    NPC.timeLeft = 60;
            }
            else
            {
                if (NPC.timeLeft < 600)
                    NPC.timeLeft = 600;
            }

            if (head == null)
            {
                Vector2 pos = NPC.Top;
                pos.X += 2f * 2f * NPC.direction;
                pos.Y += 8;

                int width = 2 * 16;
                int height = 2 * 16;

                pos.X -= width / 2f;
                pos.Y -= height / 2f;

                /*for (int i = 0; i < 3; i++)
                {
                    int d = Dust.NewDust(pos, width, height, DustID.Smoke, NPC.velocity.X, NPC.velocity.Y, 50, default, 2.5f);
                    Main.dust[d].velocity.Y -= 1.5f;
                    Main.dust[d].velocity *= 1.5f;
                    Main.dust[d].noGravity = true;
                }*/

                if (Main.rand.NextBool(2))
                {
                    int d = Dust.NewDust(pos, width, height, DustID.Torch, NPC.velocity.X * 0.9f, NPC.velocity.Y * 0.9f, 100, default, 2f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity.Y -= Main.rand.NextFloat(3f, 8f);
                    Main.dust[d].velocity *= 1.5f;
                }

                if (Main.rand.NextBool(6))
                {
                    Particle p = new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(new Rectangle((int)pos.X, (int)pos.Y, width, height)), NPC.velocity * 0.9f - Vector2.UnitY * 6, Color.Gray, 50, 0.3f, 1f);
                    p.Spawn();
                }
            }
            else
            {
                lifeMaxHead = head.lifeMax;
                head = FargoSoulsUtil.NPCExists(head.whoAmI, ModContent.NPCType<TrojanSquirrelHead>());
            }

            if (arms == null)
            {
                Vector2 pos = NPC.Center;
                pos.X -= 16f * NPC.direction;
                pos.Y -= 3f * 16f;

                int width = 2 * 16;
                int height = 2 * 16;

                pos.X -= width / 2f;
                pos.Y -= height / 2f;

                /*for (int i = 0; i < 2; i++)
                {
                    int d = Dust.NewDust(pos, width, height, DustID.Smoke, NPC.velocity.X, NPC.velocity.Y, 50, default, 1.5f);
                    Main.dust[d].noGravity = true;
                }*/

                /*if (Main.rand.NextBool(6))
                {
                    int d2 = Dust.NewDust(pos, width, height, DustID.Torch, NPC.velocity.X * 0.4f, NPC.velocity.Y * 0.4f, 100, default, 3f);
                    Main.dust[d2].noGravity = true;
                }*/
            }
            else
            {
                lifeMaxArms = arms.lifeMax;
                arms = FargoSoulsUtil.NPCExists(arms.whoAmI, ModContent.NPCType<TrojanSquirrelArms>());
            }

            /*if (NPC.life < NPC.lifeMax / 2 && Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, NPC.velocity.X, NPC.velocity.Y, 50, default, 4f);
                Main.dust[d].velocity.Y -= 1.5f;
                Main.dust[d].velocity *= 1.5f;
                Main.dust[d].noGravity = true;
            }*/

            if (WorldSavingSystem.EternityMode)
            {

                bool wasImmune = NPC.dontTakeDamage;
                NPC.dontTakeDamage = NPC.life < NPC.lifeMax / 2 && (head != null || arms != null);

                if (wasImmune != NPC.dontTakeDamage)
                {
                    for (int i = 0; i < 6; i++)
                        ExplodeDust(NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)));
                }
            }
            else
            {
                NPC.dontTakeDamage = false;
            }

            // to prevent a bug where he played the sound again.
            if (NPC.life < NPC.lifeMax / 2 && hasplayedbreaksound == false && (arms != null || head != null))
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TrojanLegsDeath, NPC.Center);
                hasplayedbreaksound = true;
            }

            SmokeVisuals();
        }
        #endregion

        private void ExplodeAttack()
        {
            if (FargoSoulsUtil.HostCheck)
            {
                Vector2 pos = NPC.Bottom - Vector2.UnitY * 16;
                Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<TrojanShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 3f, Main.myPlayer);

            }
        }

        private void SmokeVisuals()
        {
            int armsmokedir = NPC.direction == 1 ? -25 : 16;
            Vector2 headsmokepos = NPC.Center + NPC.velocity + new Vector2(7, -63 + bodyOffset.Y);
            Vector2 armsmokepos = NPC.Center + NPC.velocity + new Vector2(armsmokedir, -58 + bodyOffset.Y);

            float rotationOffset = -MathHelper.PiOver2 + Main.rand.NextFloatDirection() * 0.51f;

            int smokeAmount = 1;

            if (head == null)
            {
                smokeAmount = 5;
            }

            if (head == null && arms == null)
            {
                smokeAmount = 3;
            }

            if (head == null && arms == null && NPC.life == NPC.lifeMax / 2)
            {
                smokeAmount = 1;
            }

            if (Main.rand.NextBool(smokeAmount) && head == null)
            {
                
                Particle p = new SmokeCloudParticle(headsmokepos, new Vector2(0, Main.rand.Next(-10, -5)), Color.Gray, 50, 0.5f, 1f);
                p.Spawn();
                p = new SmokeParticle(headsmokepos, new Vector2(0, Main.rand.Next(-10, -5)), Color.Black, 50, 0.8f, 0.02f, Main.rand.NextFloat(MathHelper.TwoPi), true);
                p.Spawn();
            }

            if (Main.rand.NextBool(3) && arms == null && head != null)
            {
                Particle p = new SmokeCloudParticle(armsmokepos, new Vector2(0, Main.rand.Next(-3, 0)), Color.Gray * 3f, 50, 0.25f, 1f);
                p.Spawn();
                p = new SmokeParticle(headsmokepos, new Vector2(0, Main.rand.Next(-3, 0)), Color.Black, 25, 0.8f, 0.02f, Main.rand.NextFloat(MathHelper.TwoPi), true);
                p.Spawn();
                //Particle p2 = new SmokeParticle(armsmokepos * -1, new Vector2(0, Main.rand.Next(-10, -5)), Color.Gray, 50, 0.5f, 0.05f);
                //p2.Spawn();
            }
        }

        private void ExplodeDust(Vector2 center)
        {


            const int width = 32;
            const int height = 32;

            Vector2 pos = center - new Vector2(width, height) / 2f;

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(pos, width, height, DustID.Smoke, 0f, 0f, 100, default, 3f);
                Main.dust[dust].velocity *= 1.4f;
            }

            for (int i = 0; i < 15; i++)
            {
                int dust = Dust.NewDust(pos, width, height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 7f;

                dust = Dust.NewDust(pos, width, height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                Main.dust[dust].velocity *= 3f;
            }

            float scaleFactor9 = 0.5f;
            for (int j = 0; j < 3; j++)
            {
                int gore = Gore.NewGore(NPC.GetSource_FromThis(), center, default, Main.rand.Next(61, 64));
                Main.gore[gore].velocity *= scaleFactor9;
                Main.gore[gore].velocity.X += 1f;
                Main.gore[gore].velocity.Y += 1f;
            }
        }

        enum LegAnimationType
        {   
            Walking,
            Preparing,
            Running,
            Jumping,
            StopRunning
        }
        public override void FindFrame(int frameHeight)
        {

            NPC.frame.X = 0;
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }

            if (NPC.frame.Y >= frameHeight * 5)
                NPC.frame.Y = 0;


            switch (LegFrameType)
            {
                //Walk Animation
                case (int)LegAnimationType.Walking:
                    {
                        LegFrameX = 3;

                        float increment = 1f / BaseWalkSpeed / NPC.scale * Math.Abs(NPC.velocity.X);
                        // trojan backstepping technology
                        increment *= Math.Sign(NPC.direction * Math.Sign(NPC.velocity.X));

                        LegFramecounter += increment;
                        if (increment == 0)
                        {
                            LegFramecounter = 0.1f;
                            LegFrameY = 0;
                        }
                            
                        if (LegFramecounter >= 2.5f)
                        {
                            LegFramecounter = 0;

                            if (++LegFrameY >= LegFrameMax)
                            {
                                LegFrameY = 0;
                            }
                                
                        }
                        else if (LegFramecounter <= 0)
                        {
                            LegFramecounter = 2.5f;

                            if (--LegFrameY < 0)
                                LegFrameY = (LegFrameMax - 1);
                        }

                        LegFrameAltX = 3;
                        int frameY = LegFrameY;
                        int frameAltY = frameY + (LegFrameMax / 2);
                        frameAltY %= LegFrameMax;
                        LegFrameAltY = frameAltY;


                    }
                    break;

                //Preparing to either jump, or run.
                case (int)LegAnimationType.Preparing:
                    {
                        int animLength = AnimationLengthOverride;
                        int framesPerFrame = 3;
                        if (animLength > 0)
                            framesPerFrame = (int)(animLength / 10f);
                        bool PreparingJump = State == (int)StateEnum.Jumping;
                        bool PreparingRun = State == (int)StateEnum.Running || (State == (int)StateEnum.TelegraphAttack && NPC.ai[3] == 0f);

                        LegFrameX = 0;
                        if (++LegFramecounter >= framesPerFrame)
                        {
                            LegFramecounter = 0;
                            if (++LegFrameY >= 5)
                                LegFrameY = 5;
                           
                            if (LegFrameY >= 5)
                            {  
                                if (PreparingJump)
                                {
                                    LegFrameX = 4;
                                    LegFrameY = 0;
                                    LegFrameType = (int)LegAnimationType.Jumping;
                                }
                                if (PreparingRun)
                                {
                                    LegFrameX = 1;
                                    LegFrameY = 0;
                                    LegFrameType = (int)LegAnimationType.Running;
                                }
                            }

                        }
                    }
                    break;

                //Running
                case (int)LegAnimationType.Running:
                    {
                        ++LegFramecounter;
                        int animLength = AnimationLengthOverride;
                        int framesPerFrame = 3;
                        if (animLength > 0)
                            framesPerFrame = (int)(animLength / 5f);

                        //Reverse running to move to next stage
                        if (State == (int)StateEnum.Walking)
                        {
                            LegFrameX = 1;
                            if (LegFramecounter >= 16)
                            {
                                LegFramecounter = 0;
                                if (--LegFrameY <= 0)
                                {
                                    LegFrameY = 0;
                                    LegFrameType = (int)LegAnimationType.Walking;
                                }
                            }
                        }
                        else if (LegFrameX == 1) //Running
                        {
                            if (LegFramecounter >= framesPerFrame)
                            {
                                LegFramecounter = 0;
                                if (++LegFrameY >= 2)
                                {
                                    LegFrameX++;
                                    LegFrameY = 0;
                                    --LegFramecounter;
                                }
                            }
                        }
                        else if (LegFrameX == 2)
                        {
                            if (LegFramecounter >= 7)
                            {
                                LegFramecounter = 0;
                                if (++LegFrameY >= 2)
                                {
                                    LegFrameY = 0;
                                }
                            }
                        }



                    }
                    break;


                //Jumping
                case (int)LegAnimationType.Jumping:
                    {
                        if (++LegFramecounter >= 16)
                        {
                            LegFramecounter = 0;
                            if (++LegFrameY >= 2)
                            {
                                LegFrameY = 2;
                            }

                            if (!Jumping && !Grappling)
                            {
                                LegFrameY = 0;
                                LegFrameType = (int)LegAnimationType.Walking;
                            }

                        }
                    }
                    break;

                case (int)LegAnimationType.StopRunning:
                    {
                        int animLength = AnimationLengthOverride;
                        int framesPerFrame = 3;
                        if (animLength > 0)
                            framesPerFrame = (int)(animLength / 8f);

                        if (LegFrameX == 2)
                        {
                            LegFrameY = 3;
                            LegFrameX = 1;
                        }

                        if (LegFrameX == 1)
                        {
                            if (++LegFramecounter >= framesPerFrame)
                            {
                                LegFramecounter = 0;
                                if (--LegFrameY <= 0)
                                {
                                    LegFrameY = 5;
                                    LegFrameX = 0;
                                }
                            }
                        }
                        else
                        {
                            if (++LegFramecounter >= framesPerFrame)
                            {
                                LegFramecounter = 0;

                                if (--LegFrameY <= 0)
                                {
                                    LegFrameY = 0;
                                    LegFrameType = (int)LegAnimationType.Walking;
                                }

                            }
                        }
                    }
                    break;

                default:
                    {
                        LegFrameType = (int)LegAnimationType.Walking;
                    }
                    goto case (int)LegAnimationType.Walking;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                return true;
            }

            Texture2D BodyTexture = TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = new(NPC.frame.X, NPC.frame.Y, NPC.frame.Width / 2, NPC.frame.Height);
            Vector2 origin = rectangle.Size() / 2f;
            //Legs
            Rectangle LegRectangle = new(96 * LegFrameX, 104 * LegFrameY, 96, 104);
            Vector2 LegOrigin = LegRectangle.Size() / 2f;
            Rectangle LegRectangleAlt = new(96 * LegFrameAltX, 104 * LegFrameAltY, 96, 104);
            Vector2 LegAltOrigin = LegRectangleAlt.Size() / 2f;

            Color color = drawColor;
            color = NPC.GetAlpha(color);

            SpriteEffects effects = NPC.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (LegFrameX == 0)
            {
                bodyOffset = Vector2.Lerp(new(0, 0), new(0, 2), LegFrameY);
            }
            else if (LegFrameX == 1)
            {
                bodyOffset = Vector2.Lerp(new(0, 0), new(0, -6), LegFrameY);
            }
            else if (LegFrameX == 2)
            {
                bodyOffset = new(0, -6);
                bodyOffset += Vector2.Lerp(new(0, 0), new(0, -1), LegFrameY);
            }
            else
            {
                bodyOffset = new(0, 0);
            }

            if (arms != null)
            {
                var trojanArms = arms.As<TrojanSquirrelArms>();
                int animationType = trojanArms.AltArmAnimationType switch
                {
                    0 => 0,
                    2 => 2,
                    _ => trojanArms.ArmsAnimationType
                };
                Rectangle armsFrame = trojanArms.GetFrame(animationType, arms.frame.Height);
                Rectangle ArmRectangle = new(armsFrame.X, armsFrame.Y, armsFrame.Width / 3, armsFrame.Height);
                Main.EntitySpriteDraw(ArmTexture.Value, NPC.Center - screenPos + new Vector2(NPC.direction < 0 ? 0 : 73f, NPC.gfxOffY + 26 * NPC.scale) + bodyOffset, ArmRectangle, color, NPC.rotation, origin, NPC.scale * 0.9f, effects, 0);
            }

            Main.EntitySpriteDraw(LegTexture.Value, NPC.Center - screenPos + new Vector2(NPC.direction < 0 ? -32 : 46f, NPC.gfxOffY + 32 * NPC.scale), LegFrameType == (int)LegAnimationType.Walking ? LegRectangleAlt : LegRectangle, color, NPC.rotation, LegAltOrigin, NPC.scale, effects, 0);

            Main.EntitySpriteDraw(BodyTexture, NPC.Center - screenPos + new Vector2(NPC.direction < 0 ? 40 : -25f, NPC.gfxOffY - 43 * NPC.scale) + bodyOffset, rectangle, color, NPC.rotation, origin, NPC.scale, effects, 0);

            Main.EntitySpriteDraw(LegTexture.Value, NPC.Center - screenPos + new Vector2(NPC.direction < 0 ? 40 : -24f, NPC.gfxOffY + 32 * NPC.scale), LegRectangle, color, NPC.rotation, LegOrigin, NPC.scale, effects, 0);

            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 2; i <= 7; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TrojanSquirrelGore{i}").Type, NPC.scale);
                }
            }
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.LesserHealingPotion;
        }

        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel], -1);

            if (!NPC.AnyNPCs(ModContent.NPCType<Squirrel>()))
            {
                int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<Squirrel>());
                if (n != Main.maxNPCs)
                {
                    Main.npc[n].homeless = true;
                    if (TownNPCName != default)
                        Main.npc[n].GivenName = TownNPCName;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // I have setup the loot placement in this way because 
            // when registering loot for an npc, the bestiary checks for the order of loot registered.
            // For parity with vanilla, the order is as follows: Trophy, Classic Loot, Expert Loot, Master loot.

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TrojanSquirrelTrophy>(), 10));

            LeadingConditionRule rule = new(new Conditions.NotExpert());

            rule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<TrojanMask>(), 7));

            rule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Planks>(), 1, 50, 50));

            rule.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<TreeChainsaw>(), ModContent.ItemType<AcornCannon>(), ModContent.ItemType<SnowballStaff>(), ModContent.ItemType<KamikazeSquirrelStaff>()));
            rule.OnSuccess(ItemDropRule.OneFromOptions(1,
                ItemID.Squirrel,
                ItemID.SquirrelRed
            //ItemID.SquirrelGold,
            //ItemID.GemSquirrelAmber,
            //ItemID.GemSquirrelAmethyst,
            //ItemID.GemSquirrelDiamond,
            //ItemID.GemSquirrelEmerald,
            //ItemID.GemSquirrelRuby,
            //ItemID.GemSquirrelSapphire,
            //ItemID.GemSquirrelTopaz
            ));
            rule.OnSuccess(ItemDropRule.Common(ItemID.SquirrelHook, 3));
            rule.OnSuccess(ItemDropRule.Common(ItemID.Acorn, 1, 15, 25));
            rule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<WoodlandCharm>()));
            rule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<LumberJaxe>(), 10));

            npcLoot.Add(rule);

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<TrojanSquirrelBag>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<TrojanSquirrelRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<TrojanPet>(), 4));
        }

        public static int HeadIconIndex;

        public static int bodyIconIndex;

        public static void LoadHeadIcon()
        {
            string BodyPath = "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanSquirrel_Body_Boss";
            string HeadPath = "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanSquirrel_Head_Boss";
            FargowiltasSouls.Instance.AddBossHeadTexture(BodyPath);
            bodyIconIndex = ModContent.GetModBossHeadSlot(BodyPath);
            HeadIconIndex = ModContent.GetModBossHeadSlot(HeadPath);
        }

        public override void BossHeadSlot(ref int index)
        {
            if (head == null)
                index = bodyIconIndex;
            else
                index = HeadIconIndex;
            base.BossHeadSlot(ref index);
        }

        public override void BossHeadSpriteEffects(ref SpriteEffects spriteEffects)
        {
            spriteEffects = NPC.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        }
    }
}
