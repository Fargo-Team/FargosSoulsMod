using FargowiltasSouls.Assets.Sounds;

using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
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
    public class SquirrelSquire : ModNPC
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.NPCs.SquirrelSquire.KEY;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }
        public override void SetDefaults()
        {
            NPC.damage = 15;

            NPC.width = 22;
            NPC.height = 30;

            NPC.value = Item.buyPrice(copper: 50);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 1f;
            NPC.lifeMax = 36;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            
            NPC.npcSlots = 1;
            NPC.hide = true;

            Banner = Type;
            BannerItem = ModContent.ItemType<SquirrelSquireBanner>();
            SpawnModBiomes = [ModContent.GetInstance<SquirrelWorkshopBiome>().Type];
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.SquirrelSquire")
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
                rate = 0.34f;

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
        public int BurrowTimer = 0;
        public int Animation;
        public int CannotReachTimer = 0;
        public bool SpawnBurrow = true;
        public int StuckTimer = 0;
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
            if (State != 1)
                return false;
            if (Math.Abs(NPC.velocity.X) < 5)
                return false;
            return base.CanHitPlayer(target, ref cooldownSlot);
        }
        public static bool ChargeCanReach(Vector2 dest, Vector2 origin)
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
                if (p.Y < oldP.Y - 1)
                    return false;
                if (i == Math.Abs(dif) - 1)
                {
                    var destP = dest.ToTileCoordinates();
                    FargoSoulsUtil.FindGround(destP, true);
                    if (destP.Y < p.Y - 1)
                        return false;
                }
            }
            return true;
        }
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            BurrowTimer++;
            int burrowMax = 60 * 6;
            int telegraphTime = 30;
            switch (State)
            {
                case 0: // if in position, attack, otherwise burrow
                    {
                        NPC.knockBackResist = 1f;
                        Timer--;
                        if (NPC.velocity.X == 0)
                            Animation = 0;
                        else
                            Animation = 1;
                        float jumpHeight = 8f;

                        // trigger attack
                        if (NPC.HasPlayerTarget)
                        {
                            Player target = Main.player[NPC.target];
                            if ((NPC.velocity.Y == 0 || Collision.SolidCollision(NPC.BottomLeft, NPC.width, 4)) && Math.Abs(NPC.Center.X - target.Center.X) < 350 && Math.Abs(NPC.Center.Y - target.Center.Y) < 150 && ChargeCanReach(Main.player[NPC.target].Center, NPC.Center))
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
                                if (Math.Abs(NPC.Center.X - target.Center.X) < 200)
                                {
                                    NPC.velocity.X *= 0f;
                                    jumpHeight = 0f;
                                }
                            }

                            if (SquirrelWorkshopBiome.NotTooManyNearbySquirrels(target) && (SpawnBurrow || Timer < 0))
                            {
                                CannotReachTimer++;
                                if ((SpawnBurrow || CannotReachTimer > 60 * 3 && Main.rand.NextBool(30)))
                                {
                                    State = SpawnBurrow ? 3 : Main.rand.NextBool() ? 2 : 3;
                                    SpawnBurrow = false;
                                    Timer = 0;
                                    NPC.netUpdate = true;
                                    NPC.velocity.X *= 0;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(target.Center).X.NonZeroSign();
                                    CannotReachTimer = 0;
                                }
                            }
                        }
                        FargoSoulsUtil.FighterAI(NPC, 2f, jumpHeight, 0.2f, runAwayDuringDay: false);
                    }
                    return false;
                case 1: // attack state: charge straight forward
                    {
                        NPC.knockBackResist = 0f;
                        Timer++;

                        
                        int chargeTime = 90;
                        int breakTime = 35;

                        if (Timer < telegraphTime)
                        {
                            Animation = 2;
                            NPC.velocity *= 0.8f;

                            if (Frame == 0 && NPC.frameCounter == 3)
                            {   
                                if (FargoSoulsUtil.HostCheck)
                                    SoundEngine.PlaySound(FargosSoundRegistry.SquirrelCharge, NPC.Center);

                                NPC.velocity.X -= 6 * NPC.direction;
                                NPC.velocity.Y -= 6;
                            }

                            if (NPC.HasPlayerTarget)
                            {
                                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(Main.player[NPC.target].Center).X.NonZeroSign();
                            }
                        }
                        else if (Timer < telegraphTime + chargeTime)
                        {
                            Animation = 3;
                            NPC.Opacity = 1;
                            NPC.velocity.X += 0.2f * NPC.direction;
                            int cap = 9;
                            if (Math.Abs(NPC.velocity.X) > cap)
                                NPC.velocity.X = cap * NPC.direction;

                            if (Math.Abs(NPC.velocity.X) > 5 && Main.rand.NextBool(5))
                            {
                                SparkParticleEmitter.SpawnSpark(new()
                                {
                                    SpawnPosition = Main.rand.NextVector2FromRectangle(NPC.Hitbox),
                                    Velocity = -NPC.velocity,
                                    DrawColor = Color.WhiteSmoke,
                                    Scale = new Vector2(0.25f),
                                    Lifetime = 10,
                                });
                            }
                            // jump/collision checks

                            Point tile = (NPC.Bottom + Vector2.UnitY * 8).ToTileCoordinates();
                            Point nextTile = new(tile.X + NPC.direction, tile.Y);
                            Point upTile = new(nextTile.X, nextTile.Y - 2);

                            bool solid(Point po)
                            {
                                Tile tile = Main.tile[po];
                                return WorldGen.SolidTile(po) || tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]);
                            }

                            bool stuck = NPC.collideX;

                            if (stuck)
                            {
                                StuckTimer++;
                                if (StuckTimer >= 3)
                                {
                                    Timer = telegraphTime + chargeTime - 1;
                                    NPC.velocity.X -= NPC.direction * 6f;
                                    NPC.velocity.Y -= 3f;
                                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                                }
                            }
                            else
                                StuckTimer = 0;
                            if (NPC.velocity.Y == 0)
                            {
                                Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
                            }
                        }
                        else
                        {
                            NPC.knockBackResist = 1f;
                            StuckTimer = 0;
                            Animation = 4;
                            NPC.velocity.X *= 0.9f;
                            if (Timer % 4 == 0 && NPC.velocity.Y == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item55 with { Volume = 0.75f, Pitch = 0.2f }, NPC.Center);
                                CloudParticle.Spawn(NPC.Bottom - Vector2.UnitX * NPC.direction * 10, -Vector2.UnitY * Main.rand.NextFloat(0.6f, 1f) - Vector2.UnitX * NPC.direction * Main.rand.NextFloat(0.6f, 1f), Color.WhiteSmoke * 1f, 30, Vector2.One * 0.25f, 0.25f);
                            }
                            if (Timer > telegraphTime + chargeTime + breakTime)
                            {
                                Timer = 80;
                                State = 0;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
                                NPC.velocity.X *= 0;
                                return false;
                            }
                        }
                    }
                    return false;
                case 2: // burrow reposition
                    {
                        if (NPC.velocity.Y != 0 && Timer < 1)
                            return false;
                        NPC.velocity.X *= 0.7f;
                        NPC.knockBackResist = 0f;
                        NPC.dontTakeDamage = true;
                        float burrowTime = 4 * 12;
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

                        if (Timer < burrowTime)
                        {
                            Animation = 5;
                            //NPC.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                        }
                        else if (Timer == burrowTime)
                        {
                            if (NPC.HasPlayerTarget && NPC.Distance(Main.player[NPC.target].Center) < 16 * 1000)
                            {
                                Vector2 oldPos = NPC.Center;
                                for (int i = 0; i < 60; i++)
                                {
                                    NPC.Bottom = FargoSoulsUtil.FindGround(Main.player[NPC.target].Center + Vector2.UnitX * Main.rand.Next(100, 350) * (Main.rand.NextBool() ? 1 : -1), true) - Vector2.UnitY * 8;

                                    if (i < 30 && !SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[NPC.Center.ToTileCoordinates()].WallType))
                                        continue;

                                    if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height) && Chipmunk.CanReach(Main.player[NPC.target].Center, NPC.Center, 6))
                                        break;
                                }
                                NPC.direction = NPC.spriteDirection = NPC.DirectionTo(Main.player[NPC.target].Center).X.NonZeroSign();
                                NPC.netUpdate = true;
                                Vector2 newPos = NPC.Center;
                                if (newPos.DistanceSQ(oldPos) > 2000 * 2000)
                                {
                                    NPC.active = false;
                                    break;
                                }
                                
                            }
                        }
                        else if (Timer < burrowTime + unburrowTime * 0.7f)
                        {
                            Smoke();
                            if (Timer % 4 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f, Volume = 0.4f }, NPC.Center);
                            }
                            NPC.direction = NPC.spriteDirection = NPC.DirectionTo(Main.player[NPC.target].Center).X.NonZeroSign();
                        }
                        else
                        {
                            Animation = 6;
                            if (Frame >= 9 && NPC.frameCounter > 3)
                            {
                                NPC.Opacity = 1;
                                Animation = 0;
                                Timer = 0;
                                State = 0;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
                            }
                        }

                    }
                    return false;
                case 3: // burrow reposition, wall
                    {
                        if (NPC.velocity.Y != 0 && Timer < 1)
                            return false;
                        NPC.velocity.X *= 0.7f;
                        NPC.knockBackResist = 0f;
                        NPC.dontTakeDamage = true;
                        float burrowTime = 4 * 12;
                        float unburrowTime = 140;

                        Timer++;

                        void Smoke(int dir)
                        {
                            int amt = 6;
                            Vector2 position = Vector2.Lerp(NPC.Center, NPC.Top, 0.5f);
                            int width = NPC.width / 2;
                            for (int i = 0; i < amt; i++)
                            {
                                Vector2 bottomleft = position - Vector2.UnitY * width / 2f;
                                Vector2 pos = bottomleft + Vector2.UnitY * Main.rand.NextFloat(width);

                                Vector2 vel = Vector2.UnitX * dir * Main.rand.NextFloat(0.2f, 3);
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

                        if (Timer < burrowTime)
                        {
                            Animation = 5;
                            //NPC.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                        }
                        else if (Timer == burrowTime)
                        {
                            if (NPC.HasPlayerTarget)
                            {
                                int baseDir = Main.rand.NextBool() ? 1 : -1;

                                Vector2 oldPos = NPC.Center;
                                for (int i = 0; i < 120; i++)
                                {
                                    int dir = baseDir * (i % 2 == 0 ? 1 : -1);
                                    Point p = (Main.player[NPC.target].Center + Vector2.UnitY * Main.rand.NextFloat(-16 * 8, 0)).ToTileCoordinates();
                                    p = FargoSoulsUtil.FindGroundHorizontal(p, dir, false);

                                    if (i < 60 && !SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[p.X, p.Y - 1].WallType))
                                        continue;
                                    
                                    NPC.Center = p.ToWorldCoordinates();
                                    NPC.position.X -= dir * 10;
                                    NPC.position.Y += 8;

                                    if (dir == NPC.DirectionTo(Main.player[NPC.target].Center).X.NonZeroSign())
                                        continue;
                                        
                                    if (!Collision.SolidCollision(new(NPC.Top.X, NPC.Top.Y + 8), 0, NPC.height - 8) && Math.Abs(NPC.Center.X - Main.player[NPC.target].Center.X) < 16 * 20)
                                    {
                                        NPC.direction = NPC.spriteDirection = -dir;
                                        break;
                                    }
                                        
                                    if (i >= 29)
                                    {
                                        State = 2;
                                        Timer -= 1;
                                    }
                                }
                                NPC.netUpdate = true;
                                Vector2 newPos = NPC.Center;
                                if (newPos.DistanceSQ(oldPos) > 2000 * 2000)
                                {
                                    NPC.active = false;
                                }

                            }
                        }
                        else if (Timer < burrowTime + unburrowTime * 0.7f)
                        {
                            NPC.Opacity = 0;
                            NPC.noGravity = true;
                            NPC.velocity.Y = 0;
                            Smoke(NPC.direction);
                            if (Timer % 4 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f, Volume = 0.4f }, NPC.Center);
                            }
                            //NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(Main.player[NPC.target].Center).NonZeroSign();
                        }
                        else
                        {
                            NPC.noGravity = false;
                            NPC.Opacity = 0;
                            Timer = telegraphTime;
                            State = 1;
                            NPC.netUpdate = true;
                            Frame = 0;
                            NPC.frameCounter = 0;
                            NPC.velocity.Y = 0;
                            NPC.velocity.X = NPC.direction * 3;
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
            int frameWidth = 60;


            int frameCount = Animation switch
            {
                1 => 8, // walk
                2 => 2, // charge windup
                3 => 6, // charge
                4 => 2, // break
                5 => 12, // burrow
                6 => 10, // unburrow
                _ => 3 // idle | midair | midair charging
            };
            int animSpeed = AnimationSpeed;

            NPC.frame.X = (int)(Animation * frameWidth);

            if (Animation == 0)
            {
                Frame = 0;
                NPC.frameCounter = 0;
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 1;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 2) // charge startup;
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
                animSpeed *= 2;
            }

            if (Animation == 3)
            {
                if (State == 0)
                    animSpeed *= 2;
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 2;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 4) // don't repeat
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
            }

            if (Animation == 5) // don't repeat
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
                animSpeed = 4;
            }

            if (Animation == 6) // don't repeat
            {
                if (Frame >= frameCount - 1 && NPC.frameCounter >= 5) // don't loop
                    NPC.frameCounter = 5;
                animSpeed = 4;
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
            Vector2 pos = NPC.GetDrawPosition() - Vector2.UnitY * 7f;

            if (Animation <= 3)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (Animation == 4)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (Animation == 5)
            {
                pos.X -= NPC.spriteDirection * 10;
            }
            if (Animation == 6)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (NPC.IsABestiaryIconDummy)
                Animation = 1;

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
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
                    int type = ModContent.Find<ModGore>(Mod.Name, "SquirrelSquireGore" + i).Type;
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, NPC.velocity, type, NPC.scale);
                }
            }
        }
    }
}
