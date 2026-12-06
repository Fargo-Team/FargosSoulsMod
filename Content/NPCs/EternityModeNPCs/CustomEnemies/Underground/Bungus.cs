 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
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
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Underground
{
    public class Bungus : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => true;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 5;
        }
        public override void SetDefaults()
        {
            NPC.damage = 20;
            NPC.lifeMax = 70;

            NPC.width = 36;
            NPC.height = 36;

            NPC.value = Item.buyPrice(copper: 90);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 1f;
            NPC.HitSound = SoundID.Item150 with { Pitch = 1f};
            NPC.DeathSound = SoundID.NPCHit51 with { Pitch = -0.33f}; //the return of sunskater

            NPC.npcSlots = 1;

            Banner = Type;
            BannerItem = ModContent.ItemType<BungusBanner>();
            ItemID.Sets.KillsToBanner[BannerItem] = 50;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.Bungus")
            });
            base.SetBestiary(database, bestiaryEntry);
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            int[] acceptableTiles = [TileID.MushroomGrass, TileID.MushroomBlock, ModContent.TileType<BounshroomTile>()];
            if (spawnInfo.PlayerInTown || !acceptableTiles.Contains(spawnInfo.SpawnTileType))
                return 0;
            float rate = 0;
            if ((spawnInfo.Player.ZoneDirtLayerHeight || spawnInfo.Player.ZoneRockLayerHeight) && spawnInfo.Player.ZoneGlowshroom)
            {
                rate = 0.17f;
            }
            return rate;
        }
        public override void DrawBehind(int index)
        {
            base.DrawBehind(index);
        }
        public int State;
        public int Timer = 90;
        public int Animation;

        public int StuckTimer;
        public Vector2 BounceDirection;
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
        public static int TransitionTime => 30;
        public static int StuckTime => 20;
        public override bool PreAI()
        {
            Lighting.AddLight(NPC.Center, TorchID.Purple);
            switch (State)
            {
                case 0: // basic walk
                    {
                        NPC.rotation = 0;
                        NPC.knockBackResist = 0.2f;
                        Animation = 0;

                        float jumpHeight = 8f;

                        // trigger attack
                        if (NPC.HasPlayerTarget)
                        {
                            Player target = Main.player[NPC.target];
                            if (NPC.DistanceSQ(target.Center) < 800 * 800 && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, Main.player[NPC.target].Center, 1, 1))
                            {
                                if (Timer < 0 && Main.rand.NextBool(12))
                                {
                                    
                                    Timer = 0;
                                    State = 1;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    NPC.netUpdate = true;
                                    NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(target.Center).NonZeroSign();
                                }
                            }
                        }

                        if (Frame == 4 && NPC.frameCounter > 3 && NPC.velocity.Y == 0)
                        {
                            NPC.velocity.Y = -jumpHeight;
                            NPC.velocity.X = 2.5f * NPC.direction;
                            NPC.netUpdate = true;
                        }
                        else if (NPC.velocity.Y == 0)
                            NPC.velocity.X = 0;

                        var vel = NPC.velocity;
                        FargoSoulsUtil.FighterAI(NPC, 0f, 0f, 0.06f, runAwayDuringDay: false);
                        NPC.velocity = vel;

                        Timer--;
                    }
                    return false;
                case 1: // attack state: spin and dash in the air, bounces on blocks
                    {
                        NPC.knockBackResist = 0f;
                        int telegraphTime = 60;
                        int dashTime = 60 * 4;
                        int speed = 9;

                        if (StuckTimer <= 0)
                        {
                            Particle p = new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Main.rand.NextVector2Circular(2, 2) - NPC.velocity, Color.Lerp(Color.Blue, Color.Violet, 0.4f), 50, 0.185f, 1f);
                            p.Spawn();
                        }

                        if (Timer < telegraphTime)
                        {
                            NPC.velocity *= 0.87f;

                            if (Timer < telegraphTime - StuckTime)
                            {
                                Animation = 1;
                            }
                            if (Timer == telegraphTime - StuckTime)
                            {
                                Animation = 2;
                                Frame = 0;
                                NPC.frameCounter = 0;
                            }
                        }
                        else if (Timer == telegraphTime)
                        {
                            Animation = 2;

                            SoundEngine.PlaySound(SoundID.GlommerBounce, NPC.position);
                            if (NPC.HasPlayerTarget && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, Main.player[NPC.target].Center, 1, 1))
                                NPC.velocity = NPC.DirectionTo(Main.player[NPC.target].Center) * speed;
                            else
                                NPC.velocity = Main.rand.NextVector2Unit() * speed;

                            NPC.velocity += Main.rand.NextVector2Circular(2, 2);
                            int minBounce = 4;
                            if (Math.Abs(NPC.velocity.X) < minBounce / 2)
                                NPC.velocity.X = Math.Sign(NPC.velocity.X) * minBounce / 2;
                            if (Math.Abs(NPC.velocity.Y) < minBounce)
                                NPC.velocity.Y = Math.Sign(NPC.velocity.Y) * minBounce;
                            NPC.noGravity = true;

                            NPC.netUpdate = true;
                        }
                        else
                        {
                            Animation = 2;
                            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

                            NPC.velocity.Y += NPC.gravity / 2;
                            
                            if (StuckTimer <= 0)
                            {
                                bool collide = NPC.collideX || NPC.collideY;
                                if (collide)
                                {
                                    if (StuckTimer == 0)
                                    {
                                        StuckTimer = StuckTime;
                                        Frame = 0;
                                        NPC.frameCounter = 0;
                                    }
                                        
                                    int minBounce = 4;
                                    if (NPC.collideX)
                                    {
                                        BounceDirection.X *= -1;
                                        if (Math.Abs(BounceDirection.X) < minBounce / 2)
                                            BounceDirection.X = Math.Sign(BounceDirection.X) * minBounce / 2;
                                    }
                                    else if (NPC.collideY)
                                    {
                                        BounceDirection.Y *= -1;
                                        if (Math.Abs(BounceDirection.Y) < minBounce)
                                            BounceDirection.Y = Math.Sign(BounceDirection.Y) * minBounce;
                                    }
                                    NPC.velocity *= 0;

                                    
                                }
                                else
                                    BounceDirection = NPC.velocity;
                                if (StuckTimer < 0)
                                {
                                    StuckTimer++;
                                    if (collide)
                                    {
                                        NPC.velocity = BounceDirection;
                                        NPC.velocity += Main.rand.NextVector2Circular(2, 2);
                                    }
                                }
                            }
                            

                            if (StuckTimer > 0)
                            {
                                NPC.velocity *= 0;
                                StuckTimer--;
                                Vector2 dir;
                                if (NPC.HasPlayerTarget && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, Main.player[NPC.target].Center, 1, 1))
                                    dir = NPC.DirectionTo(Main.player[NPC.target].Top) * speed;
                                else
                                {
                                    dir = BounceDirection;
                                }
                                NPC.rotation = dir.ToRotation();
                                if (StuckTimer == 0)
                                {
                                    SoundEngine.PlaySound(SoundID.GlommerBounce, NPC.position);
                                    NPC.velocity = dir;
                                    
                                    NPC.velocity += Main.rand.NextVector2Circular(2, 2);
                                    int minBounce = 4;
                                    if (Math.Abs(NPC.velocity.X) < minBounce / 2)
                                        NPC.velocity.X = Math.Sign(NPC.velocity.X) * minBounce / 2;
                                    if (Math.Abs(NPC.velocity.Y) < minBounce)
                                        NPC.velocity.Y = Math.Sign(NPC.velocity.Y) * minBounce;
                                    StuckTimer = -20;
                                }
                            }

                            if (Timer > telegraphTime + dashTime && StuckTimer > 0)
                            {
                                Animation = 3;
                                NPC.frameCounter = 0;
                                Frame = 2;
                                State = 2;
                                StuckTimer = 0;
                                
                                NPC.netUpdate = true;

                                break;
                            }
                        }
                        Timer++;
                    }
                    return false;
                case 2: // unfurl
                    {
                        NPC.rotation = 0;
                        Animation = 3;
                        NPC.velocity *= 0.94f;
                        if (Frame == 0)
                        {
                            Timer = Main.rand.Next(120, 200);
                            
                            State = 0;

                            NPC.noGravity = false;
                            NPC.netUpdate = true;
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
            int frameWidth = 42;

            int frameCount = Animation switch
            {
                1 => 3,
                2 => 4,
                3 => 3,
                _ => Main.npcFrameCount[Type],
            };
            int animSpeed = AnimationSpeed;

            NPC.frame.X = (int)(Animation * frameWidth);

            if (Animation == 0)
            {
                if (NPC.velocity.Y != 0) // mid air
                {
                    Frame = 0;
                    NPC.frameCounter = 0;
                }
                    
            }

            if (Animation == 1) // Transition to bounce
            {
                animSpeed = TransitionTime / frameCount;
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
            }

            if (Animation == 2) // bounce
            {
                animSpeed = StuckTime / frameCount;
                if (Frame >= frameCount - 1) // don't loop
                    NPC.frameCounter = 0;
            }
            if (Animation == 3) // Transition FROM bounce
            {
                NPC.frame.X = (int)(1 * frameWidth);

                animSpeed = TransitionTime / frameCount;
            }

            if (++NPC.frameCounter > animSpeed)
            {
                if (Animation == 3)
                    Frame--;
                else
                    Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame > frameCount)
                Frame = 0;

            if (Animation == 3 && Frame < 0)
                Frame = 0;

            NPC.spriteDirection = NPC.direction;
            NPC.frame.Y = frameHeight * Frame;
            NPC.frame.Y = (int)MathF.Min(NPC.frame.Y, frameHeight * (Main.npcFrameCount[Type] - 1));
            NPC.frame.Width = frameWidth;
            NPC.frame.Height = frameHeight;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.GetDrawPosition();

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Bounshroom>(), 1, 2, 12));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;

            if (NPC.life <= 0)
            {
                for (int i = 1; i < 5; i++)
                {
                    int type = ModContent.Find<ModGore>(Mod.Name, "BungusGore" + i).Type;
                    Gore.NewGore(NPC.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(NPC.Hitbox), NPC.velocity, type, NPC.scale);
                }

            }
        }
    }
}
