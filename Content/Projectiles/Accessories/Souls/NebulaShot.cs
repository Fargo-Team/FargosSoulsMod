using System;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class NebulaShot : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Bosses.MoonLord.MoonLordNebulaBlaze.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 3;
            Projectile.penetrate = 1;
            Projectile.friendly = true;
            Projectile.timeLeft = 180 * Projectile.extraUpdates;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
            Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-0.1f, 0.1f));
        }

        //NebulaBlaze2 behavior, but with NebulaBlaze1 dust behavior 
        public override void AI()
        {
            float num28 = 5f;
            float num29 = 500f;
            float num30 = 6f;
            Vector2 vector9 = new(10f, 20f);
            float num31 = 1f;
            Vector3 rgb2 = new(0.7f, 0.1f, 0.5f);
            int num32 = 4 * Projectile.MaxUpdates;
            int num33 = Utils.SelectRandom<int>(Main.rand, 242, 73, 72, 71, 255);
            int num34 = 255;
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                Projectile.localAI[0] = -Main.rand.Next(48);
                SoundEngine.PlaySound(SoundID.Item34, Projectile.position);
            }
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                int num35 = -1;
                float num36 = num29;
                for (int num37 = 0; num37 < 200; num37++)
                {
                    if (Main.npc[num37].active && Main.npc[num37].CanBeChasedBy(Projectile))
                    {
                        Vector2 center3 = Main.npc[num37].Center;
                        float num38 = Vector2.Distance(center3, Projectile.Center);
                        if (num38 < num36 && num35 == -1 && Collision.CanHitLine(Projectile.Center, 1, 1, center3, 1, 1))
                        {
                            num36 = num38;
                            num35 = num37;
                        }
                    }
                }
                if (num36 < 20f)
                {
                    Projectile.Kill();
                    return;
                }
                if (num35 != -1)
                {
                    Projectile.ai[1] = num28 + 1f;
                    Projectile.ai[0] = num35;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.ai[1] > num28)
            {
                Projectile.ai[1] += 1f;
                int num39 = (int)Projectile.ai[0];
                if (!Main.npc[num39].active || !Main.npc[num39].CanBeChasedBy(Projectile))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.velocity.ToRotation();
                    Vector2 vector10 = Main.npc[num39].Center - Projectile.Center;
                    if (vector10.Length() < 20f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (vector10 != Vector2.Zero)
                    {
                        vector10.Normalize();
                        vector10 *= num30;
                    }
                    float num40 = 30f;
                    Projectile.velocity = (Projectile.velocity * (num40 - 1f) + vector10) / num40;
                }
            }
            if (Projectile.ai[1] >= 1f && Projectile.ai[1] < num28)
            {
                Projectile.ai[1] += 1f;
                if (Projectile.ai[1] == num28)
                {
                    Projectile.ai[1] = 1f;
                }
            }
            Projectile.alpha -= 40;
            if (Projectile.alpha < 0)
            {
                Projectile.alpha = 0;
            }
            Projectile.spriteDirection = Projectile.direction;
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= num32)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
                if (Projectile.frame >= 4)
                {
                    Projectile.frame = 0;
                }
            }
            Lighting.AddLight(Projectile.Center, rgb2);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == 48f)
            {
                Projectile.localAI[0] = 0f;
            }
            else if (Projectile.alpha == 0)
            {
                for (int num41 = 0; num41 < 2; num41++)
                {
                    Vector2 vector11 = -Vector2.UnitY.RotatedBy(Projectile.localAI[0] * ((float)Math.PI / 24f) + (float)num41 * (float)Math.PI) * vector9 - Projectile.rotation.ToRotationVector2() * 10f;
                    int num42 = Dust.NewDust(Projectile.Center, 0, 0, num34, 0f, 0f, 160);
                    Main.dust[num42].scale = num31;
                    Main.dust[num42].noGravity = true;
                    Main.dust[num42].position = Projectile.Center + vector11 + Projectile.velocity * 2f;
                    Main.dust[num42].velocity = Vector2.Normalize(Projectile.Center + Projectile.velocity * 2f * 8f - Main.dust[num42].position) * 2f + Projectile.velocity * 2f;
                }
            }
            if (Main.rand.NextBool(12))
            {
                for (int num43 = 0; num43 < 1; num43++)
                {
                    Vector2 vector12 = -Vector2.UnitX.RotatedByRandom(0.19634954631328583).RotatedBy(Projectile.velocity.ToRotation());
                    int num44 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100);
                    Main.dust[num44].velocity *= 0.1f;
                    Main.dust[num44].position = Projectile.Center + vector12 * Projectile.width / 2f + Projectile.velocity * 2f;
                    Main.dust[num44].fadeIn = 0.9f;
                }
            }
            if (Main.rand.NextBool(64))
            {
                for (int num45 = 0; num45 < 1; num45++)
                {
                    Vector2 vector13 = -Vector2.UnitX.RotatedByRandom(0.39269909262657166).RotatedBy(Projectile.velocity.ToRotation());
                    int num46 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 155, default, 0.8f);
                    Main.dust[num46].velocity *= 0.3f;
                    Main.dust[num46].position = Projectile.Center + vector13 * Projectile.width / 2f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[num46].fadeIn = 1.4f;
                    }
                }
            }
            if (Main.rand.NextBool(4))
            {
                for (int num47 = 0; num47 < 2; num47++)
                {
                    Vector2 vector14 = -Vector2.UnitX.RotatedByRandom(0.7853981852531433).RotatedBy(Projectile.velocity.ToRotation());
                    int num48 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num33, 0f, 0f, 0, default, 1.2f);
                    Main.dust[num48].velocity *= 0.3f;
                    Main.dust[num48].noGravity = true;
                    Main.dust[num48].position = Projectile.Center + vector14 * Projectile.width / 2f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[num48].fadeIn = 1.4f;
                    }
                }
            }
            if (Main.rand.NextBool(12))
            {
                Vector2 vector15 = -Vector2.UnitX.RotatedByRandom(0.19634954631328583).RotatedBy(Projectile.velocity.ToRotation());
                int num49 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num34, 0f, 0f, 100);
                Main.dust[num49].velocity *= 0.3f;
                Main.dust[num49].position = Projectile.Center + vector15 * Projectile.width / 2f;
                Main.dust[num49].fadeIn = 0.9f;
                Main.dust[num49].noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 127) * Projectile.Opacity;

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 8;
            height = 8;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];

            int total = player.FargoSouls().ForceEffect<NebulaEnchant>() ? 2 : 1;
            for (int j = 0; j < total; j++)
            {
                int boosterType = Main.rand.NextBool() ? ItemID.NebulaPickup1 : ItemID.NebulaPickup2;
                int n = Item.NewItem(player.GetSource_OpenItem(boosterType), (int)target.position.X, (int)target.position.Y, target.width, target.height, boosterType, 1, false, 0, false, false);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, n, 1f);
            }
        }

        public override void OnKill(int timeLeft)
        {
            int num121 = Utils.SelectRandom<int>(Main.rand, 242, 73, 72, 71, 255);
            int num122 = 255;
            int num123 = 255;
            float num125 = 1.7f;
            float num126 = 0.8f;
            float num127 = 2f;
            Vector2 vector25 = (Projectile.rotation).ToRotationVector2();
            Vector2 vector26 = vector25 * Projectile.velocity.Length() * Projectile.MaxUpdates;
            {
                /*num122 = 88;
                num123 = 88;
                num121 = Utils.SelectRandom<int>(Main.rand, 242, 59, 88);
                num125 = 3.7f;
                num126 = 1.5f;
                num127 = 2.2f;
                vector26 *= 0.5f;*/
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int num128 = 0; num128 < 40; num128++)
            {
                num121 = Utils.SelectRandom<int>(Main.rand, 242, 73, 72, 71, 255);
                int num129 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num121, 0f, 0f, 200, default, num125);
                Main.dust[num129].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.1415927410125732) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                Main.dust[num129].noGravity = true;
                Dust dust2 = Main.dust[num129];
                dust2.velocity *= 3f;
                dust2 = Main.dust[num129];
                dust2.velocity += vector26 * Main.rand.NextFloat();
                num129 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num122, 0f, 0f, 100, default, num126);
                Main.dust[num129].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.1415927410125732) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                dust2 = Main.dust[num129];
                dust2.velocity *= 2f;
                Main.dust[num129].noGravity = true;
                Main.dust[num129].fadeIn = 1f;
                Main.dust[num129].color = Color.Crimson * 0.5f;
                dust2 = Main.dust[num129];
                dust2.velocity += vector26 * Main.rand.NextFloat();
            }
            for (int num130 = 0; num130 < 20; num130++)
            {
                int num131 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num123, 0f, 0f, 0, default, num127);
                Main.dust[num131].position = Projectile.Center + Vector2.UnitX.RotatedByRandom(3.1415927410125732).RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 3f;
                Main.dust[num131].noGravity = true;
                Dust dust2 = Main.dust[num131];
                dust2.velocity *= 0.5f;
                dust2 = Main.dust[num131];
                dust2.velocity += vector26 * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
