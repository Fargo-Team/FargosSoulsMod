using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using FargowiltasSouls.Content.Projectiles.Enemies;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.WorldGeneration.SquirrelWorkshop;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.SquirrelWorkshop
{
    public class SquirrelMage : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/SquirrelWorkshop", Name);
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 13;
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
            //BannerItem = ModContent.ItemType<WendidogBanner>();
            //ItemID.Sets.KillsToBanner[BannerItem] = 50;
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
            var walls = SquirrelWorkshopUnsafeWalls.Types;
            int playerWall = Main.tile[spawnInfo.PlayerFloorX, spawnInfo.PlayerFloorY - 1].WallType;
            int spawnWall = Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1].WallType;
            if (walls.Contains(playerWall) || walls.Contains(spawnWall))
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
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            NPC.velocity.X *= 0.9f;
            switch (State)
            {
                case 0: // stay still and shoot mage blast
                    {
                        NPC.knockBackResist = 0.2f;
                        int startTime = 40;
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
                            new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitX.RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(0.7f, 1f) * 4 * (Main.rand.NextBool() ? 1 : -1), Color.WhiteSmoke, 20, 0.2f, 1f).Spawn();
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

                            for (int i = 0; i < 100; i++)
                            {
                                var pos = NPC.HasPlayerTarget ? Main.player[NPC.target].Center : NPC.Center;
                                var origin = pos;
                                pos += Main.rand.NextVector2Unit() * Main.rand.Next(200, 800);
                                pos.X += Math.Sign(pos.X - origin.X) * 80;
                                bool done = false;
                                if (Collision.CanHitLine(pos, 0, 0, origin, 0, 0))
                                {
                                    for (int j = 0; j < 100; j++)
                                    {
                                        NPC.Bottom = FargoSoulsUtil.FindGround(pos, true) - Vector2.UnitY * 8;
                                        NPC.position += Main.rand.NextVector2Circular(16, 16);

                                        if (i < 50 && !SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[NPC.Top.ToTileCoordinates()].WallType))
                                            continue;

                                        NPC.direction = NPC.spriteDirection = NPC.HorizontalDirectionTo(origin).NonZeroSign();
                                        if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                                        {
                                            done = true;
                                            break;
                                        }
                                    }
                                    if (done)
                                        break;
                                }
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
                    Frame = 0;
                    Animation = 0;
                    NPC.frameCounter = 0;
                }
            }

            if (++NPC.frameCounter > AnimationSpeed)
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
            if (Main.dedServ)
                return;

            if (NPC.life <= 0)
            {
                int type = ModContent.Find<ModGore>(Mod.Name, "SquirrelMageGore" + (Variant + 1)).Type;
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.Top, NPC.velocity, type, NPC.scale);

                for (int i = 0; i < 10; i++)
                {
                    new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitX.RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(0.2f, 1f) * 4 * (Main.rand.NextBool() ? 1 : -1), Color.WhiteSmoke, 80, 0.2f, 1f).Spawn();
                }
            }
        }
    }
}
