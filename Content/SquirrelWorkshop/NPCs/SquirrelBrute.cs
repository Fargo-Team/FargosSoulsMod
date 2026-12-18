using FargowiltasSouls.Assets.Sounds;

using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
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
    public class SquirrelBrute : ModNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.NPCs.SquirrelBrute.KEY;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 10;
        }
        public override void SetDefaults()
        {
            NPC.damage = 20;

            NPC.width = 70;
            NPC.height = 70;

            NPC.value = Item.buyPrice(copper: 50);
            NPC.aiStyle = NPCAIStyleID.Fighter;

            NPC.knockBackResist = 0f;
            NPC.lifeMax = 165;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            
            NPC.npcSlots = 5f;
            NPC.hide = true;

            Banner = Type;
            BannerItem = ModContent.ItemType<SquirrelBruteBanner>();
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
        public override void Load()
        {
            On_NPC.ApplyTileCollision += ModifyHitbox;
            On_NPC.GetTileCollisionParameters += ModifyHitbox2;
        }
        private void ModifyHitbox(On_NPC.orig_ApplyTileCollision orig, NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
        {
            if (self.ModNPC is SquirrelBrute)
            {
                cPosition = self.Bottom - new Vector2(16, 32);
                cWidth = 32;
                cHeight = 32;
                orig(self, fall, cPosition, cWidth, cHeight);
            }
            else orig(self, fall, cPosition, cWidth, cHeight);
        }
        private void ModifyHitbox2(On_NPC.orig_GetTileCollisionParameters orig, NPC self, out Vector2 cPosition, out int cWidth, out int cHeight)
        {
            if (self.ModNPC is SquirrelBrute)
            {
                orig(self, out cPosition, out cWidth, out cHeight);
                cPosition = self.Bottom - new Vector2(16, 32);
                cWidth = 32;
                cHeight = 32;
            }
            else orig(self, out cPosition, out cWidth, out cHeight);
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.PlayerInTown)
                return 0;
            if (NPC.CountNPCS(Type) > 0)
                return 0;
            float rate = 0;

            Vector2 spawnPosition = new(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1);
            if (SquirrelWorkshopBiome.InBiome(spawnInfo.Player) || SquirrelWorkshopBiome.NPCInBiome(spawnPosition))
                rate = 0.03f;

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
        public override bool PreAI()
        {
            NPC.dontTakeDamage = false;
            switch (State)
            {
                case 0: // if in position, attack, otherwise burrow
                    {
                        Timer--;
                        if (NPC.velocity.X == 0)
                            Animation = 0;
                        else
                            Animation = 1;

                        if (NPC.HasPlayerTarget)
                        {
                            Player target = Main.player[NPC.target];
                            if ((NPC.velocity.Y == 0 || Collision.SolidCollision(NPC.BottomLeft, NPC.width, 4)) && Math.Abs(NPC.Center.X - target.Center.X) < 250 && Math.Abs(NPC.Center.Y - target.Center.Y) < 150)
                            {
                                
                                if (Timer < 0)
                                {
                                    Timer = 0;
                                    State = 1;
                                    NPC.netUpdate = true;
                                    NPC.velocity.X *= 0;
                                    Frame = 0;
                                    NPC.frameCounter = 0;
                                    Animation = 2;
                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(target.Center).X.NonZeroSign();
                                }
                            }

                            if ((SquirrelWorkshopBiome.NotTooManyNearbySquirrels(target)) && (SpawnBurrow || Timer < 0))
                            {
                                CannotReachTimer++;
                                if ((SpawnBurrow || CannotReachTimer > 60 * 3))
                                {
                                    State = 2;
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


                        float jumpHeight = 8f;
                        FargoSoulsUtil.FighterAI(NPC, 1f, jumpHeight, 0.1f, runAwayDuringDay: false);
                    }
                    return false;
                case 1: // punch
                    {
                        if (Timer == 0)
                        {
                            Animation = 2;
                            Frame = 0;
                            NPC.frameCounter = 0;
                            Timer = 1;
                        }
                        else if (Timer > 0) // telegraph
                        {
                            Timer++;
                            if (Animation == 3 && Timer % 12 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.25f, }, NPC.Center);
                            }
                            if (Timer > 45 && Frame == 0)
                            {
                                Animation = 4;
                                Frame = 0;
                                NPC.frameCounter = 0;
                                Timer = -1;
                                

                            }
                        }
                        else if (Timer < 0) // punch
                        {
                            if (Timer == -10)
                            {
                                SoundEngine.PlaySound(FargosSoundRegistry.GenericDash with { Pitch = -0.5f }, NPC.Center);
                                NPC.velocity.X = NPC.direction * 10;

                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center + Vector2.UnitX * NPC.direction * NPC.width * 0.7f, Vector2.UnitX * NPC.direction * 13, ModContent.ProjectileType<SquirrelBruteShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1, Main.myPlayer, ai2: NPC.whoAmI);
                            }
                            NPC.velocity.X *= 0.9f;
                            Timer--;
                            if (Timer < -80)
                            {
                                Timer = 40;
                                State = 0;
                                NPC.netUpdate = true;
                                Frame = 0;
                                NPC.frameCounter = 0;
                                NPC.velocity.X *= 0;
                            }
                        }
                    }
                    return false;
                case 2:// burrow reposition
                    {
                        NPC.dontTakeDamage = true;
                        float burrowTime = 60;
                        float unburrowTime = 90;

                        Timer++;

                        void Smoke(bool burst = false)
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
                                if (burst)
                                    vel *= 6f;

                                void SmokeParticle(Vector2 pos, Vector2 vel, Color dustColor, int lifeTime, float scale, float growRate)
                                {
                                    SmokeCloudParticle.EasySpawn(pos, vel, dustColor, lifeTime, 0.325f * scale, 1f * growRate);

                                    if (Main.rand.NextBool(4))
                                        CloudParticle.Spawn(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate);
                                }

                                SmokeParticle(pos, vel, Color.WhiteSmoke * 0.6f, 30, 1f, 0.25f);

                            }
                        }

                        if (Timer == 1)
                        {
                            NPC.damage = 0;
                            NPC.velocity = -Vector2.UnitY * 4;
                            NPC.noTileCollide = true;
                        }
                        if (Timer < burrowTime)
                        {
                            NPC.position = NPC.Center;
                            NPC.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                            NPC.Center = NPC.position;
                        }
                        else if (Timer == burrowTime)
                        {
                            NPC.noTileCollide = false;
                            if (NPC.HasPlayerTarget && NPC.Distance(Main.player[NPC.target].Center) < 16 * 1000)
                            {
                                Vector2 oldPos = NPC.Center;

                                NPC.Bottom = FargoSoulsUtil.FindGround(Main.player[NPC.target].Center, true) - Vector2.UnitY * 8;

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

                            if (Timer % 8 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Dig with { Pitch = -0.5f, Volume = 0.6f }, NPC.Center);
                            }
                        }
                        else
                        {
                            if (Timer == burrowTime + unburrowTime)
                            {
                                SoundEngine.PlaySound(FargosSoundRegistry.TyrantUnburrow with { Pitch = 0.2f, Volume = 0.3f });
                                for (int i = 0; i < 25; i++)
                                    Smoke(true);
                                NPC.noTileCollide = true;
                                NPC.position.Y += NPC.height;
                                NPC.velocity = -Vector2.UnitY * 8;
                                if (NPC.HasPlayerTarget)
                                    NPC.direction = NPC.spriteDirection = NPC.DirectionTo(Main.player[NPC.target].Center).X.NonZeroSign();
                            }
                            if (NPC.velocity.Y > 0)
                                NPC.noTileCollide = false;
                            NPC.Opacity += 0.1f;
                            if (NPC.Opacity >= 1 && NPC.velocity.Y > 0)
                            {
                                
                                NPC.damage = NPC.defDamage;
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
            int frameWidth = 114;


            int frameCount = Animation switch
            {
                1 => 10, // walk; loops
                2 => 5, // punch windup; transitions into spin
                3 => 4, // punch spin; loops
                4 => 9, // punch; transitions into idle
                _ => 3 // idle | midair
            };
            int animSpeed = AnimationSpeed;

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
            else if (Animation == 1)
            {

            }
            else if (Animation == 2)
            {
                animSpeed = 3;
                if (Frame >= frameCount - 1 && NPC.frameCounter >= animSpeed - 1)
                {
                    Animation = 3;
                    Frame = 0;
                    NPC.frameCounter = 0;
                }
            }
            else if (Animation == 3)
            {
                animSpeed = 3;
            }
            else if (Animation == 4)
            {
                animSpeed = 3;
                
                if (Frame >= frameCount - 1)
                {
                    Animation = 0;
                    Frame = 0;
                    NPC.frameCounter = 0;
                }
            }
            if (++NPC.frameCounter > animSpeed)
            {
                Frame++;
                NPC.frameCounter = 0;
            }

            if (Frame >= frameCount)
                Frame = 0;

            NPC.frame.X = (int)(Animation * frameWidth);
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
            Vector2 pos = NPC.GetDrawPosition() + Vector2.UnitY * -6f;

            if (NPC.IsABestiaryIconDummy)
                Animation = 1;

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, spef, 0);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Planks>(), 1, 3, 8));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
                FargoSoulsGlobalNPC.WorkshopSpawnDecrease += 3f;

            if (Main.dedServ)
                return;

            if (NPC.life <= 0)
            {
                for (int i = 1; i < 4; i++)
                {
                    int type = ModContent.Find<ModGore>(Mod.Name, "SquirrelBruteGore" + i).Type;
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, type, NPC.scale);
                }
            }
        }
    }
}
