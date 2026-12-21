using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviRitual : BaseArena
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public DeviRitual() : base(MathHelper.Pi / 140f, 1000f, ModContent.NPCType<DeviBoss>(), -1, 3) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public float FadeoutTimer = 0;
        protected override void Movement(NPC npc)
        {
            if (npc.ai[0] <= 10)
            {
                FadeoutTimer++;
                Projectile.Opacity = 1f - FadeoutTimer / 30f;
                if (FadeoutTimer > 30f)
                    Projectile.Kill();
            }
                
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            if (Projectile.GetSourceNPC() != null)
            target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
        }
        private static WrapperShaderData<ShaderEffect.Auras.DeviDarknessShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            float leeway = Projectile.width / 2 * Projectile.scale;
            leeway *= 1.5f;
            float radius = threshold - leeway;
            Vector2 auraPos = Projectile.Center;
            var target = Main.LocalPlayer;
            float scale = MathF.Sqrt(Projectile.scale);

            var blackTile = TextureAssets.MagicPixel;

            if (!blackTile.IsLoaded)
                return false;

            Shader ??= ShaderEffect.Auras.DeviDarknessShader.CreateAutoloadPass();

            Shader.Parameters.radius = radius;
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = Projectile.Opacity;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, default);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
    }
}