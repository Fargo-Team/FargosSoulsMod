using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Nature
{
    public class NatureCloudRaining : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_238";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 28;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;

            Projectile.scale = 1.5f * 1.5f;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            float time = ModeHandler.MasochistMode ? 12 : 20;
            if (++Projectile.ai[0] > time)
            {
                Projectile.ai[0] = 0;

                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.position.X + 14 + Main.rand.Next(Projectile.width - 28),
                        Projectile.position.Y + Projectile.height + 4, 0f, 5f,
                        ModContent.ProjectileType<NatureRain>(), Projectile.damage, 0f, Main.myPlayer);
                }
            }

            if (Projectile.timeLeft <= 20)
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 20f);

            if (Projectile.ai[1] < Projectile.scale - 0.5f)
                Projectile.ai[1] += 0.1f;

            Projectile.Animate(8);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Projectile.GetTexture();
            Vector2 drawPos = Projectile.GetDrawPosition();
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 scale = new(Projectile.ai[1] + 0.5f, Projectile.scale + (Utils.Remap(Projectile.ai[1], 0.5f, Projectile.scale - 0.5f, -1f, 0f)));

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                Main.EntitySpriteDraw(texture, drawPos + afterimageOffset, frame, Projectile.GetAlpha(Color.Gray * Projectile.Opacity), Projectile.rotation, frame.Size() / 2, scale, spriteEffects);
            }
            Main.spriteBatch.ResetToDefault();
            Main.EntitySpriteDraw(texture, drawPos, frame, Projectile.GetAlpha(Color.White * Projectile.Opacity), Projectile.rotation, frame.Size() / 2, scale, spriteEffects);
            return false;
        }
    }
}