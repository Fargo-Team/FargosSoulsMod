using Fargowiltas;
using Fargowiltas.Content.NPCs;
 
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class ChibiDevi : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Pets.ChibiDevi.KEY;

        private Vector2 oldMouse;
        private int frameX;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.LightPet[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            frameX = Main.rand.Next(4);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((int)target.X);
            writer.Write((int)target.Y);
            writer.WritePackedVector2(targetSpeed);
            writer.Write(frameX);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            target.X = reader.ReadInt32();
            target.Y = reader.ReadInt32();
            targetSpeed = reader.ReadPackedVector2();
            frameX = reader.ReadInt32();
        }

        private static bool haveDoneInitScramble;
        private static bool usePlayerDiedSpawnText;

        public override void OnSpawn(IEntitySource source)
        {
            if (!haveDoneInitScramble)
            {
                haveDoneInitScramble = true;

                for (int i = 0; i < TalkCounters.Length; i++)
                    TalkCounters[i] = Main.rand.Next(MaxThingsToSay[i]);

                TalkCDs[(int)TalkType.Idle] = MediumCD;
            }

            TryTalkWithCD(usePlayerDiedSpawnText ? TalkType.Respawn : TalkType.Spawn, ShortCD);

            if (Projectile.owner == Main.myPlayer)
                usePlayerDiedSpawnText = false;
        }

        Vector2 target;
        Vector2 targetSpeed;
        int syncTimer;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead || player.ghost)
            {
                modPlayer.ChibiDevi = false;
            }
            if (modPlayer.ChibiDevi)
            {
                Projectile.timeLeft = 2;
            }

            DelegateMethods.v3_1 = new Vector3(1f, 0.5f, 0.9f);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * 6f, 20f, DelegateMethods.CastLightOpen);
            Utils.PlotTileLine(Projectile.Left, Projectile.Right, 20f, DelegateMethods.CastLightOpen);

            if (player.whoAmI == Main.myPlayer)
            {
                Vector2 oldTarget = target;
                target = Main.MouseWorld;
                if (oldTarget != Vector2.Zero)
                    targetSpeed = target - oldTarget;

                if (++syncTimer > 20)
                {
                    syncTimer = 0;
                    Projectile.netUpdate = true;
                }
            }

            Vector2 effectiveTarget = target + targetSpeed;

            bool asleep = Projectile.ai[0] == 1;
            if (asleep)
            {
                Projectile.tileCollide = true;
                Projectile.ignoreWater = false;

                Projectile.frameCounter = 0;
                Projectile.frame = Projectile.velocity.Y == 0 ? 5 : 4;

                Projectile.velocity.X *= 0.95f;
                Projectile.velocity.Y += 0.3f;

                if (Projectile.owner == Main.myPlayer && Projectile.Distance(effectiveTarget) > 180)
                {
                    Projectile.ai[0] = 0;
                    Projectile.netUpdate = true;

                    TryTalkWithCD(TalkType.Wake, ShortCD);
                }
            }
            else
            {
                Projectile.tileCollide = false;
                Projectile.ignoreWater = true;

                Projectile.direction = Projectile.Center.X < effectiveTarget.X ? 1 : -1;

                float distance = 2500;
                float possibleDist = Main.player[Projectile.owner].Distance(effectiveTarget) / 2 + 100;
                if (distance < possibleDist)
                    distance = possibleDist;
                if (Projectile.Distance(Main.player[Projectile.owner].Center) > distance && Projectile.Distance(target) > distance)
                {
                    Projectile.Center = player.Center;
                    Projectile.velocity = Vector2.Zero;
                }

                if (Projectile.Distance(effectiveTarget) > 30)
                {
                    float ratio = Math.Min(Projectile.Distance(effectiveTarget) / 1200f, 1f);
                    float accel = MathHelper.Lerp(0.1f, 0.8f, ratio);
                    Movement(effectiveTarget, accel, 16f + Main.player[Projectile.owner].velocity.Length() / 2f);
                }

                //if (oldMouse == effectiveTarget)
                //{
                //    Projectile.ai[1]++;
                //    if (Projectile.ai[1] > 600)
                //    {
                //        bool okToRest = !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);

                //        if (okToRest)
                //        {
                //            okToRest = false;

                //            Vector2 targetPos = new(Projectile.Center.X, Projectile.position.Y + Projectile.height);
                //            for (int i = 0; i < 10; i++) //collision check below self
                //            {
                //                targetPos.Y += 16;
                //                Tile tile = Framing.GetTileSafely(targetPos); //if solid, ok
                //                if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType])
                //                {
                //                    okToRest = true;
                //                    break;
                //                }
                //            }
                //        }

                //        if (okToRest) //not in solid tiles, but found tiles within a short distance below
                //        {
                //            Projectile.ai[0] = 1;
                //            Projectile.ai[1] = 0;

                //            TryTalkWithCD(TalkType.Sleep, ShortCD);

                //            Projectile.netUpdate = true;
                //        }
                //        else //try again in a bit
                //        {
                //            Projectile.ai[1] = 540;
                //        }
                //    }
                //}
                //else
                //{
                //    Projectile.ai[1] = 0;
                //    oldMouse = target;
                //}

                if (++Projectile.frameCounter > 8)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = 0;
                }
            }

            Projectile.spriteDirection = Projectile.direction;


            bool bossAlive = FargoUtils.AnyBossAlive();
            //only do idle talk when awake, not a boss fight, and not in danger
            if (TalkCDs[(int)TalkType.Idle] < 60 && (bossAlive || asleep || player.statLife < player.statLifeMax2 / 2))
                TalkCDs[(int)TalkType.Idle] = Math.Max(TalkCDs[(int)TalkType.Idle], FargoSoulsUtil.SecondsToFrames(12));

            if (bossAlive)
            {
                TryTalkWithCD(TalkType.BossSpawn, ShortCD);

                if (Main.npc[FargoGlobalNPC.Boss].life < Main.npc[FargoGlobalNPC.Boss].lifeMax / 4)
                    TryTalkWithCD(TalkType.BossAlmostDead, MediumCD);
            }
            else
            {
                TryTalkWithCD(TalkType.Idle, LongCD);

                //wont cheer in boss fight unless over 30 seconds
                const int timeRequirement = 30 * 60;
                TalkCDs[(int)TalkType.BossAlmostDead] = Math.Max(TalkCDs[(int)TalkType.BossAlmostDead], timeRequirement);
                TalkCDs[(int)TalkType.KillBoss] = Math.Max(TalkCDs[(int)TalkType.KillBoss], timeRequirement);
            }

            if (universalTalkCD > 0)
                universalTalkCD--;

            if (Projectile.owner == Main.myPlayer)
            {
                for (int i = 0; i < TalkCDs.Length; i++)
                {
                    //dont run these timer during a boss fight
                    if (bossAlive && (i == (int)TalkType.Idle || i == (int)TalkType.BossSpawn))
                        continue;

                    if (TalkCDs[i] > 0)
                        TalkCDs[i]--;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || player.ghost)
            {
                TryTalkWithCD(TalkType.PlayerDeath, MediumCD);
                if (Projectile.owner == Main.myPlayer)
                    usePlayerDiedSpawnText = true;
            }
            else
            {
                TryTalkWithCD(TalkType.ProjDeath, ShortCD);
            }
        }

        #region

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

        private void Movement(Vector2 targetPos, float speedModifier, float cap = 12f)
        {
            if (Projectile.Center.X < targetPos.X)
            {
                Projectile.velocity.X += speedModifier;
                if (Projectile.velocity.X < 0)
                    Projectile.velocity.X *= 0.95f;
            }
            else
            {
                Projectile.velocity.X -= speedModifier;
                if (Projectile.velocity.X > 0)
                    Projectile.velocity.X *= 0.95f;
            }
            if (Projectile.Center.Y < targetPos.Y)
            {
                Projectile.velocity.Y += speedModifier;
                if (Projectile.velocity.Y < 0)
                    Projectile.velocity.Y *= 0.95f;
            }
            else
            {
                Projectile.velocity.Y -= speedModifier;
                if (Projectile.velocity.Y > 0)
                    Projectile.velocity.Y *= 0.95f;
            }
            if (Math.Abs(Projectile.velocity.X) > cap)
                Projectile.velocity.X = cap * Math.Sign(Projectile.velocity.X);
            if (Math.Abs(Projectile.velocity.Y) > cap)
                Projectile.velocity.Y = cap * Math.Sign(Projectile.velocity.Y);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var texture = TextureAssets.Projectile[Type].Value;
            var frame = texture.Frame(4, 3, frameX, Projectile.frame);
            Vector2 origin = frame.Size() * 0.5f;

            bool flip = Projectile.direction > 0;
            var effects = SpriteEffects.None;

            if (flip)
            {
                int centerXOffset = frameX switch
                {
                    0 => 6,
                    1 => 6,
                    2 => 16,
                    3 => 8,
                    _ => 0
                };

                origin.X += centerXOffset;
                effects = SpriteEffects.FlipHorizontally;
            }

            Vector2 position = Projectile.Center + Vector2.UnitY * Projectile.gfxOffY;
            Color color = Projectile.GetAlpha(lightColor);

            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = length - 1; i > 0; i--)
            {
                Color trailColor = new Color(255, 51, 153, 50) * 0.65f * ((length - i) / (float)length);
                Vector2 trailPosition = Projectile.oldPos[i] + Projectile.Size * 0.5f;

                Main.EntitySpriteDraw(texture, trailPosition - Main.screenPosition, frame, trailColor, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, position - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);

            return false;
        }

        #endregion

        public override void Unload()
        {
            TalkCounters = null;
            TalkCDs = null;
        }

        public static int[] TalkCounters = new int[(int)TalkType.Count];
        public static int[] TalkCDs = new int[(int)TalkType.Count];

        int universalTalkCD = 30;

        public enum TalkType
        {
            Spawn,
            Respawn,
            Idle,
            Sleep,
            Wake,
            ProjDeath,
            PlayerDeath,
            BossAlmostDead,
            KillBoss,
            BossSpawn,

            Count
        };
        private static int[] MaxThingsToSay => [
            7, //Spawn
            7, //Respawn
            12, //Idle
            5, //Sleep
            5, //Wake
            4, //ProjDeath
            7, //PlayerDeath
            6, //BossAlmostDead
            7, //KillBoss
            8, //BossSpawn
            1 //Count
        ];

        public static int ShortCD => 600;
        public static int MediumCD => Main.rand.Next(3600, 7200);
        public static int LongCD => MediumCD * 2;

        public void TryTalkWithCD(TalkType talkType, int CD)
        {
            int talkInt = (int)talkType;

            if (TalkCDs[talkInt] > 0 || universalTalkCD > 0)
                return;

            if (Projectile.Distance(Main.player[Projectile.owner].Center) > 16 * 22)
                return;

            TalkCounters[talkInt] = (TalkCounters[talkInt] + 1) % MaxThingsToSay[talkInt];
            TalkCDs[talkInt] = CD;
            universalTalkCD = 0;

            if (Projectile.owner == Main.myPlayer && ModContent.GetInstance<SoulConfig>().DeviChatter)
            {
                if (!Main.player[Projectile.owner].dead && !Main.player[Projectile.owner].ghost)
                    EmoteBubble.MakeLocalPlayerEmote(EmoteID.EmotionLove);
                SoundEngine.PlaySound(SoundID.LucyTheAxeTalk, Projectile.Center);

                string key = Enum.GetName(talkType);
                int actualSay = TalkCounters[talkInt] + 1;
                string text = Language.GetTextValue($"Mods.FargowiltasSouls.Items.ChibiHat.DeviChatter.{key}{actualSay}");

                Vector2 pos = Vector2.Lerp(target, Projectile.Center, 0.5f);
                pos = Vector2.Lerp(pos, Main.player[Projectile.owner].Center, 0.5f);

                PopupText.NewText(new AdvancedPopupRequest()
                {
                    Text = text,
                    DurationInFrames = 420,
                    Velocity = 7 * -Vector2.UnitY,
                    Color = Color.HotPink * 1.15f
                }, pos);

                //FargoSoulsUtil.HeartDust(
                //    Projectile.Center, 
                //    addedVel: 0.5f * new Vector2(7 * Projectile.direction, -7),
                //    spreadModifier: 0.5f,
                //    scaleModifier: 0.5f
                //);
            }
        }
    }

    public class DeviTalkGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (npc.boss && Main.LocalPlayer.FargoSouls().ChibiDevi)
            {
                Projectile p = Main.projectile.FirstOrDefault(p => p.active && p.owner == Main.myPlayer && p.type == ModContent.ProjectileType<ChibiDevi>());
                if (p != null && p.ModProjectile is ChibiDevi devi)
                    devi.TryTalkWithCD(ChibiDevi.TalkType.KillBoss, ChibiDevi.MediumCD);
            }
        }
    }
}