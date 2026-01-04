using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class FleshHandLaser : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 2;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.66f, PitchRange = (0.3f, 0.6f)}, Projectile.Center);

            if (Projectile.ai[2] != 0) //regurg
            {
                Projectile.penetrate = 3;
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = -1;
                Projectile.ignoreWater = true;
                Projectile.tileCollide = false;
            }
        }

        public override void AI()
        {
            if (Projectile.ai[2] > 1)
                Lighting.AddLight(Projectile.Center, 0.4f, 0f, 0.4f);
            else Lighting.AddLight(Projectile.Center, 0.8f, 0f, 0f);
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (Projectile.alpha > 0)
                Projectile.alpha -= (int)(Projectile.velocity.Length() * 0.9f);
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;

            if (Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Projectile.ai[2] > 1 ? DustID.RedTorch : DustID.PurpleTorch, Alpha: 100, Scale: 1.5f);
                d.noGravity = true;
            }

            float num1 = Projectile.ai[2] > 0 ? 100f : 50f;
            float num2 = 3f;
            Projectile.localAI[0] += num2;
            if (Projectile.localAI[0] > (double)num1)
                Projectile.localAI[0] = num1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[2] == 0)
                target.AddBuff(BuffID.ShadowFlame, Main.rand.Next(120, 181));
            else if (Projectile.penetrate > 1)
            {
                Projectile.Opacity -= 0.66f;
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5), Projectile.ai[2] > 1 ? DustID.RedTorch : DustID.PurpleTorch, Alpha: 100, Scale: 2);
                    d.noGravity = true;
                    d.velocity *= 0.5f;
                    d.velocity += Projectile.velocity * Main.rand.NextFloat(0, 0.4f);
                }
            }
        }

        public override void OnKill(int timeleft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5), Projectile.ai[2] > 1 ? DustID.RedTorch : DustID.PurpleTorch, Alpha: 100, Scale: 2);
                d.noGravity = true;
                d.velocity *= 0.5f;
                d.velocity += Projectile.velocity * Main.rand.NextFloat(0, 0.4f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = Projectile.ai[2] > 1 ? FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "PrimeLaser").Value : TextureAssets.Projectile[Type].Value;
            float fadepos = (t.Width - Projectile.width) * 0.5f + Projectile.width * 0.5f;
            Rectangle rect = new((int)Main.screenPosition.X - 500, (int)Main.screenPosition.Y - 500, Main.screenWidth + 1000, Main.screenHeight + 1000);
            if (Projectile.getRect().Intersects(rect))
            {
                Vector2 traildist = new(Projectile.position.X - Main.screenPosition.X + fadepos, Projectile.position.Y - Main.screenPosition.Y + Projectile.height / 2 + Projectile.gfxOffY);
                float scaleFactor = 2f;
                int previousindex;
                float colorMult = Projectile.ai[2] > 0 ? 100f : 50f;
                for (int i = 1; i <= (int)Projectile.localAI[0]; i = previousindex + 1)
                {
                    Vector2 pos = Vector2.Normalize(Projectile.velocity) * i * scaleFactor;
                    Color color = Projectile.GetAlpha(Projectile.ai[2] > 1 ? Color.Lerp(Color.Red, Color.White, 0.3f) : Color.DarkViolet);
                    color *= (colorMult - i) / colorMult;
                    color.A = 0;
                    Vector2 drawpos = traildist - pos;
                    Rectangle? sourceRectangle2 = null;
                    Main.spriteBatch.Draw(t, drawpos, sourceRectangle2, color, Projectile.rotation, new Vector2(fadepos, Projectile.height / 2), Projectile.scale, SpriteEffects.None, 0);
                    previousindex = i;
                }
            }
            return false;
        }
    }
}