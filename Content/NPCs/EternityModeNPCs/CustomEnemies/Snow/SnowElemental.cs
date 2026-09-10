using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Snow
{
    public class SnowElemental : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/CustomEnemies/Snow", Name);
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.damage = 20;
            NPC.width = 30;
            NPC.height = 30;
            NPC.value = Item.buyPrice(0, 0, 1, 0);
            NPC.aiStyle = -1;
            NPC.hide = true;
            NPC.knockBackResist = 0.1f;
            NPC.lifeMax = 78;
            NPC.HitSound = SoundID.NPCHit11;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.coldDamage = true;

            NPC.ShowNameOnHover = false;

            NPC.noGravity = true;

            Banner = Type;
            BannerItem = ModContent.ItemType<SnowElementalBanner>();

            
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.SnowElemental")
            });
            base.SetBestiary(database, bestiaryEntry);
        }
        public override int SpawnNPC(int tileX, int tileY)
        {
            return NPC.NewNPC(Terraria.Entity.GetSource_NaturalSpawn(), tileX * 16 + 8, tileY * 16, NPC.type);

        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            return base.DrawHealthBar(hbPosition, ref scale, ref position);
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            int[] blocks = [TileID.SnowBlock];
            bool condition = blocks.Contains(spawnInfo.SpawnTileType) && spawnInfo.Player.ZoneSnow && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneDungeon && !spawnInfo.PlayerInTown && !spawnInfo.Player.ZoneOldOneArmy && !Main.snowMoon && !Main.pumpkinMoon;

            // check adjacent blocks too
            if (condition)
            {
                if (!blocks.Contains(Main.tile[spawnInfo.SpawnTileX - 1, spawnInfo.SpawnTileY].TileType) || !blocks.Contains(Main.tile[spawnInfo.SpawnTileX + 1, spawnInfo.SpawnTileY].TileType))
                {
                    return 0f;
                }
            }

            return condition ? Main.hardMode ? 0.2f : 0.7f : 0f;
        }
        public override void DrawBehind(int index)
        {
            if (NPC.hide)
                Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
            base.DrawBehind(index);
        }
        public ref float State => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float Animation => ref NPC.ai[2];
        public enum States
        {
            Hide,
            Hover,
            Charge,
            Stuck
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            if (Animation >= 3)
                return false;
            return base.CanHitPlayer(target, ref cooldownSlot);
        }
        bool spawn = false;
        public override void OnSpawn(IEntitySource source)
        {
            NPC.Opacity = 0;
        }
        public override void AI()
        {
            if (!NPC.HasPlayerTarget)
                NPC.TargetClosest();
            if (NPC.Opacity < 1)
                NPC.Opacity += 0.05f;

            if (!spawn)
            {
                spawn = true;
                for (int i = 0; i < 8; i++)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(NPC.Hitbox);
                    Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                    new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 20, 0.3f, 1f).Spawn();
                }
            }

            int dir = 0;
            switch ((States)State)
            {
                case States.Hide:
                    {
                        NPC.direction = 1;
                        NPC.dontTakeDamage = true;
                        NPC.TargetClosest(false);
                        if (Timer == 0)
                        {
                            Animation = 3;

                            if (NPC.HasPlayerTarget && Main.player[NPC.target].Distance(NPC.Center) < 100)
                            {
                                Timer = 1;
                                NPC.netUpdate = true;
                            }
                        }
                        else
                        {
                            Animation = 4;
                            Timer++;

                            if (Timer > 40)
                            {
                                SoundEngine.PlaySound(SoundID.Item49, NPC.Center);

                                for (int i = 0; i < 20; i++)
                                {
                                    Vector2 vDir = Vector2.UnitY;
                                    Vector2 pos = NPC.Center;
                                    float size = NPC.width / 3;
                                    pos -= Vector2.One * size / 2;
                                    Dust d = Dust.NewDustDirect(pos, (int)size, (int)size, DustID.SnowBlock);
                                    d.velocity = -vDir.RotatedByRandom(MathHelper.PiOver2 * 0.7f) * Main.rand.NextFloat(1f, 7f);
                                }

                                NPC.velocity.Y -= 4;
                                State = (int)States.Hover;
                                Timer = 0;

                                Animation = 0;

                                if (NPC.HasPlayerTarget && NPC.DirectionTo(Main.player[NPC.target].Center).X > 0)
                                {
                                    var rot = NPC.rotation.ToRotationVector2();
                                    rot.X *= -1;
                                    NPC.rotation = rot.ToRotation();
                                }
                                NPC.localAI[0] = 1;
                                NPC.netUpdate = true;

                                break;
                            }
                        }
                    }
                    break;
                case States.Hover: // hover
                    {
                        NPC.dontTakeDamage = false;
                        NPC.ShowNameOnHover = true;
                        NPC.hide = false;

                        NPC.knockBackResist = 0.1f;

                        Animation = 0;

                        dir = NPC.HasPlayerTarget && NPC.DirectionTo(Main.player[NPC.target].Center).X > 0 ? 1 : -1;

                        float desiredRot = dir > 0 ? 0 : MathHelper.Pi;

                        if (NPC.direction != dir)
                        {
                            var rot = NPC.rotation.ToRotationVector2();
                            rot.X *= -1;
                            NPC.rotation = rot.ToRotation();
                        }

                        NPC.rotation = Vector2.Lerp(NPC.rotation.ToRotationVector2(), desiredRot.ToRotationVector2(), 0.1f).ToRotation();

                        Vector2 dest;
                        if (NPC.HasPlayerTarget)
                            dest = Main.player[NPC.target].Center - Vector2.UnitY * 150 + Vector2.UnitX * Main.player[NPC.target].HorizontalDirectionTo(NPC.Center) * 50;
                        else
                            dest = NPC.Center + Vector2.UnitX * NPC.direction;
                        NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, dest, NPC.velocity, 0.2f, 0.04f);

                        int maxSpd = 5;
                        if (NPC.velocity.Length() > maxSpd)
                            NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * maxSpd;

                        Timer++;

                        if (Timer > 60 * 1 && Main.rand.NextBool(30) && NPC.HasPlayerTarget && NPC.Distance(dest) < 100 || Timer > 60 * 4)
                        {
                            State = (int)States.Charge;
                            Timer = 0;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case States.Charge:
                    {
                        NPC.knockBackResist = 0f;

                        float teleTime = 40;
                        float chargeTime = 50;

                        Timer++;

                        dir = NPC.rotation.ToRotationVector2().X > 0 ? 1 : -1;

                        if (Timer == 5 && !Main.dedServ)
                        {
                            SoundEngine.PlaySound(FargosSoundRegistry.SnowElementalCharge, NPC.Center);
                        }

                        if (Timer < teleTime)
                        {
                            Animation = 1;

                            NPC.velocity *= 0.95f;
                            NPC.velocity.Y -= 0.2f;

                            if (NPC.HasPlayerTarget)
                            {
                                Vector2 rotDir = NPC.DirectionTo(Main.player[NPC.target].Center);

                                NPC.rotation = Vector2.Lerp(NPC.rotation.ToRotationVector2(), rotDir, 0.08f).ToRotation();
                            }
                            
                        }
                        else
                        {
                            Animation = 2;

                            NPC.velocity += NPC.rotation.ToRotationVector2() * 0.3f;
                            float maxSpd = 14f;

                            if (NPC.velocity.Length() > maxSpd)
                                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * maxSpd;

                            if (NPC.HasPlayerTarget)
                            {
                                Vector2 rotDir = NPC.DirectionTo(Main.player[NPC.target].Center);

                                if (Timer < teleTime + 30)
                                    NPC.rotation = Vector2.Lerp(NPC.rotation.ToRotationVector2(), rotDir, 0.05f).ToRotation();
                            }


                            NPC.velocity = NPC.rotation.ToRotationVector2() * NPC.velocity.Length();

                            if (Collision.SolidCollision(NPC.position + NPC.velocity, NPC.width, NPC.height))
                            {
                                SoundEngine.PlaySound(SoundID.Item48, NPC.Center);

                                for (int i = 0; i < 11; i++)
                                {
                                    Vector2 vDir = NPC.rotation.ToRotationVector2();
                                    Vector2 pos = NPC.Center + vDir * NPC.width / 3;
                                    float size = NPC.width / 3;
                                    pos -= Vector2.One * size / 2;
                                    Dust d = Dust.NewDustDirect(pos, (int)size, (int)size, DustID.SnowBlock);
                                    d.velocity = -vDir.RotatedByRandom(MathHelper.PiOver2 * 0.7f) * Main.rand.NextFloat(1f, 7f);
                                }

                                State = (int)States.Stuck;
                                Timer = 0;
                                NPC.hide = true;
                                NPC.netUpdate = true;
                                NPC.noTileCollide = true;
                                NPC.position += NPC.velocity;
                                NPC.velocity *= 0;
                                break;
                            }

                            if (Timer > teleTime + chargeTime)
                            {
                                NPC.TargetClosest();

                                State = (int)States.Hover;
                                Timer = 0;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                    }
                    break;
                case States.Stuck:
                    {
                        NPC.knockBackResist = 0f;

                        Animation = 1;

                        Timer++;

                        dir = NPC.rotation.ToRotationVector2().X > 0 ? 1 : -1;

                        if (Timer == 70)
                        {
                            NPC.velocity -= 4f * NPC.rotation.ToRotationVector2();
                            NPC.hide = false;
                        }
                        if (Timer > 70 && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                        {
                            NPC.noTileCollide = false;
                        }
                        if (Timer > 90)
                        {
                            NPC.TargetClosest();
                            State = (int)States.Hover;
                            Timer = 0;
                            NPC.noTileCollide = false;
                            NPC.netUpdate = true;

                            break;
                        }
                    }
                    break;
            }

            NPC.direction = dir;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (State == (int)States.Stuck)
            {
                modifiers.FinalDamage *= 1.5f;
            }
        }
        public int Frame;
        public override void FindFrame(int frameHeight)
        {
            int frameWidth = 58;

            int frameCount = Animation switch
            {
                1 => 4,
                2 => 5,
                3 => 1,
                4 => 3,
                _ => Main.npcFrameCount[Type]
            };

            NPC.frame.X = (int)(Animation * frameWidth);

            if (++NPC.frameCounter > 4)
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
            Texture2D texture = NPC.GetTexture();
            var spef = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            Vector2 drawPos = NPC.Center - Main.screenPosition + Vector2.UnitY * NPC.gfxOffY;

            if (Animation >= 3) // hiding
            {
                drawPos.Y -= 4;
            }

            if (State == (int)States.Stuck)
            {
                if (Timer < 70)
                    drawPos += Main.rand.NextVector2Circular(6f, 6f) * MathF.Pow(Timer / 70f, 2);
            }

            if (NPC.IsABestiaryIconDummy)
            {
                drawPos = NPC.Center;
                spef = SpriteEffects.FlipVertically;
            }

            spriteBatch.Draw(texture, drawPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation + MathHelper.Pi, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.SnowBlock, 1, 10, 40));
        }

        public override bool? CanFallThroughPlatforms() => State != (int)States.Hide;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;

            int dust = DustID.SnowBlock;

            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, dust);
                }

                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "SnowElementalGore1").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "SnowElementalGore2").Type);
            }
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, dust);
                }
            }
        }
    }
}
