using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Text;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Nature
{
    public class NatureExplosionTelegraph : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.hostile = true;
            Projectile.Opacity = 0f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 60;

            Projectile.hide = true;
        }

        public override bool? CanDamage()
        {
            return false;
        }
        public ref float NPCID => ref Projectile.ai[0];
        public ref float Radius => ref Projectile.ai[1];
        public ref float Duration => ref Projectile.ai[2];
        public ref float Timer => ref Projectile.localAI[0];
        public override void AI()
        {
            int npcID = (int)NPCID;
            if (npcID.IsWithinBounds(Main.maxNPCs) && Main.npc[npcID] is NPC npc && npc.Alive())
            {
                Projectile.Center = npc.Center;
            }
            else
            {
                Projectile.Kill();
            }

            Timer++;
            Projectile.Opacity = Timer / Duration;
            if (Timer >= Duration)
            {
                Projectile.Kill();
            }
        }

        private static WrapperShaderData<ShaderEffect.Projectiles.NatureExplosionTelegraphShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 auraPos = Projectile.Center;
            float radius = Radius;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.WavyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity;

            Vector4 darkColor = new(0.65f, 0.05f, 0, 1);
            Vector4 midColor = new(1, 0.275f, 0.027f, 1);
            Vector4 lColor = new(1, 0.9f, 0, 1);

            Shader ??= ShaderEffect.Projectiles.NatureExplosionTelegraphShader.CreateAutoloadPass();
            Shader.Parameters.darkColor = darkColor;
            Shader.Parameters.midColor = midColor;
            Shader.Parameters.lightColor = lColor;
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = maxOpacity;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply(); 
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCs.Add(index);
        }
    }
}