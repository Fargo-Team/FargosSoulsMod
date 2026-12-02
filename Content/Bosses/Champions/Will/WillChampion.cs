using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Plantera;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.ItemDropRules;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    [AutoloadBossHead]
    public class WillChampion : ModNPC
    {
        public bool spawned;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.TrailCacheLength[NPC.type] = 12;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
            NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;

            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
                    BuffID.OnFire
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Position = new Vector2(16 * 3.5f, 16 * -1.5f),
                PortraitPositionXOverride = 0,
                PortraitPositionYOverride = -12
            });
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }

        public override void SetDefaults()
        {
            NPC.width = 150;
            NPC.height = 100;
            NPC.damage = 120;
            NPC.defense = 80;
            NPC.lifeMax = 210000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(7);
            NPC.npcSlots = 6;

            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            CooldownSlot = ImmunityCooldownID.Bosses;
            return NPC.Distance(target.Center) < 120;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
            writer.Write(NPC.localAI[2]);
            writer.Write(NPC.localAI[3]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
        }

        public override void AI()
        {
            if (!spawned)
            {
                NPC.TargetClosest(false);
                Movement(Main.player[NPC.target].Center, 0.8f, 32f);
                if (NPC.Distance(Main.player[NPC.target].Center) < 750f)
                {
                    spawned = true;
                    NPC.ai[2] = 4; //start with a bomb
                    NPC.velocity /= 2;
                    NPC.netUpdate = true;
                }
                else
                {
                    return;
                }
            }

            EModeGlobalNPC.championBoss = NPC.whoAmI;

            if (!NPC.HasValidTarget)
                NPC.TargetClosest(false);

            Player player = Main.player[NPC.target];

            if (NPC.HasValidTarget && NPC.Distance(player.Center) < 2500)
                NPC.timeLeft = 600;
            else if (NPC.Distance(player.Center) > 3000 && NPC.timeLeft <= 30)
            {
                NPC.active = false;
                return;
            }

            if (NPC.localAI[2] == 0 && NPC.life < NPC.lifeMax * .66)
            {
                NPC.localAI[2] = 1;
                NPC.ai[0] = -1;
                NPC.ai[1] = 0;
                NPC.ai[2] = 0;
                NPC.localAI[0] = 0;
                NPC.netUpdate = true;
            }
            else if (NPC.localAI[3] == 0 && NPC.life < NPC.lifeMax * .33)
            {
                NPC.localAI[3] = 1;
                NPC.ai[0] = -1;
                NPC.ai[1] = 0;
                NPC.ai[2] = 0;
                NPC.localAI[0] = 0;
                NPC.netUpdate = true;
            }

            NPC.damage = NPC.defDamage;

            switch ((int)NPC.ai[0])
            {
                case -1:
                    {
                        if (!NPC.HasValidTarget)
                            NPC.TargetClosest();

                        NPC.damage = 0;
                        NPC.dontTakeDamage = true;

                        Vector2 vel = player.Center - NPC.Center;
                        NPC.rotation = vel.ToRotation();

                        const float moveSpeed = 0.25f;

                        if (vel.X > 0) //im on left side of target
                        {
                            vel.X -= 450;
                            NPC.direction = NPC.spriteDirection = 1;
                        }
                        else //im on right side of target
                        {
                            vel.X += 450;
                            NPC.direction = NPC.spriteDirection = -1;
                        }
                        vel.Y -= 200f;
                        vel.Normalize();
                        vel *= 16f;
                        if (NPC.velocity.X < vel.X)
                        {
                            NPC.velocity.X += moveSpeed;
                            if (NPC.velocity.X < 0 && vel.X > 0)
                                NPC.velocity.X += moveSpeed;
                        }
                        else if (NPC.velocity.X > vel.X)
                        {
                            NPC.velocity.X -= moveSpeed;
                            if (NPC.velocity.X > 0 && vel.X < 0)
                                NPC.velocity.X -= moveSpeed;
                        }
                        if (NPC.velocity.Y < vel.Y)
                        {
                            NPC.velocity.Y += moveSpeed;
                            if (NPC.velocity.Y < 0 && vel.Y > 0)
                                NPC.velocity.Y += moveSpeed;
                        }
                        else if (NPC.velocity.Y > vel.Y)
                        {
                            NPC.velocity.Y -= moveSpeed;
                            if (NPC.velocity.Y > 0 && vel.Y < 0)
                                NPC.velocity.Y -= moveSpeed;
                        }

                        if (++NPC.ai[2] >= 60)
                        {
                            NPC.ai[2] = 0;
                            NPC.localAI[0] = NPC.localAI[0] > 0 ? -1 : 1;

                            if (NPC.ai[1] <= 420)
                            {
                                int delay = NPC.ai[1] < 70 ? 30 : 0; // extra half second on first volley
                                if (delay > 0)
                                    NPC.ai[2] = -delay;

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int max = ModeHandler.EternityMode ? 10 : 8;
                                    float offset = NPC.localAI[0] > 0 && player.velocity != Vector2.Zero //aim to intercept
                                        ? Main.rand.NextFloat((float)Math.PI * 2) : player.velocity.ToRotation();

                                    float spin = 0f;
                                    if (ModeHandler.MasochistMode) // evil spin
                                    {
                                        spin = Main.rand.NextBool() ? 1 : -1;
                                        spin *= MathF.Tau / 280;
                                    }

                                    for (int i = 0; i < max; i++)
                                    {
                                        float rotation = offset + (float)Math.PI * 2 / max * i;
                                        Projectile.NewProjectile(NPC.GetSource_FromThis(), player.Center + 450 * Vector2.UnitX.RotatedBy(rotation), Vector2.Zero,
                                            ModContent.ProjectileType<WillJavelin2>(), NPC.defDamage / 4, 0f, Main.myPlayer, spin, rotation + (float)Math.PI, ai2: -delay);
                                    }
                                }
                            }
                        }

                        if (++NPC.ai[1] == 1)
                        {
                            SoundEngine.PlaySound(SoundID.Item4, NPC.Center);

                            for (int i = 0; i < Main.maxProjectiles; i++) //purge leftover bombs and spears
                            {
                                if (Main.projectile[i].active && Main.projectile[i].hostile
                                    && (Main.projectile[i].type == ModContent.ProjectileType<WillBomb>()
                                    || Main.projectile[i].type == ModContent.ProjectileType<WillJavelin>()))
                                {
                                    Main.projectile[i].Kill();
                                }
                            }

                            NPC.alpha = 200;
                            if (FargoSoulsUtil.HostCheck)
                            {
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.SafeDirectionTo(player.Center) * 12f, ModContent.ProjectileType<WillBomb>(), NPC.defDamage / 4, 0f, Main.myPlayer, 12f / 40f, NPC.whoAmI);
                            }

                            if (FargoSoulsUtil.HostCheck)
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<Projectiles.GlowRing>(), 0, 0f, Main.myPlayer, NPC.whoAmI, -6);
                        }
                        else if (NPC.ai[1] > 480)
                        {
                            NPC.ai[0]++;
                            NPC.ai[1] = 0;
                            NPC.ai[2] = 0;
                            NPC.localAI[0] = 0;
                            NPC.localAI[1] = 0;
                            NPC.alpha = 0;
                            NPC.netUpdate = true;
                        }
                    }
                    break;

                case 0: //float at player
                    NPC.dontTakeDamage = false;

                    if (!player.active || player.dead || Vector2.Distance(NPC.Center, player.Center) > 2500f) //despawn code
                    {
                        if (NPC.timeLeft > 30)
                            NPC.timeLeft = 30;

                        NPC.noTileCollide = true;
                        NPC.noGravity = true;
                        NPC.velocity.Y -= 1f;

                        return;
                    }
                    else
                    {
                        if (++NPC.ai[1] > 45f) //time to progress
                        {
                            NPC.TargetClosest(false);

                            NPC.ai[0]++;
                            NPC.ai[1] = 0;
                            //NPC.ai[2] = 0;
                            //NPC.ai[3] = 0;
                            NPC.netUpdate = true;

                            if (++NPC.ai[2] > 4) //decide next action
                            {
                                NPC.ai[2] = 0;
                                if (++NPC.ai[3] > 3) //count which attack to do next
                                    NPC.ai[3] = 1;
                                NPC.ai[0] += NPC.ai[3];
                            }
                            else //actually just dash
                            {
                                NPC.velocity = NPC.SafeDirectionTo(player.Center) * 33f;

                                int duration = 38;
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + WillDashTrail.Offset(NPC), Vector2.Zero, ModContent.ProjectileType<WillDashTrail>(), 0, 0, Main.myPlayer, NPC.whoAmI, duration);

                                SoundEngine.PlaySound(FargosSoundRegistry.GenericDash, NPC.Center);


                                if (ModeHandler.MasochistMode) // evil
                                {   
                                    // dont spawn javelins while typhoons are alive
                                    foreach (var projectile in Main.ActiveProjectiles)
                                    {
                                        if (projectile.Alive() && projectile.type == ModContent.ProjectileType<WillTyphoon>())
                                        {
                                            return;
                                        }
                                    }

                                    if (FargoSoulsUtil.HostCheck)
                                    {
                                        int max = 3;
                                        float offset = player.velocity == Vector2.Zero //aim to intercept
                                            ? Main.rand.NextFloat((float)Math.PI * 2) : player.velocity.ToRotation();

                                        for (int i = 0; i < max; i++)
                                        {
                                            float rotation = offset + (float)Math.PI * 2 / max * i;
                                            Projectile.NewProjectile(NPC.GetSource_FromThis(), player.Center + 450 * Vector2.UnitX.RotatedBy(rotation), Vector2.Zero,
                                                ModContent.ProjectileType<WillJavelin2>(), NPC.defDamage / 4, 0f, Main.myPlayer, 0f, rotation + (float)Math.PI, ai2: 0);
                                        }
                                    }
                                }
                            }
                        }
                        else //regular movement
                        {
                            Vector2 vel = player.Center - NPC.Center;
                            NPC.rotation = vel.ToRotation();

                            const float moveSpeed = 2f;

                            if (vel.X > 0) //im on left side of target
                            {
                                vel.X -= 450;
                                NPC.direction = NPC.spriteDirection = 1;
                            }
                            else //im on right side of target
                            {
                                vel.X += 450;
                                NPC.direction = NPC.spriteDirection = -1;
                            }
                            vel.Y -= 200f;
                            vel.Normalize();
                            vel *= 20f;
                            if (NPC.velocity.X < vel.X)
                            {
                                NPC.velocity.X += moveSpeed;
                                if (NPC.velocity.X < 0 && vel.X > 0)
                                    NPC.velocity.X += moveSpeed;
                            }
                            else if (NPC.velocity.X > vel.X)
                            {
                                NPC.velocity.X -= moveSpeed;
                                if (NPC.velocity.X > 0 && vel.X < 0)
                                    NPC.velocity.X -= moveSpeed;
                            }
                            if (NPC.velocity.Y < vel.Y)
                            {
                                NPC.velocity.Y += moveSpeed;
                                if (NPC.velocity.Y < 0 && vel.Y > 0)
                                    NPC.velocity.Y += moveSpeed;
                            }
                            else if (NPC.velocity.Y > vel.Y)
                            {
                                NPC.velocity.Y -= moveSpeed;
                                if (NPC.velocity.Y > 0 && vel.Y < 0)
                                    NPC.velocity.Y -= moveSpeed;
                            }
                        }
                    }
                    break;

                case 1: //dashing
                    NPC.rotation = NPC.velocity.ToRotation();
                    NPC.direction = NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;

                    if (--NPC.localAI[0] < 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item20 with { MaxInstances = 10, Pitch = 0.5f }, NPC.Center);
                        NPC.localAI[0] = 2;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -1; i <= 1; i += 2)
                            {
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, 1.5f * Vector2.Normalize(NPC.velocity).RotatedBy(MathHelper.PiOver2 * i),
                                    ModContent.ProjectileType<WillFireball2>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                            }
                        }
                    }

                    if (++NPC.ai[1] > 30)
                    {
                        NPC.ai[0]--; //return to previous step
                        NPC.ai[1] = 0;
                        //NPC.ai[2] = 0;
                        //NPC.ai[3] = 0;
                        NPC.localAI[0] = 2;
                        NPC.netUpdate = true;
                    }

                    break;

                case 2: //arena bomb
                    NPC.velocity *= 0.975f;
                    NPC.rotation = NPC.SafeDirectionTo(player.Center).ToRotation();
                    NPC.direction = NPC.spriteDirection = NPC.Center.X < player.Center.X ? 1 : -1;

                    if (++NPC.ai[1] == 30) //spawn bomb
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.NukeBeep with { Pitch = 0.2f }, NPC.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, NPC.SafeDirectionTo(player.Center) * 12f, ModContent.ProjectileType<WillBomb>(), NPC.defDamage / 4, 0f, Main.myPlayer, 12f / 40f, NPC.whoAmI);
                        }
                    }
                    else if (NPC.ai[1] > 120)
                    {
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 3: //spear barrage
                    {
                        Vector2 vel = player.Center - NPC.Center;
                        NPC.rotation = vel.ToRotation();

                        const float moveSpeed = 0.25f;

                        if (vel.X > 0) //im on left side of target
                        {
                            vel.X -= 450;
                            NPC.direction = NPC.spriteDirection = 1;
                        }
                        else //im on right side of target
                        {
                            vel.X += 450;
                            NPC.direction = NPC.spriteDirection = -1;
                        }
                        vel.Y -= 200f;
                        vel.Normalize();
                        vel *= 16f;
                        if (NPC.velocity.X < vel.X)
                        {
                            NPC.velocity.X += moveSpeed;
                            if (NPC.velocity.X < 0 && vel.X > 0)
                                NPC.velocity.X += moveSpeed;
                        }
                        else if (NPC.velocity.X > vel.X)
                        {
                            NPC.velocity.X -= moveSpeed;
                            if (NPC.velocity.X > 0 && vel.X < 0)
                                NPC.velocity.X -= moveSpeed;
                        }
                        if (NPC.velocity.Y < vel.Y)
                        {
                            NPC.velocity.Y += moveSpeed;
                            if (NPC.velocity.Y < 0 && vel.Y > 0)
                                NPC.velocity.Y += moveSpeed;
                        }
                        else if (NPC.velocity.Y > vel.Y)
                        {
                            NPC.velocity.Y -= moveSpeed;
                            if (NPC.velocity.Y > 0 && vel.Y < 0)
                                NPC.velocity.Y -= moveSpeed;
                        }

                        if (--NPC.localAI[0] < 0)
                        {
                            NPC.localAI[0] = 40;

                            if (NPC.ai[1] < 110)
                            {
                                SoundEngine.PlaySound(FargosSoundRegistry.BaronLaserTelegraph with { Pitch = 0.66f, MaxInstances = 3}, NPC.Center);

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    for (int i = 0; i < 15; i++)
                                    {
                                        const int time = 120;
                                        float speed = Main.rand.NextFloat(240, 720) / time * 2f;
                                        Vector2 velocity = speed * NPC.DirectionFrom(player.Center).RotatedByRandom(MathHelper.PiOver2);
                                        float ai1 = speed / time;
                                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, velocity, ModContent.ProjectileType<WillJavelin>(), NPC.defDamage / 4, 0f, Main.myPlayer, 0f, ai1);
                                    }
                                }
                            }
                        }

                        if (++NPC.ai[1] > 150)
                        {
                            NPC.ai[0] = 0;
                            NPC.ai[1] = 0;
                            NPC.localAI[0] = 0;
                            NPC.netUpdate = true;
                        }
                    }
                    break;

                case 4: //fireballs
                    {
                        int telegraphTime = ModeHandler.MasochistMode ? 25 : 45;
                        Vector2 vel = player.Center - NPC.Center;
                        NPC.rotation = vel.ToRotation();

                        const float moveSpeed = 0.25f;

                        if (vel.X > 0) //im on left side of target
                        {
                            vel.X -= 550;
                            NPC.direction = NPC.spriteDirection = 1;
                        }
                        else //im on right side of target
                        {
                            vel.X += 550;
                            NPC.direction = NPC.spriteDirection = -1;
                        }
                        vel.Y -= 250f;
                        vel.Normalize();
                        vel *= 16f;
                        if (NPC.velocity.X < vel.X)
                        {
                            NPC.velocity.X += moveSpeed;
                            if (NPC.velocity.X < 0 && vel.X > 0)
                                NPC.velocity.X += moveSpeed;
                        }
                        else if (NPC.velocity.X > vel.X)
                        {
                            NPC.velocity.X -= moveSpeed;
                            if (NPC.velocity.X > 0 && vel.X < 0)
                                NPC.velocity.X -= moveSpeed;
                        }
                        if (NPC.velocity.Y < vel.Y)
                        {
                            NPC.velocity.Y += moveSpeed;
                            if (NPC.velocity.Y < 0 && vel.Y > 0)
                                NPC.velocity.Y += moveSpeed;
                        }
                        else if (NPC.velocity.Y > vel.Y)
                        {
                            NPC.velocity.Y -= moveSpeed;
                            if (NPC.velocity.Y > 0 && vel.Y < 0)
                                NPC.velocity.Y -= moveSpeed;
                        }

                        if (NPC.ai[1] <= telegraphTime)
                        {
                            for (int i = 0; i < 1; i++)
                            {
                                Vector2 spawn = new(40, 50);
                                if (NPC.direction < 0)
                                {
                                    spawn.X *= -1;
                                    spawn = spawn.RotatedBy(Math.PI);
                                }
                                spawn = spawn.RotatedBy(NPC.rotation);
                                spawn += NPC.Center;
                                Vector2 projVel = NPC.SafeDirectionTo(player.Center).RotatedBy((Main.rand.NextDouble() - 0.5) * Math.PI / 10);
                                projVel.Normalize();
                                projVel *= Main.rand.NextFloat(8f, 12f);
                                SparkParticleEmitter.SpawnSpark(new() { SpawnPosition = spawn - Vector2.One * 15 + Main.rand.NextVector2Circular(30, 30), Velocity = projVel * 2f, Lifetime = 15, Scale = new(0.5f, 1.5f), AdjustToLightColor = false, DrawColor = Color.DarkGoldenrod });
                                /*int d = Dust.NewDust(spawn - Vector2.One * 15, 30, 30, DustID.InfernoFork, projVel.X * 2, projVel.Y * 2, 100, new Color(), 2f);
                                Main.dust[d].noGravity = true;*/
                            }
                        }
                        else
                        {
                            if (++NPC.localAI[0] > 3)
                            {
                                NPC.localAI[0] = 0;
                                if (FargoSoulsUtil.HostCheck && NPC.ai[1] < 90) //shoot fireball
                                {
                                    SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
                                    Vector2 spawn = new(40, 50);
                                    if (NPC.direction < 0)
                                    {
                                        spawn.X *= -1;
                                        spawn = spawn.RotatedBy(Math.PI);
                                    }
                                    spawn = spawn.RotatedBy(NPC.rotation);
                                    spawn += NPC.Center;
                                    Vector2 projVel = NPC.SafeDirectionTo(player.Center).RotatedBy((Main.rand.NextDouble() - 0.5) * Math.PI / 10);
                                    projVel.Normalize();
                                    projVel *= Main.rand.NextFloat(8f, 12f);
                                    int type = ProjectileID.CultistBossFireBall;
                                    if (Main.rand.NextBool())
                                    {
                                        type = ModContent.ProjectileType<WillArrow>();
                                        projVel *= 2.5f;
                                    }
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), spawn, projVel, type, NPC.defDamage / 4, 0f, Main.myPlayer);
                                }
                            }
                        }

                        if (--NPC.localAI[1] < 0)
                        {
                            NPC.localAI[1] = 35;

                            if (FargoSoulsUtil.HostCheck)
                            {
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), new Vector2(player.Center.X, Math.Max(600f, player.Center.Y - 2000f)), Vector2.UnitY, ModContent.ProjectileType<WillDeathraySmall>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer, player.Center.X, NPC.whoAmI);
                            }
                        }

                        if (++NPC.ai[1] == 1)
                        {
                            SoundEngine.PlaySound(FargosSoundRegistry.BaronRoar with { Pitch = 0.72f }, NPC.Center);
                        }
                        else if (NPC.ai[1] > telegraphTime + 120)
                        {
                            NPC.ai[0] = 0;
                            NPC.ai[1] = 0;
                            NPC.localAI[0] = 0;
                            NPC.netUpdate = true;
                        }
                    }
                    break;

                default:
                    NPC.ai[0] = 0;
                    goto case 0;
            }

            if (NPC.spriteDirection < 0)
                NPC.rotation += (float)Math.PI;
        }

        private void Movement(Vector2 targetPos, float speedModifier, float cap = 12f)
        {
            if (NPC.Center.X < targetPos.X)
            {
                NPC.velocity.X += speedModifier;
                if (NPC.velocity.X < 0)
                    NPC.velocity.X += speedModifier * 2;
            }
            else
            {
                NPC.velocity.X -= speedModifier;
                if (NPC.velocity.X > 0)
                    NPC.velocity.X -= speedModifier * 2;
            }
            if (NPC.Center.Y < targetPos.Y)
            {
                NPC.velocity.Y += speedModifier;
                if (NPC.velocity.Y < 0)
                    NPC.velocity.Y += speedModifier * 2;
            }
            else
            {
                NPC.velocity.Y -= speedModifier;
                if (NPC.velocity.Y > 0)
                    NPC.velocity.Y -= speedModifier * 2;
            }
            if (Math.Abs(NPC.velocity.X) > cap)
                NPC.velocity.X = cap * Math.Sign(NPC.velocity.X);
            if (Math.Abs(NPC.velocity.Y) > cap)
                NPC.velocity.Y = cap * Math.Sign(NPC.velocity.Y);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter > 4)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
            }

            if (NPC.ai[0] == 0 || NPC.ai[0] == 2)
            {
                if (NPC.frame.Y >= 6 * frameHeight)
                    NPC.frame.Y = 0;
            }
            else
            {
                NPC.frame.Y = frameHeight * 7;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (ModeHandler.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
                target.AddBuff(ModContent.BuffType<MidasBuff>(), 300);
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 1; i <= 4; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"WillGore{i}").Type, NPC.scale);
                }
            }
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }

        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.WillChampion], -1);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WillMask>(), 7));

            npcLoot.Add(new ChampionEnchDropRule(BaseForce.EnchantsIn<WillForce>()));

            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Dyes.WillDye>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<WillChampionRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<EnerGear>(), 4));

        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Texture2D glowmask = ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Bosses/Champions/Will/{Name}_Glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Texture2D glowmask2 = ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Bosses/Champions/Will/{Name}_Glow2", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture2D13, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Rectangle?(rectangle), NPC.GetAlpha(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0);
            Main.EntitySpriteDraw(glowmask, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Rectangle?(rectangle), Color.White, NPC.rotation, origin2, NPC.scale, effects, 0);

            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.NebulaDye);
            shader.Apply(NPC, new Terraria.DataStructures.DrawData?());

            Color glowColor = Color.White * NPC.Opacity * 0.5f;

            for (float i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i += 0.25f)
            {
                Color color27 = glowColor * 0.25f;
                color27 *= (float)(NPCID.Sets.TrailCacheLength[NPC.type] - i) / NPCID.Sets.TrailCacheLength[NPC.type];
                float scale = NPC.scale;
                int max0 = (int)i - 1;
                if (max0 < 0)
                    continue;
                Vector2 value4 = NPC.oldPos[max0];
                float num165 = NPC.rotation;
                Vector2 center = Vector2.Lerp(NPC.oldPos[(int)i], NPC.oldPos[max0], 1 - i % 1);
                center += NPC.Size / 2;
                Main.EntitySpriteDraw(glowmask2, center - screenPos + new Vector2(0, NPC.gfxOffY), new Rectangle?(rectangle), color27, num165, origin2, scale, effects, 0);
            }
            Main.EntitySpriteDraw(glowmask2, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Rectangle?(rectangle), glowColor, NPC.rotation, origin2, NPC.scale, effects, 0);

            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);
            }
            return false;
        }
    }
}
