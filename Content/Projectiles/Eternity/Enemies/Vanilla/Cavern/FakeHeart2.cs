using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class BlowKissHeart : FakeHeart
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Cavern", "FakeHeart");

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;

        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.Opacity = 0.75f;
        }
        public ref float RotDir => ref Projectile.ai[0];
        public ref float Amount => ref Projectile.ai[1];
        public ref float TargetID => ref Projectile.ai[2];
        public override bool CanHitPlayer(Player target) => false;

        public override void AI()
        {
            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            Projectile.Opacity = 0.75f;


            Projectile.rotation = Projectile.velocity.X / 30f;

            Player target = FargoSoulsUtil.PlayerExists(TargetID);
            if (target != null)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 14;
                Projectile.netUpdate = true;

                if (Projectile.Distance(target.Center) <= 14)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int hearts = (int)Amount;
                        for (int i = 0; i < hearts; i++)
                        {
                            Vector2 vel = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / hearts) * 17;
                            Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center, vel, ModContent.ProjectileType<FakeHeart2>(), Projectile.damage, Projectile.knockBack, ai0: RotDir);
                        }
                    }

                    Projectile.Kill();
                }
            }
            else
            {
                Projectile.Kill();
                return;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = GetAlpha(Color.HotPink with { A = 50 } * 0.75f).Value;
                color27 *= 0.4f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            return false;
        }
    }
    public class FakeHeart2 : FakeHeart
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Cavern", "FakeHeart");

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;

        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        Vector2 Origin;
        public ref float RotDir => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            Vector2 inwards;
            if (Origin == Vector2.Zero)
            {
                Origin = Projectile.Center;
                inwards = -Projectile.velocity;
                inwards.Normalize();
            }
            else
            {
                inwards = Projectile.DirectionTo(Origin);
            }

            float totTime = 75;
            float velMax = 17;
            float inVel = MathHelper.SmoothStep(-velMax, velMax, Timer / totTime);
            Projectile.velocity = inVel * inwards + 8f * inwards.RotatedBy(RotDir * MathHelper.PiOver2);

            if (Timer >= 10 && Projectile.Distance(Origin) <= 14)
            {
                Projectile.Kill();
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            Projectile.rotation -= (float)Math.PI / 2;

            Timer++;
        }
        public override bool CanHitPlayer(Player target)
        {
            return Timer >= 30;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.HotPink with { A = 50 } * 0.75f * Projectile.Opacity;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            return base.PreDraw(ref lightColor);
        }
    }
}