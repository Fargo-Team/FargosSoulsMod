using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.ItemDropRules;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Shadow
{
    [AutoloadBossHead]
    public class ShadowChampion : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);
            NPCID.Sets.DoesntDespawnToInactivityAndCountsNPCSlots[Type] = true;

            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
                BuffID.OnFire,
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Position = new Vector2(32f, -8f),
                PortraitPositionXOverride = 0,
                PortraitPositionYOverride = 0
            });
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCrimson,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCorruption,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }

        public override void SetDefaults()
        {
            NPC.width = 110;
            NPC.height = 110;
            NPC.damage = 130;
            NPC.defense = 60;
            NPC.lifeMax = 210000;
            NPC.HitSound = SoundID.NPCHit52;
            NPC.DeathSound = SoundID.NPCDeath55;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(6);
            NPC.npcSlots = 6;

            NPC.dontTakeDamage = false;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void AI()
        {
            EModeGlobalNPC.championBoss = NPC.whoAmI;
            Main.dayTime = false;
            Main.time = 16200; //midnight

            Player player = Main.player[NPC.target];
            Vector2 targetPos;

            if (NPC.HasValidTarget && NPC.Distance(player.Center) < 2500)
                NPC.timeLeft = 600;
            else if (NPC.Distance(player.Center) > 3000 && NPC.timeLeft <= 30)
            {
                NPC.active = false;
                return;
            }

            NPC.direction = NPC.spriteDirection = NPC.Center.X < player.Center.X ? 1 : -1;


            switch ((int)NPC.ai[0])
            {

                case 0: //float over player
                    if (!player.active || player.dead || Vector2.Distance(NPC.Center, player.Center) > 2500f) //despawn code
                    {
                        NPC.TargetClosest(false);
                        if (NPC.timeLeft > 30)
                            NPC.timeLeft = 30;

                        NPC.noTileCollide = true;
                        NPC.noGravity = true;
                        NPC.velocity.Y -= 1f;

                        break;
                    }
                    else
                    {
                        targetPos = player.Center + NPC.DirectionFrom(player.Center) * 400f;
                        if (NPC.Distance(targetPos) > 50)
                            Movement(targetPos, 0.2f, 24f);
                    }
                    int idleTime = ModeHandler.MasochistMode ? 20 : 45;


                    if (++NPC.ai[1] > idleTime)
                    {
                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 1: //dungeon guardians (lost medias)
                    /*targetPos = player.Center + NPC.DirectionFrom(player.Center) * 400f;
                    if (NPC.Distance(targetPos) > 50)
                        Movement(targetPos, 0.2f, 24f);

                    //warning dust
                    Main.dust[Dust.NewDust(NPC.Center, 0, 0, DustID.Torch, 0f, 0f, 0, default, 2f)].velocity *= 7f;

                    int startTime = ModeHandler.MasochistMode ? 30 : 90;

                    if (NPC.ai[1] == startTime && FargoSoulsUtil.HostCheck) //telegraph
                    {
                        for (int i = -1; i <= 1; i++) //on both sides
                        {
                            if (i == 0)
                                continue;

                            Vector2 spawnPos = player.Center + i * Vector2.UnitX * 1000;

                            for (int j = -1; j <= 1; j++) //three angles
                            {
                                Vector2 vel = Vector2.Normalize(player.Center - spawnPos);
                                vel = vel.RotatedBy(MathHelper.ToRadians(25) * j); //offset between three streams
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<GuardianDeathraySmall>(), 0, 0f, Main.myPlayer, NPC.target, -1f);
                            }

                            Vector2 wallSpawn = player.Center + i * Vector2.UnitY * 1000;
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), wallSpawn, Vector2.Normalize(player.Center - wallSpawn),
                                ModContent.ProjectileType<GuardianDeathraySmall>(), 0, 0f, Main.myPlayer, NPC.target, -1f);
                        }
                    }

                    if (++NPC.ai[2] > 5 && NPC.ai[1] > startTime + 30)
                    {
                        NPC.ai[2] = 0;

                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -1; i <= 1; i++) //on both sides
                            {
                                if (i == 0)
                                    continue;

                                //p2 fires from above/below, others fire from sides
                                Vector2 spawnPos = player.Center + i * Vector2.UnitX * 1000;

                                for (int j = -1; j <= 1; j++) //three angles
                                {
                                    Vector2 vel = Main.rand.NextFloat(20f, 25f) * Vector2.Normalize(player.Center - spawnPos);
                                    vel = vel.RotatedBy(MathHelper.ToRadians(25) * j); //offset between three streams
                                    vel = vel.RotatedBy(MathHelper.ToRadians(5) * (Main.rand.NextDouble() - 0.5)); //random variation
                                    if (j != 0)
                                        vel *= 1.75f;
                                    int p2 = Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<ShadowGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer);
                                    if (p2 != Main.maxProjectiles)
                                        Main.projectile[p2].timeLeft = 240;
                                }

                                Vector2 wallSpawn = player.Center + i * Vector2.UnitY * 1000;
                                int p = Projectile.NewProjectile(NPC.GetSource_FromThis(), wallSpawn, Main.rand.NextFloat(20, 25f) * Vector2.Normalize(player.Center - wallSpawn),
                                    ModContent.ProjectileType<ShadowGuardian>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer);
                                if (p != Main.maxProjectiles)
                                    Main.projectile[p].timeLeft = 240;
                            }
                        }
                    }
                    int endTime = startTime + (ModeHandler.MasochistMode ? 110 : 180);

                    if (++NPC.ai[1] == startTime + 30)
                    {
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    }
                    else if (NPC.ai[1] > endTime)*/
                    {
                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 2:
                    goto case 0;

                case 3: //ninja star shadow orbs
                    targetPos = player.Center + NPC.DirectionFrom(player.Center) * 400f;
                    if (NPC.Distance(targetPos) > 50)
                        Movement(targetPos, 0.3f, 24f);

                    int threshold = 90;
                    if (ModeHandler.MasochistMode)
                        threshold -= 15;
                    int endAttack = 450;
                    Vector2 shotVel = (player.Center - NPC.Center) / 30;

                    if (NPC.ai[2] > threshold - 30 && NPC.ai[1] + 30 < 330)
                    {
                        int offset = 0;
                        for (int j = 0; j <= offset; j++)
                        {
                            int a = j;
                            if (offset > 0 && a == 0)
                                a = -1;
                            Vector2 dir = shotVel.SafeNormalize(Vector2.Zero).RotatedBy(a * MathHelper.PiOver2);
                            for (int i = 0; i < 3; i++)
                            {
                                Dust d = Dust.NewDustDirect(NPC.Center + dir * NPC.width / 2 - Vector2.One * 15, 30, 30, DustID.Shadowflame, shotVel.X * Main.rand.NextFloat(0.8f, 1f), shotVel.Y * Main.rand.NextFloat(0.8f, 1f), Scale: 2f);
                                d.noGravity = true;
                            }
                        }

                    }
                    if (++NPC.ai[2] > threshold && NPC.ai[1] < 330) //fire a little faster depending on phase
                    {
                        NPC.ai[2] = 0;

                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, shotVel, ModContent.ProjectileType<ShadowOrbProjectile>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer);
                        }
                    }

                    if (++NPC.ai[1] > endAttack)
                    {
                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 4: //dark artist shots
                    targetPos = player.Center + NPC.DirectionFrom(player.Center) * 600f;
                    if (NPC.Distance(targetPos) > 50)
                        Movement(targetPos, 0.1f, 24f);

                    if (ModeHandler.MasochistMode) //faster
                        NPC.ai[2] += 0.5f;

                    if (++NPC.ai[2] > 60)
                    {
                        NPC.ai[2] = 0;

                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, NPC.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int j = 0; j < 3; j++)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    Vector2 vel = NPC.SafeDirectionTo(player.Center).RotatedBy(Math.PI / 6 * (Main.rand.NextDouble() - 0.5) + 2 * Math.PI / 3 * j);
                                    float ai0 = Main.rand.NextFloat(1.04f, 1.06f);
                                    float ai1 = Main.rand.NextFloat(0.05f);
                                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center + vel * 30, vel, ModContent.ProjectileType<ShadowFlameburst>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 4f / 3), 0f, Main.myPlayer, ai0, ai1);
                                }
                            }
                        }
                    }

                    if (++NPC.ai[1] > 300)
                    {
                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 5:
                    goto case 0;

                case 6:
                    if (NPC.ai[1] == 1 && FargoSoulsUtil.HostCheck)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath60 with { Pitch = 0.5f}, NPC.Center);
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<Projectiles.GlowRing>(), 0, 0f, Main.myPlayer, NPC.whoAmI, -5);
                    }
                    goto case 0;

                case 7: //spooky scythe dash
                    if (++NPC.ai[2] == 1)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit56, NPC.Center);
                        NPC.velocity = (player.Center - NPC.Center) / 20f;
                        NPC.velocity.ClampLength(0, 50);
                        NPC.netUpdate = true;

                        if (NPC.ai[1] + 37 > 330) // last dash; no explosion
                        {
                            NPC.velocity /= 2;
                        }
                        else
                            Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<ShadowSpinScythe>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, NPC.whoAmI, -25);
                    }
                    else if (NPC.ai[2] == 31)
                    {
                        NPC.velocity = Vector2.Zero;
                        NPC.netUpdate = true;
                    }
                    else if (NPC.ai[2] > 60)
                    {
                        NPC.ai[2] = 0;
                    }

                    int dashEndTime = ModeHandler.MasochistMode ? 240 : 330;

                    if (++NPC.ai[1] > dashEndTime)
                    {
                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 8:
                    goto case 0;

                case 9: //shadow clones
                    targetPos = player.Center + NPC.DirectionFrom(player.Center) * 400f;
                    int windup = ModeHandler.MasochistMode ? 45 : 60;
                    if (NPC.Distance(targetPos) > 50)
                        Movement(targetPos, 0.3f, 24f);

                    if (GlobalTimer.Value % 5 == 0)
                    {
                        ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center + NPC.velocity, Lifetime = 20, DrawColor = Color.Black, Scale = new(10f), AdjustToLightColor = false, Velocity = NPC.velocity };
                        SmokeParticleEmitter.SpawnSmoke(p, false, scaleChangeRate: 0.01f, drawLayer: Common.Graphics.Layering.DrawLayer.AfterProjectiles);
                    }

                    if (NPC.ai[2] == 0)
                    {
                        NPC.ai[2] = 1;
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = 0; i < 20; i++)
                            {
                                Vector2 spawnPos = player.Center + Main.rand.NextFloat(500, 700) * Vector2.UnitX.RotatedBy(Main.rand.NextDouble() * 2 * Math.PI);
                                Vector2 vel = NPC.velocity.RotatedBy(Main.rand.NextDouble() * Math.PI * 2);
                                Projectile.NewProjectile(NPC.GetSource_FromThis(), spawnPos, vel, ModContent.ProjectileType<ShadowClone>(),
                                    FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 0f, Main.myPlayer, NPC.target, windup + 30 * (i % 10));
                            }
                        }
                    }

                    if (++NPC.ai[1] > 300 + windup)
                    {
                        //aura farm teleport before resetting pattern
                        for (int i = 0; i < 30; i++)
                        {
                            if (i == 15)
                            {
                                NPC.Center = player.Center - NPC.DirectionFrom(player.Center) * 400f;
                                SoundEngine.PlaySound(SoundID.Item131, NPC.Center);
                            }
                            Vector2 vel = Main.rand.NextVector2Circular(16, 16);
                            ParticleSpawnSettings p = new() { SpawnPosition = NPC.Center + vel * 3 + NPC.velocity, Lifetime = Main.rand.Next(40, 61), DrawColor = Color.Black, Scale = new(7f), AdjustToLightColor = false, Velocity = vel + NPC.velocity };
                            SmokeParticleEmitter.SpawnSmoke(p, false, scaleChangeRate: 0.15f, drawLayer: Common.Graphics.Layering.DrawLayer.AfterProjectiles);
                        }

                        NPC.TargetClosest();
                        NPC.ai[0]++;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                default:
                    NPC.ai[0] = 0;
                    goto case 0;
            }

        }

        /*public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            cooldownSlot = ImmunityCooldownID.Bosses;
            return base.CanHitPlayer(target, ref cooldownSlot);
        }*/

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter > 3)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * 5)
                    NPC.frame.Y = 0;
            }
        }

        private void Movement(Vector2 targetPos, float speedModifier, float cap = 12f, bool fastY = false)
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
                NPC.velocity.Y += fastY ? speedModifier * 2 : speedModifier;
                if (NPC.velocity.Y < 0)
                    NPC.velocity.Y += speedModifier * 2;
            }
            else
            {
                NPC.velocity.Y -= fastY ? speedModifier * 2 : speedModifier;
                if (NPC.velocity.Y > 0)
                    NPC.velocity.Y -= speedModifier * 2;
            }
            if (Math.Abs(NPC.velocity.X) > cap)
                NPC.velocity.X = cap * Math.Sign(NPC.velocity.X);
            if (Math.Abs(NPC.velocity.Y) > cap)
                NPC.velocity.Y = cap * Math.Sign(NPC.velocity.Y);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Obstructed, 60);
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }

        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.ShadowChampion], -1);

            if (FargoSoulsUtil.HostCheck)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].hostile && Main.projectile[i].type == ModContent.ProjectileType<ShadowClone>())
                        Main.projectile[i].Kill();
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DeathMask>(), 7));

            npcLoot.Add(new ChampionEnchDropRule(BaseForce.EnchantsIn<DeathForce>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<DeathChampionRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<PortableFogMachine>(), 4));
        }

        public override Color? GetAlpha(Color drawColor)
        {
            return null;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Texture2D texture2D14 = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/Champions/Shadow/ShadowChampion_Trail", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = NPC.GetAlpha(drawColor);

            if (!NPC.IsABestiaryIconDummy)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            }

            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.VoidDye);
            shader.Apply(NPC, new DrawData?());

            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Color color27 = Color.Lerp(Color.Black, Color.White, 0.5f) * 0.15f;
                color27 *= (float)(NPCID.Sets.TrailCacheLength[NPC.type] - i) / NPCID.Sets.TrailCacheLength[NPC.type];
                Vector2 value4 = NPC.oldPos[i];
                float num165 = NPC.rotation; //NPC.oldRot[i];
                Main.EntitySpriteDraw(texture2D14, value4 + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, NPC.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, NPC.rotation, origin2, NPC.scale, effects, 0);

            if (!NPC.IsABestiaryIconDummy)
            {
                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }
}
