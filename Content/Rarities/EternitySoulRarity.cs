using Daybreak.Common.Features.Rarities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Rarities
{
    public class EternitySoulRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;


        private static WrapperShaderData<ShaderEffect.UI.Text.Parameters> UITextPulse;
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            Color emodeColor = FargowiltasSouls.EModeColor();
            bool popup = drawContext.DrawKind == RarityDrawContext.Kind.PopupText;
            //sb.PrepareForShaders
            UITextPulse ??= ShaderEffect.UI.Text.CreateAutoloadPass();
            UITextPulse.Parameters.mainColor = new Color(42, 42, 99).ToVector3();
            UITextPulse.Parameters.secondaryColor = emodeColor.ToVector3();

            RasterizerState rasterizerState = sb.GraphicsDevice.RasterizerState;
            Matrix matrix = popup? Main.GameViewMatrix.TransformationMatrix : Main.UIScaleMatrix;
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, UITextPulse.Shader, matrix);

            UITextPulse.Apply();
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, Color.White, Color.Black, origin, scale.X);
            //draw the tooltip manually
            sb.End();
            sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, rasterizerState, null, matrix);
        }
    }
}
