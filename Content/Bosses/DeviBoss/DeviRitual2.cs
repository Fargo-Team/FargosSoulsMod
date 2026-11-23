 
using FargowiltasSouls.Content.Sky;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviRitual2 : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.DeviBoss.DeviRitual2.KEY;
        private const float PI = (float)Math.PI;
        private const float rotationPerTick = PI / 57f;
        private const float threshold = 150;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<DeviBoss>());
            if (npc != null)
            {
                Lighting.AddLight(Projectile.Center, Color.White.ToVector3());
                Projectile.alpha -= 2;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                Projectile.Center = npc.Center;
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.alpha += 2;
                if (Projectile.alpha > 255)
                {
                    Projectile.Kill();
                    return;
                }
            }

            Projectile.timeLeft = 2;
            Projectile.scale = 1f - Projectile.alpha / 255f;
            Projectile.ai[0] -= rotationPerTick;
            if (Projectile.ai[0] < -PI)
            {
                Projectile.ai[0] += 2f * PI;
                Projectile.netUpdate = true;
            }
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Projectile.GetAlpha(lightColor);

            for (int x = 0; x < 9; x++)
            {
                Vector2 drawOffset = new Vector2(threshold / (Main.getGoodWorld ? 2 : 1) * Projectile.scale / 2f, 0f).RotatedBy(Projectile.ai[0]);
                float rotation = 2f * PI / 9f * x;
                drawOffset = drawOffset.RotatedBy(rotation);
            }
            return false;
        }

        void DrawLightBeam(SpriteBatch spriteBatch, Vector2 position)
        {
            DeviSky sky = (DeviSky)SkyManager.Instance["FargowiltasSouls:DeviSky"];
            if (!sky.IsLoaded)
                return;

            Color color = Color.White;

            var texture = sky.Texture_Light.Value;
            Vector2 origin = texture.Size() * 0.5f;

            spriteBatch.Draw(texture, position, null, color, 0, origin, 1, SpriteEffects.None, 0);

            texture = sky.Texture_Beam.Value;
            origin = texture.Size() * 0.5f;
            origin.Y += texture.Height * 0.5f;

            Vector2 endPos = Main.screenPosition + Vector2.UnitX * Main.screenWidth;
            Vector2 scale = new Vector2(10, Vector2.Distance(position, endPos)) / texture.Size() * 0.5f;
            float rotation = endPos.DirectionFrom(position).ToRotation();

            spriteBatch.Draw(texture, position, null, color, (Main.LocalPlayer.Center - position).SafeNormalize(Vector2.Zero).ToRotation() + float.Pi, origin, 1, SpriteEffects.None, 0);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}