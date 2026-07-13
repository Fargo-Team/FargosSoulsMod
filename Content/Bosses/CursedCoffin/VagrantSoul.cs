using System;
using System.Collections.Generic;
using System.IO;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using FargowiltasSouls.Content.WorldGeneration;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin
{
    //[AutoloadBossHead]
    public class VagrantSoul : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", "CoffinDarkSouls");
        public override bool IsLoadingEnabled(Mod mod) => CursedCoffin.Enabled;

        #region Variables


        private int Frame = 0;

        public enum States
        {
            Chasing,
            Dashing,
            Projectiles,
            GoToCoffin,
            GoToUrn
        }
        public Player Target => Main.player[NPC.target];
        public ref float Timer => ref NPC.ai[1];
        public ref float State => ref NPC.ai[2];
        public ref float FollowTime => ref NPC.ai[3];
        public int SpawnGrace = 40;

        public int[] AttackMemory = [0, 0];

        public static readonly Color GlowColor = new(224, 196, 252, 0);

        public Vector2 UrnCenter = Vector2.Zero;

        #endregion
        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.TrailCacheLength[NPC.type] = 20;
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPC.AddDebuffImmunities(
            [
                BuffID.Confused
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Position = new Vector2(0, 30),
            });
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundDesert,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Type}"),
            });
            base.SetBestiary(database, bestiaryEntry);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 400;
            NPC.defense = 10;
            NPC.damage = 28;
            NPC.knockBackResist = 0f;
            NPC.width = 30;
            NPC.height = 30;
            //NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit54 with { Volume = 1.5f };
            NPC.DeathSound = SoundID.NPCDeath52;
            Banner = Type;
            BannerItem = ModContent.ItemType<VagrantSoulBanner>();

            NPC.value = Item.buyPrice(0, 0);
            NPC.Opacity = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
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
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {

        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {

        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            if (NPC.Opacity < 1 || SpawnGrace > 0)
                return false;
            return base.CanHitPlayer(target, ref cooldownSlot);
        }
        public override bool CanHitNPC(NPC target)
        {
            if (NPC.Opacity < 1 || SpawnGrace > 0)
                return false;
            return base.CanHitNPC(target);
        }

        #endregion
        public override bool CheckActive() => false;
        public override bool CheckDead()
        {
            if (!NPC.dontTakeDamage)
            {
                Point pos = UrnCenter.ToTileCoordinates();
                if (Main.tile[pos.X, pos.Y].TileType == ModContent.TileType<CursedUrnTile>())
                {
                    if (FargoSoulsUtil.HostCheck)
                        WorldGen.KillTile(pos.X, pos.Y);
                    SoundEngine.PlaySound(SoundID.Shatter, UrnCenter);
                }

                NPC.life = 1;
                NPC.damage = 0;
                NPC.active = true;
                NPC.dontTakeDamage = true;
                State = (int)States.GoToCoffin;
                NPC.netUpdate = true;

                if (WorldSavingSystem.VagrantSoulCount < 3)
                    WorldSavingSystem.VagrantSoulCount += 1;

                string txt = WorldSavingSystem.VagrantSoulCount switch
                {
                    1 => "1",
                    2 => "2",
                    _ => ""
                };

                if (txt != "")
                {
                    FargoSoulsUtil.PrintLocalization($"Mods.{Mod.Name}.Message.{Name}.VagrantSoul{txt}", new Color(175, 75, 255));
                }

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            return false;
        }
        // Never runs since the guy never dies. Only exists for drop display.
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            foreach (var item in CursedUrnTile.Items)
            {
                npcLoot.Add(ItemDropRule.Common(item));
            }
        }
        #region AI
        public override void OnSpawn(IEntitySource source)
        {
            int p = Player.FindClosest(NPC.position, NPC.width, NPC.height);
            if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p] is Player player && player.Alive())
            {
                NPC.velocity -= NPC.DirectionTo(player.Center) * 4;
            }
            UrnCenter = NPC.Center - Vector2.UnitX * 4 + Vector2.UnitY * 16 * 3f;
            FollowTime = 120;
        }
        public override void AI()
        {
            WorldUpdatingSystem.VagrantSoul = NPC.whoAmI;

            if (SpawnGrace > 0)
                SpawnGrace--;


            if (NPC.Opacity < 1)
                NPC.Opacity += 1f / 20;
            else
                NPC.Opacity = 1f;

            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

            var metaball = ModContent.GetInstance<CoffinMetaball>();
            Vector2 pos = NPC.Center;
            pos += Main.rand.NextVector2Circular(NPC.width / 5, NPC.width / 5);
            pos += NPC.velocity.SafeNormalize(Vector2.Zero) * NPC.width / 2;
            metaball.CreateParticle(pos, Main.rand.NextVector2Circular(0.8f, 0.8f) + 1f * NPC.velocity * 0.35f, NPC.width * 0.8f, extraInfo1: -0.04f);

            if (State == (int)States.GoToUrn)
            {
                Vector2 desiredPos = UrnCenter;
                NPC.dontTakeDamage = true;
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.5f, 0.5f);

                if (NPC.Distance(desiredPos) < 24)
                {
                    NPC.active = false;
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    return;
                }
                return;
            }

            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
                if (!NPC.HasValidTarget)
                {
                    NPC.dontTakeDamage = true;
                    State = (int)States.GoToUrn;
                    NPC.netUpdate = true;
                    return;
                }
            }


            switch ((States)State)
            {
                case States.Chasing:
                    Chasing();
                    break;
                case States.Dashing:
                    Dashing();
                    break;
                case States.Projectiles:
                    Projectiles();
                    break;
                case States.GoToCoffin:
                    Vector2 desiredPos;
                    if (WorldSavingSystem.VagrantSoulCount >= 3)
                        desiredPos = new Vector2(NPC.Center.X, 0);
                    else
                        desiredPos = CoffinArena.FightCenter;
                    NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.5f, 0.5f);
                    NPC.velocity += NPC.DirectionTo(desiredPos) * 0.1f;
                    if (NPC.Distance(Target.Center) > 1500 || NPC.Distance(desiredPos) < CoffinArena.VectorHeight / 3)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Main.BestiaryTracker.Kills.RegisterKill(NPC);
                        }
                        NPC.active = false;
                        return;
                    }
                    break;
                default:
                    break;
            }

        }
        public void Chasing()
        {
            if (Timer == 1)
                FollowTime = Main.rand.Next(90);
            Vector2 desiredPos = Target.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.15f, 0.15f), 0.5f);
            NPC.velocity += NPC.DirectionTo(Target.Center) * 0.1f;
            float cap = WorldSavingSystem.MasochistModeReal ? 7f : 5f;
            NPC.velocity = NPC.velocity.ClampLength(0, cap);

            if (!WorldSavingSystem.EternityMode) // no attacks in non-emdoe, only chase
                return;
            if (++Timer > FollowTime + 180 - 120 * (1f - NPC.GetLifePercent()))
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    State = Main.rand.NextBool() ? (int)States.Dashing : (int)States.Projectiles;
                    if (AttackMemory[0] == AttackMemory[1] && AttackMemory[0] == (int)State) // don't repeat more than twice in a row
                        State = State == 1 ? 2 : 1;
                    AttackMemory[0] = AttackMemory[1];
                    AttackMemory[1] = (int)State;

                }

                Timer = 0;
                NPC.netUpdate = true;
            }
        }
        public void Dashing()
        {
            int telegraphTime = 30;
            int dashTime = WorldSavingSystem.MasochistModeReal ? 40 : 66;
            int endTime = 20;

            if (Timer == telegraphTime + 5)
            {
                SoundEngine.PlaySound(CursedCoffin.SoulShotSFX, NPC.Center);
            }
            if (Timer < telegraphTime)
            {

                if (Timer > telegraphTime - 10)
                {
                    NPC.velocity *= 0.96f;
                }
                else
                {
                    Vector2 desiredPos = Target.Center + Target.DirectionTo(NPC.Center) * 350;
                    NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.5f, 0.5f);
                }
            }
            else
            {
                NPC.velocity += NPC.DirectionTo(Target.Center) * (WorldSavingSystem.MasochistModeReal ? 0.55f : 0.4f);
            }
            Timer++;
            if (Timer > telegraphTime + dashTime)
            {
                NPC.velocity *= 0.96f;
                if (Timer > telegraphTime + dashTime + endTime)
                {
                    State = (int)States.Chasing;
                    Timer = 0;
                    NPC.netUpdate = true;
                    return;
                }
            }
            else
            {
                SoundEngine.PlaySound(CursedCoffin.SpiritDroneSFX, NPC.Center);

                var metaball = ModContent.GetInstance<CoffinMetaball>();
                Vector2 pos = NPC.Center;
                pos += Main.rand.NextVector2Circular(NPC.width / 5, NPC.width / 5);
                pos += NPC.velocity.SafeNormalize(Vector2.Zero) * NPC.width / 2;
                metaball.CreateParticle(pos, Main.rand.NextVector2Circular(3f, 3f) + 1f * NPC.velocity * 0.35f, NPC.width * 1.2f, extraInfo1: -0.04f);
            }
        }
        public void Projectiles()
        {
            int telegraphTime = 20;
            float spinTime = 60;
            if (Timer < telegraphTime)
            {
                Vector2 desiredPos = Target.Center + Target.DirectionTo(NPC.Center) * 350;
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, desiredPos, NPC.velocity, 0.5f, 0.5f);
            }
            else
            {
                float rotation = MathF.Tau / 2 + MathF.Tau * (1 + 1f / 4) * (Timer - telegraphTime) / spinTime;
                Vector2 desiredDir = NPC.DirectionTo(Target.Center).RotatedBy(rotation);
                Vector2 desiredVel = desiredDir * 12;
                NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVel, 0.1f);

                int div = WorldSavingSystem.MasochistModeReal ? 4 : 6;
                if (Timer % div == 0)
                {
                    SoundEngine.PlaySound(CursedCoffin.SoulShotSFX, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = desiredDir * 4;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<CoffinWaveShot>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1f, Main.myPlayer);
                    }
                }
            }
            if (++Timer >= telegraphTime + spinTime)
            {
                State = (int)States.Chasing;
                Timer = 0;
                NPC.netUpdate = true;
                return;
            }

        }
        #endregion
        #region Overrides
        public override void HitEffect(NPC.HitInfo hit)
        {
            //TODO: gore
            /*
            if (NPC.life <= 0)
            {
                for (int i = 1; i <= 4; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
                    if (!Main.dedServ)
                        Gore.NewGore(NPC.GetSource_FromThis(), pos, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"BaronGore{i}").Type, NPC.scale);
                }
            }
            */
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {

            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;
            Vector2 drawOffset = NPC.rotation.ToRotationVector2() * (texture2D13.Width - NPC.width) / 2;
            SpriteEffects effects = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (NPC.IsABestiaryIconDummy)
            {
                NPC.Opacity = 1;
                return true;
            }

            Main.spriteBatch.UseBlendState(BlendState.Additive);

            for (int j = 0; j < 12; j++)
            {
                float spinOffset = (Main.GameUpdateCount * 0.001f * j) % 12;
                float magnitude = 1f + ((j % 5) * 2f * MathF.Sin(Main.GameUpdateCount * MathHelper.TwoPi / (10 + ((j - 6f) * 28f))));
                Vector2 afterimageOffset = (MathHelper.TwoPi * (j + spinOffset) / 12f).ToRotationVector2() * magnitude * NPC.scale;

                spriteBatch.Draw(texture2D13, NPC.Center + drawOffset - screenPos + new Vector2(0f, NPC.gfxOffY) + afterimageOffset, NPC.frame, NPC.GetAlpha(GlowColor), NPC.rotation, origin2, NPC.scale, effects, 0f);
            }

            Main.spriteBatch.ResetToDefault();


            Main.EntitySpriteDraw(texture2D13, NPC.Center + drawOffset - screenPos + new Vector2(0f, NPC.gfxOffY), rectangle, NPC.GetAlpha(Color.White), NPC.rotation, origin2, NPC.scale, effects, 0);
            return false;
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter > 4)
            {
                if (++Frame >= Main.npcFrameCount[Type] - 1)
                    Frame = 0;
                NPC.frameCounter = 0;
            }
            int h = 248 / 4;
            NPC.spriteDirection = NPC.direction;
            NPC.frame.X = 0;
            NPC.frame.Y = h * Frame;
            NPC.frame.Height = h;
            NPC.frame.Width = 34;
        }

        #endregion
    }
}