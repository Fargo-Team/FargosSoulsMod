using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.ItemDropRules;
using FargowiltasSouls.Core.Systems;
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
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Terra
{
    [AutoloadBossHead]
    public class TerraChampion : ModNPC
    {
        private bool spawned;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NoMultiplayerSmoothingByType[NPC.type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
            NPC.AddDebuffImmunities([ModContent.BuffType<LeadPoisonBuff>()]); //duh doy
            NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                CustomTexturePath = $"FargowiltasSouls/Content/Bosses/Champions/Terra/{Name}_Still",
                Scale = 1.5f,
                Position = new Vector2(16 * 7 * 1.5f, 0),
                PortraitScale = 1.5f,
                PortraitPositionXOverride = 16 * 5 * 1.5f
            });
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 120;
            NPC.damage = 135;
            NPC.defense = 80;
            NPC.lifeMax = 115000;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(4, 50);
            NPC.npcSlots = 6;

            NPC.behindTiles = true;
            NPC.trapImmune = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            //NPC.damage = (int)(NPC.damage * 0.5f);
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            CooldownSlot = ImmunityCooldownID.Bosses;
            return NPC.Distance(FargoSoulsUtil.ClosestPointInHitbox(target, NPC.Center)) < 30 * NPC.scale;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
        }
        public ref float State => ref NPC.ai[1];
        public ref float Timer => ref NPC.ai[2];
        public ref float Counter => ref NPC.localAI[0];
        public ref float LightningDraw => ref NPC.localAI[1];

        public override void AI()
        {
            if (TerraChampionBody.GlobalHitCD > 0)
                TerraChampionBody.GlobalHitCD--;
            NPC.ai[3] = 0;
            if (!spawned) //just spawned
            {
                Timer = -30;
                NPC.netUpdate = true;

                spawned = true;
                NPC.TargetClosest(false);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    NPC.oldPos[i] = NPC.position;

                if (FargoSoulsUtil.HostCheck) //spawn segments
                {
                    int prev = NPC.whoAmI;
                    const int max = 99;
                    for (int i = 0; i < max; i++)
                    {
                        int type = i == max - 1 ? ModContent.NPCType<TerraChampionTail>() : ModContent.NPCType<TerraChampionBody>();
                        int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI);
                        if (n != Main.maxNPCs)
                        {
                            Main.npc[n].ai[1] = prev;
                            Main.npc[n].ai[3] = NPC.whoAmI;
                            Main.npc[n].realLife = NPC.whoAmI;

                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n);

                            prev = n;
                        }
                        else //can't spawn all segments
                        {
                            NPC.active = false;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
                            return;
                        }
                    }
                }
            }

            EModeGlobalNPC.championBoss = NPC.whoAmI;


            Player player = Main.player[NPC.target];
            if (NPC.HasValidTarget && player.Center.Y >= Main.worldSurface * 16 && !player.ZoneUnderworldHeight)
                NPC.timeLeft = 600;
            else if (NPC.Distance(player.Center) > 3000 && NPC.timeLeft <= 30)
            {
                NPC.active = false;
                return;
            }

            switch ((int)State)
            {
                case 0: // charges
                    {
                        NPC.rotation = NPC.velocity.ToRotation();
                        if (Counter == 0)
                            Counter = Main.rand.Next(3, 6);
                        if (Timer <= 0) // movement
                        {
                            WormMovement(player, 30.22f, 0.522f, 0.8f);
                            Timer--;
                            if (Timer < -30)
                            {
                                if (Counter > 1)
                                {
                                    if (NPC.Distance(player.Center) < 720)
                                        Timer = 1;
                                }
                                else
                                {
                                    // choose attack;
                                    Counter = 0;
                                    Timer = 0;
                                    State++;
                                    NPC.TargetClosest(false);
                                    NPC.netUpdate = true;
                                }
                            }
                        }
                        else // charge
                        {
                            Timer++;
                            float telegraph = 45f;
                            float chargeTime = 35;
                            if (Timer < telegraph)
                            {
                                NPC.velocity *= 0.85f;
                                NPC.velocity += NPC.DirectionTo(player.Center);
                                NPC.rotation += Main.rand.NextFloat(-1, 1) * 0.1f;
                            }
                            else if (Timer == telegraph)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, NPC.Center);
                            }
                            else if (Timer < telegraph + chargeTime)
                            {
                                NPC.velocity += NPC.velocity.SafeNormalize(Vector2.Zero) * 3f;
                                NPC.velocity = NPC.velocity.ClampLength(0, 50f);

                                if (Timer % 2 == 0 && ModeHandler.EternityMode)
                                {
                                    for (int i = -1; i <= 1; i += 2)
                                    {
                                        if (FargoSoulsUtil.HostCheck)
                                        {
                                            Vector2 offs = new Vector2(77, -41) * NPC.scale; // from horns
                                            offs.Y *= i;
                                            float spd = ModeHandler.MasochistMode ? 32f : 22f;
                                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + NPC.velocity - offs.RotatedBy(NPC.rotation), NPC.velocity.RotatedBy(MathHelper.PiOver2 * i).SafeNormalize(Vector2.Zero) * spd, ModContent.ProjectileType<TerraInferno>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer);
                                        }
                                    }
                                }
                                        
                            }
                            else
                            {
                                Counter--;
                                Timer = 0;
                            }
                        }

                    }
                    break;
                case 1: // slam
                    {
                        NPC.rotation = NPC.velocity.ToRotation();
                        if (Counter < 2)
                        {
                            for (int i = 0; i < 2; i++)
                            {
                                Vector2 dustTarget = NPC.Center + NPC.velocity;
                                float f = Main.rand.NextFloat() * MathHelper.TwoPi;
                                float num2 = Main.rand.NextFloat();
                                Vector2 vel = (f - MathHelper.Pi).ToRotationVector2() * (2f * 4f + 8f * num2 * 8f);
                                ParticleSpawnSettings p = new() { SpawnPosition = dustTarget + f.ToRotationVector2() * (40 * 4f + 40 * num2 * 8f), Velocity = vel * 0.6f, DrawColor = Color.Cyan * 0.7f, Lifetime = 40, AdjustToLightColor = true, Scale = new(1f, 2f), Rotation = vel.ToRotation() + MathHelper.PiOver2 };
                                SparkParticleEmitter.SpawnSparkWithBloom(p, Color.Yellow, 0.1f, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeProjectiles);
                            }
                        }

                        if (Counter == 0) // go diagonally top left of player
                        {
                            Vector2 desiredPos = player.Center - Vector2.UnitY * 800 + Vector2.UnitX * 1200 * player.DirectionTo(NPC.Center).X.NonZeroSign();
                            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 1f, 1f, false);

                            if (NPC.Distance(desiredPos) < 300)
                            {
                                Counter = 1;
                                NPC.netUpdate = true;
                            }
                        }
                        else if (Counter == 1) // go above player
                        {
                            Vector2 desiredPos = player.Center - Vector2.UnitY * 800;
                            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 1f, 1f, false);

                            if (NPC.Distance(desiredPos) < 120)
                            {
                                Timer = 0;
                                Counter = 2;
                                NPC.netUpdate = true;

                                SoundEngine.PlaySound(FargosSoundRegistry.RumbleShort with { Volume = 0.5f }, NPC.Center);
                                SoundEngine.PlaySound(SoundID.Item94 with { Pitch = 0.5f }, NPC.Center);
                                if (Main.LocalPlayer.active)
                                    CameraSystem.StartScreenshake(NPC.Center, 4, 16);
                            }
                        }
                        else if (Counter == 2) // slam down
                        {
                            Timer++;
                            float wait = 8f;
                            float slam = 70f;
                            float endlag = 45f;

                            if (Timer < wait + 10 + slam)
                            {
                                if (LightningDraw < 1)
                                    LightningDraw += 0.05f;
                            }

                            if (Timer < wait)
                            {
                                NPC.velocity *= 0.8f;

                                for (int i = 0; i < 8; i++)
                                {
                                    SmokeCloudParticle.EasySpawn(Main.rand.NextVector2FromRectangle(NPC.Hitbox), Vector2.UnitY * Main.rand.NextFloat(10f, 60f), Color.Lerp(Color.DarkGray, Color.Brown, 0.2f), 40, 0.55f, 1f);
                                }
                                
                            }
                            else if (Timer < wait + slam)
                            {
                                if (Timer == wait + 10)
                                    SoundEngine.PlaySound(FargosSoundRegistry.Thunder with { Pitch = 0.5f, Volume = 0.6f}, NPC.Center);

                                NPC.velocity.Y += 1.33f;
                                if (NPC.velocity.Y > 60f)
                                    NPC.velocity.Y = 60f;

                                int freq = ModeHandler.EternityMode ? 4 : 8;
                                if (Timer > 24 && (Timer % freq == 0 || Timer % freq == freq / 2))
                                {
                                    SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                                    if (FargoSoulsUtil.HostCheck)
                                    {
                                        int dir = (Timer % freq == freq / 2 ? -1 : 1) * -NPC.velocity.X.NonZeroSign();
                                        Vector2 offs = new Vector2(77, -41) * NPC.scale; // from horns
                                        offs.Y *= dir;
                                        float spd = 3f;
                                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + NPC.velocity - offs.RotatedBy(NPC.rotation), NPC.velocity.RotatedBy(MathHelper.PiOver2 * dir).SafeNormalize(Vector2.Zero) * spd, ModContent.ProjectileType<HostileLightning>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer, NPC.velocity.RotatedBy(MathHelper.PiOver2 * dir).SafeNormalize(Vector2.Zero).ToRotation(), Main.rand.NextBool() ? -0.6f : 0.6f);
                                    }
                                }
                            }
                            else if (Timer < wait + slam + endlag)
                            {
                                if (LightningDraw > 0)
                                    LightningDraw -= 0.05f;
                                WormMovement(player, 20f, 0.4f, 0.4f);
                            }
                            else
                            {
                                State++;
                                Counter = 0;
                                Timer = -30;
                                LightningDraw = 0;
                                NPC.TargetClosest(false);
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;

                case 2: // coil
                    {
                        NPC.rotation = NPC.velocity.ToRotation();
                        if (Counter == 0) // get into position
                        {
                            WormMovement(player, 20f, 0.522f, 0.8f);

                            if (NPC.Distance(player.Center) < 600)
                            {
                                Counter = 1;
                            }
                        }
                        if (Counter == 1) // coil
                        {
                            float coilTime = 60 * 6;
                            Vector2 desiredPos = player.Center;
                            desiredPos += player.DirectionTo(NPC.Center).RotatedBy(MathHelper.PiOver2 * 0.2f) * 600;

                            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 3f, 3f, false);
                            Timer++;
                            int freq = ModeHandler.MasochistMode ? 9 : ModeHandler.EternityMode ? 12 : 15;
                            freq *= 2;

                            if (Timer > 100 && Timer % freq == 0)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    List<int> ids = Enumerable.Range(0, Main.npc.Length - 1).ToList();

                                    //fisher yates shuffle
                                    for (int i = ids.Count - 1; i > 0; i--)
                                    {
                                        int j = Main.rand.Next(i + 1);
                                        (ids[i], ids[j]) = (ids[j], ids[i]);
                                    }

                                    foreach (var id in ids)
                                    {
                                        var n = Main.npc[id];
                                        if ((n.TypeAlive<TerraChampionBody>() || n.TypeAlive<TerraChampion>() || n.TypeAlive<TerraChampionTail>()) && Math.Abs(n.Center.X - player.Center.X) < 160 && n.Center.Y < player.Center.Y)
                                        {
                                            Projectile.NewProjectile(NPC.GetSource_FromThis(), n.Center, Vector2.Zero, ModContent.ProjectileType<TerraDebris>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer);
                                            break;
                                        }
                                    }
                                }
                            }

                            if (Timer > coilTime)
                            {
                                Counter = 2;
                                Timer = 0;
                            }
                        }
                        if (Counter == 2)
                        {
                            if (++Timer > 30)
                            {
                                State = 0;
                                Counter = 0;
                                Timer = -30;
                                NPC.TargetClosest(false);
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;

                default:
                    State = 0;
                    goto case 0;
            }

            NPC.netUpdate = true;
            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 dustOffset = new Vector2(77, 41 * i) * NPC.scale; //dust from horns
                int randvel = Math.Min(4, (int)(NPC.velocity.Length() / 10f));
                ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center + NPC.velocity - dustOffset.RotatedBy(NPC.rotation), Velocity = -NPC.velocity * 0.4f + Main.rand.NextVector2Circular(randvel, randvel), DrawColor = LightningDraw >= 0.5f ? Color.Cyan : Color.OrangeRed, Scale = new(0.33f, 0.75f), Lifetime = 30 };
                if (Main.rand.NextBool())
                    SparkParticleEmitter.SpawnSpark(p, easingFunction: Easing.InExpo);
                else SparkParticleEmitter.SpawnGravitySpark(p, 0.2f);
            }

            int pastPos = NPCID.Sets.TrailCacheLength[NPC.type] - (int)NPC.ai[3] - 1; //ai3 check is to trace better and coil tightly
            Vector2 myPosAfterVelocity = NPC.position + NPC.velocity;
            if ((myPosAfterVelocity - NPC.oldPos[pastPos - 1]).Length() > 45 * NPC.scale / 1.5f * 1.25f)
            {
                NPC.oldPos[pastPos - 1] = myPosAfterVelocity + Vector2.Normalize(NPC.oldPos[pastPos - 1] - myPosAfterVelocity) * 45 * NPC.scale / 1.5f * 1.25f;
            }
        }


        private void WormMovement(Player player, float maxSpeed, float turnSpeed, float accel)
        {
            if (!player.active || player.dead || player.Center.Y < Main.worldSurface * 16 || player.ZoneUnderworldHeight) //despawn code
            {
                NPC.TargetClosest(false);
                if (NPC.timeLeft > 30)
                    NPC.timeLeft = 30;
                NPC.velocity.Y += 1f;
                NPC.rotation = NPC.velocity.ToRotation();
                return;
            }

            float comparisonSpeed = player.velocity.Length() * 1.5f;
            float rotationDifference = MathHelper.WrapAngle(NPC.velocity.ToRotation() - NPC.SafeDirectionTo(player.Center).ToRotation());
            bool inFrontOfMe = Math.Abs(rotationDifference) < MathHelper.ToRadians(90 / 2);
            if (maxSpeed < comparisonSpeed && inFrontOfMe) //player is moving faster than my top speed
            {
                maxSpeed = comparisonSpeed; //outspeed them
            }

            if (NPC.Distance(player.Center) > 1600f) //better turning when out of range
            {
                turnSpeed *= 2f;
                accel *= 2f;

                if (inFrontOfMe && maxSpeed < 30f) //much higher top speed to return to the fight
                    maxSpeed = 30f;
            }

            if (NPC.velocity.Length() > maxSpeed) //decelerate if over top speed
                NPC.velocity *= 0.975f;

            Vector2 target = player.Center;
            float num17 = target.X;
            float num18 = target.Y;

            float num21 = num17 - NPC.Center.X;
            float num22 = num18 - NPC.Center.Y;
            float num23 = (float)Math.Sqrt((double)num21 * (double)num21 + (double)num22 * (double)num22);

            //ground movement code but it always runs
            float num2 = (float)Math.Sqrt(num21 * num21 + num22 * num22);
            float num3 = Math.Abs(num21);
            float num4 = Math.Abs(num22);
            float num5 = maxSpeed / num2;
            float num6 = num21 * num5;
            float num7 = num22 * num5;
            if ((NPC.velocity.X > 0f && num6 > 0f || NPC.velocity.X < 0f && num6 < 0f) && (NPC.velocity.Y > 0f && num7 > 0f || NPC.velocity.Y < 0f && num7 < 0f))
            {
                if (NPC.velocity.X < num6)
                    NPC.velocity.X += accel;
                else if (NPC.velocity.X > num6)
                    NPC.velocity.X -= accel;
                if (NPC.velocity.Y < num7)
                    NPC.velocity.Y += accel;
                else if (NPC.velocity.Y > num7)
                    NPC.velocity.Y -= accel;
            }
            if (NPC.velocity.X > 0f && num6 > 0f || NPC.velocity.X < 0f && num6 < 0f || NPC.velocity.Y > 0f && num7 > 0f || NPC.velocity.Y < 0f && num7 < 0f)
            {
                if (NPC.velocity.X < num6)
                    NPC.velocity.X += turnSpeed;
                else if (NPC.velocity.X > num6)
                    NPC.velocity.X -= turnSpeed;
                if (NPC.velocity.Y < num7)
                    NPC.velocity.Y += turnSpeed;
                else if (NPC.velocity.Y > num7)
                    NPC.velocity.Y -= turnSpeed;

                if (Math.Abs(num7) < maxSpeed * 0.2f && (NPC.velocity.X > 0f && num6 < 0f || NPC.velocity.X < 0f && num6 > 0f))
                {
                    if (NPC.velocity.Y > 0f)
                        NPC.velocity.Y += turnSpeed * 2f;
                    else
                        NPC.velocity.Y -= turnSpeed * 2f;
                }
                if (Math.Abs(num6) < maxSpeed * 0.2f && (NPC.velocity.Y > 0f && num7 < 0f || NPC.velocity.Y < 0f && num7 > 0f))
                {
                    if (NPC.velocity.X > 0f)
                        NPC.velocity.X += turnSpeed * 2f;
                    else
                        NPC.velocity.X -= turnSpeed * 2f;
                }
            }
            else if (num3 > num4)
            {
                if (NPC.velocity.X < num6)
                    NPC.velocity.X += turnSpeed * 1.1f;
                else if (NPC.velocity.X > num6)
                    NPC.velocity.X -= turnSpeed * 1.1f;

                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < maxSpeed * 0.5f)
                {
                    if (NPC.velocity.Y > 0f)
                        NPC.velocity.Y += turnSpeed;
                    else
                        NPC.velocity.Y -= turnSpeed;
                }
            }
            else
            {
                if (NPC.velocity.Y < num7)
                    NPC.velocity.Y += turnSpeed * 1.1f;
                else if (NPC.velocity.Y > num7)
                    NPC.velocity.Y -= turnSpeed * 1.1f;

                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < maxSpeed * 0.5f)
                {
                    if (NPC.velocity.X > 0f)
                        NPC.velocity.X += turnSpeed;
                    else
                        NPC.velocity.X -= turnSpeed;
                }
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 1; i <= 3; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TerraGore{i}").Type, NPC.scale);
                }
            }
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }

        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TerraChampion], -1);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TerraMask>(), 7));

            npcLoot.Add(new ChampionEnchDropRule(BaseForce.EnchantsIn<TerraForce>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<TerraChampionRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<MostlyOrdinaryRock>(), 4));
        }

        public override void BossHeadRotation(ref float rotation)
        {
            rotation = NPC.rotation;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = NPC.frame;//new Rectangle(0, y3, texture2D13.Width, turnSpeed6);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture2D13, NPC.GetDrawPosition(), rectangle, NPC.GetNPCColorTintedByBuffs(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0);
            Texture2D glowmask = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/Champions/Terra/TerraChampion_Glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Main.EntitySpriteDraw(glowmask, NPC.GetDrawPosition(), rectangle, NPC.GetNPCColorTintedByBuffs(Color.White), NPC.rotation, origin2, NPC.scale, effects, 0);

            //lightning dash
            if (LightningDraw > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.CyanDye);
                shader.Apply(NPC, new Terraria.DataStructures.DrawData?());
                Main.spriteBatch.Draw(glowmask, NPC.GetDrawPosition(), rectangle, Color.White * LightningDraw, NPC.rotation, origin2, NPC.scale, effects, 0);
                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }
}
