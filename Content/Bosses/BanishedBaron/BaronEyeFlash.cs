using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronEyeFlash : ModProjectile
    {
        public override string Texture => FargoTexture.AdditiveTextures.BloomFlare.KEY;
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 0.15f;
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            if (npc.TypeAlive<BanishedBaron>())
            {
                Projectile.Center = npc.Center + npc.rotation.ToRotationVector2() * npc.width * 0.3f;
                Projectile.velocity = npc.velocity;
            }
            Projectile.localAI[0] += 0.03f;
            if (Projectile.localAI[0] == 1)
            {
                Projectile.ai[1] = Main.rand.NextBool() ? 1 : -1;
            }
            Projectile.rotation += 0.03f;

            if (Projectile.localAI[0] < 2 && Projectile.scale < 0.2f)
                Projectile.scale = Easing.InSine(Projectile.localAI[0]) * 0.15f;

            if (Projectile.localAI[0] > 2.5f)
            {
                Projectile.Opacity -= 0.1f;
            }
            if(Projectile.Opacity == 0)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemAmethyst, 0f, 0f, 0, default, 1.5f);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            Texture2D star = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, star.Width, star.Height);
            float scale = Projectile.scale * Main.rand.NextFloat(1.2f, 1.4f);
            Vector2 origin = new((star.Width / 2) + scale, (star.Height / 2) + scale);

            Main.spriteBatch.Draw(star, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.HotPink * Projectile.Opacity, Projectile.rotation, origin, scale, SpriteEffects.None, 0);
            DrawData starDraw = new(star, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.HotPink * Projectile.Opacity, Projectile.rotation, origin, scale, SpriteEffects.None, 0);
            GameShaders.Misc["LCWingShader"].UseColor(Color.HotPink * Projectile.Opacity).UseSecondaryColor(Color.HotPink * Projectile.Opacity);
            GameShaders.Misc["LCWingShader"].Apply(new DrawData?());
            starDraw.Draw(Main.spriteBatch);
            Main.spriteBatch.ResetToDefault();
            return false;
        }
    }
}
