using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using FargowiltasSouls.Content.Projectiles.Enemies;
using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.NPCs
{
    public class Chipmunk : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.NPCs.Chipmunk.KEY;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
        }
        public override void SetDefaults()
        {
            NPC.damage = 17;

            NPC.width = 22;
            NPC.height = 30;

            NPC.value = Item.buyPrice(copper: 50);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 1f;
            NPC.lifeMax = 38;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;

            NPC.npcSlots = 1;
            NPC.hide = true;

            Banner = Type;
            BannerItem = ModContent.ItemType<ChipmunkBanner>();
            SpawnModBiomes = [ModContent.GetInstance<SquirrelWorkshopBiome>().Type];
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.Chipmunk")
            });
            base.SetBestiary(database, bestiaryEntry);
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            if (NPC.Opacity < 0.5f)
                return false;
            return base.DrawHealthBar(hbPosition, ref scale, ref position);
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.PlayerInTown)
                return 0;
            if (NPC.CountNPCS(Type) > 2)
                return 0;
            float rate = 0;

            Vector2 spawnPosition = new(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1);
            if (SquirrelWorkshopBiome.InBiome(spawnInfo.Player) || SquirrelWorkshopBiome.NPCInBiome(spawnPosition))
                return 0.34f;

            List<int> walls = [WallID.LivingWoodUnsafe, WallID.LivingWood];
            int playerWall = Main.tile[spawnInfo.PlayerFloorX, spawnInfo.PlayerFloorY - 1].WallType;
            int spawnWall = Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1].WallType;
            if (walls.Contains(playerWall) || walls.Contains(spawnWall))
                rate = 1f;
            return rate;
        }
        public override void DrawBehind(int index)
        {
            if (NPC.hide)
            {
                if (State == 2)
                    Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
                else
                    Main.instance.DrawCacheNPCProjectiles.Add(index);
            }
        }
        public int State;
        public int Timer = 90;
        public int Animation;
        public int CannotReachTimer = 0;
        public bool SpawnBurrow = true;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(State);
            writer.Write(Timer);
            writer.Write(Animation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            State = reader.ReadInt32();
            Timer = reader.ReadInt32();
            Animation = reader.ReadInt32();
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public static bool CanReach(Vector2 dest, Vector2 origin, int maxHeight)
        {
            float dif = (dest.X - origin.X) / 16;
            int dir = dif.NonZeroSign();
            Point originP = origin.ToTileCoordinates();
            Point p = FargoSoulsUtil.FindGround(originP, true);
            for (int i = 0; i < Math.Abs(dif); i++)
            {
                var oldP = p;
                p = new(originP.X + i * dir, originP.Y);
                p = FargoSoulsUtil.FindGround(p, true);
                if (Math.Abs(oldP.Y - p.Y) > maxHeight)
                    return false;
                if (i == Math.Abs(dif) - 1)
                {
                    var destP = dest.ToTileCoordinates();
                    FargoSoulsUtil.FindGround(destP, true);
                    if (Math.Abs(destP.Y - p.Y) > maxHeight)
                        return false;
                }
            }
            return true;
        }
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            switch (State)
            {
                case 0: // fighter ai, when close enough, go to attack state
                    {
                        Timer--;
                        Animation = 1;
                        float jumpHeight = 8f;

                        // trigger attack
                        if (NPC.HasPlayerTarget)
                        {

                            Player target = Main.player[NPC.target];
                            if (NPC.velocity.Y == 0 && Math.Abs(NPC.Center.X - target.Center.X) < 400 && NPC.Distance(target.Center) < 1000 && (Collision.CanHitLine(NPC.Center, 1, 1, target.Center, 1, 1) || Math.Abs(NPC.Center.Y - target.Center.Y) < 100))
                            {
                                
                                if (Timer < 0 && Main.rand.NextBool(4))
                                {
                                    Timer = 0;
                                    State = 1;
                                    NPC.netUpdate = true;
                                    NPC.velocity.X *= 0;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(target.Center).X.NonZeroSign();
                                    CannotReachTimer = 0;
                                }
                                if (Math.Abs(NPC.Center.X - target.Center.X) < 200 && Math.Abs(NPC.Center.Y - target.Center.Y) < 16 * 5)
                                {
                                    Animation = 0;
                                    NPC.velocity.X *= 0.8f;

                                    return false;
                                }
                            }

                            if ((SquirrelWorkshopBiome.NotTooManyNearbySquirrels(target)) && (SpawnBurrow || Timer < 0))
                            {
                                CannotReachTimer++;
                                if ((SpawnBurrow || CannotReachTimer > 60 * 5 && Main.rand.NextBool(60)) && Collision.SolidCollision(NPC.Bottom, 1, 8))
                                {
                                    SpawnBurrow = false;
                                    Timer = 0;
                                    State = 2;
                                    NPC.netUpdate = true;
                                    NPC.velocity.X *= 0;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(target.Center).X.NonZeroSign();
                                    CannotReachTimer = 0;
                                }
                            }
                        }
                        FargoSoulsUtil.FighterAI(NPC, 3f, jumpHeight, 0.2f, runAwayDuringDay: false);
                    }
                    return false;
                case 1: // attack state: throw acorn and then jump away
                    {
                        Timer++;

                        int telegraphTime = 3 * (Main.npcFrameCount[Type] - 1); // throw on second to last frame
                        int animTime = 3 * Main.npcFrameCount[Type];

                        if (Timer < animTime)
                        {
                            NPC.velocity.X *= 0.92f;
                            Animation = 2;
                            NPC.velocity.Y += 1;

                            if (Timer < telegraphTime)
                            {

                            }
                            if (Timer == telegraphTime) // throw
                            {
                                NPC.netUpdate = true;
                                if (NPC.HasPlayerTarget)
                                    SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                                if (FargoSoulsUtil.HostCheck && NPC.HasPlayerTarget)
                                {
                                    Player target = Main.player[NPC.target];
                                    Vector2 targetPos = target.Center;
                                    float variance = 0f + NPC.Distance(target.Center) / 20f;
                                    targetPos.X += Main.rand.NextFloat(-variance, variance);
                                    #region Mortar Tech
                                    Vector2 startPos = new(NPC.Center.X + 4f * NPC.direction, NPC.Center.Y + -4f + NPC.gfxOffY);
                                    float terminalVelocity = 6f;
                                    float yVelocity = -terminalVelocity;
                                    if (targetPos.Y < startPos.Y)
                                    {
                                        yVelocity += (targetPos.Y - startPos.Y) / 48f;
                                    }

                                    float gravity = ChipmunkAcorn.Gravity;
                                    float xDiff = targetPos.X - startPos.X;
                                    float yDiff = targetPos.Y - startPos.Y;
                                    float sqrt = yVelocity * yVelocity + 2 * gravity * yDiff;
                                    if (sqrt < 0)
                                    {
                                        sqrt = 1;
                                    }
                                    float time = (-yVelocity + MathF.Sqrt(sqrt)) / -gravity;
                                    float x = xDiff / time;
                                    int rand = 1;
                                    float factor = 0.1f;
                                    float randX = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                    float randY = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                                    Vector2 velocity = new(-x + randX, yVelocity + randY);
                                    #endregion Mortar Tech
                                    FargoSoulsUtil.NewNPCEasy(NPC.GetSource_FromAI(), startPos, ModContent.NPCType<ChipmunkAcorn>(), velocity: velocity);
                                }
                            }
                        }
                        else
                        {
                            Animation = 0;
                            if (Timer == animTime)
                            {
                                NPC.velocity.Y = -Main.rand.NextFloat(4f, 6f);
                                NPC.velocity.X = -Main.rand.NextFloat(2f, 3.5f) * NPC.spriteDirection;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity.X = -3 * NPC.spriteDirection;
                                if (NPC.velocity.Y == 0)
                                {
                                    Animation = 1;
                                    float timerMult = 1f;
                                    if (NPC.HasPlayerTarget)
                                        timerMult += NPC.Distance(Main.player[NPC.target].Center) / 400f;
                                    Timer = (int)(Main.rand.Next(30, 60) * timerMult);

                                    State = 0;
                                    NPC.netUpdate = true;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                }
                            }
                        }

                    }
                    return false;
                case 2: // burrow reposition
                    {
                        NPC.dontTakeDamage = true;
                        float burrowTime = 10;
                        float unburrowTime = 90;

                        Timer++;

                        void Smoke()
                        {
                            int amt = 6;
                            Vector2 position = NPC.Bottom;

                            float baseY = FargoSoulsUtil.FindGround(position, true).Y;

                            int width = NPC.width;
                            for (int i = 0; i < amt; i++)
                            {
                                Vector2 bottomleft = position - Vector2.UnitX * width / 2f;
                                Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                                pos.Y = FargoSoulsUtil.FindGround(pos, true).Y - 8;

                                if (Math.Abs(pos.Y - baseY) > 16 * 1)
                                    continue;

                                Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(0.2f, 3);
                                vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                                vel *= 0.6f;

                                void SmokeParticle(Vector2 pos, Vector2 vel, Color dustColor, int lifeTime, float scale, float growRate)
                                {
                                    SmokeCloudParticle.EasySpawn(pos, vel, dustColor, lifeTime, 0.75f * scale, 1f * growRate);

                                    if (Main.rand.NextBool(4))
                                        CloudParticle.Spawn(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate);
                                }

                                SmokeParticle(pos, vel, Color.WhiteSmoke * 0.6f, 30, 0.4f, 0.25f);

                            }
                        }

                        if (Timer == 1)
                        {
                            NPC.velocity = -Vector2.UnitY * 2;
                        }
                        if (Timer < burrowTime)
                        {
                            NPC.position = NPC.Center;
                            NPC.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                            NPC.Center = NPC.position;
                        }
                        else if (Timer == burrowTime)
                        {
                            if (NPC.HasPlayerTarget && NPC.Distance(Main.player[NPC.target].Center) < 16*1000)
                            {
                                Vector2 oldPos = NPC.Center;
                                for (int i = 0; i < 120; i++)
                                {
                                    NPC.Bottom = FargoSoulsUtil.FindGround(Main.player[NPC.target].Center + Vector2.UnitX * Main.rand.Next(100, 350) * (Main.rand.NextBool() ? 1 : -1), true) - Vector2.UnitY * 8;

                                    if (i < 60 && !SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[NPC.Top.ToTileCoordinates()].WallType))
                                        continue;

                                    if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height) && CanReach(Main.player[NPC.target].Center, NPC.Center, 6))
                                        break;
                                }
                                Vector2 newPos = NPC.Center;
                                if (newPos.DistanceSQ(oldPos) > 2000 * 2000)
                                {
                                    NPC.active = false;
                                    break;
                                }
                            }
                        }
                        else if (Timer < burrowTime + unburrowTime)
                        {
                            Smoke();

                            if (Timer % 4 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f, Volume = 0.4f }, NPC.Center);
                            }
                        }
                        else
                        {
                            NPC.Opacity += 0.1f;
                            if (NPC.Opacity >= 1)
                            {
                                NPC.Opacity = 1;
                                Animation = 1;
                                Timer = 20;
                                State = 0;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
                            }
                            else
                            {
                                Smoke();
                            }
                        }

                    }
                    return false;
            }

            return base.PreAI();
        }
        public static int AnimationSpeed => 5;
        public int Frame;
        public override void FindFrame(int frameHeight)
        {
            int frameWidth = 40;

            int frameCount = Animation switch
            {
                1 => Main.npcFrameCount[Type], // walk cycle
                2 => Main.npcFrameCount[Type], // throw
                _ => 2 // idle | midair
            };

            float animSpeed = AnimationSpeed;

            NPC.frame.X = (int)(Animation * frameWidth);

            if (Animation == 0)
            {
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 1;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 1)
            {
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 1;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 2) // don't repeat
            {
                animSpeed = 3;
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

        public override bool ModifyCollisionData(Rectangle victimHitbox, ref int immunityCooldownSlot, ref MultipliableFloat damageMultiplier, ref Rectangle npcHitbox)
        {
            return base.ModifyCollisionData(victimHitbox, ref immunityCooldownSlot, ref damageMultiplier, ref npcHitbox);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            var pos = NPC.GetDrawPosition();
            if (NPC.IsABestiaryIconDummy)
                Animation = 1;
            spriteBatch.Draw(texture, pos + new Vector2(0, 0), NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, new Vector2(NPC.scale * NPC.Opacity, NPC.scale), spef, 0);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Planks>(), 1, 1, 2));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
                FargoSoulsGlobalNPC.WorkshopSpawnDecrease += 1f;

            if (Main.dedServ)
                return;

            if (NPC.life <= 0)
            {
                for (int i = 1; i < 4; i++)
                {
                    int type = ModContent.Find<ModGore>(Mod.Name, "ChipmunkGore" + i).Type;
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, NPC.velocity, type, NPC.scale);
                }
            }
        }
        
    }
}
