
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Escarghost;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Snow;
using FargowiltasSouls.Core.Systems;
using Luminance.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using static Daybreak.Common.Features.Hooks.GlobalEmoteBubbleHooks;

namespace FargowiltasSouls.Content.Bosses.Escarghost
{
    [AutoloadBossHead]
    public class Escarghost : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.Escarghost.Escarghost_Bosses.KEY;


        #region Variables
        public enum States
        {
            Spawn,
            Neutral,
            DashSlam,
            ThreeSlams,
            Summon
        }
        public List<int> Attacks =>
        [
            (int)States.DashSlam,
            (int)States.ThreeSlams,
            (int)States.Summon
        ];
        // AI-related
        /// <summary>
        /// The player the boss is targeting
        /// </summary>
        Player player => Main.player[NPC.target];
        public List<int> AvailableStates = [];
        public ref float State => ref NPC.localAI[0];
        public ref float Timer => ref NPC.ai[0];
        public ref float AI1 => ref NPC.ai[1];
        public ref float AI2 => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];
        public int Animation;
        public int SpawnTimer = 12 * 60;

        /// <summary>
        /// Contact damage
        /// </summary>
        public bool HitPlayer = false;
        public bool Spawned = false;

        public Vector2 LockVector1 = Vector2.Zero; // arena center 
        public float ShellInterpolate;
        public float LastShellInterpolate;

        public static Asset<Texture2D> Body;
        public static Asset<Texture2D> Organs1;
        public static Asset<Texture2D> Organs2;
        public static Asset<Texture2D> Shell;

        #endregion
        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 14;
            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.TrailCacheLength[Type] = 16;

            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);

            NPC.AddDebuffImmunities(
            [

            ]);

            if (!Main.dedServ)
            {
                Organs1 = FargoTexture.Content.Bosses.Escarghost.EscarghostOrgans1.Asset;
                Organs2 = FargoTexture.Content.Bosses.Escarghost.EscarghostOrgans2.Asset;
                Shell = FargoTexture.Content.Bosses.Escarghost.EscarghostShell.Asset;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Rain,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);

            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], quickUnlock: true);
        }
        public static int BaseWidth => 90;
        public static int BaseHeight => 90;
        public override void SetDefaults()
        {
            NPCID.Sets.TrailingMode[Type] = 3;
            NPC.aiStyle = -1;

            NPC.lifeMax = 2000;
            NPC.defense = 10;
            NPC.damage = 26;

            NPC.knockBackResist = 0f;

            NPC.width = BaseWidth;
            NPC.height = BaseHeight;

            NPC.npcSlots = 3;

            NPC.rarity = 2;

            //NPC.boss = true;

            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;

            NPC.HitSound = SoundID.NPCHit38;
            NPC.DeathSound = SoundID.NPCDeath41;


            /*Music = MusicID.Boss2; //ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod) ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron") : MusicID.Boss2;
            SceneEffectPriority = SceneEffectPriority.BossLow;*/

            NPC.value = Item.buyPrice(0, 2);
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
                    NPC.active = false;
                }
            }
            if (!Spawned)
                Spawned = true;

            LastShellInterpolate = ShellInterpolate;

            SpawnTimer++;

            Lighting.AddLight(NPC.Center, TorchID.Ice);

            switch ((States)State)
            {
                case States.Spawn:
                    Spawn();
                    break;
                case States.Neutral:
                    Neutral();
                    break;
                case States.DashSlam:
                    DashSlam();
                    break;
                case States.ThreeSlams:
                    ThreeSlams();
                    break;
                case States.Summon:
                    Summon();
                    break;
            }

            if (ShellInterpolate > 0 && ShellInterpolate >= LastShellInterpolate)
            {
                Animation = 2;
            }
            else if (ShellInterpolate > 0 && ShellInterpolate <= LastShellInterpolate)
            {
                Animation = 3;
            }
        }
        public void Spawn()
        {
            int startTime = 120;
            int endlag = 40;
            NPC.noGravity = true;
            if (Timer < startTime)
            {
                ShellInterpolate += 1f / startTime;
                ShellInterpolate = MathHelper.Clamp(ShellInterpolate, 0, 1);

                NPC.Center = player.Center - Vector2.UnitY * 450;

                float lerp = Timer / (startTime - 20);
                lerp = MathHelper.Clamp(lerp, 0, 1);

                int width = (int)(lerp * 400);
                int height = (int)(lerp * (NPC.height + 60));
                var rect = new Rectangle((int)(NPC.Center.X - width / 2), (int)(NPC.Center.Y - height / 2), width, height);
                for (int i = 0; i < (int)(lerp * 3); i++)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(rect);
                    Vector2 vel = Main.rand.NextVector2Circular(14, 5);
                    new SmokeCloudParticle(pos, vel, Color.LightSkyBlue, 60, lerp * 0.55f, 1f).Spawn();
                }

                if (Timer > startTime - 10)
                {
                    NPC.Opacity += 0.1f;
                    if (NPC.Opacity > 1)
                        NPC.Opacity = 1;
                }
                else
                {
                    NPC.Opacity = 0;
                }

                Timer++;
            }
            else if (Timer == startTime)
            {
                HitPlayer = true;

                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();
                NPC.rotation = NPC.rotation.AngleTowards(0f, 0.15f) * NPC.rotation.ToRotationVector2().Length();
                NPC.velocity.X *= 0.9f;

                SlamSnow();

                if (NPC.Bottom.Y >= player.Top.Y)
                    NPC.noTileCollide = false;
                else
                    NPC.noTileCollide = true;

                if (!NPC.noTileCollide && Grounded(NPC) && Timer > 4)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);

                    Timer++;
                    NPC.velocity.Y = -4f;

                    SlamHitbox();
                    return;
                }
                NPC.velocity.Y += 2f;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -22, 22);
            }
            else
            {

                NPC.rotation = NPC.rotation.AngleTowards(0f, 0.15f) * NPC.rotation.ToRotationVector2().Length();
                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();
                ShellInterpolate = MathHelper.Lerp(1, 0, (Timer - startTime) / endlag);

                NPC.noTileCollide = false;
                NPC.noGravity = false;

                if (Timer > startTime + endlag)
                {
                    NPC.velocity *= 0;
                    ShellInterpolate = 0;
                    StateReset(false, true);
                    return;
                }
                Timer++;
            }
        }
        public void Neutral()
        {
            Animation = 1;
            float time = 200;

            int projStart = 60;
            int delay = 45;
            int amt = 4;

            Vector2 projPos = NPC.Center;
            projPos.X += NPC.direction * NPC.width * 0.94f;
            projPos.Y -= NPC.height * 0.47f;

            if (Timer < projStart + delay * amt)
            {
                if (Timer % 5 == 0)
                {
                    Vector2 dustVel = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 * 0.24f) * Main.rand.NextFloat(3f, 4f);
                    //Dust.NewDust(projPos + dustVel * Main.rand.NextFloat(0f, 3f), 0, 0, DustID.IceTorch, dustVel.X, dustVel.Y, Scale: 1f);
                    new SmokeCloudParticle(projPos, dustVel, Color.HotPink, 30, 0.2f, 1f).Spawn();
                    projPos.Y -= 8;
                    projPos.X += Main.rand.NextFloat(-14, 14);

                    SparkParticleEmitter.SpawnSparkWithBloom(new()
                    {
                        SpawnPosition = projPos,
                        Velocity = dustVel,
                        DrawColor = Color.HotPink,
                        Scale = new(0.5f),
                        Lifetime = 15
                    }, Color.White);
                }

            }

            NPC.direction = NPC.spriteDirection = (int)NPC.DirectionTo(player.Center).X.NonZeroSign();
            NPC.velocity.X += NPC.DirectionTo(player.Center).X.NonZeroSign() * 0.02f;
            NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -1, 1);
            if (NPC.collideX)
            {
                NPC.velocity.Y -= 0.5f;
                if (NPC.velocity.Y < -2)
                    NPC.velocity.Y = -2;
            }

            if (Timer >= projStart && (Timer - projStart) % delay == 0 && Timer < projStart + delay * amt)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 dir = -Vector2.UnitY * 3f + -NPC.direction * Vector2.UnitX * 1f;
                    dir *= 1.2f;
                    dir = dir.RotatedByRandom(MathHelper.PiOver2 * 0.44f);
                    dir *= Main.rand.NextFloat(0.8f, 1.2f);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), projPos, dir,
                            ModContent.ProjectileType<SpiritShot>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, NPC.target, 60);
                }
            }

            Timer++;

            if (Timer > time)
            {
                Frame = 0;
                NPC.frameCounter = 0;
                StateReset();
                return;
            }
        }
        public void DashSlam()
        {
            ref float substate = ref AI3;

            float prepTime = 140;
            float prep2Time = 70;
            float endlag = 40;

            HitPlayer = false;
            if (substate != 0)
                NPC.rotation += NPC.velocity.X / 75f;

            if (substate == 0) // line up for dash
            {
                NPC.noTileCollide = true;
                NPC.noGravity = true;

                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();

                Vector2 desiredPos = player.Center + Vector2.UnitX * NPC.DirectionTo(player.Center).X.NonZeroSign() * 400;
                Movement(desiredPos, 20f, 1f);

                ShellInterpolate = (float)Timer * 2f / prepTime;
                ShellInterpolate = MathHelper.Clamp(ShellInterpolate, 0, 1);

                Timer++;
                if (Timer > prepTime)
                {
                    ShellInterpolate = 1;
                    substate = 1;
                    Timer = 0;
                    return;
                }
            }
            else if (substate == 1) // dash
            {
                HitPlayer = true;

                NPC.velocity.Y *= 0.8f;
                NPC.velocity.X += NPC.direction * 0.8f;
                float speedMax = 20;
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -speedMax, speedMax);

                float xDif = NPC.Center.X - player.Center.X;
                if (xDif * NPC.direction > 0 && Math.Abs(xDif) > 100) // if we've gone 200 units past the player
                {
                    Timer = 0;
                    substate = 2;
                    return;
                }
            }
            else if (substate == 2) // line up for slam
            {
                Vector2 desiredPos = player.Center - Vector2.UnitY * 400;
                NPC.rotation = NPC.rotation.AngleTowards(NPC.DirectionTo(desiredPos).ToRotation(), 0.1f) * NPC.rotation.ToRotationVector2().Length();
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(desiredPos) * Math.Min(18f, NPC.Distance(desiredPos)), 0.1f);
                //Movement(desiredPos, speedMultiplier: 2.4f);
                if (NPC.Distance(player.Center) < 400)
                    NPC.velocity += player.DirectionTo(NPC.Center) * 1f;

                if (NPC.Distance(desiredPos) < 300)
                    SlamSnow();

                if (NPC.Distance(desiredPos) < 100)
                {
                    Timer = 0;
                    substate = 3;
                    return;
                }

            }
            else if (substate == 3) // slam
            {
                HitPlayer = true;
                
                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();
                NPC.rotation = NPC.rotation.AngleTowards(0f, 0.15f) * NPC.rotation.ToRotationVector2().Length();
                NPC.velocity.X *= 0.9f;

                SlamSnow();

                if (NPC.Bottom.Y >= player.Top.Y)
                    NPC.noTileCollide = false;
                else
                    NPC.noTileCollide = true;

                if (!NPC.noTileCollide && Grounded(NPC) && Timer > 4)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);

                    substate = 4;
                    Timer = 0;
                    NPC.velocity.Y = -4f;

                    SlamHitbox();
                    return;
                }
                if (Timer < 15)
                    NPC.velocity.Y *= 0.9f;
                else
                    NPC.velocity.Y += 2f;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -22, 22);
            }
            else // endlag
            {
                NPC.rotation = NPC.rotation.AngleTowards(0f, 0.15f) * NPC.rotation.ToRotationVector2().Length();
                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();
                ShellInterpolate = MathHelper.Lerp(1, 0, Timer / endlag);

                NPC.noTileCollide = false;
                NPC.noGravity = false;

                if (Timer > endlag)
                {
                    NPC.velocity *= 0;
                    ShellInterpolate = 0;
                    StateReset(false, true);
                    return;
                }
            }
            Timer++;
        }

        public void ThreeSlams()
        {
            // float up a bit -> slam straight down -> slam 3 times with x-acceleration towards player -> ascend a bit and telegraph final grand slam -> grand slam with slam proj

            ref float substate = ref AI3;
            float floatup = 40;
            float endlag = 40;

            float gravity = 0.45f;
            float maxVelY = 22;
            float xAcc = 0.4f;
            float maxVelX = 10;

            NPC.noGravity = true;

            HitPlayer = false;
            if (substate > 0)
                HitPlayer = true;

            bool SlamHandling()
            {
                ref float substate = ref AI3;
                if (NPC.Bottom.Y >= player.Top.Y && NPC.velocity.Y >= 0)
                    NPC.noTileCollide = false;
                else
                    NPC.noTileCollide = true;

                if (!NPC.noTileCollide && Grounded(NPC) && Timer > 4)
                {
                    substate++;
                    Timer = 0;
                    NPC.velocity.Y = -15f;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);

                    return true;
                }

                NPC.velocity.Y += gravity;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxVelY, maxVelY);
                return false;
            }

            if (substate == 0) // float up
            {
                float ac = MathHelper.Lerp(1f, 0f, Timer / floatup);
                NPC.velocity.X *= 0.9f;
                NPC.velocity.Y -= ac;
                NPC.velocity.Y *= 0.9f;

                ShellInterpolate = (float)Timer * 2f / floatup;
                ShellInterpolate = MathHelper.Clamp(ShellInterpolate, 0, 1);

                if (Timer >= floatup)
                {
                    substate++;
                    Timer = 0;
                    return;
                }
            }
            else if (substate == 1) // first slam
            {
                if (SlamHandling())
                    return;
            }
            else if (substate == 2 || substate == 3) // slam 1 and slam 2
            {
                NPC.velocity.X += xAcc * NPC.DirectionTo(player.Center).X.NonZeroSign();
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -maxVelX, maxVelX);
                if (SlamHandling())
                    return;
            }
            else if (substate == 4) // await final slam telegraph
            {
                NPC.velocity.X += xAcc * NPC.DirectionTo(player.Center).X.NonZeroSign();
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -maxVelX, maxVelX);

                if (Timer > 20)
                    SlamSnow();

                NPC.velocity.Y += gravity;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxVelY, maxVelY);
                if (NPC.velocity.Y >= -5 && (Math.Abs(NPC.Center.X - player.Center.X) < 70 || Timer > 45))
                {
                    NPC.velocity.Y /= 3;
                    substate++;
                    Timer = 0;
                    return;
                }
            }
            else if (substate == 5) // final slam telegraph
            {
                float ac = MathHelper.Lerp(0.24f, 0f, Timer / floatup);
                NPC.velocity.X *= 0.9f;
                NPC.velocity.Y -= ac;
                SlamSnow();

                if (Timer >= 15)
                {
                    substate++;
                    Timer = 0;
                    return;
                }
            }
            else if (substate == 6) // final slam
            {
                NPC.velocity.X *= 0.9f;
                if (NPC.Bottom.Y >= player.Top.Y)
                    NPC.noTileCollide = false;
                else
                    NPC.noTileCollide = true;

                SlamSnow();

                if (!NPC.noTileCollide && Grounded(NPC) && Timer > 4)
                {
                    substate++;
                    Timer = 0;
                    NPC.velocity.Y = -4f;

                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);

                    SlamHitbox();
                    return;
                }

                NPC.velocity.Y += gravity * 5f;
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y, -maxVelY, maxVelY);
            }
            else // endlag
            {
                NPC.velocity.X *= 0.9f;
                NPC.rotation = NPC.rotation.AngleTowards(0f, 0.3f) * NPC.rotation.ToRotationVector2().Length();
                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(player.Center).X.NonZeroSign();
                ShellInterpolate = MathHelper.Lerp(1, 0, Timer / endlag);

                NPC.noTileCollide = false;
                NPC.noGravity = false;

                if (Timer > endlag)
                {
                    NPC.velocity *= 0;
                    ShellInterpolate = 0;
                    StateReset(false, true);
                    return;
                }
            }
            NPC.rotation += NPC.velocity.X / 75f;
            Timer++;
        }
        public void Summon()
        {
            // up in the air, twirl, summon two snow elementals, down, continue
            Timer++;

            int duration = 140;
            float floatup = duration / 2;
            float spinStart = duration / 4;
            float spinEnd = 3 * duration / 4;

            if (Timer < floatup)
            {
                float ac = MathHelper.Lerp(1f, 0f, Timer / floatup);
                NPC.velocity.X *= 0.9f;
                NPC.velocity.Y -= ac;
                NPC.velocity.Y *= 0.9f;

                ShellInterpolate = (float)Timer * 2f / floatup;
                ShellInterpolate = MathHelper.Clamp(ShellInterpolate, 0, 1);
            }
            if (Timer >= spinEnd)
            {
                ShellInterpolate = MathHelper.Lerp(1, 0, (Timer - spinEnd) / (duration - spinEnd));
                ShellInterpolate = MathHelper.Clamp(ShellInterpolate, 0, 1);
            }
            int rotationStart = duration / 8;
            if (Timer >= rotationStart)
            {
                float rotprogress = (Timer - rotationStart) / (spinEnd - rotationStart);
                float rotation = MathHelper.SmoothStep(0f, MathF.Tau, rotprogress);
                NPC.rotation = NPC.direction * rotation;
            }
            if (Timer >= spinStart)
            {
                int spinHalf = (int)(spinStart + (spinEnd - spinStart) / 2);

                int off = 5;
                if ((Timer == spinHalf - off || Timer == spinHalf + off) && NPC.CountNPCS(ModContent.NPCType<SnowElemental>()) < 4)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int dirX = Timer < spinHalf ? -1 : 1;
                        dirX *= NPC.direction;
                        Vector2 vel = dirX * Vector2.UnitX * 2;
                        var pos = player.Center + Vector2.UnitX * (150 * dirX + Main.rand.NextFloat(-50, 50));
                        pos = FargoSoulsUtil.FindGround(pos) - Vector2.UnitY * 8;
                        FargoSoulsUtil.NewNPCEasy(NPC.GetSource_FromThis(), pos, ModContent.NPCType<SnowElemental>(), velocity: vel);
                    }
                }
            }

            if (Timer > spinStart && Timer < spinEnd)
            {
                SummonSnow();
            }

            if (Timer >= duration)
            {
                StateReset(false, true);
                ShellInterpolate = 0;

                SpawnTimer = 60 * 4;

                return;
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
        public static int AnimationSpeed => 6;
        public int Frame;
        public override void FindFrame(int frameHeight)
        {
            int frameWidth = 172;


            int frameCount = Animation switch
            {
                1 => 11, // crawl
                2 => Main.npcFrameCount[Type], // curl
                3 => Main.npcFrameCount[Type], // uncurl
                _ => 1 // idle
            };
            int animSpeed = AnimationSpeed;

            int offX = Animation == 3 ? 2 : Animation;
            NPC.frame.X = (int)(offX * frameWidth);

            if (Animation == 0)
            {
                NPC.frame.X = 0;
                NPC.frameCounter = 0;
            }

            if (Animation == 1) // crawl
            {
                
            }

            if (Animation == 2 || Animation == 3) // curl and uncurl
            {
                if (Animation == 2 && Frame >= frameCount / 2) // don't proceed to uncurl too early
                    NPC.frameCounter = 0;

                if (Animation == 3 && Frame < frameCount / 2) // if still in curl, go to uncurl
                    Frame = frameCount / 2;

                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
            }

            if (++NPC.frameCounter > animSpeed)
            {
                Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame >= frameCount)
                Frame = 0;

            NPC.spriteDirection = NPC.direction;
            NPC.frame.Y = frameHeight * Frame;
            NPC.frame.Width = frameWidth;
            NPC.frame.Height = frameHeight;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D bodyTexture = TextureAssets.Npc[Type].Value;
            Vector2 drawPos = NPC.Center - screenPos + Vector2.UnitY * NPC.gfxOffY;
            if (NPC.IsABestiaryIconDummy) drawPos.X += 35;
            Vector2 origin = NPC.frame.Size() / 2;
            origin.X -= NPC.direction * 28;
            SpriteEffects flip = NPC.direction != -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            var gutFrame = NPC.frame;
            //gutFrame.Y -= 8;
            var shellFrame = NPC.frame;
            //shellFrame.X += 0;

            float shellLerp = ShellInterpolate;
            float shellUnlerp = 1f - ShellInterpolate;
            float bodyOp = NPC.Opacity * 1f;
            float organ1Op = NPC.Opacity * 0.4f * shellUnlerp;
            float organ2Op = NPC.Opacity * 1f * shellUnlerp;
            float shellOp = NPC.Opacity * (0.65f + 0.35f * shellLerp);

            void DrawParts(Vector2 pos, Color clr, float rot)
            {
                spriteBatch.Draw(bodyTexture, pos, NPC.frame, NPC.GetAlpha(clr) * bodyOp, rot, origin, NPC.scale, flip, 0f);

                spriteBatch.Draw(Organs1.Value, pos, gutFrame, NPC.GetAlpha(clr) * organ1Op, rot, origin, NPC.scale, flip, 0f);

                spriteBatch.Draw(Organs2.Value, pos, gutFrame, NPC.GetAlpha(clr) * organ2Op, rot, origin, NPC.scale, flip, 0f);

                spriteBatch.Draw(Shell.Value, pos, shellFrame, NPC.GetAlpha(clr) * shellOp, rot, origin, NPC.scale, flip, 0f);
            }



            if (!NPC.IsABestiaryIconDummy && Spawned)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Color color27 = drawColor * 0.4f;
                    color27 *= (float)(NPCID.Sets.TrailCacheLength[Type] - i) / NPCID.Sets.TrailCacheLength[Type];
                    Vector2 oldPos = NPC.oldPos[i];
                    float oldRot = NPC.oldRot[i];
                    Vector2 oldDrawPos = oldPos + NPC.Size / 2 - screenPos + Vector2.UnitY * NPC.gfxOffY;
                    //GameShaders.Misc["LCWingShader"].UseColor(Color.LightBlue).UseSecondaryColor(Color.Black);
                    // GameShaders.Misc["LCWingShader"].Apply(oldGlow);
                    DrawParts(oldDrawPos, color27, oldRot);
                }
            }


            DrawParts(drawPos, drawColor, NPC.rotation);

            return false;
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.downedEscarghost, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            /* TODO: add gore
            if (NPC.life <= 0)
            {
                for (int i = 1; i <= 5; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height / 2));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TyrantlionGore{i}").Type, NPC.scale);
                }
            }
            */
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EscarghostMask>(), 7));

            npcLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 10));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FreezingLungs>()));
            npcLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<OmmatophoreStaff>(), ModContent.ItemType<OrganPile>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<EscarghostRelic>()));

        }

        #endregion

        #region Help Methods
        void StateReset(bool randomizeState = true, bool toNeutral = false)
        {
            HitPlayer = false;
            NPC.TargetClosest(false);

            if (toNeutral)
            {
                State = (int)States.Neutral;
            }
            else if (randomizeState)
            {
                RandomizeState();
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

                if (SpawnTimer <= 60 * 20)
                {
                    attacks.Remove((int)States.Summon);
                }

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
        void Movement(Vector2 target, float maxSpeed = 35f, float speedMultiplier = 1f)
        {
            float accel = 0.4f * speedMultiplier;
            float decel = 0.7f * speedMultiplier;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed * speedMultiplier);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, target, NPC.velocity, accel - resistance, decel + resistance);
        }
        public void SlamSnow()
        {
            for (int i = 0; i < 2; i++)
            {
                Vector2 pos = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 60, 0.3f, 1f).Spawn();
            }
            
        }
        public void SummonSnow()
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 pos = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                Vector2 vel = Main.rand.NextVector2Circular(10, 10);
                new SmokeCloudParticle(pos, vel, Color.LightSkyBlue, 60, 0.3f, 1f).Spawn();
            }
        }
        public void SlamHitbox()
        {
            Vector2 pos = NPC.Bottom - Vector2.UnitY * 16;
            if (FargoSoulsUtil.HostCheck)
                Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<EscarghostSlam>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 3f, Main.myPlayer);

            if (!Main.dedServ)
            {
                int minDistance = 700;
                float rumble = 3f;
                float dist = NPC.Distance(Main.LocalPlayer.Center);
                if (dist > minDistance)
                {
                    rumble = MathHelper.Lerp(rumble, 0f, (dist - minDistance) / minDistance * 3);
                }
                CameraSystem.StartUniversalScreenshake(rumble, 5);
            }
        }
        private static bool Grounded(NPC npc) => npc.velocity.Y == 0 || NPCInAnyTiles(npc);
        private static bool NPCInAnyTiles(NPC npc)
        {
            //WHERE'S TJHE FKC IJNGI METHOD FOR HTIS? ITS NOT COLLISION.SOLKIDCOLLIOSOM ITS NOPT COLLISON.SOLDITILES I HATE 1.4 IHATE TMODLAOREI I HATE THIS FUSPTID FUCKIGN GNAME SOFU KIGN MCUCH FUCK FUCK FUCK
            bool isInTilesIncludingPlatforms = false;
            for (int x = 0; x < npc.width; x += 16)
            {
                for (float y = npc.height / 2; y < npc.height + 16; y += 16)
                {
                    Tile tile = Framing.GetTileSafely((int)(npc.position.X + x) / 16, (int)(npc.position.Y + y) / 16);
                    if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
                    {
                        isInTilesIncludingPlatforms = true;
                        break;
                    }
                }
            }

            return isInTilesIncludingPlatforms;
        }
        #endregion
    }
}