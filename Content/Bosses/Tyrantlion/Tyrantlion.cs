using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Tyrantlion;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{
    [AutoloadBossHead]
    public class Tyrantlion : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.Tyrantlion.Tyrantlion_Bosses.KEY;


        #region Variables
        public enum States
        {
            RepositionWalls,
            Antlions,
            SandSpikes,
            WallShatter,
            Summon,
            Despawn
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
        public bool HitPlayer = false;
        public bool Ground = true;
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

        public float[,] UpperArmRotations;
        public float[,] LowerArmRotations;

        public int[] UpperArmDirections = [-1, 1];
        public int[] LowerArmDirections = [-1, 1];
        public int ArmAnimation;
        public int ArmIdleTimer;
        public int ArmAnimationTimer;
        public int ArmAnimationTimeOverride;
        public int ArmAnimationTimeOverride2;
        public enum ArmAnimationID
        {
            Idle,
            Unburrow,
            PullUp,
            Scream,
            PointUp,
            Burrow,
        }
        public static int PillarDistance => 580;
        public static int SummonCooldownMax => 5;
        public static int PillarCooldownMax => 3;
        public static Color DustColor => new(218f / 255, 206f / 255, 110f / 255);
        public static void SmokeParticle(Vector2 pos, Vector2 vel, Color dustColor, int lifeTime, float scale, float growRate)
        {
            new SmokeCloudParticle(pos, vel, dustColor, lifeTime, 0.75f * scale, 1f * growRate).Spawn();

            if (Main.rand.NextBool(4))
                new CloudParticle(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate).Spawn();
        }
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
                TyrantlionHead = FargoTexture.Content.Bosses.Tyrantlion.TyrantlionHead.Asset;
                TyrantlionUpperArm = new Asset<Texture2D>[2];
                for (int i = 0; i < 2; i++)
                    TyrantlionUpperArm[i] = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/Content/Bosses/Tyrantlion/TyrantlionArm_Upper{i}");
                TyrantlionLowerArm = new Asset<Texture2D>[3];
                for (int i = 0; i < 3; i++)
                    TyrantlionLowerArm[i] = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/Content/Bosses/Tyrantlion/TyrantlionArm_Lower{i}");
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Sandstorm,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);

            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], quickUnlock: true);
        }
        public static int BaseWidth => 88;
        public static int BaseHeight => 128;
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;

            NPC.lifeMax = 2000;
            NPC.defense = 10;
            NPC.damage = 26;

            NPC.knockBackResist = 0f;

            NPC.width = BaseWidth;
            NPC.height = BaseHeight;

            NPC.npcSlots = 3;

            NPC.rarity = 2;

            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.HitSound = SoundID.NPCHit32;
            NPC.DeathSound = SoundID.NPCDeath35;

            NPC.value = Item.buyPrice(0, 2);

            //NPC.hide = true;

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
            if (!NPC.target.IsWithinBounds(Main.maxPlayers) || Main.player[NPC.target] is not Player p1 || !p1.active || p1.dead || Vector2.Distance(NPC.Center, p1.Center) > 3500f)
            {
                NPC.TargetClosest();
                Player p = Main.player[NPC.target];
                if (!p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 3500f)
                {
                    if (State != (int)States.Despawn)
                    {
                        StateReset(false);
                        State = (int)States.Despawn;
                    }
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
                case States.Despawn:
                    Despawn();
                    break;
            }

            DoArmAnimation();

            NPC.position = NPC.Center;
            NPC.width = (int)(NPC.scale * BaseWidth);
            NPC.height = (int)(NPC.scale * BaseHeight);
            NPC.Center = NPC.position;
            if (Ground)
            {
                Vector2 ground = FindGround(NPC.Bottom);
                ground.Y += 8;
                NPC.Bottom = new Vector2(NPC.Bottom.X, MathHelper.Lerp(MathF.Max(NPC.Bottom.Y, ground.Y - 16f), ground.Y, 0.5f));
                NPC.velocity.Y *= 0;
            }
            Ground = true;

            if (Collision.SolidCollision(NPC.Center, 1, 1))
            {
                NPC.Opacity -= 0.2f;
            }
            else
                NPC.Opacity += 0.1f;
            NPC.Opacity = MathHelper.Clamp(NPC.Opacity, 0f, 1f);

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
            int burrowTime = Enraged ? 20 : 60;
            int unburrowTime = Enraged ? 10 : 20;
            int telegraphTime = (Enraged ? 20 : FirstAppearance ? 150 : 40) + unburrowTime;
            int endlagTime = 8;
            if (Timer < burrowTime + telegraphTime)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TyrantRumble with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, NPC.Bottom);
            }

            if (Timer < burrowTime) // burrow
            {
                if (Timer == 0)
                {
                    StartArmAnimation(ArmAnimationID.Burrow);
                    ArmAnimationTimeOverride = burrowTime / 2;
                }
                HitPlayer = false;
                if (FirstAppearance)
                {
                    Timer = burrowTime;
                    return;
                }
                float progress = Timer / burrowTime;
                Ground = false;
                NPC.position.Y += NPC.height * 1.2f / burrowTime;
            }
            else if (Timer == burrowTime) // get new position
            {
                HitPlayer = false;
                NPC.Bottom = player.Bottom;
                NPC.Bottom = FindGround(NPC.Bottom);
                for (int i = 0; i < 100; i++)
                {
                    if (Math.Abs(NPC.Bottom.Y - player.Bottom.Y) > 300)
                    {
                        NPC.Bottom = player.Bottom + Vector2.UnitX * Main.rand.NextFloat(-300f, 300f);
                        NPC.Bottom = FindGround(NPC.Bottom);
                    }
                    else
                        break;
                }
                NPC.position.Y += NPC.height * 1.2f;
                Ground = false;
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
                Ground = false;

                HeadFrameType = (int)HeadAnimationID.Unburrow;

                ArmAnimationTimeOverride = unburrowTime + endlagTime;

                float burrowStart = burrowTime + telegraphTime - unburrowTime;
                if (Timer == burrowStart)
                {
                    StartArmAnimation(ArmAnimationID.Unburrow);

                    LockVector1 = NPC.Center;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 pos = NPC.Center + Vector2.UnitX * i * PillarDistance;
                            pos = FindGround(pos - Vector2.UnitY * 600);
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<TyrantlionSpike>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 1), 1f, Main.myPlayer, ai1: i, ai2: NPC.whoAmI);
                        }
                    }
                }

                if (Timer < burrowStart)
                {
                    HitPlayer = false;
                    TelegraphDust(1, NPC.Bottom, BaseWidth);

                    for (int i = -1; i <= 1; i += 2)
                        TelegraphDust(1, NPC.Bottom + i * Vector2.UnitX * PillarDistance - Vector2.UnitY * 600, 80);
                }
                else
                {
                    HitPlayer = true;
                    float unbProgress = Utils.GetLerpValue(burrowStart, burrowStart + unburrowTime, Timer, true);
                    Ground = false;
                    NPC.position.Y -= NPC.height * 1.2f / unburrowTime;

                    TelegraphDust(1, NPC.Bottom, BaseWidth);
                }

            }
            else if (Timer == burrowTime + telegraphTime) // spike spawn, just erupted
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TyrantUnburrow, NPC.Bottom);
                int amt = 40;
                Vector2 position = NPC.Bottom;
                int width = BaseWidth;
                for (int i = 0; i < amt; i++)
                {
                    Vector2 bottomleft = position - Vector2.UnitX * width / 2;
                    Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                    pos = FindGround(pos) - Vector2.UnitY * 8;
                    Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(10, 50);
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                    vel *= 0.6f;

                    SmokeParticle(pos, vel, DustColor, 30, 1f, 1f);

                }
            }
            else // endlag
            {
                if (Timer >= burrowTime + telegraphTime + endlagTime)
                {
                    Enraged = false;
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
            if (Timer == 0)
            {
                NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(player.Center).NonZeroSign();
                StartArmAnimation(ArmAnimationID.PointUp);
                ArmAnimationTimeOverride = windup - 15;
                ArmAnimationTimeOverride2 = windup + antlions * antlionDelay;
                SideView = true;

                SoundEngine.PlaySound(FargosSoundRegistry.TyrantRoarSmall, NPC.Bottom);
            }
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
                    SoundEngine.PlaySound(FargosSoundRegistry.TyrantUnburrow with { Pitch = 0.2f }, NPC.Bottom);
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
                SideView = false;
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
                StartArmAnimation(ArmAnimationID.PullUp);
                ArmAnimationTimeOverride = telegraphTime - 5;
                direction = NPC.HorizontalDirectionTo(player.Center);
                NPC.direction = NPC.spriteDirection = (int)direction;
            }
            Vector2 startPos = NPC.Bottom + Vector2.UnitX * direction * NPC.width / 2;
            float atkWidth = TyrantlionSpikeDiagonal.BaseWidth;
            if (Timer < telegraphTime)
            {
                int amt = 1;

                for (int i = 0; i < amt; i++)
                {
                    Vector2 pos = startPos + Vector2.UnitX * direction * Main.rand.NextFloat(0, atkWidth);
                    pos = FindGround(pos) - Vector2.UnitY * 8;
                    Vector2 vel = -Vector2.UnitY + Vector2.UnitX * direction;
                    vel *= Main.rand.NextFloat(1f, 10);
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);
                    Particle p = new SmokeCloudParticle(pos, vel, DustColor, 30, 0.7f, 1f);
                    p.Spawn();
                }

            }
            else if (Timer == telegraphTime)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TyrantScoop, NPC.Bottom);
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
                SideView = false;
                StateReset();
                return;
            }
            Timer++;
        }
        public void WallShatter()
        {
            int windup = 30;
            int endlag = 70;

            if (Timer == 0)
            {
                ArmAnimationTimeOverride = windup + endlag;
                StartArmAnimation(ArmAnimationID.Scream);
                HeadFrameType = (int)HeadAnimationID.Scream;

                //var p = new BossRoarParticle(NPC.Top, ArmAnimationTimeOverride, 0.2f, 0.0095f, new(0, 0.35f), 0.4f, 0.7f);
                //p.Spawn();

                new ScreamParticle(NPC.Top, ArmAnimationTimeOverride, 5, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f)).Spawn();

                SoundEngine.PlaySound(FargosSoundRegistry.TyrantRoar, NPC.Bottom);
            }

            if (Timer == windup)
            {
                NPC.netUpdate = true;
                PillarCooldown--;
                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.TypeAlive<TyrantlionSpike>() && p.ai[2] == NPC.whoAmI)
                    {
                        if (PillarCooldown <= 0)
                            p.ai[0] = -1;
                        else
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
                ArmAnimationTimeOverride = Duration;
                StartArmAnimation(ArmAnimationID.Scream);
                HeadFrameType = (int)HeadAnimationID.Scream;

                //var p = new BossRoarParticle(NPC.Top, ArmAnimationTimeOverride, 0.2f, 0.0095f, new(0, 0.35f), 0.4f, 0.7f);
                //p.Spawn();

                new ScreamParticle(NPC.Top, ArmAnimationTimeOverride, 5, new ScreamParticle.BurstSettings(0.1f, 1, 0.5f)).Spawn();

                SoundEngine.PlaySound(FargosSoundRegistry.TyrantRoar, NPC.Bottom);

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
        public void Despawn()
        {
            int burrowTime = 30;
            if (Timer == 0)
            {
                StartArmAnimation(ArmAnimationID.Burrow);
                ArmAnimationTimeOverride = burrowTime;
            }
            HitPlayer = false;
            float progress = Timer / burrowTime;
            Ground = false;
            NPC.position.Y += NPC.height * 1.2f / burrowTime;
            if (progress >= 1f)
            {
                NPC.active = false;
            }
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
            //if (NPC.hide)
                //Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        #region Arm Animation
        public void StartArmAnimation(ArmAnimationID id)
        {
            ArmAnimationTimer = 0;
            ArmAnimation = (int)id;
            NPC.netUpdate = true;
        }
        public static float PI2 => MathHelper.PiOver2;
        // returns float[5]: [up1, up2, low1, low2, low3]
        public float[] DefaultIdlePose()
        {
            float timer = ArmIdleTimer;
            float period = 35f;
            float sine = MathF.Pow(MathF.Sin(timer * MathF.PI / period), 2f);

            float up1 = PI2 * MathHelper.Lerp(-0.1f, -0.16f, sine);
            float up2 = PI2 * MathHelper.Lerp(-0.6f, -0.55f, sine);

            float period2 = 42f;
            float sine2 = MathF.Pow(MathF.Sin(timer * MathF.PI / period2), 2f);

            float low1 = PI2 * MathHelper.Lerp(0, -0.05f, sine2);
            float low2 = PI2 * MathHelper.Lerp(-0.7f, -0.66f, sine2);
            float low3 = PI2 * MathHelper.Lerp(0.85f, 0.8f, sine2);

            return [up1, up2, low1, low2, low3];
        }
        public void DefaultArmDirections()
        {
            UpperArmDirections[0] = -1;
            UpperArmDirections[1] = 1;
            LowerArmDirections[0] = -1;
            LowerArmDirections[1] = 1;
        }
        public void MirrorLerpToDefault(float[] rots, float lerper)
        {
            float[] defs = DefaultIdlePose();
            for (int i = 0; i < defs.Length; i++)
            {
                rots[i] = MathHelper.SmoothStep(rots[i], defs[i], lerper);
            }
            Mirror(rots);
        }
        public void Mirror(float[] rots)
        {
            UpperArmRotations[0, 0] = rots[0];
            UpperArmRotations[0, 1] = rots[1];

            UpperArmRotations[1, 0] = rots[0];
            UpperArmRotations[1, 1] = rots[1];


            LowerArmRotations[0, 0] = rots[2];
            LowerArmRotations[0, 1] = rots[3];
            LowerArmRotations[0, 2] = rots[4];

            LowerArmRotations[1, 0] = rots[2];
            LowerArmRotations[1, 1] = rots[3];
            LowerArmRotations[1, 2] = rots[4];
        }
        public void DoArmAnimation()
        {
            if (UpperArmRotations == null || LowerArmRotations == null)
            {
                UpperArmRotations = new float[2, 2];
                LowerArmRotations = new float[2, 3];
                DefaultIdlePose();
            }
            ref int timer = ref ArmAnimationTimer;
            float duration = ArmAnimationTimeOverride;
            float duration2 = ArmAnimationTimeOverride2;

            timer++;


            switch ((ArmAnimationID)ArmAnimation)
            {
                case ArmAnimationID.Idle:
                    {
                        float[] rots = DefaultIdlePose();
                        Mirror(rots);
                        ArmIdleTimer++;
                    }
                    break;
                case ArmAnimationID.Unburrow:
                    {
                        if (duration == 0)
                            duration = 30;
                        float progress = timer / duration;
                        float upFrac = 0.75f;

                        if (progress < upFrac)
                        {
                            UpperArmDirections[0] = 1;
                            UpperArmDirections[1] = -1;
                            LowerArmDirections[0] = 1;
                            LowerArmDirections[1] = -1;

                            float up1 = PI2 * 0.5f;
                            float up2 = PI2;
                            float low1 = PI2 * 0.5f;
                            float low2 = PI2;
                            float low3 = PI2;

                            Mirror([up1, up2, low1, low2, low3]);
                        }
                        else
                        {
                            DefaultArmDirections();

                            float lerper = (progress - upFrac) / (1f - upFrac);

                            float up1 = PI2 * 0.5f;
                            float up2 = PI2;
                            float low1 = PI2 * 0.5f;
                            float low2 = PI2;
                            float low3 = PI2;

                            MirrorLerpToDefault([up1, up2, low1, low2, low3], lerper);
                        }

                        if (progress >= 1)
                        {
                            StartArmAnimation(ArmAnimationID.Idle);
                        }
                    }
                    break;
                case ArmAnimationID.PullUp:
                    {
                        if (duration == 0)
                            duration = 70;
                        int dir = NPC.spriteDirection;
                        UpperArmDirections[0] = dir;
                        UpperArmDirections[1] = dir;
                        LowerArmDirections[0] = dir;
                        LowerArmDirections[1] = dir;

                        float up1Down = PI2 * -0.05f;
                        float up2Down = PI2 * 0.25f;
                        float low1Down = PI2 * 0.25f;
                        float low2Down = PI2 * -0.35f;
                        float low3Down = PI2 * 0.9f;

                        float up1Up = PI2 * -0.5f;
                        float up2Up = PI2 * -1f;
                        float low1Up = PI2 * -0.5f;
                        float low2Up = PI2 * -1.12f;
                        float low3Up = PI2 * -1.34f;

                        float duration3 = 5f; // pullup time
                        float duration4 = 15f; // idle time after pullup
                        float duration5 = 10f; // reset time;

                        float time1 = duration;
                        float time2 = time1 + duration3;
                        float time3 = time2 + duration4;
                        float time4 = time3 + duration5;

                        if (Timer < time1)
                        {
                            float lerper = timer / (duration * 0.5f);
                            lerper = MathHelper.Clamp(lerper, 0, 1);

                            MirrorLerpToDefault([up1Down, up2Down, low1Down, low2Down, low3Down], 1 - lerper);
                        }
                        else if (Timer < time2) // pullup
                        {
                            float lerper = (timer - time1) / duration3;

                            float up1 = MathHelper.SmoothStep(up1Down, up1Up, lerper);
                            float up2 = MathHelper.SmoothStep(up2Down, up2Up, lerper);

                            float low1 = MathHelper.SmoothStep(low1Down, low1Up, lerper);
                            float low2 = MathHelper.SmoothStep(low2Down, low2Up, lerper);
                            float low3 = MathHelper.SmoothStep(low3Down, low3Up, lerper);

                            Mirror([up1, up2, low1, low2, low3]);
                        }
                        else if (Timer < time3) // idle up
                        {
                            Mirror([up1Up, up2Up, low1Up, low2Up, low3Up]);
                        }
                        else // back to idle
                        {
                            float lerper = (timer - time3) / duration5;

                            MirrorLerpToDefault([up1Up, up2Up, low1Up, low2Up, low3Up], lerper);
                            if (lerper >= 1f)
                            {
                                DefaultArmDirections();
                                StartArmAnimation(ArmAnimationID.Idle);
                            }
                        }
                    }
                    break;
                case ArmAnimationID.Scream:
                    {
                        if (duration == 0)
                            duration = 60;
                        float progress = timer / duration;

                        float frac = 0.08f;

                        float up1 = PI2 * 0.65f;
                        float up2 = PI2 * 1.4f;
                        float low1 = PI2 * -0.2f;
                        float low2 = PI2 * -1f;
                        float low3 = PI2 * -0.4f;
                        float[] pose = [up1, up2, low1, low2, low3];

                        if (progress < frac)
                        {
                            float lerper = progress / frac;
                            MirrorLerpToDefault(pose, 1f - lerper);
                        }
                        else if (progress < 1f - frac)
                        {
                            Mirror(pose);
                        }
                        else
                        {
                            float lerper = (progress - (1f - frac)) / frac;
                            MirrorLerpToDefault(pose, lerper);
                        }
                        if (progress >= 1f)
                        {
                            StartArmAnimation(ArmAnimationID.Idle);
                        }
                    }
                    break;
                case ArmAnimationID.PointUp:
                    {
                        // duration here is time until point-up start
                        if (duration == 0)
                            duration = 60;
                        if (duration2 == 0)
                            duration2 = 180;

                        float up1Down = PI2 * 1.1f;
                        float up2Down = PI2 * -0.12f;

                        float low1Down = PI2 * 1.35f;
                        float low2Down = PI2 * 0f;
                        float low3Down = PI2 * -0.12f;

                        float up1Up = PI2 * -0.22f;
                        float up2Up = PI2 * -0.8f;

                        float low1Up = PI2 * -0.4f;
                        float low2Up = PI2 * -0.55f;
                        float low3Up = PI2 * -0.95f;

                        float low1;
                        float low2;
                        float low3;

                        float up1;
                        float up2;
                        float[] idle = DefaultIdlePose();
                        if (timer < duration) // telegraph, arm held low
                        {
                            float lerper = timer / duration;

                            up1 = MathHelper.SmoothStep(idle[0], up1Down, lerper);
                            up2 = MathHelper.SmoothStep(idle[1], up2Down, lerper);

                            low1 = MathHelper.SmoothStep(idle[2], low1Down, lerper);
                            low2 = MathHelper.SmoothStep(idle[3], low2Down, lerper);
                            low3 = MathHelper.SmoothStep(idle[4], low3Down, lerper);

                        }
                        else // point up
                        {
                            if (timer < duration2)
                            {
                                float lerper = (timer - duration) / 10f;
                                lerper = MathHelper.Clamp(lerper, 0, 1);

                                up1 = MathHelper.SmoothStep(up1Down, up1Up, lerper);
                                up2 = MathHelper.SmoothStep(up2Down, up2Up, lerper);

                                low1 = MathHelper.SmoothStep(low1Down, low1Up, lerper);
                                low2 = MathHelper.SmoothStep(low2Down, low2Up, lerper);
                                low3 = MathHelper.SmoothStep(low3Down, low3Up, lerper);
                            }
                            else // return to idle
                            {
                                float lerper = (timer - duration2) / 20f;
                                lerper = MathHelper.Clamp(lerper, 0, 1);

                                up1 = MathHelper.SmoothStep(up1Up, idle[0], lerper);
                                up2 = MathHelper.SmoothStep(low1Up, idle[1], lerper);

                                low1 = MathHelper.SmoothStep(low1Up, idle[2], lerper);
                                low2 = MathHelper.SmoothStep(low2Up, idle[3], lerper);
                                low3 = MathHelper.SmoothStep(low3Up, idle[4], lerper);

                                if (lerper >= 1f)
                                {
                                    StartArmAnimation(ArmAnimationID.Idle);
                                }
                            }
                        }
                        Mirror(DefaultIdlePose());
                        if (NPC.spriteDirection > 0) // right arm
                        {
                            UpperArmRotations[1, 0] = up1;
                            UpperArmRotations[1, 1] = up2;

                            LowerArmRotations[1, 0] = low1;
                            LowerArmRotations[1, 1] = low2;
                            LowerArmRotations[1, 2] = low3;
                        }
                        else // left arm
                        {
                            UpperArmRotations[0, 0] = up1;
                            UpperArmRotations[0, 1] = up2;

                            LowerArmRotations[0, 0] = low1;
                            LowerArmRotations[0, 1] = low2;
                            LowerArmRotations[0, 2] = low3;
                        }
                    }
                    break;
                case ArmAnimationID.Burrow:
                    {
                        if (duration == 0)
                            duration = 20;

                        float lerper = timer / duration;
                        lerper = MathHelper.Clamp(lerper, 0, 1);

                        float up1 = PI2 * 0.5f;
                        float up2 = PI2;
                        float low1 = PI2 * 0.5f;
                        float low2 = PI2;
                        float low3 = PI2;
                        float[] pose = [up1, up2, low1, low2, low3];

                        UpperArmDirections[0] = 1;
                        UpperArmDirections[1] = -1;
                        LowerArmDirections[0] = 1;
                        LowerArmDirections[1] = -1;

                        MirrorLerpToDefault(pose, 1f - lerper);
                    }
                    break;
            }
        }
        #endregion
        public void DrawUpperArm(SpriteBatch spriteBatch, Vector2 drawPos, Vector2[] basePositions, Color drawColor, int[] armLengthsUpper, float rot, int i)
        {
            Vector2 armPos = drawPos + basePositions[i];
            for (int j = 0; j < 2; j++)
            {
                int d = UpperArmDirections[i];
                var tex = TyrantlionUpperArm[j].Value;
                var origin = tex.Size() / 2;
                float armRot = UpperArmRotations[i, j];
                if (d < 0)
                {
                    armRot = MathHelper.Pi - armRot;
                }
                if (ArmAnimation == (int)ArmAnimationID.PointUp && j != 0)
                {
                    if (NPC.spriteDirection > 0 && i == 1 || NPC.spriteDirection < 0 && i == 0)
                    {
                        d *= -1;
                    }
                }
                if (ArmAnimation == (int)ArmAnimationID.PullUp && ArmAnimationTimer > ArmAnimationTimeOverride && j != 0)
                {
                    d *= -1;
                }
                armRot += rot;
                SpriteEffects armEf = d < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
                float rotOff = MathHelper.PiOver2 + (d < 0 ? 0 : MathHelper.Pi);

                spriteBatch.Draw(tex, armPos + armRot.ToRotationVector2() * tex.Height / 2, null, NPC.GetAlpha(drawColor), armRot + rotOff, origin, NPC.scale, armEf, default);

                armPos += armRot.ToRotationVector2() * armLengthsUpper[j] * NPC.scale;
            }
        }
        public void DrawLowerArm(SpriteBatch spriteBatch, Vector2 drawPos, Vector2[] basePositions, Color drawColor, int[] armLengthsLower, float rot, int i)
        {
            Vector2 armPos = drawPos + basePositions[i + 2];
            for (int j = 0; j < 3; j++)
            {
                int d = LowerArmDirections[i];
                var tex = TyrantlionLowerArm[j].Value;
                var origin = tex.Size() / 2;
                float armRot = LowerArmRotations[i, j];

                if (d < 0)
                {
                    armRot = MathHelper.Pi - armRot;
                }
                if (ArmAnimation == (int)ArmAnimationID.PointUp && j != 0)
                {
                    if (NPC.spriteDirection > 0 && i == 1 || NPC.spriteDirection < 0 && i == 0)
                    {
                        d *= -1;
                    }
                }
                if (ArmAnimation == (int)ArmAnimationID.PullUp && ArmAnimationTimer > ArmAnimationTimeOverride && j != 0)
                {
                    d *= -1;
                }
                armRot += rot;
                SpriteEffects armEf = d < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
                float rotOff = MathHelper.PiOver2 + (d < 0 ? 0 : MathHelper.Pi);

                spriteBatch.Draw(tex, armPos + armRot.ToRotationVector2() * tex.Height / 2, null, NPC.GetAlpha(drawColor), armRot + rotOff, origin, NPC.scale, armEf, default);

                armPos += armRot.ToRotationVector2() * armLengthsLower[j] * NPC.scale;
            }
        }

        public override void BossHeadSlot(ref int index)
        {
            if (ArmAnimation == (int)ArmAnimationID.Burrow)
                index = -1;
            base.BossHeadSlot(ref index);
        }

        public override void Load()
        {
            DrawAtLayerSystem.OnBeforeTiles_Solid += StartDrawFunc;
        }

        public static void StartDrawFunc()
        {
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (!n.IsABestiaryIconDummy && n.ModNPC is Tyrantlion t)
                {
                    Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
                    t.DrawFunc(Main.spriteBatch, Main.screenPosition);
                    Main.spriteBatch.End();
                }
            }
        }

        public void DrawFunc(SpriteBatch spriteBatch, Vector2 screenPos)
        {
            Color drawColor = NPC.IsABestiaryIconDummy ? Color.White : Lighting.GetColor(FargoSoulsUtil.FindGround(NPC.Top.ToTileCoordinates()) + new Point(0, -1));


            if (UpperArmRotations == null || LowerArmRotations == null)
            {
                UpperArmRotations = new float[2, 2];
                LowerArmRotations = new float[2, 3];
                Mirror(DefaultIdlePose());
            }
            
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            float rot = NPC.rotation;
            rot += NPC.velocity.X / 80f;
            SpriteEffects flip = NPC.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            if (NPC.IsABestiaryIconDummy)
            {
                drawPos.Y += 30f;
                Mirror(DefaultIdlePose());
            }

            List<int> armsToDrawBefore = [];
            if (SideView)
            {
                int i = NPC.spriteDirection == 1 ? 1 : 0;
                armsToDrawBefore.Add(i);
            }

            // ARMS

            // offset from npc.center
            Vector2[] basePositions = [new Vector2(NPC.width * -0.25f, NPC.height * -0.0f), new Vector2(NPC.width * 0.25f, NPC.height * -0.0f), new Vector2(NPC.width * -0.3f, NPC.height * 0.2f), new Vector2(NPC.width * 0.3f, NPC.height * 0.2f)];
            if (SideView)
            {
                basePositions = [new Vector2(NPC.width * -0.22f, NPC.height * -0.0f), new Vector2(NPC.width * 0.22f, NPC.height * -0.0f), new Vector2(NPC.width * -0.24f, NPC.height * 0.2f), new Vector2(NPC.width * 0.24f, NPC.height * 0.2f)];
            }

            // to make the overlap correct
            int[] armLengthsUpper = [16, 28];
            int[] armLengthsLower = [24, 32, 40];


            // ARMS PRE DRAW
            for (int i = 0; i < 2; i++)
            {
                if (!armsToDrawBefore.Contains(i))
                    continue;
                DrawUpperArm(spriteBatch, drawPos, basePositions, drawColor, armLengthsUpper, rot, i);
                DrawLowerArm(spriteBatch, drawPos, basePositions, drawColor, armLengthsLower, rot, i);
            }

            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, NPC.GetAlpha(drawColor), rot, new Vector2(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]), NPC.scale, flip, 0f);

            HeadRect = new Rectangle(0, 160 * HeadFrame, 88, 160);
            spriteBatch.Draw(TyrantlionHead.Value, drawPos + new Vector2(1 * NPC.direction, 0), HeadRect, NPC.GetAlpha(drawColor), rot, HeadRect.Size() / 2f, NPC.scale, flip, default);


            // ARMS POST DRAW
            for (int i = 0; i < 2; i++)
            {
                if (armsToDrawBefore.Contains(i))
                    continue;
                DrawUpperArm(spriteBatch, drawPos, basePositions, drawColor, armLengthsUpper, rot, i);
                DrawLowerArm(spriteBatch, drawPos, basePositions, drawColor, armLengthsLower, rot, i);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                DrawFunc(spriteBatch, screenPos);
            }
            return false;
        }

        public int roarLoops;
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
                ArmIdleTimer++;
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
                                HeadFrameType = FirstAppearance ? 2 : 0;
                            }
                        }
                    }
                    break;
                case 2: //scream
                    {
                        if (HeadFrame < 11)
                            HeadFrame = 11;
                        if (++HeadFrameCounter >= 5)
                        {
                            HeadFrameCounter = 0;
                            if (HeadFrame++ >= 16)
                            {
                                roarLoops++;
                                HeadFrame = 13;
                                if (roarLoops >= 3)
                                {
                                    roarLoops = 0;
                                    HeadFrame = 0;
                                    HeadFrameType = 0;
                                }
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
            NPC.SetEventFlagCleared(ref WorldSavingSystem.downedTyrantlion, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 1; i <= 5; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height / 2));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TyrantlionGore{i}").Type, NPC.scale);
                }
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TyrantlionMask>(), 7));

            npcLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 10));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SandsofTime>()));
            npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<DesertEagle>(), ModContent.ItemType<MantisBlade>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<TyrantlionRelic>()));
        }

        #endregion

        #region Help Methods
        public static Vector2 FindGround(Vector2 pos) => new(pos.X, FargoSoulsUtil.FindGround(pos).Y);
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

                if (SummonCooldown > 0 || NPC.CountNPCS(NPCID.WalkingAntlion) >= 3 || State == (int)States.WallShatter)
                    attacks.Remove((int)States.Summon);

                if (State == (int)States.Summon)
                    attacks.Remove((int)States.WallShatter);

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
            width = (int)(width * 1.2f);
            for (int i = 0; i < amt; i++)
            {

                Vector2 bottomleft = position - Vector2.UnitX * width / 2;
                Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                pos = FindGround(pos) - Vector2.UnitY * 8;
                Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(1, 10);
                vel *= 0.6f;

                Dust.NewDust(pos - Vector2.UnitX * 4, 8, 2, DustID.Sand, 0, -1);
                if (Main.rand.NextBool())
                    continue;
                SmokeParticle(pos, vel, DustColor, 30, 1f, 1f);
            }
        }
        #endregion
    }
}