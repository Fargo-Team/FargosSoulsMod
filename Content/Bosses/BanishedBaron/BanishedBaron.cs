using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.BossBars;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Placables.Furniture.Trophies;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static FargowiltasSouls.FargowiltasSouls;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    [AutoloadBossHead]
    public partial class BanishedBaron : ModNPC
    {
        public override string Texture => FargoTexture.Content.Bosses.BanishedBaron.BanishedBaron_Bosses.KEY;
        Player player => Main.player[NPC.target];

        #region Variables
        public enum StateEnum //ALL states
        {
            Opening,
            Phase2Transition,
            P1BigNuke,
            P1MineChase,
            P1DashDown,
            P1SeafloorMines,
            P1Shockwave,
            P1Propeller,
            P2TornadoDash,
            P2DashDown,
            P2RocketStorm,
            P2TornadoPush,
            P2LaserSweep,
            P2ComboNuke,
            DeathAnimation
        }

        public static List<int> P1Attacks =>
        //these are randomly chosen attacks in p1
        [
            (int)StateEnum.P1BigNuke,
            (int)StateEnum.P1MineChase,
            (int)StateEnum.P1DashDown,
            (int)StateEnum.P1SeafloorMines,
            (int)StateEnum.P1Shockwave
        ];
        public static List<int> P2Attacks =>
        //these are randomly chosen attacks in p2
        [
            (int)StateEnum.P2TornadoDash,
            (int)StateEnum.P2DashDown,
            (int)StateEnum.P2RocketStorm,
            (int)StateEnum.P2TornadoPush,
            (int)StateEnum.P2LaserSweep,
            (int)StateEnum.P2ComboNuke
        ];

        public bool Attacking = true;
        public bool HitPlayer = true;
        public int Trail = 0;

        bool DidWhirlpool = false;

        bool startedThrusterLoop = false;

        public int Phase = 1;

        public int ArenaProjID = -1;

        public const int MaxWhirlpools = 40;

        public List<int> availablestates = [];

        public Vector2 LockVector1 = Vector2.Zero;

        public int LastState;
        public Vector2 LockVector2 = Vector2.Zero;

        //NPC.ai[] overrides
        public ref float Timer => ref NPC.ai[0];
        public ref float State => ref NPC.ai[1];
        public ref float AI2 => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];
        public ref float AI4 => ref NPC.localAI[0];
        public bool Desperation => NPC.GetLifePercent() <= 0.15f;
        public int ShakeDuration = 0;
        private bool droppedSummon = false;
        #endregion

        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;
            NPCID.Sets.TrailCacheLength[NPC.type] = 10;
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);

            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                CustomTexturePath = $"FargowiltasSouls/Assets/Textures/Content/Bosses/BanishedBaron/{Name}_Still",
                Position = new Vector2(16 * 4.4f, 16 * 0.7f),
            });

            if (!Main.dedServ)
            {
                BaronHead = FargoTexture.Content.Bosses.BanishedBaron.BaronHead.Asset;
                BaronHead_Glow = FargoTexture.Content.Bosses.BanishedBaron.BaronHead_glow.Asset;
                BaronHead_Glow2 = FargoTexture.Content.Bosses.BanishedBaron.BaronHead_glow2.Asset;
                BaronEngine = FargoTexture.Content.Bosses.BanishedBaron.BaronEngines.Asset;
                BaronEngine_Glow = FargoTexture.Content.Bosses.BanishedBaron.BaronEngines_glow.Asset;
                BaronThruster = FargoTexture.Content.Bosses.BanishedBaron.BaronThrusters.Asset;
                BaronThruster_Glow = FargoTexture.Content.Bosses.BanishedBaron.BaronThrusters_glow.Asset;
                Willbur = FargoTexture.Content.Bosses.BanishedBaron.BaronWillbur.Asset;
                BaronWings = FargoTexture.Content.Bosses.BanishedBaron.BaronWings.Asset;
                BaronWings_Glow = FargoTexture.Content.Bosses.BanishedBaron.BaronWings_glow.Asset;
                BaronWingsBack = FargoTexture.Content.Bosses.BanishedBaron.BaronWingsBack.Asset;
                BaronWingsBack_Glow = FargoTexture.Content.Bosses.BanishedBaron.BaronWingsBack_glow.Asset;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 25000;
            NPC.defense = 15;
            NPC.damage = 56;
            NPC.knockBackResist = 0f;
            NPC.width = 132; //194
            NPC.height = 132;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Baron/BaronHit") with { Variants = [1, 2, 3], PitchRange = (-0.7f, -0.5f), Volume = 0.5f };
            NPC.DeathSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Baron/BaronDeath");
            NPC.alpha = 255;
            NPC.BossBar = ModContent.GetInstance<BaronBossBar>();


            NPC.value = Item.buyPrice(0, 2);

        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                // This is required because we have NPC.alpha = 255, in the bestiary it would look transparent
                return NPC.GetBestiaryEntryColor();
            }
            return base.GetAlpha(drawColor);
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(ArenaProjID);
            writer.Write(Phase);
            writer.WriteVector2(LockVector1);
            writer.WriteVector2(LockVector2);
            writer.Write(LastState);
            writer.Write(DidWhirlpool);
            writer.Write(startedThrusterLoop);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            ArenaProjID = reader.ReadInt32();
            Phase = reader.ReadInt32();
            LockVector1 = reader.ReadVector2();
            LockVector2 = reader.ReadVector2();
            LastState = reader.ReadInt32();
            DidWhirlpool = reader.ReadBoolean();
            startedThrusterLoop = reader.ReadBoolean();
        }
        #endregion
        #region Overrides
        #region Hitbox
        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            if (HitPlayer)
            {
                Vector2 boxPos = target.position;
                Vector2 boxDim = target.Size;
                return Collides(boxPos, boxDim);
            }
            return false;
        }
        public override bool CanHitNPC(NPC target)
        {
            if (HitPlayer)
            {
                Vector2 boxPos = target.position;
                Vector2 boxDim = target.Size;
                return Collides(boxPos, boxDim);
            }
            return false;
        }
        public bool Collides(Vector2 boxPos, Vector2 boxDim)
        {
            //circular hitbox-inator
            Vector2 ellipseDim = NPC.Size;
            Vector2 ellipseCenter = NPC.position + 0.5f * new Vector2(NPC.width, NPC.height);

            float x = 0f; //ellipse center
            float y = 0f; //ellipse center
            if (boxPos.X > ellipseCenter.X)
            {
                x = boxPos.X - ellipseCenter.X; //left corner
            }
            else if (boxPos.X + boxDim.X < ellipseCenter.X)
            {
                x = boxPos.X + boxDim.X - ellipseCenter.X; //right corner
            }
            if (boxPos.Y > ellipseCenter.Y)
            {
                y = boxPos.Y - ellipseCenter.Y; //top corner
            }
            else if (boxPos.Y + boxDim.Y < ellipseCenter.Y)
            {
                y = boxPos.Y + boxDim.Y - ellipseCenter.Y; //bottom corner
            }
            float a = ellipseDim.X / 2f;
            float b = ellipseDim.Y / 2f;

            return x * x / (a * a) + y * y / (b * b) < 1; //point collision detection
        }
        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }
        public override void Load()
        {
            On_NPC.ApplyTileCollision += ModifyHitbox;
            On_NPC.GetTileCollisionParameters += ModifyHitbox2;
        }
        private void ModifyHitbox(On_NPC.orig_ApplyTileCollision orig, NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
        {
            if (self.ModNPC is BanishedBaron)
            {
                cPosition = self.Center;
                cWidth = 1;
                cHeight = 1;
                orig(self, fall, cPosition, cWidth, cHeight);
            }
            else orig(self, fall, cPosition, cWidth, cHeight);
        }
        private void ModifyHitbox2(On_NPC.orig_GetTileCollisionParameters orig, NPC self, out Vector2 cPosition, out int cWidth, out int cHeight)
        {
            if (self.ModNPC is BanishedBaron)
            {
                orig(self, out cPosition, out cWidth, out cHeight);
                cPosition = self.Center;
                cWidth = 1;
                cHeight = 1;
            }
            else orig(self, out cPosition, out cWidth, out cHeight);
        }
        #endregion
        public override bool? CanFallThroughPlatforms() => true;
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            if (NPC.Opacity < 0.5f)
                return false;
            return base.DrawHealthBar(hbPosition, ref scale, ref position);
        }
        public override void BossHeadSlot(ref int index)
        {
            //if (NPC.Opacity < 0.5f)
            //    index = -1;
            base.BossHeadSlot(ref index);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 360);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (State == (int)StateEnum.Phase2Transition)
            {
                modifiers.FinalDamage /= 4;
            }
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron], -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.GreaterHealingPotion;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life - hit.Damage < 0 && !NPC.dontTakeDamage)
            {
                hit.Null();
                NPC.life = 10;
                NPC.dontTakeDamage = true;
                State = (int)StateEnum.DeathAnimation;
                Timer = 0;
                NPC.velocity = Vector2.Zero;

                SoundEngine.PlaySound(SoundID.Item62 with { Pitch = 0.0f, Volume = 2f }, NPC.Center);

                Vector2 expos = NPC.position - NPC.Size / 2;
                int exwidth = NPC.width * 2;
                int exheight = NPC.height * 2;
                for (int i = 0; i < 30; i++)
                {
                    int dust = Dust.NewDust(expos, exwidth,
                        exheight, DustID.Smoke, 0f, 0f, 100, default, 3f);
                    Main.dust[dust].velocity *= 1.4f;
                }

                for (int i = 0; i < 20; i++)
                {
                    int dust = Dust.NewDust(expos, exwidth,
                        exheight, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 7f;
                    dust = Dust.NewDust(expos, exwidth,
                        exheight, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                    Main.dust[dust].velocity *= 3f;
                }

                float scaleFactor9 = 0.5f;
                if (!Main.dedServ)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        int gore = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center,
                            default,
                            Main.rand.Next(61, 64));

                        Main.gore[gore].velocity *= scaleFactor9;
                        Main.gore[gore].velocity += new Vector2(1f, 1f).RotatedBy(MathHelper.TwoPi / 4 * j);
                    }
                }

            }
            if (NPC.life <= 0)
            {
                CameraSystem.StartScreenshake(NPC.Center, 15, 4);
                for (int i = 1; i <= 7; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    float vel = NPC.velocity.Length();
                    float spd = Main.rand.NextFloat(vel * 1.25f, vel * 1.3f);
                    if (!Main.dedServ && i != 5)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2) * spd, ModContent.Find<ModGore>(Mod.Name, $"BaronGore{i}").Type, NPC.scale);
                }

                for (int j = 0; j < 20; j++)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                    Vector2 vel = Main.rand.NextVector2CircularEdge(1, 1) * Main.rand.NextFloat(16, 24);
                    int type = Main.rand.Next(6) + 1;
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, vel, ModContent.Find<ModGore>(Mod.Name, $"BaronScrapGore{type}").Type, NPC.scale);
                }

                if (FargoSoulsUtil.HostCheck)
                {
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCID.Goldfish);
                }
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // I have setup the loot placement in this way because 
            // when registering loot for an npc, the bestiary checks for the order of loot registered.
            // For parity with vanilla, the order is as follows: Trophy, Classic Loot, Expert Loot, Master loot.

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BaronTrophy>(), 10));

            LeadingConditionRule rule = new(new Conditions.NotExpert());

            rule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<BaronMask>(), 7));

            rule.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<TheBaronsTusk>(), ModContent.ItemType<RoseTintedVisor>(), ModContent.ItemType<NavalRustrifle>(), ModContent.ItemType<DecrepitAirstrikeRemote>()));
            rule.OnSuccess(ItemDropRule.OneFromOptions(1, 
                ItemID.AnglerHat,
                ItemID.AnglerVest,
                ItemID.AnglerPants,
                ItemID.HighTestFishingLine,
                ItemID.AnglerEarring,
                ItemID.TackleBox,
                ItemID.Sextant, 
                ItemID.WeatherRadio, 
                ItemID.FishermansGuide,
                ItemID.FishingBobber));
            rule.OnSuccess(ItemDropRule.Common(ItemID.GoldenBugNet, 50, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.GoldenFishingRod, 150, 1, 1));
            npcLoot.Add(rule);

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<BanishedBaronBag>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BaronRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<BiteSizeBait>(), 4));
        }

        #endregion
        #region AI
        public override bool PreAI()
        {
            EModeGlobalNPC.baronBoss = NPC.whoAmI;
            HandleSky();
            return base.PreAI();
        }
        public override void AI()
        {
            if (Phase == 2)
            {
                int maxSpeed = Main.IsItStorming? 128 : 78;
                int minSpeed = Main.IsItStorming? 28 : 78;
                float targetWindSpeed = MathHelper.Lerp(maxSpeed, minSpeed, NPC.GetLifePercent() + (Main.expertMode ? 0.33f : 0.5f)) / 50f;
                float currentWindSpeed = Math.Abs(Main.windSpeedCurrent);
                if (currentWindSpeed <= targetWindSpeed || currentWindSpeed >= targetWindSpeed)
                {
                    int worldSide = (NPC.Center.X / 16f) <= Main.spawnTileX ? -1 : 1;

                    // the game uses the value of Main.windSpeedTarget when trying to randomly spawn lightning bolts during thunderstorms
                    // which means if the wind speed is too high! the game throws endless exceptions and freezes because maxValue is invalid
                    // Yay!
                    Main.UseStormEffects = false;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Main.windSpeedTarget = targetWindSpeed * worldSide;
                    }            
                }
            }

            if (Phase == 2 && !startedThrusterLoop)
            {
                startedThrusterLoop = true;
                SoundEngine.PlaySound(FargosSoundRegistry.BaronThrusterLoop with { Volume = 0.8f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center, delegate (ActiveSound s)
                {
                    s.Position = NPC.Center;
                    s.Volume = 0.6f;
                    s.Pitch = 1 + (NPC.velocity.Length() / 20);
                    if (!NPC.active || State == (int)StateEnum.DeathAnimation)
                        return false;

                    return true;
                });
            }

            //Defaults
            NPC.noTileCollide =
                Phase == 2 ||
                Collision.SolidCollision(NPC.Center, 1, 1) ||
                !Collision.CanHitLine(NPC.Center, 1, 1, player.position, player.width, player.height);
            //no tile collide in p2, tile collide in p1 except if in tiles, or if obstructed

            if (Phase == 1 && NPC.Center.Y < player.Center.Y && !(Collision.WetCollision(NPC.Center, 1, 1) || Collision.SolidCollision(NPC.Center, 1, 1)))
            {
                NPC.position.Y += 4f;
                NPC.velocity.Y += 1f;
            }
            NPC.defense = NPC.defDefense;
            NPC.direction = NPC.spriteDirection = NPC.rotation.ToRotationVector2().X > 0 ? 1 : -1;

            if (HitPlayer && Phase == 1 || State == (float)StateEnum.Phase2Transition)
            {
                Lighting.AddLight(NPC.Center, TorchID.Pink);
            }

            if (!AliveCheck(player))
                return;

            if (State == 0 && Timer == 0) //opening
            {
                NPC.position = player.Center + new Vector2(Math.Sign(player.Center.X - Main.spawnTileX) * 1400, -100) - NPC.Size / 2;
                NPC.rotation = NPC.SafeDirectionTo(player.Center).ToRotation();
                NPC.velocity = Vector2.Zero;
            }
            //Phase 1/2 specific passive attributes
            switch (Phase)
            {
                case 1:
                    if (State != (float)StateEnum.Opening || Timer >= 60) //also do it during opening but only after 1 sec
                    {
                        //inflict all nearby permanently with Please Go Underwater debuff that PRESSES them down
                        if (NPC.Distance(Main.LocalPlayer.Center) < 2000)
                        {
                            Main.LocalPlayer.AddBuff(ModContent.BuffType<BaronsBurdenBuff>(), 1);
                        }
                    }
                    if (Wet() && NPC.velocity.Length() > 3)
                    {
                        //stream of water dust and bubbles behind
                        if (Main.rand.NextBool(2) && Main.netMode != NetmodeID.Server)
                        {
                            Vector2 backPos = NPC.Center - Vector2.Normalize(NPC.velocity) * 220 / 2f + Main.rand.NextVector2Circular(10, 10);
                            Bubble.Spawn(backPos, -NPC.velocity.RotatedByRandom(MathF.PI * 0.12f) * Main.rand.NextFloat(0.6f, 1f) / 2f, 1, 30, rotation: Main.rand.NextFloat(MathF.Tau));
                            Dust.NewDust(backPos, 2, 2, DustID.Water, -NPC.velocity.X, -NPC.velocity.Y, 0, default, 1f);
                        }
                    }
                    break;
                case 2:
                    int type = ModContent.ProjectileType<BaronArenaWhirlpool>();
                    if (ArenaProjID == -1 && FargoSoulsUtil.HostCheck)
                    {
                        ArenaProjID = Projectile.NewProjectile(NPC.GetSource_FromThis(), player.Center, Vector2.Zero, type, FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 3f, Main.myPlayer, NPC.whoAmI, 0);

                    }
                    NPC.netUpdate = true;
                    break;
            }
            //Normal looping attack AI

            if (Attacking) //Phases and random attack choosing
            {
                switch ((StateEnum)State) //Attack Choices
                {
                    // stuff
                    case StateEnum.Opening:
                        Opening();
                        break;
                    case StateEnum.Phase2Transition:
                        Phase2Transition();
                        break;
                    // p1
                    case StateEnum.P1BigNuke:
                        P1BigNuke();
                        break;
                    case StateEnum.P1MineChase:
                        P1MineChase();
                        break;
                    case StateEnum.P1DashDown:
                        P1DashDown();
                        break;
                    case StateEnum.P1SeafloorMines:
                        P1SeafloorMines();
                        break;
                    case StateEnum.P1Shockwave:
                        P1Shockwave();
                        break;
                    case StateEnum.P2TornadoDash:
                        P2TornadoDash();
                        break;
                    case StateEnum.P2DashDown:
                        P2DashDown();
                        break;
                    case StateEnum.P2RocketStorm:
                        P2RocketStorm();
                        break;
                    case StateEnum.P2TornadoPush:
                        P2TornadoPush();
                        break;
                    case StateEnum.P2LaserSweep:
                        P2LaserSweep();
                        break;
                    case StateEnum.P2ComboNuke:
                        P2ComboNuke();
                        break;
                    // end
                    case StateEnum.DeathAnimation:
                        DeathAnimation();
                        break;
                    default:
                        StateReset();
                        break;
                }
            }
            if (ShakeDuration > 0)
                ShakeDuration--;
            else
                ShakeDuration = 0;
            Timer++;

            if (ThrusterFrameType == (int)ThrusterAnimationID.ThrusterLoop || ThrusterFrameType == (int)ThrusterAnimationID.FastThrusterLoop)
            {
                Vector2 smokePos = NPC.Center - NPC.rotation.ToRotationVector2() * NPC.width * 0.4f + Main.rand.NextVector2Circular(14, 14);
                smokePos -= (NPC.rotation + NPC.direction * MathHelper.PiOver2).ToRotationVector2() * NPC.height * 0.2f;
                SmokeCloudParticle.EasySpawn(smokePos, (-NPC.velocity / 2).RotatedByRandom(MathHelper.PiOver2 * 0.14f), Color.HotPink, 25, 0.44f, 1f);
            }
        }
        bool Wet(Vector2? pos = null) //small helper
        {
            if (pos == null)
            {
                pos = NPC.Center;
            }
            return Collision.WetCollision((Vector2)pos, 1, 1);
        }
        #endregion
        #region States
        void Opening()
        {
            HitPlayer = false;
            //Main.NewText(Timer);
            //Main.NewText((StateEnum)State);

            if (Timer == 1)
            {
                HeadFrameType = (int)HeadAnimationID.Mines;
                WingFrameType = (int)WingAnimationID.Spinning;
            }
            //NPC.rotation = (float)(Math.Sin(MathHelper.ToRadians(Timer) * 16) * MathHelper.Pi/24);
            if (LockVector1 == Vector2.Zero)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.TypeAlive<MechLureProjectile>())
                    {
                        LockVector1 = p.Center;
                        break;
                    }
                }
                if (LockVector1 == Vector2.Zero) //no lure found
                {
                    LockVector1 = player.Center;
                }
            }
            if (NPC.alpha > 0)
            {
                NPC.alpha -= 2;
            }
            else
            {
                NPC.alpha = 0;
            }
            if (LockVector1 != Vector2.Zero)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, LockVector1, 1.5f);
                //Movement(LockVector1, 50f, 10f);
                NPC.velocity = Vector2.Lerp(NPC.velocity, (LockVector1 - NPC.Center) * (Timer / 90f) * 0.4f, 0.3f);
            }


            //hold pan until cutscene ends.
            if (CrossMod.CalamityFables.Loaded && LockVector1 != player.Center)
            {
                CameraSystem.SlideCameraToPosition(LockVector1, 0.5f);
                CameraSystem.ZoomIn(0.5f / 3f);
            }

            if (Timer == 60)
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Baron/BaronSummon"), NPC.Center);

                ScreamParticle.EasySpawn(NPC.Center, 90, 5, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f));
                EModeUtils.DropSummon(NPC, ModContent.ItemType<MechLure>(), WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron], ref droppedSummon, ModeHandler.EternityMode);

                string songName = Language.GetTextValue("Mods.FargowiltasSouls.MusicDisplay.WilloftheWaves.DisplayName");
                string composerName = "Zentaque & Azathoth";

                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 2000 * 2000 && CrossMod.CalamityFables.Mod != null)
                {
                    CrossMod.CalamityFables.Mod.Call("vfx.displayBossIntroCard",
                        Language.GetTextValue("Mods.FargowiltasSouls.NPCs.BanishedBaron.DisplayName"),
                        Language.GetTextValue("Mods.FargowiltasSouls.NPCs.BanishedBaron.FablesTitle"),
                        90,
                        NPC.Center.X > Main.LocalPlayer.Center.X, // should bar be horizontally flipped
                        Color.Blue, //color of the bar's borders
                        Color.HotPink, //color of the bosses title
                        Color.DarkBlue, // first color of the chromatic abberation effect around the bosses name
                        Color.DarkSlateBlue, // second color of the chromatic abberation effect around the bosses name
                        songName,
                        composerName
                    );

                    CrossMod.CalamityFables.Mod.Call("vfx.toggleUIVisibilty", false);
                }

                HeadFrameType = (int)HeadAnimationID.ClosingMouth;
            }
            if (Timer > 60)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
            }
            if (Timer > 150)
            {
                HitPlayer = true;
                StateReset();
            }
        }
        void Phase2Transition()
        {
            HitPlayer = false;
            const int transTime = 150;

            if (Timer < 135)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitX * NPC.DirectionTo(player.Center).X, 6);
            }
            else if (Timer < 150)
            {
                Vector2 up = NPC.Center + new Vector2(0.1f * Math.Sign(NPC.SafeDirectionTo(player.Center).X), -5);
                if (Wet())
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, up, 15);
            }
            if (!Wet())
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitX * NPC.DirectionTo(player.Center).X, 2);

            if (Timer == 1)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronHit with { Variants = [1, 2, 3], PitchRange = (-0.7f, -0.5f), Volume = 0.5f }, NPC.Center);
                HitPlayer = false;
            }
            if (Timer == 45)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronPropellerEject, NPC.Center);

                if (!Main.dedServ)
                {
                    Vector2 propeller = NPC.Center + new Vector2(-44 * NPC.direction, -20);//.RotatedBy(NPC.rotation);
                    Gore.NewGore(NPC.GetSource_FromThis(), propeller, new Vector2(-12 * NPC.direction, 0), ModContent.Find<ModGore>(Mod.Name, $"BaronPhaseTransitionGore{-4 * NPC.direction}").Type, NPC.scale);

                    Vector2 fin = NPC.Center + new Vector2(-2 * NPC.direction, -40);//.RotatedBy(NPC.rotation);
                    Gore.NewGore(NPC.GetSource_FromThis(), fin, new Vector2(0, Main.rand.NextFloat(-9, -12)), ModContent.Find<ModGore>(Mod.Name, $"BaronPhaseTransitionGore{-2 * NPC.direction}").Type, NPC.scale);

                    Vector2 frontWing = NPC.Center + new Vector2(-10 * NPC.direction, -10);//.RotatedBy(NPC.rotation);
                    Gore.NewGore(NPC.GetSource_FromThis(), frontWing, new Vector2(-1.8f * NPC.direction, 0), ModContent.Find<ModGore>(Mod.Name, $"BaronPhaseTransitionGore{-3 * NPC.direction}").Type, NPC.scale);

                    Vector2 backWing = NPC.Center + new Vector2(100 * NPC.direction, -10);//.RotatedBy(NPC.rotation);
                    Gore.NewGore(NPC.GetSource_FromThis(), backWing, new Vector2(1.3f * NPC.direction, 0), ModContent.Find<ModGore>(Mod.Name, $"BaronPhaseTransitionGore{-1 * NPC.direction}").Type, NPC.scale);
                }

                ThrusterFrameType = (int)ThrusterAnimationID.PhaseTransition;
                WillburFrameType = (int)WillburAnimationID.PhaseTransition;
                HeadFrameType = (int)HeadAnimationID.Inactive;
                EngineFrameType = (int)EngineAnimationID.PhaseTransition;
                WingFrameType = (int)WingAnimationID.PhaseTransition;
            }
            if (Timer > 45 && Timer < transTime)
            {
                EngineInterpolant += 0.04f;
                EngineInterpolant = Math.Clamp(EngineInterpolant, 0, 1);
            }
            if (Timer >= 135 && Wet() && NPC.velocity.Y > -10)
                NPC.velocity.Y -= 6f;

            if (Timer < transTime)
            {
                CameraSystem.StartUniversalScreenshake(6, 5);
                if (Main.LocalPlayer.wet)
                {
                    Main.LocalPlayer.velocity.Y -= 0.05f;
                }
                NPC.velocity *= 0.8f;
            }
            if (Timer == transTime)
            {
                //NPC.velocity = NPC.rotation.ToRotationVector2() * 20;
                SoundEngine.PlaySound(FargosSoundRegistry.BaronYell, NPC.Center);
                Phase = 2;
                FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);

                HeadFrameType = (int)HeadAnimationID.Roar;
                EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                WillburFrameType = (int)WillburAnimationID.Idle;
                WingFrameType = (int)WingAnimationID.ThrusterLoop;

            }
            if (Timer > transTime)
            {
                if (!Wet() || Timer > transTime + 90)
                {
                    NPC.velocity *= 0.96f;
                    if (NPC.velocity.Length() < 2f && Timer > transTime + 40)
                    {
                        DidWhirlpool = false; // reset this
                        HitPlayer = true;
                        availablestates.Clear();
                        StateReset();

                    }
                }
                if (Main.LocalPlayer.wet && Main.LocalPlayer.velocity.Y > -20)
                {
                    Main.LocalPlayer.velocity.Y -= 0.75f;
                    Main.LocalPlayer.position.Y -= 2f;
                }
            }

        }
        public float camInterpolant;
        void DeathAnimation()
        {
            if (HeadFrameType != (int)HeadAnimationID.Still && HeadFrameType != (int)HeadAnimationID.Inactive)
                HeadFrameType = (int)HeadAnimationID.Still;
            const int AnimTime = 285;
            HitPlayer = false;
            Main.musicFade[Main.curMusic] = (float)Utils.Lerp(1f, 0.3f, Timer / AnimTime);
            NPC.velocity *= 0.93f;
            NPC.Opacity = 1;

            if (Timer < 5)
                NPC.direction = (NPC.Center.X <= player.Center.X ? 1 : -1);
            NPC.rotation = NPC.direction == -1 ? MathHelper.Pi : 0; //(float)Utils.Lerp(NPC.rotation, 0 + NPC.direction == -1 ? 0 : 0, Timer / AnimTime);

            if (Timer <= 25)
            {
                NPC.velocity = NPC.SafeDirectionTo(player.Center + new Vector2(200 * -NPC.direction, 0)) * 5;
                WillburFrameType = (int)WillburAnimationID.Happy;
            }

            camInterpolant += 0.03f;
            camInterpolant = MathHelper.Clamp(camInterpolant, 0, 0.7f);
            CameraSystem.SlideCameraToPosition(NPC.Center, camInterpolant);
            CameraSystem.ZoomIn(0.7f / 8);

            if (WillburFrameType == (int)WillburAnimationID.Stare && FargoSoulsUtil.HostCheck)
            {
                if (WillburFrameY == 5 && WillburFrameCounter <= 0)
                    SoundEngine.PlaySound(FargosSoundRegistry.plink with { Volume = 0.3f }, NPC.Center);
            }

            if (Timer >= 15 && Timer <= 120)
            {
                if (Main.rand.NextBool(3))
                {
                    Vector2 sparkPosition = NPC.Top;
                    Vector2 sparkVelocity = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(3, 13);
                    SparkParticleEmitter.SpawnSparkWithBloom(new()
                    {
                        SpawnPosition = sparkPosition,
                        Velocity = sparkVelocity,
                        DrawColor = Color.Pink,
                        Scale = new(0.45f, 1.2f),
                        Lifetime = Main.rand.Next(10, 25)
                    });
                }
            }
            

            if (Timer == 120)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 position = NPC.Top - new Vector2(0, 800);
                    Vector2 velocity = position.SafeDirectionTo(NPC.Center);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), position, velocity, ModContent.ProjectileType<BaronLightningStrike>(), 0, 0, Main.myPlayer, ai2: 840); 
                    SoundEngine.PlaySound(FargosSoundRegistry.Thunder with { Volume = 0.6f }, NPC.Center);
                }
                ShakeDuration = 30;
                ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                WingFrameType = (int)WingAnimationID.InactiveThruster;
                EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                WillburFrameType = (int)WillburAnimationID.Shock;
                HeadFrameType = (int)HeadAnimationID.Inactive;
            }

            if (Timer == 155)
                WillburFrameType = (int)WillburAnimationID.Stare;

            if (Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1) || Timer > AnimTime)
            {
                CameraSystem.StartScreenshake(NPC.Center, 10, 3);

                int ExplosionDiameter = 500;

                BaronNuke.ExplosionVisual(NPC.Center, ExplosionDiameter * 2, NPC.GetSource_FromThis());

                if (!Main.dedServ)
                {
                    float scaleFactor9 = 2;
                    for (int j = 0; j < 20; j++)
                    {
                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, (Vector2.UnitX * 5).RotatedByRandom(MathHelper.TwoPi), Main.rand.Next(61, 64), scaleFactor9);
                    }
                }

                SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
                NPC.StrikeInstantKill();
            }
        }
        #region Phase 1 Attacks
        void P1BigNuke()
        {
            RepelBottom();

            int startup = 40;
            if (Timer < startup)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
                HeadFrameType = (int)HeadAnimationID.Nuke;

                NPC.velocity *= 0.92f;
            }
            else
            {
                HeadFrameType = (int)HeadAnimationID.ClosingMouth;

                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
                ThrusterFrameType = (int)ThrusterAnimationID.Spinning;

                if (Timer > startup + 60 && NPC.Distance(player.Center) > 300)
                {
                    NPC.velocity += NPC.rotation.ToRotationVector2() * 0.5f;
                    NPC.velocity *= 0.96f;
                }
                else
                {
                    NPC.velocity *= 0.96f;
                }
            }

            if (Timer == startup)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronNukeShoot, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 vel = NPC.rotation.ToRotationVector2() * 10f;
                    AI2 = Main.rand.NextFloat(190, 220); //nuke duration
                    NPC.netUpdate = true;
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.Zero) * 50, vel, ModContent.ProjectileType<BaronNuke>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, AI2, player.whoAmI);
                }
            }
            if (Timer > AI2 + startup && AI2 > 0)
            {
                StateReset();
            }
        }
        void P1MineChase()
        {
            int startup = 30;
            int chaseTime = 120;
            int endlagTime = ModeHandler.MasochistMode ? 30 : 80;
            if (Timer < startup)
            {
                if (Timer == startup - 15)
                {
                    ShakeDuration = 30;
                }
                if (Timer == startup - 10)
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP1, NPC.Center);

                ThrusterFrameType = (int)ThrusterAnimationID.FastSpinning;
                WingFrameType = (int)WingAnimationID.FastSpinning;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);

                RepelBottom();

                NPC.velocity *= 0.9f;

                if (!Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1))
                    AI4 = 1;
                else AI4 = 0;
            }
            else if (Timer < startup + chaseTime)
            {
                float rot = 1;
                float spd = 1.4f;
                if (!Collision.WetCollision(NPC.Center, 1, 1))
                {
                    rot = 4;
                    spd = 0;
                }
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, rot);

                float ramp = MathHelper.Clamp((Timer - startup) / (chaseTime * 0.7f), 0, 1);
                NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, 24);

                if (Timer > startup + chaseTime / 4 && Timer % 35 == 30)
                {
                    SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 3, player.whoAmI);
                    }
                }

                if (!Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1))
                    AI4 = 0;

                if (Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1) && AI4 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronHit with { PitchRange = (-0.7f, -0.5f), Volume = 0.5f }, NPC.Center);
                    Timer = startup + chaseTime;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 v = Vector2.Normalize(NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.2f)) * Main.rand.NextFloat(7, 10);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + v, v, ModContent.ProjectileType<BaronScrap>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                        }
                    }
                }
            }
            else
            {
                ThrusterFrameType = (int)ThrusterAnimationID.Spinning;
                WingFrameType = (int)WingAnimationID.Spinning;
                int spd = ModeHandler.MasochistMode ? 7 : 3;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, spd);
                NPC.velocity *= 0.94f;
            }
            if (Timer > startup + chaseTime + endlagTime)
            {
                NPC.velocity *= 0;
                StateReset();
            }
        }
        void P1DashDown()
        {
            int startup = 50;
            int accelTime = 16;
            int dashTime = 50;
            int midTime = 28;
            int dash2Time = 50;
            int endlag = ModeHandler.MasochistMode ? 15 : 40;
            int dashEndTime = startup + dashTime + midTime + dash2Time;

            void Rockets()
            {
                if (!ModeHandler.MasochistMode)
                    return;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = -2; i <= 2; i++)
                    {
                        if (i == 0)
                            continue;

                        float rot = MathF.PI * 0.17f * i;
                        rot += NPC.rotation;
                        Vector2 v = rot.ToRotationVector2();
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + (v * 30), v * 1.25f, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 4, player.whoAmI);
                    }
                }

                for (int i = 0; i < 12; i++)
                {
                    float rot = Main.rand.NextFloat(-1, 1);
                    Vector2 v = NPC.rotation.ToRotationVector2().RotatedBy(rot * MathHelper.PiOver2 * 0.8f);
                    float offset = 0.5f + Math.Abs(rot) / 2;

                    SparkParticleEmitter.SpawnSparkWithBloom(new()
                    {
                        SpawnPosition = NPC.Center + v * offset * 50,
                        Velocity = v * offset * Main.rand.NextFloat(12f, 24f),
                        DrawColor = Color.OrangeRed,
                        Scale = new(Main.rand.NextFloat(0.8f, 1.2f)),
                        Lifetime = 12
                    }, Color.Red);
                }
            }

            if (Timer < startup) // position
            {
                ThrusterFrameType = (int)ThrusterAnimationID.FastSpinning;
                WingFrameType = (int)WingAnimationID.SpinningUp;
                float rotSpeed = 5;


                Vector2 target = player.Center + (NPC.Center.Y - player.Center.Y).NonZeroSign() * Vector2.UnitY * 400 + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 100;
                target = FindSeafloor(target);

                for (int i = 0; i < 400 / 16; i++)
                {
                    if (!Collision.WetCollision(target - NPC.Size / 2, NPC.width, NPC.height))
                        target.Y += 16;
                }

                Movement(target, 24f, 4);

                if (NPC.Distance(player.Center) < NPC.width * 3)
                    NPC.velocity.X += player.DirectionTo(NPC.Center).X;

                if (NPC.Distance(target) > 200 && Timer > startup - 15 && Timer < startup - 12)
                    Timer = startup - 15;

                if (Timer > startup - 12)
                {
                    ShakeDuration = 15;
                    NPC.velocity *= 0.84f;
                    rotSpeed = 0.5f;
                    WingFrameType = (int)WingAnimationID.FastSpinning;
                }


                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, rotSpeed);
            }
            else if (Timer < startup + dashTime)
            {
                if (Timer == startup)
                {
                    // sfx
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP1, NPC.Center);

                    Rockets();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * -20;
                }
                if (Timer < startup + accelTime)
                {
                    float spd = 6f;
                    float max = 55f;
                    float ramp = MathHelper.Clamp((Timer - startup) / (accelTime * 0.7f), 0, 1);
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }
                else
                {

                }

                if (Timer > startup + accelTime * 0.75f && Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1))
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronHit with { PitchRange = (-0.7f, -0.5f), Volume = 0.5f }, NPC.Center);
                    Timer = dashEndTime;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 v = Vector2.Normalize(NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.2f)) * Main.rand.NextFloat(7, 10);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + v, v, ModContent.ProjectileType<BaronScrap>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                        }
                    }
                }
            }
            else if (Timer < startup + dashTime + midTime)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 6);
                NPC.velocity *= 0.85f;
                RepelBottom();

                if (Timer > startup + dashTime + midTime - 15)
                {
                    ShakeDuration = 15;
                }
            }
            else if (Timer < startup + dashTime + midTime + dash2Time)
            {
                int d2startTime = startup + dashTime + midTime;
                if (Timer == d2startTime)
                {
                    // sfx
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP1, NPC.Center);

                    Rockets();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * -20;
                }
                if (Timer < d2startTime + accelTime)
                {
                    float spd = 6f;
                    float max = 55f;
                    float ramp = MathHelper.Clamp((Timer - d2startTime) / (accelTime * 0.7f), 0, 1);
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }

                if (Timer > d2startTime + accelTime * 0.75f && Collision.SolidCollision(NPC.Center + NPC.velocity, 1, 1))
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronHit with { PitchRange = (-0.7f, -0.5f), Volume = 0.5f }, NPC.Center);
                    Timer = dashEndTime;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 v = Vector2.Normalize(NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.2f)) * Main.rand.NextFloat(7, 10);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + v, v, ModContent.ProjectileType<BaronScrap>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                        }
                    }
                }
            }
            else
            {
                int spd = ModeHandler.MasochistMode ? 8 : 3;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, spd);
                NPC.velocity *= 0.93f;
            }
            if (Timer > startup + dashTime + midTime + dash2Time + endlag)
            {
                WingFrameType = (int)WingAnimationID.Spinning;
                NPC.velocity *= 0;
                StateReset();
            }
        }
        void P1SeafloorMines()
        {
            int windup = 20;
            int waitTime = 25 + (ModeHandler.MasochistMode ? 75 : 140) + 15;

            int freq = 12;
            int amt = 4;
            int spacing = 430;

            NPC.velocity *= 0.95f;
            HeadFrameType = (int)HeadAnimationID.Roar;
            NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);

            if (Timer == windup)
            {
                // sfx
                SoundEngine.PlaySound(FargosSoundRegistry.BaronRoar with { Pitch = -0.25f }, NPC.Center);

                ScreamParticle.EasySpawn(NPC.Center, 45, 2, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f));

                LockVector1 = player.Center;
                CameraSystem.StartScreenshake(NPC.Center, 4, 5);
            }

            if (Timer >= windup && Timer < windup + freq * amt && Timer % freq == 0)
            {
                int i = (int)((Timer - windup) / freq);
                i -= 2;

                Vector2 pos = LockVector1 + Vector2.UnitX * spacing * i * NPC.DirectionTo(LockVector1).X.NonZeroSign();
                pos.Y -= 500;

                int maxDistY = 550 + 500;
                for (int j = 0; j < maxDistY; j += 16)
                {
                    if (Collision.SolidCollision(pos, 8, 8))
                        break;
                    pos.Y += 16;
                }
                pos = FindSeafloor(pos);

                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), pos + Vector2.UnitY * 50, Vector2.Zero, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 1, player.whoAmI);
                }
            }

            if (Timer > windup && Timer < windup + freq * amt)
            {
                NPC.velocity += NPC.rotation.ToRotationVector2() * 0.5f;
                NPC.velocity *= 0.96f;
            }

            if (Timer > windup + waitTime)
            {
                NPC.velocity *= 0;
                StateReset();
            }
        }
        void P1Shockwave()
        {
            int windupTime = 150;
            int endTime = ModeHandler.MasochistMode ? 30 : 50;
            int freqMin = 30;
            int freqMax = 5;

            ref float shockwaveTimer = ref AI3;

            if (Timer == 1)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + NPC.rotation.ToRotationVector2() * NPC.width * 0.5f, NPC.rotation.ToRotationVector2() * 2, ModContent.ProjectileType<BaronShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, -(windupTime - 1), ai2: NPC.whoAmI);
                }
            }

            if (Timer < windupTime)
            {
                HeadFrameType = (int)HeadAnimationID.LaserPrep;
                Vector2 pos = player.Center;
                if (ModeHandler.MasochistMode)
                    pos += player.velocity * 15;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, pos, 1.5f);
                NPC.velocity += NPC.rotation.ToRotationVector2() * 0.4f;
                NPC.velocity *= 0.92f;

                float lerper = Timer / windupTime;
                int freq = (int)MathHelper.Lerp(freqMin, freqMax, lerper);
                if (++shockwaveTimer > freq)
                {
                    SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.25f + 1f * lerper, MaxInstances = 0 }, NPC.Center);
                    shockwaveTimer = 0;
                }
            }
            else if (Timer == windupTime)
            {
                HeadFrameType = (int)HeadAnimationID.Still;
                SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
                NPC.velocity -= NPC.rotation.ToRotationVector2() * 40;
            }
            else
            {
                NPC.velocity *= 0.92f;
                if (Timer > windupTime + endTime)
                {
                    NPC.velocity *= 0;
                    StateReset();
                }
            }

        }
        #endregion
        #region Phase 2 Attacks
        void P2TornadoDash()
        {
            // line up horizontally
            // dash and forward thrusters
            // when hit tornado, fade out, turn around, fade in, keep going same speed
            // drop some mines behind while dashing

            int windupTime = 100;
            int telegraphTime = 40;
            int dashDuration = 60 * 6;
            int endlag = 25;

            if (Timer < windupTime)
            {
                Vector2 pos = player.Center + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 700;
                Movement(pos, 15f, 1.2f);
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);

                if (Timer > windupTime - telegraphTime)
                {
                    WillburFrameType = (int)WillburAnimationID.Angry;
                    HeadFrameType = (int)HeadAnimationID.Roar;
                    ShakeDuration = 15;
                }

                if (Timer > windupTime - 10)
                {
                    EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                    ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                    WingFrameType = (int)WingAnimationID.InactiveThruster;
                    ShakeDuration = 15;
                }
            }
            if (Timer == windupTime)
            {
                NPC.velocity = NPC.rotation.ToRotationVector2() * 16;
                SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.25f }, NPC.Center);
                P2DashPoof();
                P2DashPoof();
                P2DashPoof();

                if (ModeHandler.MasochistMode)
                    AI2 = 1;

                EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                WingFrameType = (int)WingAnimationID.InactiveThruster;
                HeadFrameType = (int)HeadAnimationID.OpeningMouth;
            }
            if (Timer == windupTime + 15) // animation
            {
                EngineFrameType = (int)EngineAnimationID.FastThrusterLoop;
                ThrusterFrameType = (int)ThrusterAnimationID.FastThrusterLoop;
            }

            if (AI2 == 1 && Math.Abs(NPC.Center.X - player.Center.X) < 100)
            {
                AI2 = 0;
                SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                }
            }

            int dir = NPC.velocity.X.NonZeroSign();
            Projectile arena = Main.projectile[ArenaProjID];
            if (Timer > windupTime + 15 && AI3 == 0 && arena != null && arena.active && arena.type == ModContent.ProjectileType<BaronArenaWhirlpool>())
            {
                var whirlpool = arena.ModProjectile as BaronArenaWhirlpool;
                Vector2 center = arena.Center;

                if (dir < 0)
                {
                    if (NPC.Center.X < center.X - whirlpool?.WaterwallDistance + NPC.width)
                    {
                        AI3 = 1;
                    }
                }
                else if (dir > 0)
                {
                    if (NPC.Center.X > center.X + whirlpool?.WaterwallDistance - NPC.width)
                    {
                        AI3 = -1;
                    }
                }
            }

            if (AI3 != 0)
            {
                AI3 += Math.Sign(AI3);
                float fadeTimer = Math.Abs(AI3);
                fadeTimer = (int)fadeTimer;
                int fadeTime = 52;
                if (fadeTimer < fadeTime)
                {
                    EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                    ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                    NPC.Opacity -= 0.15f;
                    NPC.velocity *= 0.82f;
                }
                else if (fadeTimer == fadeTime)
                {
                    NPC.position.Y = MathHelper.Lerp(NPC.Center.Y, player.Center.Y + NPC.height / 2, 0.8f);
                    NPC.velocity = NPC.DirectionTo(player.Center) * 4;
                    NPC.rotation = NPC.velocity.ToRotation();
                }
                else if (fadeTimer > fadeTime)
                {
                    NPC.Opacity += 1f / 5;
                    if (NPC.Opacity >= 1)
                    {
                        EngineFrameType = (int)EngineAnimationID.FastThrusterLoop;
                        ThrusterFrameType = (int)ThrusterAnimationID.FastThrusterLoop;
                        NPC.Opacity = 1;
                        AI3 = 0;
                        AI2 = 1;

                        int amt = 25;
                        for (int i = -amt; i <= amt; i++)
                        {
                            Vector2 vel = NPC.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * Math.Sign(i)) * Main.rand.NextFloat(4f, 18f);
                            SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(NPC.Hitbox), vel, Color.WhiteSmoke, 90, 0.55f, 1f);
                        }
                    }
                }

                if (NPC.Opacity < 1)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Main.rand.NextVector2Circular(4, 4), Color.WhiteSmoke, 25, 0.55f, 1f);
                    }
                    
                }
            }
            else if (Timer > windupTime && (Timer < windupTime + dashDuration || Desperation))
            {
                ShakeDuration = 4;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 0.25f);
                NPC.velocity = NPC.velocity.Length() * NPC.rotation.ToRotationVector2();
                NPC.velocity += NPC.rotation.ToRotationVector2() * 1f;
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, 34f); //ClampLength(0, 34f);
            }
            else if (Timer > windupTime + dashDuration && !Desperation)
            {

                NPC.velocity *= 0.92f;
                if (NPC.velocity.Length() < 6f)
                {
                    EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                    ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                    WillburFrameType = (int)WillburAnimationID.Idle;
                    WingFrameType = (int)WingAnimationID.ThrusterLoop;
                    HeadFrameType = (int)HeadAnimationID.Still;
                }
                if (Timer > windupTime + dashDuration + endlag)
                {
                    NPC.velocity = Vector2.Zero;
                    StateReset();
                }
            }
        }
        void P2DashDown()
        {
            int startup = 65;
            int accelTime = 8;
            int dashTime = 24;
            int midTime = 30;
            int dash2Time = 24;
            int endlag = 40;

            int d2startTime = startup + dashTime + midTime;
            int dashEndTime = startup + dashTime + midTime + dash2Time;

            if (Timer < startup) // position
            {
                float rotSpeed = 5;

                int dirY = (NPC.Center.Y - player.Center.Y).NonZeroSign();

                Vector2 target = player.Center + dirY * Vector2.UnitY * 500 + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 140;

                Movement(target, 20f, 3);

                if (NPC.Distance(player.Center) < NPC.width * 3)
                    NPC.velocity.X += player.DirectionTo(NPC.Center).X;

                if (NPC.Distance(target) > 150 && Timer > startup - 15)
                    Timer = startup - 15;

                if (Timer > startup - 12)
                {
                    NPC.velocity *= 0.84f;
                    rotSpeed = 0.5f;
                    WingFrameType = (int)WingAnimationID.ThrusterLoop;
                }


                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, rotSpeed);

                if (Timer >= startup - 15)
                {
                    EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                    ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                    WingFrameType = (int)WingAnimationID.InactiveThruster;
                    ShakeDuration = 15;
                }
            }
            else if (Timer < startup + dashTime)
            {
                if (Timer == startup)
                {
                    // sfx
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                    P2DashPoof();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * 20;

                    if (ModeHandler.MasochistMode)
                    {
                        SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                            vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                        }
                    }
                }
                if (Timer < startup + accelTime)
                {
                    float spd = 1.5f;
                    float max = 40f;
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }
                else
                {

                }

                if (Timer == startup + dashTime / 2)
                {
                    SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                    }
                }
            }
            else if (Timer < d2startTime)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 6);
                NPC.velocity *= 0.85f;

                if (Timer >= d2startTime - 15)
                {
                    EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                    ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                    WingFrameType = (int)WingAnimationID.InactiveThruster;
                    ShakeDuration = 15;
                }
                else
                {
                    EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                    ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                    WingFrameType = (int)WingAnimationID.ThrusterLoop;
                }

            }
            else if (Timer < startup + dashTime + midTime + dash2Time)
            {

                if (Timer == d2startTime)
                {
                    // sfx
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                    P2DashPoof();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * 20;

                    if (ModeHandler.MasochistMode)
                    {
                        SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                            vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                        }
                    }
                }
                if (Timer < d2startTime + accelTime)
                {
                    float spd = 1.5f;
                    float max = 40f;
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }
                else
                {

                }

                if (Timer == d2startTime + dashTime / 2)
                {
                    SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = -NPC.velocity.SafeNormalize(Vector2.Zero) * 3;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.6f);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                    }
                }
            }
            else
            {
                int spd = ModeHandler.MasochistMode ? 8 : 3;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, spd);
                NPC.velocity *= 0.93f;
            }
            if (Timer > startup + dashTime + midTime + dash2Time + endlag)
            {
                NPC.velocity *= 0;
                StateReset();
            }
        }
        void P2RocketStorm()
        {
            float startup = 0;
            float windupTime = ModeHandler.MasochistMode ? 60 : 80;
            float endlagTime = 70;
            float dashTime = windupTime + endlagTime;
            int dashes = 2;

            if (Timer >= startup)
            {
                float dashTimer = Timer - startup;
                dashTimer %= dashTime;
                if (dashTimer < windupTime)
                {
                    Vector2 target = player.Center + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 700 + Vector2.UnitY * 400 * Math.Sign(NPC.Center.Y - player.Center.Y);

                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, new(player.Center.X, MathHelper.Lerp(target.Y, player.Center.Y, 0.25f)), 7);

                    
                    Movement(target, 20f, 3f);

                    if (dashTimer > windupTime - 10)
                    {
                        ShakeDuration = 15;
                        EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                        ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                        WingFrameType = (int)WingAnimationID.InactiveThruster;
                    }
                    else
                    {
                        EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                        ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                        WingFrameType = (int)WingAnimationID.ThrusterLoop;
                    }

                }
                else if (dashTimer == windupTime)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                    P2DashPoof();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * 15;
                }
                else
                {

                    int freq = ModeHandler.MasochistMode ? 9 : 11;
                    if (Timer % freq == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                        Vector2 center = NPC.Center - NPC.rotation.ToRotationVector2() * 0.2f * NPC.width;

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 dir = NPC.DirectionTo(player.Center).RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                            float mspd = 2;
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), center, dir * mspd, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2);
                        }
                    }

                    float spd = 1.5f;
                    float max = 25f;
                    //NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 0.25f);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }
            }
            if (Timer > startup + dashTime * dashes + 20)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2TornadoPush()
        {
            float startup = 60;
            if (Timer == 1)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronRoar, NPC.Center);
                HeadFrameType = (int)HeadAnimationID.Roar;
                WillburFrameType = (int)WillburAnimationID.Happy;
            }
            float windupTime = ModeHandler.MasochistMode ? 40 : 50;
            float endlagTime = 30;
            float dashTime = windupTime + endlagTime;
            int dashes = 3;
            if (Timer < startup)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);

                Vector2 target = player.Center + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 640;
                Movement(target, 20f, 3f);
            }
            if (Timer >= startup)
            {
                float dashTimer = Timer - startup;
                dashTimer %= dashTime;
                if (dashTimer < windupTime)
                {
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 7);

                    Vector2 target = player.Center + Vector2.UnitX * player.DirectionTo(NPC.Center).X * 640;
                    Movement(target, 20f, 3f);

                    if (dashTimer > windupTime - 10)
                    {
                        ShakeDuration = 15;
                        EngineFrameType = (int)EngineAnimationID.ThrusterLoop;
                        ThrusterFrameType = (int)ThrusterAnimationID.ThrusterLoop;
                        WingFrameType = (int)WingAnimationID.InactiveThruster;
                    }
                    else
                    {
                        EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                        ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                        WingFrameType = (int)WingAnimationID.ThrusterLoop;
                    }

                }
                else if (dashTimer == windupTime)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                    P2DashPoof();

                    NPC.velocity = NPC.rotation.ToRotationVector2() * 15;
                }
                else
                {

                    if ((ModeHandler.MasochistMode || Timer > startup + dashTime) && Math.Abs(NPC.Center.X - player.Center.X) < 300)
                    {
                        if (Timer % 4 == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                            Vector2 center = NPC.Center - NPC.rotation.ToRotationVector2() * 0.2f * NPC.width;
                            for (int i = -1; i <= 1; i += 2)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Vector2 dir = NPC.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * i);
                                    float mspd = 1;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), center, dir * mspd, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2);
                                }
                            }
                        }
                    }

                    float spd = 1.5f;
                    float max = 40f;
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 0.25f);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd;
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(NPC.velocity.Length(), 0, max);
                }
            }
            if (Timer > startup + dashTime * dashes + 20)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }

        }
        void P2ComboNuke()
        {
            // overlaps with other attacks
            int startup = 40;
            if (Timer < startup)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
                Vector2 target = player.Center + player.DirectionTo(NPC.Center) * 500;
                Movement(target, 14f, 1.25f);
                HeadFrameType = (int)HeadAnimationID.Nuke;

                NPC.velocity *= 0.92f;
            }
            else
            {
                HeadFrameType = (int)HeadAnimationID.ClosingMouth;

                NPC.velocity *= 0.92f;
            }

            if (Timer == startup)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronNukeShoot, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 vel = NPC.rotation.ToRotationVector2() * 10f;
                    AI2 = Main.rand.NextFloat(190, 220); //nuke duration
                    NPC.netUpdate = true;
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel.SafeNormalize(Vector2.Zero) * 50, vel, ModContent.ProjectileType<BaronNuke>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, AI2, player.whoAmI, 1);
                }
            }
            if (Timer > startup + 50 && AI2 > 0)
            {
                StateReset();
            }
        }
        void P2LaserSweep()
        {
            // change laser -> starts at 0 length, extends; doesn't reposition to center of arena but just repositions a little bit

            HeadFrameType = (int)HeadAnimationID.LaserLoop;

            const int PositioningTime = 60;
            int WindupTime = ModeHandler.MasochistMode ? 85 : 95;
            int AttackTime = 120;
            const int Endlag = 10;
            const float MaxRot = MathHelper.Pi / 5;

            if (Timer == 1)
            {
                LockVector1 = player.Center + Vector2.UnitX * player.DirectionTo(NPC.Center).X.NonZeroSign() * 450;
                //go towards center of arena so you don't get fucked by arena border and can't go around
                Projectile arena = Main.projectile[ArenaProjID];
                if (arena != null && arena.active && arena.type == ModContent.ProjectileType<BaronArenaWhirlpool>())
                {
                    Vector2 center = arena.Center;
                    var whirlpool = arena.ModProjectile as BaronArenaWhirlpool;
                    float minDistance = NPC.width * 4f;
                    if (center.X - whirlpool.WaterwallDistance + minDistance >= center.X + whirlpool.WaterwallDistance - minDistance)
                        LockVector1.X = center.X;
                    else
                        LockVector1.X = MathHelper.Clamp(LockVector1.X, center.X - whirlpool.WaterwallDistance + minDistance, center.X + whirlpool.WaterwallDistance - minDistance);
                }

            }
            LockVector1.Y = player.Center.Y + Math.Sign(NPC.Center.Y - player.Center.Y) * 200;
            if (Timer < PositioningTime) //get to position
            {
                Vector2 target = LockVector1;

                Movement(target, 18f, 1.25f);
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
            }
            else if (Timer < PositioningTime + WindupTime) //rotate with telegraph line
            {
                NPC.velocity *= 0.9f;
                Vector2 target = LockVector1;
                Movement(target, 18f, 1.25f);


                if (Timer == PositioningTime)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronLaserTelegraph with { Volume = 1.25f }, NPC.Center);
                    NPC.netUpdate = true;
                    ScreamParticle.EasySpawn(NPC.Center, 45, 2, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f));
                    LockVector2 = player.Center;
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.rotation.ToRotationVector2(), ModContent.ProjectileType<BaronEyeFlash>(), 0, 0f, Main.myPlayer, ai0: NPC.whoAmI);
                }
                //AI3 = MathHelper.SmoothStep(0, 1, (Timer - PositioningTime) / WindupTime); // telegraph opacity
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitX * NPC.DirectionTo(LockVector2).X.NonZeroSign() + 1f * Vector2.UnitY * Math.Sign(NPC.Center.Y - LockVector2.Y), 1f);
            }
            else if (Timer < PositioningTime + WindupTime + AttackTime) //rotate back with attack deathray
            {
                AI3 = 0;
                NPC.velocity *= 0.8f;
                float RotationSpeed = ModeHandler.EternityMode ? 2.1f : 1.5f;
                float atkTimer = Timer - PositioningTime - WindupTime;
                float speeduptime = 40;
                if (atkTimer < speeduptime)
                {
                    RotationSpeed = MathHelper.Lerp(0, RotationSpeed, atkTimer / speeduptime);
                }

                if (Timer == PositioningTime + WindupTime)
                {
                    AI4 = FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), (LockVector2 - NPC.Center)); //cache rotation direction towards player
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronLaserSoundSlow with { Pitch = -0.2f, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.rotation.ToRotationVector2(), ModContent.ProjectileType<BaronDeathray>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, ai0: NPC.whoAmI, ai2: AttackTime);
                    }
                    NPC.netUpdate = true;
                }
                float rotDirection = Math.Sign(AI4);
                NPC.rotation += rotDirection * RotationSpeed * MathHelper.Pi / 180; //keep rotating in direction rotated first frame, no turning direction


            }
            else if (Timer > PositioningTime + WindupTime + AttackTime + Endlag)
            {
                NPC.velocity = Vector2.Zero;
                HeadFrameType = (int)HeadAnimationID.Still;
                StateReset();
            }
        }
        #endregion
        #endregion
        #region Help Methods
        void Movement(Vector2 target, float maxSpeed = 35f, float speedMultiplier = 1f)
        {
            float accel = 0.4f * speedMultiplier;
            float decel = 0.7f * speedMultiplier;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed * speedMultiplier);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }
        Vector2 FindSeafloor(Vector2 target, float offsetUp = 0, bool forceToFloor = false)
        {
            var pos = FargoSoulsUtil.FindGround(target);
            if (forceToFloor)
                return new Vector2(pos.X, pos.Y - offsetUp);
            return new Vector2(pos.X, Math.Min(pos.Y - offsetUp, target.Y));
        }
        void P2DashPoof()
        {
            for (int i = 0; i < 17; i++)
            {
                Vector2 vel = NPC.rotation.ToRotationVector2().RotatedByRandom(MathHelper.PiOver2) * Main.rand.NextFloat(7f, 20f) * -1;
                Dust.NewDust(NPC.Center - NPC.rotation.ToRotationVector2() * NPC.width * 0.45f - Vector2.One * 10, 20, 20, DustID.PinkTorch, vel.X, vel.Y);
            }

            for (int i = 0; i < 12; i++)
            {
                Vector2 vel = NPC.rotation.ToRotationVector2().RotatedByRandom(MathHelper.PiOver2 * 0.38f) * Main.rand.NextFloat(14f, 30f) * -1;

                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = NPC.Center - NPC.rotation.ToRotationVector2() * NPC.width * 0.45f,
                    Velocity = vel,
                    DrawColor = Color.Pink,
                    Scale = new(1f),
                    Lifetime = 15
                }, Color.Red);
            }

        }
        void RepelBottom()
        {
            Vector2 floor = FindSeafloor(NPC.Top, 1);
            if (floor.Y < NPC.Center.Y)
                NPC.velocity.Y -= 0.5f;
        }
        void StateReset(bool randomizeState = true)
        {
            HeadFrameType = (int)HeadAnimationID.Still;
            if (Phase > 1)
            {
                WillburFrameType = (int)WillburAnimationID.Idle;
                EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                WingFrameType = (int)WingAnimationID.ThrusterLoop;
            }

            NPC.TargetClosest(false);
            if (randomizeState)
                RandomizeState();
            bool expertP2 = NPC.GetLifePercent() < 0.5f && Phase == 1 && Main.expertMode;
            bool nonexpertP2 = NPC.GetLifePercent() < (1f/3) && Phase == 1 && !Main.expertMode;
            if (expertP2 || nonexpertP2)
            {
                State = (float)StateEnum.Phase2Transition;
            }
            if (Desperation)
            {
                State = (float)StateEnum.P2TornadoDash;
            }
            Timer = 0;
            AI2 = 0;
            AI3 = 0;
            AI4 = 0;
        }
        void RandomizeState() // cycles between attacks in a random order: for increased variety
        {
            List<int> GetAttacks()
            {
                List<int> attacks = availablestates.ToArray().ToList(); // copy

                attacks.Remove(LastState); // just to make sure
                // remove bad combos
                if (LastState == (int)StateEnum.P1BigNuke)
                    attacks.Remove((int)StateEnum.P1Shockwave);
                if (LastState == (int)StateEnum.P1Shockwave)
                    attacks.Remove((int)StateEnum.P1BigNuke);

                if (LastState == (int)StateEnum.P2ComboNuke)
                    attacks.Remove((int)StateEnum.P2TornadoPush);

                if (attacks.Count == 0)
                {
                    availablestates.Clear();
                    if (Phase == 1)
                    {
                        availablestates.AddRange(P1Attacks);
                    }
                    else if (Phase == 2)
                    {
                        availablestates.AddRange(P2Attacks);
                    }
                    availablestates.Remove(LastState); //avoid possible repeat after refilling list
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
                availablestates.Remove((int)State);
            }
            LastState = (int)State;
            NPC.netUpdate = true;
        }
        bool AliveCheck(Player p, bool forceDespawn = false)
        {
            if (forceDespawn || !p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 5000f)
            {
                NPC.TargetClosest();
                p = Main.player[NPC.target];
                if (forceDespawn || !p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 5000f)
                {
                    NPC.noTileCollide = true;
                    if (NPC.timeLeft > 30)
                        NPC.timeLeft = 30;
                    NPC.velocity.Y += 1f;
                    if (NPC.timeLeft == 1)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);
                        }
                    }
                    return false;
                }
            }
            if (NPC.timeLeft < 600)
                NPC.timeLeft = 600;

            return true;
        }
        void HandleSky()
        {
            if (Phase < 2)
                return;
            string name = "FargowiltasSouls:BaronSky";

            if (!SkyManager.Instance[name].IsActive())
            {
                SkyManager.Instance.Activate(name);
            }
        }
        #endregion
    }
}