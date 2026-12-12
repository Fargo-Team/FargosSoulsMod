using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SkyAndRain;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Space
{
    public class Harpoyle : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.friendly = false;
            NPC.lifeMax = 150;
            NPC.aiStyle = -1;
            NPC.width = 40;
            NPC.height = 40;
            NPC.damage = 30;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(silver: 4);
            Main.npcFrameCount[Type] = 8;
            NPC.frame.Height = 66;
            NPC.frame.Width = 90;
            NPC.knockBackResist = 0.5f;
            NPC.ai[2] = -10;
            Banner = Type;
            BannerItem = ModContent.ItemType<HarpoyleBanner>();

            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[Type] = 7;
            NPCID.Sets.TrailingMode[Type] = 3;
            base.SetStaticDefaults();
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return SpawnCondition.Sky.Chance * 0.25f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
            new FlavorTextBestiaryInfoElement("Mods.FargowiltasSouls.Bestiary.Harpoyle")]);

            base.SetBestiary(database, bestiaryEntry);
        }
        public override void OnSpawn(IEntitySource source)
        {
            NPC.ai[2] = -10;
            base.OnSpawn(source);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                if (NPC.life <= 0)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "HarpoyleGore1").Type);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "HarpoyleGore2").Type);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "HarpoyleGore3").Type);
                }
                for (int i = 0; i < 5; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X, NPC.velocity.Y);
                }
            }
            base.HitEffect(hit);
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frame.Height = 66;
            int frame = NPC.frame.Y / NPC.frame.Height;
            if (NPC.IsABestiaryIconDummy || (Perch == 0 && !NPC.HasValidTarget))
            {
                if (frame == 0) frame = 1;
                NPC.frameCounter++;
                if (NPC.frameCounter >= 6)
                {
                    frame++;
                    if (frame >= 7) frame = 1;
                    NPC.frameCounter = 0;
                }
                NPC.frame.Y = frame * NPC.frame.Height;
                return;
            }
            if (Perch > 0)
            {
                frame = 0;
            }
            else if (AttackTimer > 0)
            {
                frame = 7;
            }
            else
            {
                if (FlapTimer > TimeToNextFlap - 15)
                {
                    frame = (int)(MathHelper.Lerp(1, 6, (TimeToNextFlap - FlapTimer) / 15f));
                }
                else if (FlapTimer > TimeToNextFlap - 20)
                {
                    frame = 6;
                }
                else
                {
                    frame = 1;
                }
            }

            NPC.frame.Y = frame * NPC.frame.Height;

        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Rectangle source = new Rectangle(0, NPC.frame.Y, NPC.frame.Width, NPC.frame.Height);
            Vector2 origin = source.Size() / 2 + new Vector2(8 * -NPC.spriteDirection, 8);
            if (NPC.IsABestiaryIconDummy)
            {

                spriteBatch.Draw(t.Value, NPC.Center + new Vector2(10, -10), source, drawColor, NPC.rotation, source.Size() / 2, NPC.scale, SpriteEffects.None, 1);
                return false;
            }

            float funnyRot = 0;



            if (Perch == 2)
            {
                funnyRot = Main.instance.TilesRenderer.GetWindCycle((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16 + 3, Main.instance.TilesRenderer._treeWindCounter);
                funnyRot = funnyRot / 5;
                origin = source.Size() / 2 + new Vector2(4 * NPC.spriteDirection, 32);
            }
            for (int i = 0; i < NPC.localAI[0]; i++)
            {
                spriteBatch.Draw(t.Value, NPC.oldPos[i] + NPC.Size / 2 - Main.screenPosition, source, drawColor * MathHelper.Lerp(0.7f, 0f, (float)i / NPC.oldPos.Length), NPC.oldRot[i] + funnyRot, origin, MathHelper.Lerp(NPC.scale, NPC.scale * 0.8f, (float)i / NPC.oldPos.Length), NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            }

            if (AttackTimer > 0)
            {
                float x = AttackTimer / 60f;

                Asset<Texture2D> wind = TextureAssets.Projectile[ProjectileID.Terragrim];
                Rectangle windsource = new(18, 200, 46, 44);
                Vector2 windorigin = new Vector2(0, windsource.Height / 2 + 6);
                if (NPC.spriteDirection == 1) windorigin.X = windsource.Width;
                spriteBatch.Draw(wind.Value, NPC.Center - Main.screenPosition, windsource, drawColor * (1 - MathF.Pow(1 - x, 3)), NPC.rotation, windorigin, new Vector2(NPC.scale, NPC.scale * 1.5f), NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);

                for (int i = 0; i < NPC.localAI[0]; i++)
                {
                    spriteBatch.Draw(wind.Value, NPC.oldPos[i] + NPC.Size / 2 - Main.screenPosition, windsource,
                        drawColor * MathHelper.Lerp(1, 0f, (float)i / NPC.oldPos.Length) * (1 - MathF.Pow(1 - x, 3)),
                        NPC.oldRot[i], windorigin,
                        Vector2.Lerp(new Vector2(NPC.scale, NPC.scale * 1.5f), new Vector2(NPC.scale, NPC.scale * 1.5f) * 0.8f, (float)i / NPC.oldPos.Length),
                        NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                }
            }


            spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition + new Vector2(0, Perch == 2 ? 28 : 0), source, drawColor, NPC.rotation + funnyRot, origin, NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);

            if (TelegraphTimer > 0)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                float opacity;
                if (TelegraphTimer > 50)
                {
                    opacity = 1.4f * MathHelper.Lerp(1, 0, (TelegraphTimer - 50f) / 30f);
                }
                else
                {
                    opacity = 1.4f * TelegraphTimer / 50f;
                }

                TelegraphTimer--;

                spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition + new Vector2(0, Perch == 2 ? 28 : 0), source, drawColor * opacity, NPC.rotation + funnyRot, origin, NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                spriteBatch.ResetToDefault();
            }

            return false;
        }
        public override bool CheckActive()
        {
            if (Perch > 0 && Player.FindClosest(NPC.Center, 1, 1) is byte plr && plr >= 0 && Main.player[plr].Distance(NPC.Center) < 2500)
            {
                return false;
            }
            return base.CheckActive();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(protectedChest);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            protectedChest = reader.ReadVector2();
        }
        public float FlapTimer
        {
            get { return NPC.ai[0]; }
            set { NPC.ai[0] = value; }
        }
        public float TimeToNextFlap
        {
            get { return NPC.ai[1]; }
            set { NPC.ai[1] = value; }
        }
        public float AttackTimer
        {
            get { return NPC.ai[2]; }
            set { NPC.ai[2] = value; }
        }
        public float Perch
        {
            get { return NPC.ai[3]; }
            set { NPC.ai[3] = value; }
        }
        public Vector2 protectedChest = Vector2.Zero;
        public int TelegraphTimer;
        public override void AI()
        {
            NPC.TargetClosest();
            if (!NPC.HasValidTarget)
            {
                if (Perch == 0)
                {
                    NPC.GravityMultiplier *= 0;
                    NPC.velocity.Y -= 0.2f;
                    NPC.EncourageDespawn(30);
                }
                return;
            }
            NPC.hide = Perch == 2;
            Player target = Main.player[NPC.target];

            if (Perch > 0)
            {
                if (target.Distance(NPC.Center) < 300)
                {
                    Perch = 0;

                    AttackTimer = -10;
                    NPC.netUpdate = true;
                    if (Perch == 2)
                    {
                        Point tree = new((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16 + 4);
                        MethodInfo info = typeof(WorldGen).GetMethod("ShakeTree", FargoSoulsUtil.UniversalBindingFlags);
                        info.Invoke(null, [tree.X, tree.Y]);
                        SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.8f }, NPC.Center);
                    }
                }
                if (Perch == 2)
                    NPC.GravityMultiplier *= 0;
                return;
            }
            float targetRot = NPC.velocity.X * 0.1f;
            NPC.GravityMultiplier *= 0.5f;
            NPC.GravityIgnoresSpace = true;
            int dir = target.Center.X > NPC.Center.X ? -1 : 1;
            Vector2 targetPos = target.Center + new Vector2(180 * dir, -20);
            foreach (NPC w in Main.ActiveNPCs)
            {
                if (w.Alive() && w.type == NPCID.WyvernHead && w.Distance(NPC.Center) < 1000)
                {
                    targetPos = target.Center + new Vector2(800 * dir, -140);
                    AttackTimer = -8;
                    break;
                }
            }
            float ydist = MathF.Abs((NPC.Center.Y - targetPos.Y));

            if (FlapTimer == 0 && AttackTimer <= 0)
            {
                if (AttackTimer == 0)
                {
                    AttackTimer = 60;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, NPC.Center);
                    NPC.knockBackResist = 0;
                    NPC.netUpdate = true;
                }
                if (AttackTimer < 0) AttackTimer++;
                if (AttackTimer == 0)
                {
                    NPC.velocity.X += dir * 3;

                    TelegraphTimer = 80;
                }
                else
                {
                    float velAmount = Math.Min(2, NPC.Distance(targetPos) / 100);
                    NPC.velocity.X += (NPC.DirectionTo(targetPos) * velAmount).X;
                }
                NPC.velocity.Y = -3.2f;
                TimeToNextFlap = 40;
                if (NPC.Center.Y > targetPos.Y && ydist > 40)
                {
                    TimeToNextFlap = 20;
                    if (ydist > 250) NPC.velocity.Y -= 1;
                }
                if (NPC.Center.Y < targetPos.Y && ydist > 40)
                {
                    TimeToNextFlap = 50;
                }

                if (AttackTimer == 0)
                    TimeToNextFlap = 50;

                FlapTimer = TimeToNextFlap;

                SoundEngine.PlaySound(SoundID.Item32, NPC.Center);

            }
            if (AttackTimer > 0)
            {
                if (NPC.collideX)
                {
                    Point left = NPC.Left.ToTileCoordinates();
                    Point right = NPC.Right.ToTileCoordinates();
                    WorldGen.OpenDoor(left.X - 1, left.Y, -1);
                    WorldGen.OpenDoor(right.X + 1, right.Y, 1);
                    Collision.HitTiles(NPC.position, NPC.velocity, NPC.width, NPC.height);
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                    NPC.velocity = new Vector2(NPC.spriteDirection * 3, -2);
                    AttackTimer = -6;
                }
                if (AttackTimer == 60)
                {
                    NPC.netUpdate = true;
                    NPC.velocity = new Vector2(NPC.spriteDirection * -10, 0).RotateTowards(NPC.AngleTo(target.Center + new Vector2(0, -10)), MathHelper.ToRadians(15));
                }
                AttackTimer--;
                NPC.GravityMultiplier *= 0;
                if (AttackTimer == 0)
                {
                    NPC.knockBackResist = NPC.FargoSouls().defKnockBackResist;
                    AttackTimer = -10;
                }
                if (NPC.localAI[0] < NPC.oldPos.Length) NPC.localAI[0]++;
                if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(5))
                {
                    Color color = Main.rand.NextBool(4) ? Color.Red : Color.Green;
                    color = Color.Lerp(color, Color.White, 0.5f);
                    FeatherParticle.Spawn(Main.rand.NextVector2FromRectangle(new((int)NPC.position.X, (int)NPC.position.Y, (int)NPC.width, (int)NPC.height)), NPC.velocity.RotatedByRandom(MathHelper.ToRadians(20)) * 0.2f, color, 0.6f, 60);
                }
            }
            else if (NPC.localAI[0] > 0)
            {
                NPC.localAI[0]--;
            }
            float rotChange = NPC.rotation.ToRotationVector2().AngleBetween(targetRot.ToRotationVector2()) / 10;
            NPC.rotation = NPC.rotation.AngleTowards(targetRot, rotChange);
            if (FlapTimer > 0) FlapTimer--;

            NPC.velocity.X *= 0.99f;
            if (AttackTimer <= 0)
            {
                NPC.spriteDirection = dir;
                NPC.direction = dir;
            }
        }
        public override bool? CanFallThroughPlatforms()
        {
            return Perch == 0;
        }
        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            Perch = 0;
            base.OnHitByItem(player, item, hit, damageDone);
        }
        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            Perch = 0;
            base.OnHitByProjectile(projectile, hit, damageDone);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.Feather, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.GiantHarpyFeather, 150));
        }
        public override void OnKill()
        {
            if (protectedChest != Vector2.Zero)
            {
                int[] types = [NPCID.Harpy, Type];
                int numharps = 0;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.Alive())
                    {
                        if (n.TryGetGlobalNPC(out Harpy harpy) && harpy.protectedChest == protectedChest)
                        {
                            numharps++;
                            if (numharps > 1)
                                break;
                        }
                        else if (n.type == ModContent.NPCType<Harpoyle>() && ((Harpoyle)n.ModNPC).protectedChest == protectedChest)
                        {
                            numharps++;
                            if (numharps > 1)
                                break;
                        }
                    }
                }
                if (numharps <= 1)
                {
                    HarpySystem.HarpyChests.Remove(protectedChest);
                }
            }
        }
    }
}
