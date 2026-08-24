using Daybreak.Common.Features.Hooks;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Armor;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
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

            NPC.width = 70;
            NPC.height = 48;

            NPC.value = Item.buyPrice(silver: 8);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 0.1f;
            NPC.lifeMax = 200;
            NPC.HitSound = SoundID.NPCHit6 with { Pitch = 0.2f };
            NPC.DeathSound = SoundID.NPCDeath5 with { Pitch = 0.3f };
            NPC.coldDamage = true;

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
                        float jumpHeight = 8.5f;

                        // trigger attack
                        if (NPC.HasPlayerTarget)
                        {
                            Player target = Main.player[NPC.target];
                            if (NPC.velocity.Y == 0 && Math.Abs(NPC.Center.X - target.Center.X) < 300 && NPC.Distance(target.Center) < 1000 && Timer > 60 * 5)
                            {
                                if (Main.rand.NextBool(60))
                                {
                                    Timer = 0;
                                    State = 1;
                                    NPC.netUpdate = true;
                                    NPC.velocity.X *= 0;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    return false;
                                }
                                else jumpHeight = 0;
                            }
                        }
                        FargoSoulsUtil.FighterAI(NPC, 4f, jumpHeight, 0.15f, runAwayDuringDay: false);
                    }
                    return false;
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
                            SoundEngine.PlaySound(SoundID.DeerclopsRubbleAttack with { Volume = 0.6f, Pitch = 0.3f }, NPC.Center);

                            if (FargoSoulsUtil.HostCheck && NPC.HasPlayerTarget)
                            {
                                // modified deerclops code
                                Point sourceTileCoords = NPC.Bottom.ToTileCoordinates();
                                for (int amt = 0; amt < 3; amt++)
                                {
                                    int num2 = amt * 2;
                                    for (int i = 0; i < 35; i++)
                                    {
                                        int num3 = sourceTileCoords.X + num2 * NPC.direction;
                                        int num4 = sourceTileCoords.Y + i;
                                        if (WorldGen.SolidTileAllowBottomSlope(num3, num4))
                                        {
                                            Vector2 vector3 = new Vector2(0f, -1f).RotatedBy((float)(amt * NPC.direction) * 0.7f * ((float)Math.PI / 4f / 3f));
                                            int num5 = 6 + Main.rand.Next(6);
                                            Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(NPC.GetSource_FromAI(), new Vector2(num3 * 16 + 8, num4 * 16 - 8), vector3 * (8f + Main.rand.NextFloat() * 8f) * 0.7f, ProjectileID.DeerclopsRangedProjectile, FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, 0f, num5);
                                            if (p != null)
                                            {
                                                p.tileCollide = true;

                                                //swapping out onspawn cloud dust for glowing ice dust to be visible at night without projectile.light
                                                p.localAI[0] = 1;
                                                p.rotation = p.velocity.ToRotation();

                                                for (int j = 0; j < 5; j++)
                                                {
                                                    Dust dust20 = Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.IceTorch, p.velocity * MathHelper.Lerp(0.2f, 0.7f, Main.rand.NextFloat()));
                                                    dust20.velocity += Main.rand.NextVector2Circular(0.5f, 0.5f);
                                                    dust20.scale = 0.8f + Main.rand.NextFloat() * 0.5f;

                                                    Dust dust21 = Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.IceTorch, Main.rand.NextVector2Circular(2f, 2f) + p.velocity * MathHelper.Lerp(0.2f, 0.5f, Main.rand.NextFloat()));
                                                    dust21.velocity += Main.rand.NextVector2Circular(0.5f, 0.5f);
                                                    dust21.scale = 0.8f + Main.rand.NextFloat() * 0.5f;
                                                    dust21.fadeIn = 1f;
                                                }
                                            }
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

        public override bool ModifyCollisionData(Rectangle victimHitbox, ref int immunityCooldownSlot, ref MultipliableFloat damageMultiplier, ref Rectangle npcHitbox)
        {
            return base.ModifyCollisionData(victimHitbox, ref immunityCooldownSlot, ref damageMultiplier, ref npcHitbox);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(texture, NPC.GetDrawPosition() + new Vector2(0, -5), NPC.frame, drawColor, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.Leather, 1, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WendidogSkull>(), 4));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;

            if (NPC.life <= 0)
            {
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore1").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore2").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore3").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "WendidogGore4").Type);
            }
        }
    }
}
