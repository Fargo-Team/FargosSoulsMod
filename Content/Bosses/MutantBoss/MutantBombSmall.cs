using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantBombSmall : MutantBomb
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantBombSmall.KEY;
        private static Asset<Texture2D> Texture_Cyan;
        public bool IsCyan = false;
        public ref float Cyan => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            if (!Main.dedServ)
            {
                Texture_Cyan = FargoTexture.Content.Bosses.MutantBoss.MutantBombSmallCyan.Asset;
            }
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 275;
            Projectile.height = 275;
            Projectile.scale = 1f;
            Projectile.FargoSouls().TimeFreezeImmune = false;
        }

        public override bool? CanDamage()
        {
            if (IsCyan)
            {
                if (Projectile.frame >= 0 && Projectile.frame < 4)
                {
                    Projectile.FargoSouls().GrazeCD = 1;
                    return false;
               
                }
            }
            else
            {
                if (Projectile.frame >= 2 && Projectile.frame <= 4)
                {
                    Projectile.FargoSouls().GrazeCD = 1;
                    return false;
                }
            }
            return true;
        }

        public override void AI()
        {
            if (Cyan == 1)
                IsCyan = true;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);

            }

            if (IsCyan)
            {
                if (++Projectile.frameCounter >= 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 6)
                    {
                        Projectile.frame--;
                        Projectile.Kill();
                    }
                }
            }
            else
            {
                if (++Projectile.frameCounter >= 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 7)
                    {
                        Projectile.frame--;
                        Projectile.Kill();
                    }
                }
            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D cyan = Texture_Cyan.Value;
            int y3 = 250 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, 250);
            int y4 = 242 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle2 = new(0, y4, cyan.Width, 242);

            Vector2 origin2 = rectangle.Size() / 2f;
            Color color = Projectile.GetAlpha(lightColor);
            color.A = 255;
            if (IsCyan) 
            {
                Main.EntitySpriteDraw(cyan, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                   new Rectangle?(rectangle2), color, Projectile.rotation, origin2,
                   Projectile.scale * 1.2f, SpriteEffects.None, 0);
            }
            else
            {
                Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                    new Rectangle?(rectangle), color, Projectile.rotation, origin2,
                    Projectile.scale * 1.2f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}