using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.VerdantDoomsayerMask
{
    public class GeyserFriendly : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.GeyserTrap);
            Projectile.trap = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = 0;
            Projectile.extraUpdates = 1;
            //AIType = ProjectileID.GeyserTrap;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 12;
        }

        //hell yeah vanilla code because i dont know how else to reduce the dust spam hell yeah
        public override void AI()
        {
            int num1020 = Math.Sign(Projectile.velocity.Y);
            int num1021 = ((num1020 != -1) ? 1 : 0);
            if (Projectile.ai[0] == 0f)
            {
                if (!Collision.SolidCollision(Projectile.position + new Vector2(0f, (num1020 == -1) ? (Projectile.height - 48) : 0), Projectile.width, 48) && !Collision.WetCollision(Projectile.position + new Vector2(0f, (num1020 == -1) ? (Projectile.height - 20) : 0), Projectile.width, 20))
                {
                    Projectile.velocity = new Vector2(0f, (float)Math.Sign(Projectile.velocity.Y) * 0.001f);
                    Projectile.ai[0] = 1f;
                    Projectile.ai[1] = 0f;
                    Projectile.timeLeft = 60;
                }
                Projectile.ai[1]++;
                if (Projectile.ai[1] >= 60f)
                {
                    Projectile.Kill();
                }
                for (int num1022 = 0; num1022 < 3; num1022++)
                {
                    int num1023 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100);
                    Main.dust[num1023].scale = 0.1f + (float)Main.rand.Next(5) * 0.1f;
                    Main.dust[num1023].fadeIn = 1.5f + (float)Main.rand.Next(5) * 0.1f;
                    Main.dust[num1023].noGravity = true;
                    Main.dust[num1023].position = Projectile.Center + new Vector2(0f, -Projectile.height / 2).RotatedBy(Projectile.rotation) * 1.1f;
                }
            }
            if (Projectile.ai[0] != 1f)
            {
                return;
            }
            Projectile.velocity = new Vector2(0f, (float)Math.Sign(Projectile.velocity.Y) * 0.001f);
            if (num1020 != 0)
            {
                int num1024 = 16;
                int num1025 = 320;
                for (; num1024 < num1025 && !Collision.SolidCollision(Projectile.position + new Vector2(0f, (num1020 == -1) ? (Projectile.height - num1024 - 16) : 0), Projectile.width, num1024 + 16); num1024 += 16)
                {
                }
                if (num1020 == -1)
                {
                    Projectile.position.Y += Projectile.height;
                    Projectile.height = num1024;
                    Projectile.position.Y -= num1024;
                }
                else
                {
                    Projectile.height = num1024;
                }
            }
            Projectile.ai[1]++;
            if (Projectile.ai[1] >= 60f)
            {
                Projectile.Kill();
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                for (int num1029 = 0; (float)num1029 < 30f; num1029++)
                {
                    int num1030 = Utils.SelectRandom<int>(Main.rand, 6, 259, 158);
                    int num1031 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num1030, 0f, -2.5f * (float)(-num1020));
                    Main.dust[num1031].alpha = 200;
                    Dust dust2 = Main.dust[num1031];
                    dust2.velocity *= new Vector2(0.3f, 2f);
                    Main.dust[num1031].velocity.Y += 2 * num1020;
                    dust2 = Main.dust[num1031];
                    dust2.scale += Main.rand.NextFloat() / 2f;
                    Main.dust[num1031].position = new Vector2(Projectile.Center.X, Projectile.Center.Y + Projectile.height * 0.5f * (float)(-num1020));
                    Main.dust[num1031].customData = num1021;
                    if (num1020 == -1 && Main.rand.Next(4) != 0)
                    {
                        Main.dust[num1031].velocity.Y -= 0.2f;
                    }
                }
                SoundEngine.PlaySound(SoundID.Item34, Projectile.position);
            }
            if (num1020 == 1)
            {
                for (int num1032 = 0; (float)num1032 < 5f; num1032++)
                {
                    int num1033 = Utils.SelectRandom<int>(Main.rand, 6, 259, 158);
                    int num1034 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num1033, 0f, -2.5f * (float)(-num1020));
                    Main.dust[num1034].alpha = 200;
                    Dust dust2 = Main.dust[num1034];
                    dust2.velocity *= new Vector2(0.3f, 2f);
                    Main.dust[num1034].velocity.Y += 2 * num1020;
                    dust2 = Main.dust[num1034];
                    dust2.scale += Main.rand.NextFloat() / 2f;
                    Main.dust[num1034].position = new Vector2(Projectile.Center.X, Projectile.Center.Y + (float)Projectile.height * 0.5f * (float)(-num1020));
                    Main.dust[num1034].customData = num1021;
                    if (num1020 == -1 && Main.rand.Next(4) != 0)
                    {
                        Main.dust[num1034].velocity.Y -= 0.2f;
                    }
                }
            }
            int num1035 = (int)(Projectile.ai[1] / 60f * (float)Projectile.height) * 3;
            if (num1035 > Projectile.height)
            {
                num1035 = Projectile.height;
            }
            Vector2 vector162 = Projectile.position + ((num1020 == -1) ? new Vector2(0f, Projectile.height - num1035) : Vector2.Zero);
            Vector2 vector163 = Projectile.position + ((num1020 == -1) ? new Vector2(0f, Projectile.height) : Vector2.Zero);
            for (int num1036 = 0; (float)num1036 < 6f; num1036++)
            {
                if (Main.rand.Next(3) < 1)
                {
                    int num1037 = Dust.NewDust(vector162, Projectile.width, num1035, DustID.Torch, 0f, 0f, 90, default(Color), 1.5f);
                    Main.dust[num1037].noGravity = true;
                    Main.dust[num1037].fadeIn = 1f;
                    if (Main.dust[num1037].velocity.Y > 0f)
                    {
                        Main.dust[num1037].velocity.Y *= -1f;
                    }
                    if (Main.rand.Next(6) < 3)
                    {
                        Main.dust[num1037].position.Y = MathHelper.Lerp(Main.dust[num1037].position.Y, vector163.Y, 0.5f);
                        Dust dust2 = Main.dust[num1037];
                        dust2.velocity *= 5f;
                        Main.dust[num1037].velocity.Y -= 3f;
                        Main.dust[num1037].position.X = Projectile.Center.X;
                        Main.dust[num1037].noGravity = false;
                        Main.dust[num1037].noLight = true;
                        Main.dust[num1037].fadeIn = 0.4f;
                        dust2 = Main.dust[num1037];
                        dust2.scale *= 0.3f;
                    }
                    else
                    {
                        Main.dust[num1037].velocity = Projectile.DirectionFrom(Main.dust[num1037].position) * Main.dust[num1037].velocity.Length() * 0.25f;
                    }
                    Main.dust[num1037].velocity.Y *= -num1020;
                    Main.dust[num1037].customData = num1021;
                }
            }
            for (int num1038 = 0; (float)num1038 < 3f; num1038++)
            {
                if (!(Main.rand.NextFloat() < 0.5f))
                {
                    int num1039 = Utils.SelectRandom<int>(Main.rand, 6, 259, 158);
                    int num1040 = Dust.NewDust(vector162, Projectile.width, num1035, num1039, 0f, -2.5f * (float)(-num1020));
                    Main.dust[num1040].alpha = 200;
                    Dust dust2 = Main.dust[num1040];
                    dust2.velocity *= new Vector2(0.6f, 1.5f);
                    dust2 = Main.dust[num1040];
                    dust2.scale += Main.rand.NextFloat() / 2f;
                    if (num1020 == -1 && Main.rand.Next(4) != 0)
                    {
                        Main.dust[num1040].velocity.Y -= 0.2f;
                    }
                    Main.dust[num1040].customData = num1021;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 600);
        }
    }
}