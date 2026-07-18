using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using static Daybreak.Common.Mathematics.Angle;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Snow
{
    public class Wendidog : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/Snow", Name);
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 9;
        }
        public override void SetDefaults()
        {
            NPC.damage = 24;

            NPC.width = 80;
            NPC.height = 60;

            NPC.value = Item.buyPrice(silver: 8);
            NPC.aiStyle = NPCAIStyleID.Unicorn;


            NPC.knockBackResist = 0.1f;
            NPC.lifeMax = 200;
            NPC.HitSound = SoundID.NPCHit6;
            NPC.DeathSound = SoundID.NPCDeath5;

            NPC.npcSlots = 2;

            Banner = Type;
            BannerItem = ModContent.ItemType<WendidogBanner>();
            ItemID.Sets.KillsToBanner[BannerItem] = 50;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Blizzard,
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.Wendidog")
            });
            base.SetBestiary(database, bestiaryEntry);
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            return base.DrawHealthBar(hbPosition, ref scale, ref position);
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            bool condition = spawnInfo.Player.ZoneSnow && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneDungeon && !spawnInfo.PlayerInTown && !spawnInfo.Player.ZoneOldOneArmy && !Main.snowMoon && !Main.pumpkinMoon;
            
            condition &= Main.IsItRaining;

            float rate = condition ? Main.hardMode ? 0.08f : 0.16f : 0f;
            return rate;
        }
        public override void DrawBehind(int index)
        {
            base.DrawBehind(index);
        }
        public int State;
        public int Timer;
        public int Animation;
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
        public static int ScoopTelegraph => 40;
        public enum States
        {
            
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return base.CanHitPlayer(target, ref cooldownSlot);
        }
        public override bool PreAI()
        {
            switch (State)
            {
                case 0: // normal run ai
                    {
                        Timer++;
                        Animation = 0;
                        // trigger attack

                        if (NPC.HasPlayerTarget)
                        {
                            Player target = Main.player[NPC.target];
                            if (NPC.velocity.Y == 0 && target.Distance(NPC.Center) < 200 && Timer > 60 * 5 && Main.rand.NextBool(60))
                            {
                                Timer = 0;
                                State = 1;
                                NPC.netUpdate = true;
                                NPC.velocity.X *= 0;
                                Frame = 0;
                                return false;
                            }
                        }
                        
                        
                    }
                    return base.PreAI();
                case 1:
                    {
                        NPC.velocity.X *= 0.85f;
                        Timer++;
                        Animation = 1;

                        if (Timer < ScoopTelegraph) // telegraph
                        {

                        }
                        else if (Timer == ScoopTelegraph) // scoop
                        {
                            SoundEngine.PlaySound(SoundID.Item69, NPC.Center);

                            if (FargoSoulsUtil.HostCheck && NPC.HasPlayerTarget)
                            {
                                Player target = Main.player[NPC.target];

                                int type = ProjectileID.DeerclopsRangedProjectile;

                                // modified deerclops code
                                Point sourceTileCoords = NPC.Bottom.ToTileCoordinates();
                                for (int amt = 0; amt < 3; amt++)
                                {

                                    int num = 18;
                                    int num2 = amt * 2;
                                    for (int i = 0; i < 35; i++)
                                    {
                                        int num3 = sourceTileCoords.X + num2 * NPC.direction;
                                        int num4 = sourceTileCoords.Y + i;
                                        if (WorldGen.SolidTile(num3, num4))
                                        {
                                            Vector2 vector = target.Center;
                                            Vector2 vector2 = new Vector2(num3 * 16 + 8, num4 * 16 + 8);
                                            Vector2 vector3 = (vector - vector2).SafeNormalize(-Vector2.UnitY);
                                            vector3 = new Vector2(0f, -1f).RotatedBy((float)(amt * NPC.direction) * 0.7f * ((float)Math.PI / 4f / 3f));
                                            int num5 = Main.rand.Next(Main.projFrames[962] * 4);
                                            num5 = 6 + Main.rand.Next(6);
                                            Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(num3 * 16 + 8, num4 * 16 - 8), vector3 * (8f + Main.rand.NextFloat() * 8f) * 0.7f, type, FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, num5);
                                            break;
                                        }
                                    }

                                }
                                
                            }
                        }
                        else // endlag
                        {
                            int endTime = 6 * 3;

                            if (Timer >= ScoopTelegraph + endTime)
                            {
                                Timer = 0;
                                State = 0;
                                NPC.netUpdate = true;
                                return false;
                            }
                        }
                    }
                    return false;
            }
            
            return base.PreAI();
        }
        public int Frame;
        public override void FindFrame(int frameHeight)
        {
            int frameWidth = 88;

            int frameCount = Animation switch
            {
                1 => 5,
                2 => Main.npcFrameCount[Type],
                3 => 3,
                _ => 4
            };

            NPC.frame.X = (int)(Animation * frameWidth);

            int animSpeed = 6;

            if (Animation == 0)
            {
                if (NPC.velocity.Y != 0)
                {
                    NPC.frame.X = 3 * frameWidth;
                    Frame = 2;
                    NPC.frameCounter = 0;
                }
            }

            if (Animation == 1)
            {
                if (Frame == 0 || Frame == 1)
                    animSpeed = ScoopTelegraph / 2;
                else
                    animSpeed = 6;

                if (Frame >= 4) // don't loop
                    NPC.frameCounter = 0;
                
            }

            if (++NPC.frameCounter > animSpeed)
            {
                Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame >= frameCount - 1)
                Frame = 0;

            NPC.spriteDirection = NPC.direction;
            NPC.frame.Y = frameHeight * Frame;
            NPC.frame.Width = frameWidth;
            NPC.frame.Height = frameHeight;

        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.direction < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 drawPos = NPC.Center - Main.screenPosition + Vector2.UnitY * NPC.gfxOffY;

            spriteBatch.Draw(texture, drawPos, NPC.frame, drawColor, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.Leather, 1, 1, 2));
            base.ModifyNPCLoot(npcLoot);
        }


        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;

            int dust = DustID.SnowBlock;

            for (int i = 0; i < 5; i++)
            {
                //Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, dust);
            }
            if (NPC.life <= 0)
            {
                /*
                for (int i = 0; i < 30; i++)
                {
                    var d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, dust);
                   
                }
                */
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore1").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore2").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore3").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore4").Type);
            }
            base.HitEffect(hit);
        }

    }
}
