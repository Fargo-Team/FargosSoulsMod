
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Relics;
using FargowiltasSouls.Content.Items.Placables.Trophies;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Patreon.DanielTheRobot;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using static FargowiltasSouls.FargowiltasSouls;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    [AutoloadBossHead]
    public partial class BanishedBaron : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/BanishedBaron", "BanishedBaron");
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
            P2PredictiveDash,
            P2CarpetBomb,
            P2RocketStorm,
            P2SpinDash,
            P2MineFlurry,
            P2Whirlpool,
            P2LaserSweep,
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
            (int)StateEnum.P2PredictiveDash,
            (int)StateEnum.P2CarpetBomb,
            (int)StateEnum.P2RocketStorm,
            (int)StateEnum.P2SpinDash,
            (int)StateEnum.P2MineFlurry,
            (int)StateEnum.P2Whirlpool,
            (int)StateEnum.P2LaserSweep
        ];

        public bool Attacking = true;
        public bool HitPlayer = true;
        public int Trail = 0;

        bool DidWhirlpool = false;

        bool startedThrusterLoop = false;

        public int Frame = 0;
        public int Phase = 1;
        public int Anim = 0;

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
                BuffID.Chilled,
                BuffID.Suffocation,
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                CustomTexturePath = $"FargowiltasSouls/Assets/Textures/Content/Bosses/BanishedBaron/{Name}_Still",
                Position = new Vector2(16 * 4.4f, 16 * 0.7f),
            });

            if (!Main.dedServ)
            {
                BaronHead = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronHead", AssetRequestMode.AsyncLoad).Asset;
                BaronHead_Glow = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronHead_glow", AssetRequestMode.AsyncLoad).Asset;
                BaronHead_Glow2 = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronHead_glow2", AssetRequestMode.AsyncLoad).Asset;
                BaronEngine = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronEngines", AssetRequestMode.AsyncLoad).Asset;
                BaronEngine_Glow = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronEngines_glow", AssetRequestMode.AsyncLoad).Asset;
                BaronThruster = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronThrusters", AssetRequestMode.AsyncLoad).Asset;
                BaronThruster_Glow = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronThrusters_glow", AssetRequestMode.AsyncLoad).Asset;
                Willbur = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronWillbur", AssetRequestMode.AsyncLoad).Asset;
                BaronWings = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronWings", AssetRequestMode.AsyncLoad).Asset;
                BaronWings_Glow = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronWings_glow", AssetRequestMode.AsyncLoad).Asset;
                BaronWingsBack = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronWingsBack", AssetRequestMode.AsyncLoad).Asset;
                BaronWingsBack_Glow = FargoAssets.GetTexture2D("Content/Bosses/BanishedBaron", "BaronWingsBack_glow", AssetRequestMode.AsyncLoad).Asset;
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
            NPC.lifeMax = 28000;
            NPC.defense = 15;
            NPC.damage = 69;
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

            /*Music = ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod) ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron") : MusicID.DukeFishron;
            SceneEffectPriority = SceneEffectPriority.BossLow;*/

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
        #endregion
        public override bool? CanFallThroughPlatforms() => true;
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (!WorldSavingSystem.EternityMode)
            {
                return;
            }
            target.AddBuff(BuffID.Bleeding, 60 * 4);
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
                ScreenShakeSystem.StartShake(15, shakeStrengthDissipationIncrement: 15f / 60);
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
            rule.OnSuccess(ItemDropRule.OneFromOptions(3, ItemID.Sextant, ItemID.WeatherRadio, ItemID.FishermansGuide));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishingBobber, 4, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishingPotion, 3, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.SonarPotion, 2, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.CratePotion, 5, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.GoldenBugNet, 50, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishHook, 50, 1, 1));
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

            /* baron ex (fake)
            for (int i = 0; i < 3; i++)
            {
                AI();
                NPC.position += NPC.velocity;
            }
            */
            return base.PreAI();
        }
        public override void AI()
        {

            if (Phase == 2 && !startedThrusterLoop)
            {
                startedThrusterLoop = true;
                SoundEngine.PlaySound(FargosSoundRegistry.BaronThrusterLoop with { Volume = 0.8f, IsLooped = true}, NPC.Center, delegate (ActiveSound s)
                {
                    s.Position = NPC.Center;
                    s.Volume = Main.gamePaused ? 0 : 0.8f;
                    s.Pitch = 1 + (NPC.velocity.Length() / 20);
                    if (!NPC.active || State == (int)StateEnum.DeathAnimation)
                        return false;

                    return true;
                });
            }

            //Defaults
            NPC.noTileCollide =
                Phase == 2 ||
                Collision.SolidCollision(NPC.position + NPC.Size / 10, (int)(NPC.width * 0.9f), (int)(NPC.height * 0.9f)) ||
                !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, player.position, player.width, player.height);
            //no tile collide in p2, tile collide in p1 except if in tiles, or if obstructed

            if (Phase == 1 && NPC.Center.Y < player.Center.Y && !(Collision.WetCollision(NPC.position, NPC.width, NPC.height) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height)))
            {
                NPC.position.Y += 4f;
                NPC.velocity.Y += 1f;
            }
            NPC.defense = NPC.defDefense;
            NPC.direction = NPC.spriteDirection = NPC.rotation.ToRotationVector2().X > 0 ? 1 : -1;

            if ((HitPlayer || State == (float)StateEnum.Phase2Transition))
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
                            Vector2 backPos = NPC.Center - Vector2.Normalize(NPC.velocity) * 120 / 2f + Main.rand.NextVector2Circular(10, 10);
                            Particle p = new Bubble(backPos, -NPC.velocity.RotatedByRandom(MathF.PI * 0.12f) * Main.rand.NextFloat(0.6f, 1f) / 2f, 1, 30, rotation: Main.rand.NextFloat(MathF.Tau));
                            p.Spawn();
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
                    // p2 
                    case StateEnum.P2PredictiveDash:
                        P2PredictiveDash();
                        break;
                    case StateEnum.P2CarpetBomb:
                        P2CarpetBomb();
                        break;
                    case StateEnum.P2RocketStorm:
                        if (!Main.expertMode)
                        {
                            goto default;
                        }
                        else
                        {
                            P2RocketStorm();
                        }
                        break;
                    case StateEnum.P2SpinDash:
                        if (!Main.expertMode)
                        {
                            goto default;
                        }
                        else
                        {
                            P2SpinDash();
                        }
                        break;
                    case StateEnum.P2MineFlurry:
                        P2MineFlurry();
                        break;
                    case StateEnum.P2Whirlpool:
                        if (!WorldSavingSystem.EternityMode)
                        {
                            goto default;
                        }
                        else
                        {
                            P2Whirlpool();
                        }
                        break;
                    case StateEnum.P2LaserSweep:
                        P2LaserSweep();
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
            Timer++;
        }
        bool Wet(Vector2? pos = null) //small helper
        {
            if (pos == null)
            {
                pos = NPC.position;
            }
            return Collision.WetCollision((Vector2)pos, NPC.width, NPC.height);
        }
        #endregion
        #region States
        void Opening()
        {
            HitPlayer = false;
            Anim = 1;
            if (Timer == 1)
            {
                HeadFrameType = (int)HeadAnimationID.Mines;
                WingFrameType = BackWingFrameType = (int)WingAnimationID.Spinning;
            }
            //NPC.rotation = (float)(Math.Sin(MathHelper.ToRadians(Timer) * 16) * MathHelper.Pi/24);
            bool fables = CalamityFables != null;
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
            if (FargowiltasSouls.CalamityFables != null && LockVector1 != player.Center)
            {
                CameraPanSystem.PanTowards(LockVector1, 0.7f);
                CameraPanSystem.ZoomIn(0.7f / 4);
            }

            if (Timer == 60)
            {
                //SoundEngine.PlaySound(SoundID.Item21, NPC.Center);
                //SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, NPC.whoAmI, -24);
                }
                EModeUtils.DropSummon(NPC, ModContent.ItemType<MechLure>(), WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron], ref droppedSummon, WorldSavingSystem.EternityMode);

                string songName = Language.GetTextValue("Mods.FargowiltasSouls.MusicDisplay.WilloftheWaves.DisplayName");
                string composerName = "Zentaque & Azathoth";

                CalamityFables?.Call("vfx.displayBossIntroCard",
                    NPC.TypeName,
                    Language.GetTextValue("Mods.FargowiltasSouls.NPCs.BanishedBaron.FablesTitle"),
                    90,
                    false,
                    Color.Blue, //color of the bar's borders
                    Color.HotPink, //color of the bosses title
                    Color.DarkBlue, // first color of the chromatic abberation effect around the bosses name
                    Color.DarkSlateBlue, // second color of the chromatic abberation effect around the bosses name
                    songName,
                    composerName);

                HeadFrameType = (int)HeadAnimationID.ClosingMouth;
            }
            if (Timer > 60)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 5);
            }
            if (Timer > (fables? 120 : 90))
            {
                HitPlayer = true;
                //HeadFrameType = (int)HeadAnimationID.Still;
                Anim = 0;
                StateReset();
            }
        }
        void Phase2Transition()
        {
            HitPlayer = false;
            const int transTime = 150;
            //comedy rotation anim to look at falling propeller
            if (Timer < 135)
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitX * NPC.HorizontalDirectionTo(player.Center), 6);
            }
            else if (Timer < 150)
            {
                Vector2 up = NPC.Center + new Vector2(3 * Math.Sign(NPC.SafeDirectionTo(player.Center).X), -5);
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, up, 15);
            }


            if (Timer == 1)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronHit, NPC.Center);

                HitPlayer = false;
            }
            if (Timer == 45)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronPropellerEject with {Volume = 64}, NPC.Center);

                HeadFrameType = (int)HeadAnimationID.Inactive;
                EngineFrameType = (int)EngineAnimationID.PhaseTransition;
                ThrusterFrameType = (int)ThrusterAnimationID.PhaseTransition;
                WillburFrameType = (int)WillburAnimationID.PhaseTransition;
                WingFrameType = (int)WingAnimationID.PhaseTransition;
                BackWingFrameType = (int)WingAnimationID.PhaseTransition;
            }
            if (Timer > 45 && Timer < transTime)
            {
                Anim = 3;
                EngineInterpolant += 0.03f;
                EngineInterpolant = Math.Clamp(EngineInterpolant, 0, 1);
            }
            else
            {
                Anim = 0;
            }
            if (Timer < transTime)
            {
                if (!Main.dedServ)
                    FargoSoulsUtil.ScreenshakeRumble(6);
                if (Main.LocalPlayer.wet)
                {
                    Main.LocalPlayer.velocity.Y -= 0.05f;
                }
                NPC.velocity *= 0.8f;
            }
            if (Timer == transTime)
            {
                NPC.velocity = NPC.rotation.ToRotationVector2() * 20;
                SoundEngine.PlaySound(FargosSoundRegistry.BaronYell, NPC.Center);
                Phase = 2;
                FargoSoulsUtil.ClearHostileProjectiles(2, NPC.whoAmI);

                HeadFrameType = (int)HeadAnimationID.Roar;
                EngineFrameType = (int)EngineAnimationID.InactiveThrusters;
                ThrusterFrameType = (int)ThrusterAnimationID.InactiveThruster;
                WillburFrameType = (int)WillburAnimationID.Idle;
                WingFrameType = (int)WingAnimationID.ThrusterLoop;
                BackWingFrameType = (int)WingAnimationID.ThrusterLoop;

            }
            if (Timer > transTime)
            {
                if (!Wet() || Timer > transTime + 60)
                {
                    NPC.velocity *= 0.95f;
                    if (NPC.velocity.Length() < 0.1f)
                    {
                        DidWhirlpool = false; // reset this
                        HitPlayer = true;
                        availablestates.Clear();
                        StateReset();

                    }
                }
                if (Main.LocalPlayer.wet && Main.LocalPlayer.velocity.Y > -30)
                {
                    Main.LocalPlayer.velocity.Y -= 1.25f;
                    Main.LocalPlayer.position.Y -= 6f;
                }
            }

        }
        void DeathAnimation()
        {
            const int AnimTime = 200;
            HitPlayer = false;
            Main.musicFade[Main.curMusic] = (float)Utils.Lerp(1f, 0.3f, Timer / AnimTime);
            NPC.velocity *= 0.96f;
            Trail = 8;
            Anim = 1;
            NPC.noTileCollide = false;
            NPC.waterMovementSpeed = 0.75f;
            if (NPC.velocity.Y < 20)
            {
                NPC.velocity.Y += 0.6f;
            }
            if (Timer % 20 == 19)
            {
                SoundEngine.PlaySound(BaronNuke.Beep with { Pitch = Utils.Clamp(-1 + 1.25f * (Timer / AnimTime), -1, 1) }, NPC.Center);
            }
            int expFreq = (int)Math.Round(30 - 28 * (Timer / AnimTime));
            if (Timer % expFreq == 0)
            {
                Vector2 topleft = NPC.position + NPC.Size / 3;
                Rectangle rect = new((int)topleft.X, (int)topleft.Y, (int)(NPC.width * 1 / 3f), (int)(NPC.height * 1 / 3f));
                Vector2 exCenter = Main.rand.NextVector2FromRectangle(rect);
                SoundEngine.PlaySound(SoundID.Item14, exCenter);
                Vector2 pos = exCenter; //circle with highest density in middle
                Vector2 vel = NPC.velocity;
                Particle p = new ExpandingBloomParticle(pos, vel, Color.Lerp(Color.Yellow, Color.Red, Main.rand.NextFloat()), startScale: Vector2.One * 3, endScale: Vector2.One * 6, lifetime: 15);
                p.Spawn();

                Vector2 dir = Main.rand.NextVector2CircularEdge(1, 1);
                float speed = Main.rand.NextFloat(6, 15);
                int type = Main.rand.Next(6) + 1;
                if (!Main.dedServ)
                    Gore.NewGore(NPC.GetSource_FromThis(), pos, dir * speed, ModContent.Find<ModGore>(Mod.Name, $"BaronScrapGore{type}").Type, NPC.scale);
            }
            if (Wet())
            {
                NPC.velocity *= 0.85f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.rotation.ToRotationVector2() * NPC.velocity.Length(), 0.2f);
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitX * Math.Sign(NPC.rotation.ToRotationVector2().X), 0.25f);
            }
            else
            {
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + Vector2.UnitY, 1.2f);
            }
            if (Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height) || Timer > AnimTime)
            {
                ScreenShakeSystem.StartShake(10, shakeStrengthDissipationIncrement: 10f / 30);

                int ExplosionDiameter = 500;
                for (int i = 0; i < 200; i++)
                {
                    Vector2 pos = NPC.Center + new Vector2(0, Main.rand.NextFloat(ExplosionDiameter * 0.8f)).RotatedBy(Main.rand.NextFloat(MathHelper.TwoPi)); //circle with highest density in middle
                    Vector2 vel = (pos - NPC.Center) / 500;
                    Particle p = new ExpandingBloomParticle(pos, vel, Color.Lerp(Color.Yellow, Color.Red, pos.Distance(NPC.Center) / (ExplosionDiameter / 2f)), startScale: Vector2.One * 3, endScale: Vector2.One * 0, lifetime: 60);
                    p.Velocity *= 2f;
                    p.Spawn();
                }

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
                Anim = 1;
                HeadFrameType = (int)HeadAnimationID.Nuke;

                NPC.velocity *= 0.92f;
            }
            else
            {
                Anim = 0;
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
                Anim = 0;
                StateReset();
            }
        }
        void P1MineChase()
        {
            int startup = 30;
            int chaseTime = 120;
            int endlagTime = WorldSavingSystem.MasochistModeReal ? 30 : 80;
            if (Timer < startup)
            {
                if (Timer == startup - 10)
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP1, NPC.Center);
                Anim = 1;
                ThrusterFrameType = (int)ThrusterAnimationID.FastSpinning;
                WingFrameType = BackWingFrameType = (int)WingAnimationID.FastSpinning;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);

                RepelBottom();

                NPC.velocity *= 0.9f;
            }
            else if (Timer < startup + chaseTime)
            {
                Anim = 0;
                float rot = 1;
                float spd = 1.4f;
                if (!Collision.WetCollision(NPC.position, NPC.width, NPC.height))
                {
                    rot = 4;
                    spd = 0;
                }
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, rot);

                float ramp = LumUtils.Saturate((Timer - startup) / (chaseTime * 0.7f));
                NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                NPC.velocity = NPC.velocity.ClampLength(0f, 24f);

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


                if (Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height))
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    NPC.SimpleStrikeNPC(500, 1);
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
                WingFrameType = BackWingFrameType = (int)WingAnimationID.Spinning;
                int spd = WorldSavingSystem.MasochistModeReal ? 7 : 3;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, spd);
                NPC.velocity *= 0.94f;
            }
            if (Timer > startup + chaseTime + endlagTime)
            {
                NPC.velocity *= 0;
                Anim = 0;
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
            int endlag = WorldSavingSystem.MasochistModeReal ? 15 : 50;
            int dashEndTime = startup + dashTime + midTime + dash2Time;

            void Rockets()
            {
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

                    SparkParticle p = new(NPC.Center + v * offset * 50, v * offset * Main.rand.NextFloat(12f, 24f), Color.OrangeRed, Main.rand.NextFloat(0.8f, 1.2f), 12, true, Color.Red);
                    p.Spawn();
                }
            }

            if (Timer < startup) // position
            {
                Anim = 1;
                ThrusterFrameType = (int)ThrusterAnimationID.FastSpinning;
                WingFrameType =  BackWingFrameType = (int)WingAnimationID.SpinningUp;
                float rotSpeed = 5;
                

                Vector2 target = player.Center - Vector2.UnitY * 400 + Vector2.UnitX * player.HorizontalDirectionTo(NPC.Center) * 100;

                for (int i = 0; i < 400 / 16; i++)
                {
                    if (!Collision.WetCollision(target - NPC.Size / 2, NPC.width, NPC.height))
                        target.Y += 16;
                }
                
                Movement(target, 20f, 3);

                if (NPC.Distance(player.Center) < NPC.width * 3)
                    NPC.velocity.X += player.DirectionTo(NPC.Center).X;

                if (NPC.Distance(target) > 150 && Timer > startup - 15)
                    Timer = startup - 15;

                if (Timer > startup - 12)
                {
                    NPC.velocity *= 0.84f;
                    rotSpeed = 0.5f;
                    WingFrameType = BackWingFrameType = (int)WingAnimationID.FastSpinning;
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
                    float ramp = LumUtils.Saturate((Timer - startup) / (accelTime * 0.7f));
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                    NPC.velocity = NPC.velocity.ClampLength(0f, max);
                }
                else
                {

                }

                if (Timer > startup + accelTime * 0.75f && Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height))
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    NPC.SimpleStrikeNPC(500, 1);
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
                    float ramp = LumUtils.Saturate((Timer - d2startTime) / (accelTime * 0.7f));
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);
                    NPC.velocity += NPC.rotation.ToRotationVector2() * spd * ramp;
                    NPC.velocity = NPC.velocity.ClampLength(0f, max);
                }
                else
                {

                }

                if (Timer > d2startTime + accelTime * 0.75f && Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height))
                {
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.velocity = -NPC.velocity / 4;
                    NPC.velocity = NPC.velocity.RotatedByRandom(MathHelper.Pi * 0.15f);
                    NPC.SimpleStrikeNPC(500, 1);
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
                int spd = WorldSavingSystem.MasochistModeReal ? 8 : 3;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, spd);
                NPC.velocity *= 0.93f;
            }
            if (Timer > startup + dashTime + midTime + dash2Time + endlag)
            {
                WingFrameType = BackWingFrameType = (int)WingAnimationID.Spinning;
                NPC.velocity *= 0;
                Anim = 0;
                StateReset();
            }
        }
        void P1SeafloorMines()
        {
            int windup = 20;
            int waitTime = WorldSavingSystem.MasochistModeReal ? 75 : 140;

            int freq = 12;
            int amt = 5;
            int spacing = 370;

            NPC.velocity *= 0.95f;
            HeadFrameType = (int)HeadAnimationID.Roar;
            NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1);

            if (Timer == windup)
            {
                // sfx
                SoundEngine.PlaySound(FargosSoundRegistry.BaronRoar with { Pitch = -0.25f }, NPC.Center);

                LockVector1 = player.Center;
                ScreenShakeSystem.StartShakeAtPoint(NPC.Center, 4f);

            }

            if (Timer >= windup && Timer < windup + freq * amt && Timer % freq == 0)
            {
                int i = (int)((Timer - windup) / freq);
                i -= 2;

                Vector2 pos = LockVector1 + Vector2.UnitX * spacing * i * NPC.HorizontalDirectionTo(LockVector1);

                int maxDistY = 550;
                pos = FindSeafloor(pos + Vector2.UnitY * maxDistY);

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
            int windupTime = 100;
            int endTime = WorldSavingSystem.MasochistModeReal ? 40 : 100;
            int freqMin = 30;
            int freqMax = 5;

            ref float shockwaveTimer = ref AI3;

            if (Timer < windupTime)
            {
                HeadFrameType = (int)HeadAnimationID.LaserPrep;
                Vector2 pos = player.Center;
                if (WorldSavingSystem.MasochistModeReal)
                    pos += player.velocity * 15;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, pos, 1.5f);
                NPC.velocity += NPC.rotation.ToRotationVector2() * 0.4f;
                NPC.velocity *= 0.92f;

                float lerper = Timer / windupTime;
                int freq = (int)MathHelper.Lerp(freqMin, freqMax, lerper);
                if (++shockwaveTimer > freq)
                {
                    SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.25f + 1f * lerper, MaxInstances = 0 }, NPC.Center);

                    if (FargoSoulsUtil.HostCheck)
                    {
                        //Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, NPC.whoAmI, -24);
                    }
                    shockwaveTimer = 0;
                }
            }
            else if (Timer == windupTime)
            {
                HeadFrameType = (int)HeadAnimationID.Still;
                SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.rotation.ToRotationVector2() * 2, ModContent.ProjectileType<BaronShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                }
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
        void P2PredictiveDash()
        {
            float PredictStr = 35;
            const int ReactTime = 72;
            if (Timer == 1)
            {
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BloomLine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, NPC.whoAmI);
            }
            if (Timer == ReactTime - 5) //slight telegraph sound to be cute
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Baron/BaronShine") with {Variants = [1, 2, 3], Volume = 0.5f }, NPC.Center);
            }
            if (Timer < ReactTime - 5) //stop aligning 5 frames before dashing
            {
                Vector2 target = player.Center + (Vector2.Normalize(NPC.Center - player.Center) * 500);
                if ((NPC.Distance(target) < 25 && AI3 == 0) || (Timer % 60 == 0 && AI3 != 0))
                {
                    AI3 = -1;
                    NPC.netUpdate = true;
                }

                if (AI3 == 0)
                {
                    /*
                    if (NPC.velocity.Length() < 20 + (player.velocity.Length() / 2))
                    {
                        NPC.velocity += NPC.SafeDirectionTo(target) * 0.02f;
                        Movement(target, 45f, 2.5f);
                        //NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * NPC.velocity.Length() * 1.05f, 0.5f);
                    }
                    else
                    {
                        //NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * (20 + (player.velocity.Length() / 2)), 0.5f);
                        Movement(target, 30f, 1.5f);
                    }
                    */
                    Movement(target, 30f, 2f);
                }
                else
                {
                    //NPC.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) / 10, 0.3f);
                    Movement(target, 30f, 1f);
                }
                if (NPC.Distance(player.Center) < 200)
                    NPC.velocity -= NPC.SafeDirectionTo(player.Center);
                LockVector1 = FargoSoulsUtil.PredictiveAim(NPC.Center, player.Center, player.velocity, PredictStr);
                Vector2 dir = Vector2.Lerp(NPC.rotation.ToRotationVector2(), Vector2.Normalize(LockVector1), 0.115f);
                NPC.rotation = dir.ToRotation();

                //LockVector1 = NPC.SafeDirectionTo(player.Center + (player.velocity * PredictStr)) * PredictStr;
                //RotateTowards(NPC.Center + LockVector1, 4);
            }
            int accelTime = 7;
            if (Timer > ReactTime - accelTime && Timer < ReactTime)
            {
                float speed = Math.Max(((Timer - (ReactTime - accelTime)) / accelTime), 0);
                NPC.velocity = NPC.rotation.ToRotationVector2() * PredictStr * speed;
            }
            if (Timer == ReactTime)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                Trail = 8;
                NPC.velocity = NPC.rotation.ToRotationVector2() * PredictStr;
                Vector2 uv = Vector2.Normalize(NPC.velocity);
                Vector2 lp = player.Center - NPC.Center;
                float lambda = Vector2.Dot(uv, lp);
                LockVector2 = NPC.Center + (uv * lambda);

                //below: instantly decelerate if dash is at large angle from player
                Vector2 PV = NPC.SafeDirectionTo(player.Center);
                Vector2 LV = LockVector1;
                float anglediff = FargoSoulsUtil.RotationDifference(LV, PV);
                if (Math.Abs(anglediff) > MathHelper.PiOver2)
                {
                    AI3 = 1;
                }
            }
            if (Timer >= ReactTime && Timer < ReactTime + 65 && NPC.velocity.Length() > 5)
            {
                int rocketTime = (int)(8 * 20 / NPC.velocity.Length());
                if (Timer % rocketTime == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item64, NPC.Center);
                    for (int i = -1; i < 2; i += 2)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 v = NPC.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * i) * 1f;
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + (v * 20), v * 0.3f, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                        }
                    }
                }
            }

            if (NPC.Distance(LockVector2) <= NPC.velocity.Length() || (Timer > ReactTime + 45 && Timer < ReactTime + 90) || (Timer > ReactTime + 90 + 45) && WorldSavingSystem.EternityMode)
            {
                AI3 = 1;
            }
            if (AI3 == 1)
            {
                NPC.velocity *= 0.97f;
                if (Timer >= ReactTime + 65)
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 8);
            }
            if (Timer == ReactTime + 90 && WorldSavingSystem.EternityMode)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, NPC.Center);
                NPC.velocity = NPC.rotation.ToRotationVector2() * PredictStr * 1.2f;

            }
            if (NPC.velocity.Length() < 5f && AI3 == 1 && (!WorldSavingSystem.EternityMode || Timer > ReactTime + 90))
            {
                Trail = 0;
                NPC.velocity *= 0.9f;
                if (NPC.velocity.Length() < 0.7f)
                    StateReset();
            }
        }
        void P2CarpetBomb()
        {
            const int Xstart = 800;
            const int YMax = 500;
            const int YMin = 300;
            if (Timer == 1)
            {
                AI2 = Math.Sign(NPC.Center.X - player.Center.X);

            }
            if (AI3 == 0) //startup, reach starting point
            {
                float x = Xstart * AI2;
                LockVector2 = player.Center;
                LockVector1 = LockVector2 + new Vector2(x, -YMin);
                NPC.rotation = NPC.SafeDirectionTo(LockVector1).ToRotation();
                if (NPC.velocity.Length() < 30 + player.velocity.Length())
                {
                    NPC.velocity += 0.5f * NPC.rotation.ToRotationVector2();
                    NPC.velocity *= 1.03f;
                }
                //NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.velocity.Length() * NPC.rotation.ToRotationVector2(), 0.3f);
                Movement(LockVector1, 45f, 2f);
                if (NPC.Distance(LockVector1) < 25)
                {
                    AI3 = 1; //reached point, start attack
                    NPC.netUpdate = true;
                }
            }
            if (AI3 > 0) //arc attack
            {
                const int ArcTime = 90;

                //funky real math i did on paper and translated to code

                Vector2 Curve(float p) //makes a smooth wide curve
                {
                    float x = AI2 * Xstart * (1 - (2 * p));
                    return new Vector2(x, (float)(-YMin - ((YMax - YMin) * Math.Sin(MathHelper.Pi * p))));
                }
                float prog = AI3 / ArcTime;

                Vector2 curve = Curve(prog);
                Vector2 dydx = Curve(prog + 0.00001f) - curve;
                NPC.rotation = dydx.ToRotation();
                LockVector1 = LockVector2 + curve;
                NPC.velocity = LockVector1 - NPC.Center;
                AI3++;

                float mineCount = WorldSavingSystem.MasochistModeReal ? 8f : WorldSavingSystem.EternityMode ? 7f : 6f;
                if ((AI3 % Math.Round(ArcTime / mineCount)) == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = new(0, Main.rand.Next(15, 20));
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                    }
                }

                if (prog >= 1)
                {
                    AI3 = -1; //end attack, start next part
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronYell, NPC.Center);
                }
            }
            if (AI3 < 0) //home into player after arc
            {

                if (NPC.Distance(player.Center) < 300 && AI3 < -30)
                {
                    AI2 = -2;
                }
                if (AI2 == -2)
                {
                    NPC.velocity *= 0.975f;
                }
                else
                {
                    float maxSpeed = 15 + (player.velocity.Length() / 2);
                    if (NPC.velocity.Length() < maxSpeed)
                    {
                        NPC.velocity += NPC.rotation.ToRotationVector2() * 0.02f;
                        NPC.velocity = NPC.rotation.ToRotationVector2() * NPC.velocity.Length() * 1.03f;
                    }
                    else
                    {
                        NPC.velocity = NPC.rotation.ToRotationVector2() * maxSpeed;
                    }
                    float rotSpeed = 2.5f;
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, rotSpeed);
                }
                AI3--;

            }
            if ((AI3 < -30 && NPC.velocity.Length() < 1.25) || AI3 < -220) //second condition is failsafe for circle cheese
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2RocketStorm()
        {
            const int distance = 620;
            float rotModifier = 1;
            float minRot = 0.2f;
            if (Timer == 1)
            {
                AI2 = Math.Sign(NPC.Center.X - player.Center.X);
                LockVector1 = new Vector2(distance * AI2, 0);

            }

            NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);

            float rotation = MathHelper.ToRadians(AI3 + (minRot * Math.Sign(AI3)));
            LockVector1 = LockVector1.RotatedBy(rotation * rotModifier);

            Vector2 target = player.Center + LockVector1;

            if ((NPC.Distance(target) < 200 && AI3 == 0) || (Timer % 60 == 0 && AI3 != 0))
            {
                AI3 = Main.rand.NextFloat(-1, 1);
                NPC.netUpdate = true;
            }

            if (AI3 == 0)
            {
                /*
                if (NPC.velocity.Length() <= 20 + (player.velocity.Length() / 2))
                {
                    NPC.velocity += NPC.SafeDirectionTo(target) * 0.02f;
                    NPC.velocity = NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * NPC.velocity.Length() * 1.05f, 0.5f);
                }
                else
                {
                    NPC.velocity = NPC.SafeDirectionTo(target) * (20 + (player.velocity.Length() / 2));

                }
                */
                Movement(target, 16f, 1.2f);
                if (Timer > 2)
                {
                    Timer = 2;
                }
            }
            else
            {
                //.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) / 10, 0.3f);
                Movement(target, 20f, 0.75f);
            }

            if (AI3 != 0 && Timer < 300)
            {

                bool volleyTime = (Timer > 30 && Timer < 70) || (Timer > 85 && Timer < 125) || (Timer > 140 && Timer < 180);
                bool volleyTimeReal = (Timer == 35 || Timer == 90 || Timer == 145);
                if (volleyTime)
                {
                    Anim = 1;
                    if (volleyTimeReal)
                    {
                        SoundEngine.PlaySound(SoundID.Item64, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            int bothSides = (Timer > 140) ? -2 : 0; // third barrage fires from both sides
                            for (int j = 1; j > bothSides; j -= 2)
                            {
                                for (int i = 0; i < 7; i++)
                                {
                                    int side = (Timer > 70 && Timer < 140) ? -1 : 1;
                                    side *= j;
                                    float minspeed = (Timer > 140) ? 14f : 3f;
                                    float speed = Main.rand.NextFloat(minspeed, 32);
    
                                    Vector2 vel = NPC.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * side).RotatedByRandom(MathHelper.Pi / 8) * speed;
                                    float trackingPower = WorldSavingSystem.MasochistModeReal ? 1 : 1;
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + (Vector2.Normalize(vel) * 20), vel, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 5, player.whoAmI, trackingPower); //ai2 is tracking power
                                }
                            }
     
                        }
                            
                    }
                    /*
                    if (Timer % 8 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item64, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            int side = (Timer > 140 && Timer < 200) ? -1 : 1;
                            float speed = Main.rand.NextFloat(10, 25);
                            Vector2 vel = NPC.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * side).RotatedByRandom(MathHelper.Pi / 8) * speed;
                            float trackingPower = WorldSavingSystem.MasochistModeReal ? 1 : 1;
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + (Vector2.Normalize(vel) * 20), vel, ModContent.ProjectileType<BaronRocket>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 1, player.whoAmI, trackingPower); //ai2 is tracking power
                        }
                    }
                    */
                }
                else
                {
                    Anim = 0;
                }
                //fire rockets
            }

            if (Timer > 200)
            {
                Anim = 0;
            }
            if (Timer > 210)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2SpinDash()
        {
            const int radius = 500;
            const float startRot = MathHelper.PiOver2 * 0.7f;
            float rotModifier = 3.5f;
            if (Timer == 1)
            {
                AI2 = Math.Sign(NPC.Center.X - player.Center.X);

            }
            if (AI3 == 0) //startup, reach starting point
            {

                LockVector1 = new Vector2(0, radius).RotatedBy(startRot * -AI2);
                Vector2 target = player.Center + LockVector1;
                //NPC.rotation = NPC.SafeDirectionTo(target).ToRotation();
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1f);

                //velocity on rotation = radius * rotation per tick
                NPC.netUpdate = true;
                float rotVelocity = radius * MathHelper.ToRadians(3); //maximum value since random rotation velocity is not determined yet (could be done better by determining random before but would have to rework structure and i'm too lazy)
                /*
                if (NPC.velocity.Length() < rotVelocity + player.velocity.Length())
                {
                    NPC.velocity += 0.5f * NPC.rotation.ToRotationVector2();
                    NPC.velocity *= 1.03f;
                }
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.velocity.Length() * NPC.rotation.ToRotationVector2(), 0.3f);
                */
                Movement(target, 30f, 2f);
                if (NPC.Distance(target) < 25)
                {
                    AI3 = Main.rand.NextFloat(0.2f, 0.4f); //reached point, start attack, decide random rotation during charge windup
                    NPC.netUpdate = true;
                }
            }
            if (AI3 > 0) //rotate a random bit below, and then dash
            {
                const int rotStart = 38;
                const int dashStart = 45;
                const int DashSpeed = 27;

                AI2 += Math.Sign(AI2); //internal timer, efficient variable use (?)

                Vector2 target = player.Center + LockVector1;



                if (Math.Abs(AI2) <= rotStart)
                {
                    //NPC.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) / 10, 0.3f);
                    Movement(target, 25f, 1.5f);
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 1f);
                    NPC.rotation += Main.rand.NextFloat(-MathHelper.PiOver2 * 0.04f, MathHelper.PiOver2 * 0.04f);
                    if (Math.Abs(AI2) == rotStart)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.BaronYell, NPC.Center);
                    }
                }
                else //prepare for dash and dash
                {
                    const int reactTime = 20;
                    rotModifier = 0.025f; //rotate very slowly when preparing for dash
                    NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 6f);
                    if (Math.Abs(AI2) > dashStart + reactTime)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.BaronRoar, NPC.Center);
                        SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                        NPC.velocity = NPC.rotation.ToRotationVector2() * DashSpeed;
                        AI3 = -1;
                        AI2 = Math.Sign(AI2);
                    }
                }

                float rotation = MathHelper.ToRadians(AI3 * Math.Sign(AI2) * rotModifier);
                LockVector1 = LockVector1.RotatedBy(rotation);

            }
            const int end = -110;
            const int bulletStart = -42;
            if (AI3 < 0) //spin after dash
            {
                if (AI3 == -1)
                {
                    AI2 = Math.Sign(NPC.Center.X - player.Center.X);
                }
                AI3--;


                if (AI3 >= end)
                {
                    if (Math.Abs(AI2) < 60)
                    {
                        AI2 += Math.Sign(AI2) * 2;
                    }
                    NPC.velocity *= 0.995f;
                    NPC.velocity.Y += 0.2f;
                    NPC.rotation += -AI2 * MathHelper.Pi / 16 / 60;
                }
                else
                {
                    if (Math.Abs(AI2) > 4)
                    {
                        AI2 -= Math.Sign(AI2) * 2;
                    }

                    NPC.velocity *= 0.955f;
                    NPC.rotation += -AI2 * MathHelper.Pi / 16 / 60;
                }
                if (AI3 < bulletStart)
                {
                    Anim = 1;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        float speed = Main.rand.NextFloat(8, 13);
                        Vector2 v = Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2();
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + v, v * speed, ModContent.ProjectileType<BaronScrap>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                    }
                }
            }
            if (AI3 < end - 20)
            {
                Anim = 0;
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2MineFlurry()
        {
            const int distance = 500;
            if (Timer == 1)
            {
                AI2 = Math.Sign(NPC.Center.X - player.Center.X);
                LockVector1 = new Vector2(distance * AI2, 0);

            }

            LockVector1 = new Vector2(distance * AI2, 0);
            Vector2 target = player.Center + LockVector1;

            if ((NPC.Distance(target) < 25 && AI3 == 0) || (Timer % 60 == 0 && AI3 != 0))
            {
                AI3 = 1;
            }

            if (AI3 == 0)
            {
                Timer--; //timer doesnt go up until you reach start position
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 4);
                /*
                if (NPC.velocity.Length() < 200 + (player.velocity.Length() / 2))
                {
                    NPC.velocity += NPC.SafeDirectionTo(target) * 0.02f;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * NPC.velocity.Length() * 1.05f, 0.7f);
                }
                else
                {
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * (20 + (player.velocity.Length() / 2)), 0.7f);

                }
                */
                Movement(target, 30f, 2f);
            }
            else
            {
                Movement(target, 20f, 0.75f);
                //NPC.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) / 10, 0.3f);
            }

            const int cd = 5;
            const int Flurry1Time = 20;
            const int Flurry2Time = 20 + 110;

            bool time = (Timer >= Flurry1Time && Timer <= Flurry1Time + (cd * 6)) || (Timer >= Flurry2Time && Timer <= Flurry2Time + (cd * 6));
            bool timeFirstHalf = (Timer >= Flurry1Time && Timer <= Flurry1Time + (cd * 3)) || (Timer >= Flurry2Time && Timer <= Flurry2Time + (cd * 3));
            if (Timer == Flurry1Time - 15) //choose side
            {
                AI4 = Main.rand.NextBool() ? 1 : -1;
                NPC.netUpdate = true;
            }
            if (Timer == Flurry2Time - 15)
            {
                AI4 = -AI4; //switch side
                NPC.netUpdate = true;
            }
            if (Timer == Flurry1Time - 15 || Timer == Flurry2Time - 15) //choose position
            {
                int ExtraDistance = 0;
                if (AI4 == Math.Sign(player.velocity.X))
                {
                    ExtraDistance = (int)(player.velocity.X * 10);
                }
                LockVector2 = new Vector2(0, Main.rand.NextFloat(250 + ExtraDistance, 350 + ExtraDistance) * AI4);
                NPC.netUpdate = true;
            }
            if (Timer > Flurry1Time - 15)
            {
                int rotspeed = WorldSavingSystem.MasochistModeReal ? 15 : 10;
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center + LockVector2, rotspeed);
            }
            if (time)
            {
                Anim = 1;

                if (Timer % cd == cd - 2 && (!timeFirstHalf || (WorldSavingSystem.MasochistModeReal))) //shoot
                {
                    SoundEngine.PlaySound(SoundID.Item63, NPC.Center);
                    NPC.velocity -= NPC.rotation.ToRotationVector2() * 6;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        float speed = Main.rand.Next(10, 38);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, speed * NPC.rotation.ToRotationVector2(), ModContent.ProjectileType<BaronMine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 2, player.whoAmI);
                    }
                }
            }
            else
            {
                Anim = 0;
            }


            //int maxTime = WorldSavingSystem.MasochistModeReal ? 320 * 2 : 320;
            int maxTime = 320;
            if (Timer > maxTime)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2Whirlpool()
        {
            Projectile arena = Main.projectile[ArenaProjID];
            bool arenaReal = arena != null && arena.active && arena.type == ModContent.ProjectileType<BaronArenaWhirlpool>();
            if (!arenaReal)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
                return;
            }

            if (Timer == 1)
            {
                if (DidWhirlpool)
                {
                    DidWhirlpool = false;
                    StateReset();
                    return;
                }
                DidWhirlpool = true;
                Anim = 1;
                SoundEngine.PlaySound(SoundID.Item21, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, NPC.whoAmI, -24);
                }
            }
            if (Timer == 61)
            {
                Anim = 0;
                arena.ai[2] = 1; //activate projectile shooting AI of arena
                arena.netUpdate = true;
            }
            if (Timer >= 61)
            {
                LockVector1 = Vector2.Normalize(NPC.Center - player.Center) * 500;

                Vector2 target = player.Center + LockVector1;
                if ((NPC.Distance(target) < 25 && AI3 == 0) || (Timer % 60 == 0 && AI3 != 0))
                {
                    AI3 = Main.rand.NextFloat(-1, 1);
                    NPC.netUpdate = true;
                }

                if (AI3 == 0)
                {
                    /*
                    if (NPC.velocity.Length() < 20 + (player.velocity.Length() / 2))
                    {
                        NPC.velocity += NPC.SafeDirectionTo(target) * 0.02f;
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * NPC.velocity.Length() * 1.05f, 0.3f);
                    }
                    else
                    {
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * (20 + (player.velocity.Length() / 2)), 0.3f);

                    }
                    */
                    Movement(target, 30f, 2f);
                }
                else
                {
                    //NPC.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) / 10, 0.3f);
                    Movement(target, 15f, 0.25f);
                }
            }
            NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 2f);
            if (Timer > 420)
            {
                arena.ai[2] = 0; //deactivate projectile shooting AI of arena
                arena.netUpdate = true;
            }
            int endTime = WorldSavingSystem.MasochistModeReal ? 560 : 500; //maso alternation makes it kinda bullshit otherwise
            if (Timer > endTime)
            {
                NPC.velocity = Vector2.Zero;
                StateReset();
            }
        }
        void P2LaserSweep()
        {
            const int PositioningTime = 30;
            const int WindupTime = 90;
            int AttackTime = 120;
            const int Endlag = 10;
            const int distance = 500;
            const float MaxRot = MathHelper.Pi / 5;

            if (Timer == 1)
            {

                //go towards center of arena so you don't get fucked by arena border and can't go around
                Projectile arena = Main.projectile[ArenaProjID];
                bool arenaReal = arena != null && arena.active && arena.type == ModContent.ProjectileType<BaronArenaWhirlpool>();
                if (!arenaReal)
                {
                    LockVector1 = new Vector2(distance * Math.Sign(NPC.Center.X - player.Center.X), -distance * 0.7f);
                }
                else
                {
                    int x = (int)Math.Min(Math.Abs(arena.Center.X - player.Center.X), distance) * Math.Sign(arena.Center.X - player.Center.X);
                    LockVector1 = new Vector2(x, -distance * 0.7f);
                    HitPlayer = false;
                }


            }
            if (Timer < PositioningTime && NPC.Distance(player.Center + LockVector1) > 15) //don't progress time if too far away from start position
            {
                Timer--;
            }
            else if (Timer < PositioningTime) //if close enough, start attack
            {
                Timer = PositioningTime;
                HitPlayer = true;
                if (WorldSavingSystem.EternityMode)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronNukeShoot, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = NPC.rotation.ToRotationVector2() * 10f;
                        int nukeDur = Main.rand.Next(160, 160); //nuke duration
                        NPC.netUpdate = true;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, -vel, ModContent.ProjectileType<BaronNuke>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, nukeDur, player.whoAmI, 1);
                    }
                }
            }
            if (Timer < PositioningTime) //get to position
            {
                Vector2 target = player.Center + LockVector1;
                /*
                if (NPC.velocity.Length() < 20 + (player.velocity.Length() / 2))
                {
                    NPC.velocity += NPC.SafeDirectionTo(target) * 0.02f;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * NPC.velocity.Length() * 1.05f, 0.75f);
                }
                else
                {
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target) * (20 + (player.velocity.Length() / 2)), 0.75f);

                }
                */
                Movement(target, 20f, 1f);
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, player.Center, 2);
            }
            else if (Timer < PositioningTime + WindupTime) //rotate with telegraph line
            {
                NPC.velocity *= 0.8f;
                if (Timer == PositioningTime)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.BaronLaserTelegraph with { Volume = 1.25f }, NPC.Center);
                    AI3 = Main.rand.NextBool() ? 1 : -1; //sign for rotation
                    LockVector1 = (player.Center - NPC.Center).RotatedBy(AI3 * MaxRot);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BloomLine>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 7, NPC.whoAmI, WindupTime + 20);
                    }
                    NPC.netUpdate = true;
                }
                NPC.rotation = FargoSoulsUtil.NPCRotateTowards(NPC, NPC.Center + LockVector1, 1.75f);
            }
            else if (Timer < PositioningTime + WindupTime + AttackTime) //rotate back with attack deathray
            {
                float RotationSpeed = WorldSavingSystem.EternityMode ? 1.1f : 1f;

                if (Timer == PositioningTime + WindupTime)
                {
                    /*
                    if (WorldSavingSystem.MasochistModeReal)
                    {
                        SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 vel = NPC.rotation.ToRotationVector2() * 10f;
                            int nukeDur = Main.rand.Next(160, 160); //nuke duration
                            NPC.netUpdate = true;
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, -vel, ModContent.ProjectileType<BaronNuke>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, nukeDur, player.whoAmI, 1);
                        }
                    }
                    */
                    //const float RotationFactor = 0.75f;


                    AI4 = FargoSoulsUtil.RotationDifference(NPC.rotation.ToRotationVector2(), (player.Center - NPC.Center)); //cache rotation direction towards player

                    SoundEngine.PlaySound(FargosSoundRegistry.BaronLaserSoundSlow with { Pitch = -0.2f }, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.rotation.ToRotationVector2(), ModContent.ProjectileType<BaronDeathray>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, ai0: NPC.whoAmI, ai2: AttackTime);
                    }
                    NPC.netUpdate = true;
                }
                float rotDirection = Math.Sign(AI4);
                NPC.rotation += rotDirection * RotationSpeed * MathHelper.Pi / 180; //keep rotating in direction rotated first frame, no turning direction


            }
            else if (WorldSavingSystem.EternityMode && Timer > PositioningTime + WindupTime + AttackTime) // in emode, go right into predictive dash without endlag
            {
                StateReset();
            }
            else if (Timer > PositioningTime + WindupTime + AttackTime + Endlag)
            {

                NPC.velocity = Vector2.Zero;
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
            var pos = LumUtils.FindGroundVertical(target.ToTileCoordinates()).ToWorldCoordinates();
            if (forceToFloor)
                return new Vector2(pos.X, pos.Y - offsetUp);
            return new Vector2(pos.X, Math.Min(pos.Y - offsetUp, target.Y));
        }
        void RepelBottom()
        {
            Vector2 floor = FindSeafloor(NPC.Center, NPC.width * 1.5f);
            if (floor.Y < NPC.Center.Y)
                NPC.velocity.Y -= 0.5f;
        }
        void StateReset(bool randomizeState = true)
        {
            HeadFrameType = (int)HeadAnimationID.Still;

            NPC.TargetClosest(false);
            if (WorldSavingSystem.EternityMode && State == (int)StateEnum.P2LaserSweep) //combos into predictive dash in emode
            {
                State = (int)StateEnum.P2PredictiveDash;
                availablestates.Remove((int)StateEnum.P2LaserSweep);
                availablestates.Remove((int)StateEnum.P2PredictiveDash);
            }
            else if(randomizeState)
                    RandomizeState();
            bool expertP2 = NPC.GetLifePercent() < (2f / 3) && Phase == 1 && Main.expertMode;
            bool nonexpertP2 = NPC.GetLifePercent() < 0.5f && Phase == 1 && !Main.expertMode;
            if (expertP2 || nonexpertP2)
            {
                State = (float)StateEnum.Phase2Transition;
            }
            Timer = 0;
            AI2 = 0;
            AI3 = 0;
        }
        void RandomizeState() // cycles between attacks in a random order: for increased variety
        {
            int index;
            if (availablestates.Count < 1)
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
            }
            if (FargoSoulsUtil.HostCheck) //only run for host in mp, will sync to others
            {
                index = Main.rand.Next(availablestates.Count);
                State = availablestates[index];
                availablestates.RemoveAt(index);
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