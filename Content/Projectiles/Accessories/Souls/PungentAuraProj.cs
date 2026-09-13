using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class PungentAuraProj : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override Color? GetAlpha(Color lightColor) => lightColor * Projectile.Opacity; // Color.White * Projectile.Opacity;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }
        public override void AI()
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive() || !player.HasEffect<PungentEyeballCursor>() || player.FargoSouls().SoulofTheMaster)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = Main.MouseWorld;
            Projectile.timeLeft = 60;
            Projectile.ai[0] = 85;
        }

        private static WrapperShaderData<ShaderEffect.Auras.PungentAuraShader.Parameters> PungentAuraShader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return false;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive() || !player.HasEffect<PungentEyeballCursor>() || player.FargoSouls().SoulofTheMaster)
            {
                Projectile.Kill();
                return false;
            }



            Color darkColor = Color.DarkRed;
            Color mediumColor = Color.Red;
            Color lightColor2 = Color.Lerp(Color.IndianRed, Color.White, 0.35f);
            if (player.FargoSouls().PureHeart)
            {
                darkColor = Color.DarkGreen;
                mediumColor = Color.Lime;
                lightColor2 = Color.Teal;
            }

            Vector2 auraPos = Main.MouseWorld;
            float radius = Projectile.ai[0];
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.HoneycombNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity * ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            PungentAuraShader ??= ShaderEffect.Auras.PungentAuraShader.CreateAutoloadPass();
            PungentAuraShader.Parameters.colorMult = 7.35f;
            PungentAuraShader.Parameters.time = Main.GlobalTimeWrappedHourly;
            PungentAuraShader.Parameters.radius = radius;
            PungentAuraShader.Parameters.anchorPoint = auraPos;
            PungentAuraShader.Parameters.screenPosition = Main.screenPosition;
            PungentAuraShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            PungentAuraShader.Parameters.playerPosition = target.Center;
            PungentAuraShader.Parameters.maxOpacity = maxOpacity;
            PungentAuraShader.Parameters.darkColor = darkColor.ToVector4();
            PungentAuraShader.Parameters.midColor = mediumColor.ToVector4();
            PungentAuraShader.Parameters.lightColor = lightColor2.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, PungentAuraShader.Shader, Main.GameViewMatrix.TransformationMatrix);

            PungentAuraShader.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}
