using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomLaser : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.SaucerLaser);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 5;
            Projectile.height = 5;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.SaucerLaser;
            Projectile.hostile = true;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.Bosses;

            if (WorldSavingSystem.MasochistModeReal)
                Projectile.FargoSouls().GrazeCheck = Projectile => false;
        }

        public override void AI()
        {
            AbomBoss.KillProjectileOutsideBorder(Projectile);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.FireworkFountain_Yellow);
                Main.dust[d].velocity *= 3;
                if (!Main.rand.NextBool(3))
                    Main.dust[d].noGravity = true;
                else Main.dust[d].velocity *= 0.4f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new(255 - Projectile.alpha, 255 - Projectile.alpha, 255 - Projectile.alpha);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            float fadepos = (t.Width - Projectile.width) * 0.5f + Projectile.width * 0.5f;
            Rectangle rect = new((int)Main.screenPosition.X - 500, (int)Main.screenPosition.Y - 500, Main.screenWidth + 1000, Main.screenHeight + 1000);
            if (Projectile.getRect().Intersects(rect))
            {
                Vector2 traildist = new(Projectile.position.X - Main.screenPosition.X + fadepos, Projectile.position.Y - Main.screenPosition.Y + Projectile.height / 2 + Projectile.gfxOffY);
                float scaleFactor = 3f;
                int previousindex;
                float colorMult = 100f;
                for (int i = 1; i <= (int)Projectile.localAI[0]; i = previousindex + 1)
                {
                    Vector2 pos = Vector2.Normalize(Projectile.velocity) * i * scaleFactor;
                    Color color = Projectile.GetAlpha(lightColor);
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