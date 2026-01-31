using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    public class CirnoIceCube : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60; //
            Projectile.penetrate = 1;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.tileCollide = true;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X / 10;
            if (Projectile.alpha > 50)
                Projectile.alpha -= 50;
            else Projectile.alpha = 50; //ice is hollow

            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceRod, Alpha: 100);
            d.velocity /= 2;
            d.velocity -= Projectile.velocity / 4;
            d.noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            //crystal bullet tm
            SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.position);

            for (int num596 = 0; num596 < 5; num596++)
            {
                int num597 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.IceRod, Alpha: 100);
                Main.dust[num597].noGravity = true;
                Dust dust2 = Main.dust[num597];
                dust2.velocity *= 1.5f;
                dust2 = Main.dust[num597];
                dust2.scale *= 0.9f;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                for (int num598 = 0; num598 < 2; num598++)
                {
                    float num599 = (0f - Projectile.velocity.X) * (float)Main.rand.Next(40, 70) * 0.01f + (float)Main.rand.Next(-20, 21) * 0.4f;
                    float num600 = (0f - Projectile.velocity.Y) * (float)Main.rand.Next(40, 70) * 0.01f + (float)Main.rand.Next(-20, 21) * 0.4f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.position.X + num599, Projectile.position.Y + num600, num599, num600, ModContent.ProjectileType<CirnoIceChunk>(), (int)((double)Projectile.damage * 0.5), 0f, Projectile.owner);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally; 

            Texture2D t = TextureAssets.Projectile[Type].Value;
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.Cyan * Projectile.Opacity * 0.25f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), null, color27, Projectile.oldRot[i], t.Size() / 2, Projectile.scale - (0.05f * (i - 1)), effects);
            }
            return false;
        }
    }
}
