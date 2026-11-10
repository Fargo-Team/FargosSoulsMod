using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class ProbeLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_658";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.MiniRetinaLaser;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override bool? CanCutTiles() => false;
        public override bool PreAI()
        {
            if (Projectile.ai[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f }, Projectile.position);
                Projectile.ai[1] = 1;
            }
            return base.PreAI();
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.56f, 0f, 0.35f);
            float num1 = 50f;
            float num2 = 3f;
            Projectile.localAI[0] += num2;
            if (Projectile.localAI[0] > (double)num1)
                Projectile.localAI[0] = num1;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D text = FargoTexture.Content.Projectiles.Weapons.BossWeapons.PrimeLaser.Asset.Value;
            Color color25 = Color.White;
            float num150 = (text.Width - Projectile.width) * 0.5f + Projectile.width * 0.5f;
            Rectangle value7 = new((int)Main.screenPosition.X - 500, (int)Main.screenPosition.Y - 500, Main.screenWidth + 1000, Main.screenHeight + 1000);
            if (Projectile.getRect().Intersects(value7))
            {
                Vector2 value8 = new(Projectile.position.X - Main.screenPosition.X + num150, Projectile.position.Y - Main.screenPosition.Y + Projectile.height / 2 + Projectile.gfxOffY);
                float num176 = 50f;
                float scaleFactor = 3f;
                int num43;
                for (int num177 = 1; num177 <= (int)Projectile.localAI[0]; num177 = num43 + 1)
                {
                    Vector2 value9 = Vector2.Normalize(Projectile.velocity) * num177 * scaleFactor;
                    Color color32 = Projectile.GetAlpha(color25);
                    color32 *= (num176 - num177) / num176;
                    color32.A = 0;
                    SpriteBatch arg_7727_0 = Main.spriteBatch;
                    Vector2 arg_7727_2 = value8 - value9;
                    Rectangle? sourceRectangle2 = null;
                    arg_7727_0.Draw(text, arg_7727_2, sourceRectangle2, color32, Projectile.rotation, new Vector2(num150, Projectile.height / 2), Projectile.scale * (Projectile.ai[0] == 1 ? 2f : 1f), SpriteEffects.None, 0);
                    num43 = num177;
                }
            }
            return false;
        }
    }
}