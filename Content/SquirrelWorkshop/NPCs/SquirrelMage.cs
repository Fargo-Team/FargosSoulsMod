using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.NPCs
{
    public class SquirrelMage : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.NPCs.SquirrelMage.KEY;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 13;
            NPCID.Sets.NoMultiplayerSmoothingByType[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.damage = 17;

            NPC.width = 22;
            NPC.height = 30;

            NPC.value = Item.buyPrice(copper: 50);
            //NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 1f;
            NPC.lifeMax = 38; 
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;

            NPC.npcSlots = 1;

            Banner = Type;
            BannerItem = ModContent.ItemType<SquirrelMageBanner>();
            SpawnModBiomes = [ModContent.GetInstance<SquirrelWorkshopBiome>().Type]; 
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.SquirrelMage")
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
                rate = 0.2f;
            return rate;
        }
        public override void DrawBehind(int index)
        {
            base.DrawBehind(index);
        }
        public int State;
        public int Timer;
        public int Animation;
        public int Variant;
        public int CannotReachTimer = 0;
        public bool SpawnBurrow = true;
        public override void OnSpawn(IEntitySource source)
        {
            Variant = Main.rand.Next(6);
            State = 1;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(State);
            writer.Write(Timer);
            writer.Write(Animation);
            writer.Write(Variant);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            State = reader.ReadInt32();
            Timer = reader.ReadInt32();
            Animation = reader.ReadInt32();
            Variant = reader.ReadInt32();
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.9f;
            switch (State)
            {
                case 0: // stay still and shoot mage blast
                    {
                        NPC.knockBackResist = 0.2f;
                        int startTime = 90;
                        int teleTime = 90;
                        int endTime = 90;
                        if (Timer == startTime)
                        {
                            if (FargoSoulsUtil.HostCheck)
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<SquirrelMageStaff>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, NPC.whoAmI, Variant, teleTime);
                        }
                        Timer++;
                        if (Timer > startTime + teleTime + endTime)
                        {
                            Timer = 0;
                            State = 1;
                            NPC.netUpdate = true;
                        }
                    }
                    return false;
                case 1: // reposition
                    {
                        NPC.knockBackResist = 0f;
                        if (Timer == 0)
                        {
                            Timer = 1;

                            Animation = 1;
                            NPC.frameCounter = 0;
                            Frame = 0;

                            NPC.netUpdate = true;
                        }
                        int teleportFrame = 6;
                        if (Frame >= teleportFrame - 2 && Frame <= teleportFrame + 1)
                        {
                            SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitX.RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(0.7f, 1f) * 4 * (Main.rand.NextBool() ? 1 : -1), Color.WhiteSmoke, 20, 0.2f, 1f);
                        }
                        if (Frame == teleportFrame - 1)
                        {
                            NPC.Opacity -= 0.2f;
                        }
                        else
                        {
                            NPC.Opacity += 0.2f;
                        }
                        if (Frame == teleportFrame && NPC.frameCounter == 2)
                        {
                            NPC.TargetClosest();

                            Vector2 oldPos = NPC.Center;
                            for (int i = 0; i < 100; i++)
                            {
                                var pos = NPC.HasPlayerTarget && NPC.Distance(Main.player[NPC.target].Center) < 16 * 1000 ? Main.player[NPC.target].Center : NPC.Center;
                                Vector2 chosenTile = Vector2.Zero;
                                bool e = NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, (int)(pos.X / 16), (int)(pos.Y / 16));
                                Vector2 origin = pos;
                                pos = chosenTile * 16;
                                bool done = false;
                                for (int j = 0; j < 100; j++)
                                {
                                    NPC.Bottom = FargoSoulsUtil.FindGround(pos, true) - Vector2.UnitY * 8;
                                    NPC.position.X += Main.rand.NextFloat(-16f, 16f);

                                    if (i < 50 && !SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[NPC.Top.ToTileCoordinates()].WallType))
                                        continue;

                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(origin).X.NonZeroSign();
                                    if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                                    {
                                        done = true;
                                        break;
                                    }
                                }
                                if (done)
                                    break;
                            }
                            Vector2 newPos = NPC.Center;
                            if (newPos.DistanceSQ(oldPos) > 2000 * 2000)
                            {
                                NPC.active = false;
                                break;
                            }
                            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                            NPC.netUpdate = true;

                        }

                        if (Animation == 0)
                        {
                            State = 0;
                            Timer = 0;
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
            int frameWidth = 40;

            int frameCount = Animation switch
            {
                _ => Main.npcFrameCount[Type]
            };

            NPC.frame.X = (int)(Variant * frameWidth);

            if (Animation == 0) // idle
            {
                Frame = 0;
                NPC.frameCounter = 0;
            }
            else // speen
            {
                if (Frame >= frameCount - 1 && NPC.frameCounter >= AnimationSpeed) // back to idle at end of anim
                {   
                    if (!NPC.IsABestiaryIconDummy)
                    {
                        Frame = 0;
                        Animation = 0;
                        NPC.frameCounter = 0;
                    }
                }
            }

            if (++NPC.frameCounter > AnimationSpeed)
            {
                Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame >= frameCount)
                Frame = NPC.IsABestiaryIconDummy? frameCount - 1 : 0;

            NPC.spriteDirection = NPC.direction;
            NPC.frame.Y = frameHeight * Frame;
            NPC.frame.Width = frameWidth;
            NPC.frame.Height = frameHeight;
        }

        public override bool? CanFallThroughPlatforms() => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            var pos = NPC.GetDrawPosition() - Vector2.UnitY * 5f;
            if (NPC.IsABestiaryIconDummy)
                Animation = 1;
            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, new Vector2(NPC.scale * NPC.Opacity, NPC.scale), spef, 0);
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
                int type = ModContent.Find<ModGore>(Mod.Name, "SquirrelMageGore" + (Variant + 1)).Type;
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.Top, NPC.velocity, type, NPC.scale);

                for (int i = 0; i < 10; i++)
                {
                    SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitX.RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(0.2f, 1f) * 4 * (Main.rand.NextBool() ? 1 : -1), Color.WhiteSmoke, 80, 0.2f, 1f);
                }
            }
        }
    }
}
