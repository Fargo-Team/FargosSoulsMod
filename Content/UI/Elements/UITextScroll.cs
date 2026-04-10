using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class UITextScroll : UIElement
    {
        float progress = 0f;
        DynamicSpriteFont font;
        string text;
        float timer = 0f;
        float scrollSpeed;
        int scrollDelay;
        int scrollCD = 0;

        public UITextScroll(DynamicSpriteFont font, string text, float scrollSpeed = 1, int scrollDelay = 90)
        {
            this.font = font;
            this.text = text;
            this.scrollDelay = scrollDelay;
            this.scrollSpeed = scrollSpeed;
            scrollCD = scrollDelay;

            SetPadding(2);
        }

        public void SetText(string text)
        {
            this.text = text;
        }

        public void ResetScroll(bool top = true)
        {
            scrollCD = scrollDelay;
            scrollDown = !top;
        }

        public void SetProgress(float progress)
        {
            bool top = progress <= 0.5f;
            this.progress = progress;
            ResetScroll(top);
        }

        private readonly RasterizerState rastState = new RasterizerState
        {
            CullMode = CullMode.None,
            ScissorTestEnable = true
        };

        private bool scrollDown = true;
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (ContainsPoint(Main.MouseScreen))
            {
                PlayerInput.LockVanillaMouseScroll("FargowiltasSouls");
                if (PlayerInput.ScrollWheelDeltaForUI != 0)
                {

                    timer = 0;
                    progress += scrollSpeed * (PlayerInput.ScrollWheelDelta / 8f) / scrollDelay;
                    progress = MathHelper.Clamp(progress, 0, 1);

                    scrollCD = scrollDelay / 2;

                    scrollDown = PlayerInput.ScrollWheelDeltaForUI > 0;
                }

            }

            timer++;

            if (scrollCD > 0)
            {
                scrollCD--;
                return;
            }

            if (scrollDown)
            {
                progress += scrollSpeed / scrollDelay;
            }
            else
            {
                progress -= scrollSpeed / scrollDelay;
            }


            progress = MathHelper.Clamp(progress, 0, 1);

            if (progress == 0 || progress == 1)
            {
                scrollCD = scrollDelay;
                scrollDown = !scrollDown;
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {

            int lineCount = -1;
            float maxWidth = GetInnerDimensions().Width - 2 * (PaddingLeft + PaddingRight);
            Vector2 textPos = GetInnerDimensions().Position() + new Vector2(PaddingLeft, PaddingTop);
            float textHeight = FargoSoulsUtil.GetTextHeight(font, text, out lineCount, maxWidth);
            float aHeight = GetOuterDimensions().Height;

            if (textHeight > aHeight)
            {
                float heightDiff = textHeight - aHeight;
                textPos.Y -= progress * heightDiff;
            }

            TextSnippet[] textSnippets = ChatManager.ParseMessage(text, Color.White).ToArray();
            ChatManager.ConvertNormalSnippets(textSnippets);
            int hoveredSnippet = -1;

            RasterizerState rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;
            Rectangle scissorRectangle = spriteBatch.GraphicsDevice.ScissorRectangle;
            SamplerState anisotropicClamp = SamplerState.AnisotropicClamp;
            spriteBatch.End();
            Rectangle clippingRectangle = GetClippingRectangle(spriteBatch);
            Rectangle adjustedClippingRectangle = Rectangle.Intersect(clippingRectangle, spriteBatch.GraphicsDevice.ScissorRectangle);
            spriteBatch.GraphicsDevice.ScissorRectangle = adjustedClippingRectangle;

            spriteBatch.GraphicsDevice.RasterizerState = rasterizerState;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);

            hoveredSnippet = FargoSoulsUtil.DrawTaggedText(spriteBatch, FontAssets.MouseText.Value, textSnippets, textPos, Color.White, maxWidth);

            rasterizerState = spriteBatch.GraphicsDevice.RasterizerState;

            spriteBatch.End();
            spriteBatch.GraphicsDevice.ScissorRectangle = scissorRectangle;
            spriteBatch.GraphicsDevice.RasterizerState = rasterizerState;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, anisotropicClamp, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);

            if (hoveredSnippet != -1)
                textSnippets[hoveredSnippet].OnHover();
        }
    }
}
