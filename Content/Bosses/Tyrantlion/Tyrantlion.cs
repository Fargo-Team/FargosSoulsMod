using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.Tyrantlion;
using log4net.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{
    public class Tyrantlion : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Tyrantlion", Name);

        public const bool LoadThis = true;
        public override bool IsLoadingEnabled(Mod mod) => LoadThis;
        #region Variables
        public enum States
        {
            RepositionWalls,
            Antlions,
            SandSpikes,
            WallShatter,
            Summon
        }
        public List<int> Attacks =>
            [
                (int)States.Antlions,
                (int)States.SandSpikes,
                (int)States.WallShatter, 
                (int)States.Summon
            ];
        // AI-related
        /// <summary>
        /// The player the boss is targeting
        /// </summary>
        Player player => Main.player[NPC.target];
        public List<int> AvailableStates = [];
        public bool FirstAppearance = true;
        public bool Enraged = false;
        public ref float State => ref NPC.localAI[0];
        public ref float Timer => ref NPC.ai[0];
        public ref float AI1 => ref NPC.ai[1];
        public ref float AI2 => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];

        /// <summary>
        /// Contact damage
        /// </summary>
        public bool HitPlayer = true;
        public int SummonCooldown = SummonCooldownMax;
        public int PillarCooldown = PillarCooldownMax;

        public Vector2 LockVector1 = Vector2.Zero; // arena center 

        public static Asset<Texture2D> TyrantlionHead;
        public int HeadFrameCounter;
        public int HeadFrame;
        public const int HeadFrameMax = 19;
        public Rectangle HeadRect;
        public int HeadFrameType;

        public bool SideView;

        public enum HeadAnimationID
        {
            Idle = 0,
            Unburrow = 1,
            Scream = 2
        }
        public static Asset<Texture2D>[] TyrantlionUpperArm;
        public static Asset<Texture2D>[] TyrantlionLowerArm;

        public float[,] UpperArmRotations = new float[2, 2];
        public float[,] LowerArmRotations = new float[2, 3];

        public int[] UpperArmDirections = [-1, 1];
        public int[] LowerArmDirections = [-1, 1];

        public static int PillarDistance => 580;
        public static int SummonCooldownMax => 5;
        public static int PillarCooldownMax => 7;
        public static Color DustColor => Color.Lerp(Color.Goldenrod, Color.LightYellow, 0.3f);
        #endregion
        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 9;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);

            NPC.AddDebuffImmunities(
            [
                
            ]);

            if (!Main.dedServ)
            {
                TyrantlionHead = FargoAssets.GetTexture2D("Content/Bosses/Tyrantlion", "TyrantlionHead").Asset;
                TyrantlionUpperArm = new Asset<Texture2D>[2];
                for (int i = 0; i < 2; i++)
                    TyrantlionUpperArm[i] = FargoAssets.GetTexture2D("Content/Bosses/Tyrantlion", $"TyrantlionArm_Upper{i}").Asset;
                TyrantlionLowerArm = new Asset<Texture2D>[3];
                for (int i = 0; i < 3; i++)
                    TyrantlionLowerArm[i] = FargoAssets.GetTexture2D("Content/Bosses/Tyrantlion", $"TyrantlionArm_Lower{i}").Asset;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Sandstorm,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }
        public static int BaseWidth => 88;
        public static int BaseHeight => 128;
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;

            NPC.lifeMax = 2000;
            NPC.defense = 10;
            NPC.damage = 22;

            NPC.knockBackResist = 0f;

            NPC.width = 88;
            NPC.height = 128;

            //NPC.boss = true;

            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.HitSound = SoundID.NPCHit32;
            NPC.DeathSound = SoundID.NPCDeath35;

            /*Music = MusicID.Boss2; //ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod) ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron") : MusicID.Boss2;
            SceneEffectPriority = SceneEffectPriority.BossLow;*/

            NPC.value = Item.buyPrice(0, 2);

            NPC.hide = true;

        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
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
            writer.Write(NPC.localAI[1]);
            writer.Write(NPC.localAI[2]);
            writer.Write(NPC.localAI[3]);

        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
        }
        #endregion
        #region AI
        public override void AI()
        {
            if (!NPC.target.IsWithinBounds(Main.maxPlayers) || Main.player[NPC.target] is not Player p1 || !p1.active || p1.dead || Vector2.Distance(NPC.Center, p1.Center) > 2500f)
            {
                NPC.TargetClosest();
                Player p = Main.player[NPC.target];
                if (!p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 2500f)
                {
                    NPC.noTileCollide = true;
                    if (NPC.timeLeft > 30)
                        NPC.timeLeft = 30;
                    NPC.velocity.Y += 1f;
                    return;
                }
            }

            if (Main.LocalPlayer.active && !Main.LocalPlayer.ghost && !Main.LocalPlayer.dead && NPC.Distance(Main.LocalPlayer.Center) < 1000)
            {
                Main.LocalPlayer.AddBuff(ModContent.BuffType<LowGroundBuff>(), 2);
            }

            switch ((States)State)
            {
                case States.RepositionWalls:
                    RepositionWalls();
                    break;
                case States.Antlions:
                    Antlions();
                    break;
                case States.SandSpikes:
                    SandSpikes();
                    break;
                case States.WallShatter:
                    WallShatter();
                    break;
                case States.Summon:
                    Summon();
                    break;
            }
            
            NPC.position = NPC.Center;
            NPC.width = (int)(NPC.scale * BaseWidth);
            NPC.height = (int)(NPC.scale * BaseHeight);
            NPC.Center = NPC.position;
            Vector2 ground = FindGround(NPC.Bottom);
            ground.Y += 8;
            NPC.Bottom = new Vector2(NPC.Bottom.X, MathHelper.Lerp(MathF.Max(NPC.Bottom.Y, ground.Y - 16f), ground.Y, 0.5f));
            NPC.velocity.Y *= 0;

            if (Math.Abs(NPC.velocity.X) > 1)
            {
                Vector2 pos = NPC.Bottom - Vector2.UnitX * NPC.width / 2;
                pos.X += Main.rand.NextFloat(NPC.width);
                pos = FindGround(pos) - Vector2.UnitY * 8f;
                Dust.NewDust(pos, 0, 8, DustID.Sand);
            }

        }
        public void RepositionWalls()
        {
            // burrow down
            // burrow up (telegraph)
            // spawn walls
            // endlag
            int burrowTime = 60;
            int telegraphTime = Enraged ? 25 : FirstAppearance ? 180 : 70;
            int endlagTime = 5;


            if (Timer < burrowTime) // burrow
            {
                HitPlayer = false;
                if (FirstAppearance)
                {
                    Timer = burrowTime;
                    NPC.scale = 0;
                    return;
                }
                float progress = Timer / burrowTime;
                NPC.scale = MathHelper.SmoothStep(1, 0, progress);
            }
            else if (Timer == burrowTime) // get new position
            {
                HitPlayer = false;
                NPC.Bottom = player.Bottom;
                NPC.Bottom = FindGround(NPC.Bottom);
                NPC.netUpdate = true;

                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.TypeAlive<TyrantlionSpike>())
                    {
                        p.Kill();
                    }
                }
            }
            else if (Timer < burrowTime + telegraphTime) // unburrow
            {
                HeadFrameType = (int)HeadAnimationID.Unburrow;
                int unburrowTime = Enraged ? 10 : 30;

                float burrowStart = burrowTime + telegraphTime - unburrowTime;
                if (Timer == burrowStart)
                {
                    LockVector1 = NPC.Center;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 pos = NPC.Center + Vector2.UnitX * i * PillarDistance;
                            pos = FindGround(pos);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<TyrantlionSpike>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 1), 1f, Main.myPlayer, ai1: i, ai2: NPC.whoAmI);
                        }
                    }
                }

                if (Timer < burrowStart)
                {
                    HitPlayer = false;
                    TelegraphDust(1, NPC.Bottom, BaseWidth);

                    for (int i = -1; i <= 1; i += 2)
                        TelegraphDust(1, NPC.Bottom + i * Vector2.UnitX * PillarDistance, 80);
                }
                else
                {
                    HitPlayer = true;
                    float unbProgress = LumUtils.InverseLerp(burrowStart, burrowStart + unburrowTime, Timer);
                    NPC.scale = MathHelper.SmoothStep(0, 1, unbProgress);

                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 pos = NPC.Bottom + i * Vector2.UnitX * NPC.width / 2;
                        Vector2 vel = -Vector2.UnitY * 1.4f + Vector2.UnitX * i;
                        vel *= Main.rand.NextFloat(2f, 6f) * NPC.scale;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);
                        Particle p = new SmokeParticle(pos, vel, DustColor, 30, 0.7f, 0.02f, Main.rand.NextFloat(MathF.Tau / 4));
                        p.Spawn();
                    }
                }
                    
            }
            else if (Timer == burrowTime + telegraphTime) // spike spawn, just erupted
            {
                NPC.scale = 1;
            }
            else // endlag
            {
                if (Timer >= burrowTime + telegraphTime + endlagTime)
                {
                    FirstAppearance = false;
                    StateReset(false);
                    State = (int)States.SandSpikes;
                    return;
                }
            }
            Timer++;
        }
        public void Antlions()
        {
            int windup = 45;
            int antlions = 2;
            int antlionDelay = 70;
            int endlag = 80;
            if (Timer < windup)
            {
                if (Timer == windup - 1)
                    AI2 = player.Center.X;

                
            }
            else if (Timer >= windup && Timer < windup + antlions * antlionDelay)
            {
                int aTimer = (int)Timer - windup;
                if (aTimer % antlionDelay == antlionDelay - 1)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 pos = new(AI2, player.Center.Y);
                        pos = FindGround(pos);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, -Vector2.UnitY * 18f, ModContent.ProjectileType<TyrantlionAntlion>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 1f), 2f, Main.myPlayer);
                    }
                    AI2 = player.Center.X;
                }

                Vector2 tpos = new(AI2, player.Center.Y);
                tpos = FindGround(tpos);
                TelegraphDust(1, tpos, 40);
            }
            else
            {
                if (Timer > windup + antlions * antlionDelay + endlag)
                {
                    StateReset();
                    return;
                }
            }
            Timer++;
        }
        public void SandSpikes()
        {
            SideView = true;
            int telegraphTime = 40;

            int endlagTime = 30;
            ref float direction = ref AI2;

            if (Timer == 0)
            {
                direction = NPC.HorizontalDirectionTo(player.Center);
            }
            Vector2 startPos = NPC.Bottom + Vector2.UnitX * direction * NPC.width / 2;
            float atkWidth = TyrantlionSpikeDiagonal.BaseWidth;
            if (Timer <  telegraphTime)
            {
                int amt = 1;

                for (int i = 0; i < amt; i++)
                {
                    Vector2 pos = startPos + Vector2.UnitX * direction * Main.rand.NextFloat(0, atkWidth);
                    pos = FindGround(pos) - Vector2.UnitY * 8;
                    Vector2 vel = -Vector2.UnitY + Vector2.UnitX * direction;
                    vel *= Main.rand.NextFloat(1f, 10);
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);
                    Particle p = new SmokeParticle(pos, vel, DustColor, 30, 0.7f, 0.02f, Main.rand.NextFloat(MathF.Tau / 4));
                    p.Spawn();
                }

            }
            else if (Timer == telegraphTime)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 pos = startPos;
                    pos.X += direction * NPC.width;
                    pos = FindGround(pos);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<TyrantlionSpikeDiagonal>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 1), 1f, Main.myPlayer, ai2: direction);
                }
            }
            else
            {
                NPC.velocity *= 0.86f;
            }
            if (Timer > telegraphTime + endlagTime)
            {
                StateReset();
                return;
            }
            Timer++;
        }
        public void WallShatter()
        {
            int windup = 30;
            int endlag = 70;

            if (Timer == windup)
            {
                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.TypeAlive<TyrantlionSpike>() && p.ai[2] == NPC.whoAmI)
                    {
                        p.ai[0] = 1;
                        p.netUpdate = true;
                    }
                }
            }
            if (Timer > windup + endlag)
            {
                SideView = false;
                StateReset();
                return;
            }
            Timer++;
        }
        public void Summon()
        {
            int Duration = 120;

            if (Timer == 0)
            {
                int antlions = 2;
                Vector2 GetPos(int i)
                {
                    Vector2 pos = NPC.Bottom;
                    pos.X += (i % 2 == 0 ? 1 : -1) * 1600;
                    pos.X += Main.rand.NextFloat(-300f, 300f);
                    pos = FindGround(pos);
                    pos.Y -= 24f;
                    return pos;
                }
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < antlions; i++)
                    {
                        Vector2 pos = GetPos(i);
                        NPC.NewNPC(NPC.GetSource_FromThis(), (int)pos.X, (int)pos.Y, NPCID.WalkingAntlion);
                    }
                }
            }
            if (Timer > Duration)
            {
                StateReset();
                SummonCooldown = SummonCooldownMax;
                return;
            }
            Timer++;
        }
        #endregion
        #region Overrides
        #region Hitbox
        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            if (HitPlayer)
            {
                return true;
            }
            return false;
        }
        public override bool CanHitNPC(NPC target)
        {
            if (HitPlayer)
            {
                return true;
            }
            return false;
        }
        #endregion

        public override void DrawBehind(int index)
        {
            if (NPC.hide)
                Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            float rot = NPC.rotation;
            rot += NPC.velocity.X / 80f;
            SpriteEffects flip = NPC.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, NPC.GetAlpha(drawColor), rot, new Vector2(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]), NPC.scale, flip, 0f);
            
            HeadRect = new Rectangle(0, 160 * HeadFrame, 88, 160);
            spriteBatch.Draw(TyrantlionHead.Value, drawPos, HeadRect, NPC.GetAlpha(drawColor), rot, HeadRect.Size() / 2f, NPC.scale, flip, default);

            // ARMS

            // offset from npc.center
            Vector2[] basePositions = [new Vector2(NPC.width * -0.25f, NPC.height * -0.0f), new Vector2(NPC.width * 0.25f, NPC.height * -0.0f), new Vector2(NPC.width * -0.3f, NPC.height * 0.2f), new Vector2(NPC.width * 0.3f, NPC.height * 0.2f)];

            // to make the overlap correct
            int[] armLengthsUpper = [16, 28];
            int[] armLengthsLower = [24, 32, 40];

            UpperArmRotations[0, 0] = -MathHelper.PiOver2 * 0.1f;
            UpperArmRotations[0, 1] = -MathHelper.PiOver2 * 0.6f;

            UpperArmRotations[1, 0] = -MathHelper.PiOver2 * 0.1f;
            UpperArmRotations[1, 1] = -MathHelper.PiOver2 * 0.6f;

            LowerArmRotations[0, 0] = 0;
            LowerArmRotations[0, 1] = -MathHelper.PiOver2 * 0.7f;
            LowerArmRotations[0, 2] = MathHelper.PiOver2 * 0.85f;

            LowerArmRotations[1, 0] = 0;
            LowerArmRotations[1, 1] = -MathHelper.PiOver2 * 0.7f;
            LowerArmRotations[1, 2] = MathHelper.PiOver2 * 0.85f;

            // UPPER
            for (int i = 0; i < 2; i++)
            {
                int d = UpperArmDirections[i];
                Vector2 armPos = drawPos + basePositions[i];
                for (int j = 0; j < 2; j++)
                {
                    var tex = TyrantlionUpperArm[j].Value;
                    var origin = tex.Size() / 2;
                    float armRot = UpperArmRotations[i, j];
                    if (d < 0)
                    {
                        armRot = MathHelper.Pi - armRot;
                    }
                    armRot += rot;
                    SpriteEffects armEf = d < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
                    float rotOff = MathHelper.PiOver2 + (d < 0 ? 0 : MathHelper.Pi);

                    spriteBatch.Draw(tex, armPos + armRot.ToRotationVector2() * tex.Height / 2, null, NPC.GetAlpha(drawColor), armRot + rotOff, origin, NPC.scale, armEf, default);

                    armPos += armRot.ToRotationVector2() * armLengthsUpper[j] * NPC.scale;
                }
            }
            // LOWER
            for (int i = 0; i < 2; i++)
            {
                int d = LowerArmDirections[i];
                Vector2 armPos = drawPos + basePositions[i + 2];
                for (int j = 0; j < 3; j++)
                {
                    var tex = TyrantlionLowerArm[j].Value;
                    var origin = tex.Size() / 2;
                    float armRot = LowerArmRotations[i, j];
                    if (d < 0)
                    {
                        armRot = MathHelper.Pi - armRot;
                    }
                    armRot += rot;
                    SpriteEffects armEf = d < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
                    float rotOff = MathHelper.PiOver2 + (d < 0 ? 0 : MathHelper.Pi);

                    spriteBatch.Draw(tex, armPos + armRot.ToRotationVector2() * tex.Height / 2, null, NPC.GetAlpha(drawColor), armRot + rotOff, origin, NPC.scale, armEf, default);

                    armPos += armRot.ToRotationVector2() * armLengthsLower[j] * NPC.scale;
                }
            }
            return false;
        }

        public override void FindFrame(int frameHeight)
        {   
            if (SideView)
            {
                NPC.frame.Y = frameHeight * 8;
                HeadFrame = 18;
                return;
            }
            switch (HeadFrameType)
            {
                case 0: //idle
                    {
                        if (++HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            if (HeadFrame++ >= 5)
                                HeadFrame = 0;
                        }
                    }
                    break;
                case 1: //unburrow
                    {
                        if (HeadFrame < 6)
                            HeadFrame = 6;
                        if (++HeadFrameCounter >= 3)
                        {
                            HeadFrameCounter = 0;
                            if (HeadFrame++ >= 10)
                            {
                                HeadFrame = 0;
                                HeadFrameType = FirstAppearance? 2 : 0;
                            }
                        }
                    }
                    break;
                case 2: //scream
                    {
                        if (HeadFrame < 10)
                            HeadFrame = 10;
                        if (++HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            if (HeadFrame++ >= 17)
                            {
                                HeadFrame = 0;
                                HeadFrameType = 0;
                            }
                        }
                    }
                    break;
            }

            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * (Main.npcFrameCount[Type] - 2))
                {
                    NPC.frame.Y = 0;
                }
            }
        }
        public override void OnKill()
        {
            
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {

            npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<DesertEagle>()));
            //TODO: Add loot
            /*
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<BanishedBaronBag>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BaronTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BaronRelic>()));

            LeadingConditionRule rule = new LeadingConditionRule(new Conditions.NotExpert());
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
            */
        }

        #endregion

        #region Help Methods
        public static Vector2 FindGround(Vector2 pos) => new Vector2(pos.X, LumUtils.FindGroundVertical(pos.ToTileCoordinates()).ToWorldCoordinates().Y);
        void StateReset(bool randomizeState = true)
        {
            NPC.TargetClosest(false);
            if (Math.Abs(player.Center.X - LockVector1.X) > PillarDistance)
            {
                PillarCooldown = PillarCooldownMax;
                randomizeState = false;
                State = (int)States.RepositionWalls;
                Enraged = true;
            }
            else if (PillarCooldown <= 0f)
            {
                PillarCooldown = PillarCooldownMax;
                randomizeState = false;
                State = (int)States.RepositionWalls;
            }
            if (randomizeState)
            {
                RandomizeState();
                if (SummonCooldown > 0)
                    SummonCooldown--;
                if (PillarCooldown > 0)
                    PillarCooldown--;
            }
                

            Timer = 0;
            AI2 = 0;
            AI3 = 0;
        }
        void RandomizeState() // cycles between attacks in a random order: for increased variety
        {
            List<int> GetAttacks()
            {
                List<int> attacks = AvailableStates.ToArray().ToList(); // copy

                attacks.Remove((int)State); // just to make sure

                if (SummonCooldown > 0 || NPC.CountNPCS(NPCID.WalkingAntlion) >= 3)
                    attacks.Remove((int)States.Summon);

                if (!NPC.HasPlayerTarget || Math.Abs(NPC.Center.X - player.Center.X) > 200f)
                    attacks.Remove((int)States.SandSpikes);

                if (attacks.Count == 0)
                {
                    AvailableStates.Clear();
                    AvailableStates.AddRange(Attacks);
                    AvailableStates.Remove((int)State); //avoid possible repeat after refilling list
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
                AvailableStates.Remove((int)State);
            }
            NPC.netUpdate = true;
        }
        private static void TelegraphDust(int amt, Vector2 position, int width)
        {
            for (int i = 0; i < amt; i++)
            {
                Vector2 bottomleft = position - Vector2.UnitX * width / 2;
                Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                pos = FindGround(pos) - Vector2.UnitY * 8;
                Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(1, 10);
                Particle p = new SmokeParticle(pos, vel, DustColor, 30, 0.7f, 0.02f, Main.rand.NextFloat(MathF.Tau / 4));
                p.Spawn();
            }
        }
        #endregion
    }
}