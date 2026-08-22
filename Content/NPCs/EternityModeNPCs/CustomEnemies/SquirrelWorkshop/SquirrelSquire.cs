using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Enemies;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.SquirrelWorkshop
{
    public class SquirrelSquire : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/SquirrelWorkshop", Name);
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 12;
        }
        public override void SetDefaults()
        {
            NPC.damage = 20;

            NPC.width = 22;
            NPC.height = 34;

            NPC.value = Item.buyPrice(copper: 50);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 1f;
            NPC.lifeMax = 42;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            
            NPC.npcSlots = 1;

            Banner = Type;
            //BannerItem = ModContent.ItemType<WendidogBanner>();
            ItemID.Sets.KillsToBanner[BannerItem] = 50;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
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
            if (spawnInfo.PlayerInTown || !spawnInfo.Player.ZonePurity)
                return 0;
            float rate = 0;
            List<int> walls = [WallID.LivingWoodUnsafe, WallID.LivingWood];
            int playerWall = Main.tile[spawnInfo.PlayerFloorX, spawnInfo.PlayerFloorY - 1].WallType;
            int spawnWall = Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1].WallType;
            if (walls.Contains(playerWall) || walls.Contains(spawnWall))
                rate = 0.6f;

            return rate;
        }
        public override void DrawBehind(int index)
        {
            base.DrawBehind(index);
        }
        public int State;
        public int Timer = 90;
        public int BurrowTimer = 0;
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
            if (State == 2)
                return false;
            return base.CanHitPlayer(target, ref cooldownSlot);
        }
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            BurrowTimer++;
            int burrowMax = 60 * 6;
            switch (State)
            {
                case 0: // if in position, attack, otherwise burrow
                    {
                        Animation = 0;
                        NPC.knockBackResist = 1f;
                        Timer++;
                        if (NPC.HasPlayerTarget && Timer > 20)
                        {
                            var player = Main.player[NPC.target];
                            
                            if (BurrowTimer < burrowMax && Math.Abs(player.Bottom.Y - NPC.Bottom.Y) < 200)
                            {
                                Timer = 0;
                                State = 1;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
                                return false;
                            }
                            BurrowTimer = 0;
                            Timer = 0;
                            State = 2;
                            NPC.netUpdate = true;
                            Frame = 0;
                            NPC.frameCounter = 0;
                            return false;
                        }
                        NPC.TargetClosest();
                    }
                    return false;
                case 1: // attack state: charge straight forward
                    {
                        NPC.knockBackResist = 0f;
                        Timer++;

                        int telegraphTime = 30;
                        int chargeTime = 50;
                        int breakTime = 35;

                        if (Timer < telegraphTime)
                        {
                            // put animation here
                            Animation = 1;
                            NPC.velocity *= 0.8f;

                            if (NPC.HasPlayerTarget)
                            {
                                NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(Main.player[NPC.target].Center).NonZeroSign();
                            }
                        }
                        else if (Timer < telegraphTime + chargeTime)
                        {
                            Animation = 2;
                            NPC.velocity.X += 0.5f * NPC.direction;
                            int cap = 12;
                            if (Math.Abs(NPC.velocity.X) > cap)
                                NPC.velocity.X = cap * NPC.direction;

                            if (Math.Abs(NPC.velocity.X) > 5 && Main.rand.NextBool(5))
                            {
                                new SparkParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), -NPC.velocity, Color.WhiteSmoke, 0.5f, 20).Spawn();
                            }
                            // jump checks
                            if (NPC.velocity.Y == 0)
                            {
                                bool solid(Point po)
                                {
                                    Tile tile = Main.tile[po];
                                    return WorldGen.SolidTile(po) || tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]);
                                }

                                Point tile = (NPC.Bottom + Vector2.UnitY * 8).ToTileCoordinates();
                                Point nextTile = new(tile.X + NPC.direction, tile.Y);
                                if (!Main.tile[nextTile].HasTile || !solid(nextTile))
                                {
                                    NPC.velocity.Y = -5;
                                }

                                Point upTile = new(nextTile.X, nextTile.Y - 1);
                                if (NPC.collideX)
                                {
                                    NPC.velocity.Y = -5;
                                }
                            }

                            
                        }
                        else
                        {
                            Animation = 3;
                            NPC.velocity.X *= 0.9f;
                            if (Timer % 4 == 0 && NPC.velocity.Y == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item55, NPC.Center);
                                new CloudParticle(NPC.Bottom - Vector2.UnitX * NPC.direction * 10, -Vector2.UnitY * Main.rand.NextFloat(0.6f, 1f) - Vector2.UnitX * NPC.direction * Main.rand.NextFloat(0.6f, 1f), Color.WhiteSmoke * 1f, 30, Vector2.One * 0.25f, 0.25f).Spawn();

                            }
                            if (Timer > telegraphTime + chargeTime + breakTime)
                            {
                                Timer = 0;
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
                        float unburrowTime = 4 * 10;

                        Timer++;

                        void Smoke()
                        {
                            int amt = 4;
                            Vector2 position = NPC.Bottom;
                            int width = NPC.width;
                            for (int i = 0; i < amt; i++)
                            {
                                Vector2 bottomleft = position - Vector2.UnitX * width / 2f;
                                Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                                pos.Y = FargoSoulsUtil.FindGround(pos, true).Y - 8;
                                Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(0.2f, 3);
                                vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                                vel *= 0.6f;

                                void SmokeParticle(Vector2 pos, Vector2 vel, Color dustColor, int lifeTime, float scale, float growRate)
                                {
                                    new SmokeCloudParticle(pos, vel, dustColor, lifeTime, 0.75f * scale, 1f * growRate).Spawn();

                                    if (Main.rand.NextBool(4))
                                        new CloudParticle(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate).Spawn();
                                }

                                SmokeParticle(pos, vel, Color.WhiteSmoke * 0.6f, 30, 0.25f, 0.25f);

                            }
                        }

                        if (Timer < burrowTime)
                        {
                            Animation = 4;
                            NPC.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                        }
                        else if (Timer == burrowTime)
                        {
                            if (NPC.HasPlayerTarget)
                            {
                                for (int i = 0; i < 30; i++)
                                {
                                    NPC.Bottom = FargoSoulsUtil.FindGround(Main.player[NPC.target].Center + Vector2.UnitX * Main.rand.Next(-40, 40), true) + Vector2.UnitY * 8;
                                    if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                                        break;
                                }
                                NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(Main.player[NPC.target].Center).NonZeroSign();
                            }
                        }
                        else if (Timer < burrowTime + unburrowTime * 0.7f)
                        {
                            Smoke();
                            NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(Main.player[NPC.target].Center).NonZeroSign();
                        }
                        else
                        {
                            Animation = 5;
                            if (Frame >= 9)
                                NPC.Opacity += 0.2f;
                            if (NPC.Opacity >= 1f)
                            {
                                NPC.Opacity = 1;
                                Animation = 0;
                                Timer = 50;
                                State = 0;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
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
            int frameWidth = 60;


            int frameCount = Animation switch
            {
                1 => 2,
                2 => 6, // charge
                3 => 2, // break
                4 => 12, // burrow
                5 => 10, // unburrow
                _ => 3 // idle | midair | midair charging
            };
            int animSpeed = AnimationSpeed;

            NPC.frame.X = (int)(Animation * frameWidth);

            if (Animation == 0)
            {
                NPC.frameCounter = 0;
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 1;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 1) // charge startup;
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
                animSpeed *= 2;
            }

            if (Animation == 2)
            {
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 2;
                    NPC.frame.X = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 3) // don't repeat
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
            }

            if (Animation == 4) // don't repeat
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
                animSpeed = 4;
            }

            if (Animation == 5) // don't repeat
            {
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
                animSpeed = 4;
            }

            if (++NPC.frameCounter > animSpeed)
            {
                Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame > frameCount - 1)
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
            Vector2 pos = NPC.GetDrawPosition();

            if (Animation <= 2)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (Animation == 3)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (Animation == 4)
            {
                pos.X -= NPC.spriteDirection * 10;
            }
            if (Animation == 5)
            {
                pos.X += NPC.spriteDirection * 10;
            }
            if (NPC.IsABestiaryIconDummy)
            {
                pos = NPC.Center;
                Animation = 2;
            }

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {

        }

        public override void HitEffect(NPC.HitInfo hit)
        {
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
