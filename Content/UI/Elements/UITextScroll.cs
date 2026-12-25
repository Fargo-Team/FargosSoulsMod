using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Globalization;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class UITextScroll : UIElement
    {
        DynamicSpriteFont font;
        float scrollSpeed;
        int scrollDelay;

        float progress;
        int scrollCD;
        private bool scrollDown = true;
        private bool manuallyScrolled;

        string text;
        private TextSnippet[]? wrappedText;
        private float wrappedWidth;
        private CultureInfo? wrappedCulture;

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
            wrappedText = null;
        }

        public void ResetScroll(bool top = true)
        {
            scrollCD = scrollDelay;
            scrollDown = !top;
        }

        public void SetProgress(float progress)
        {
            if (manuallyScrolled)
                return;

            this.progress = progress;
            ResetScroll(progress <= 0.5f);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (ContainsPoint(Main.MouseScreen))
            {
                PlayerInput.LockVanillaMouseScroll("FargowiltasSouls");
                if (PlayerInput.ScrollWheelDeltaForUI != 0)
                {
                    progress -= scrollSpeed * (PlayerInput.ScrollWheelDelta / 8f) / scrollDelay;
                    progress = MathHelper.Clamp(progress, 0, 1);
                    manuallyScrolled = true;
                }
            }

            if (manuallyScrolled)
                return;

            if (scrollCD > 0)
            {
                scrollCD--;
                return;
            }

            float step = 0.6f * scrollSpeed / scrollDelay;
            progress = MathHelper.Clamp(progress + (scrollDown ? step : -step), 0, 1);

            if (progress == 0 || progress == 1)
            {
                scrollCD = scrollDelay;
                scrollDown = !scrollDown;
            }
        }

        internal static TextSnippet[] WrapText(DynamicSpriteFont font, string text, float maxWidth, CultureInfo culture)
        {
            List<TextSnippet> snippets = ChatManager.ParseMessage(text, Color.White);
            float usedWidth = 0;

            for (int i = 0; i < snippets.Count; i++)
            {
                TextSnippet snippet = snippets[i];

                // Measure icons as ChatManager does and keep their hover handlers intact.
                if (snippet.UniqueDraw(true, out Vector2 size, null, scale: snippet.Scale))
                {
                    if (usedWidth > 0 && usedWidth + size.X > maxWidth)
                    {
                        snippets.Insert(i, new TextSnippet("\n"));
                        i++;
                        usedWidth = 0;
                    }

                    usedWidth += size.X;
                    continue;
                }

                float lineWidth = maxWidth / snippet.Scale;
                string[] paragraphs = snippet.Text.Split('\n');
                for (int p = 0; p < paragraphs.Length; p++)
                {
                    if (p > 0)
                    {
                        usedWidth = 0;
                    }

                    string paragraph = paragraphs[p];
                    if (paragraph.Length == 0)
                    {
                        continue;
                    }

                    float remaining = (maxWidth - usedWidth) / snippet.Scale;
                    if (usedWidth > 0 && font.MeasureString(paragraph).X > remaining)
                    {
                        string firstLine = GetPartialLine(font, paragraph, remaining, culture);
                        string rest = paragraph[firstLine.Length..].TrimStart(' ');
                        paragraphs[p] = firstLine + "\n" + font.CreateWrappedText(rest, lineWidth, culture);
                    }
                    else
                    {
                        paragraphs[p] = font.CreateWrappedText(paragraph, lineWidth, culture);
                    }
                }

                snippet.Text = string.Join('\n', paragraphs);
                int lastBreak = snippet.Text.LastIndexOf('\n');
                if (lastBreak >= 0)
                {
                    usedWidth = 0;
                }

                usedWidth += font.MeasureString(snippet.Text[(lastBreak + 1)..]).X * snippet.Scale;
            }

            TextSnippet[] result = snippets.ToArray();
            ChatManager.ConvertNormalSnippets(result);
            return result;
        }

        private static string GetPartialLine(DynamicSpriteFont font, string text, float remaining, CultureInfo culture)
        {
            if (remaining <= 0)
            {
                return string.Empty;
            }

            // The leading space lets the font move a whole word to the next line after an icon.
            float probeWidth = remaining + font.MeasureString(" ").X;
            string probe = font.CreateWrappedText(" " + text, probeWidth, culture);
            int lineEnd = probe.IndexOf('\n');
            if (lineEnd <= 1)
            {
                return string.Empty;
            }

            string firstLine = probe[1..lineEnd];
            if (!text.StartsWith(firstLine, StringComparison.Ordinal) || font.MeasureString(firstLine).X > remaining)
            {
                return string.Empty;
            }

            return firstLine;
        }

        private TextSnippet[] GetWrappedText(float maxWidth)
        {
            CultureInfo culture = Language.ActiveCulture.CultureInfo;
            if (wrappedText == null || wrappedWidth != maxWidth || wrappedCulture != culture)
            {
                wrappedText = WrapText(font, text, maxWidth, culture);
                wrappedWidth = maxWidth;
                wrappedCulture = culture;
            }

            return wrappedText;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle inner = GetInnerDimensions();
            float maxWidth = inner.Width - 2 * (PaddingLeft + PaddingRight);
            if (maxWidth <= 0 || text.Length == 0)
            {
                return;
            }

            TextSnippet[] textSnippets = GetWrappedText(maxWidth);
            float textHeight = ChatManager.GetStringSize(font, textSnippets, Vector2.One).Y;
            float visibleHeight = inner.Height - PaddingTop - PaddingBottom;
            Vector2 textPos = inner.Position() + new Vector2(PaddingLeft, PaddingTop);
            if (textHeight > visibleHeight)
            {
                textPos.Y -= progress * (textHeight - visibleHeight);
            }

            GraphicsDevice device = spriteBatch.GraphicsDevice;
            RasterizerState rasterizerState = device.RasterizerState;
            Rectangle scissorRectangle = device.ScissorRectangle;

            spriteBatch.End();
            device.ScissorRectangle = Rectangle.Intersect(GetClippingRectangle(spriteBatch), device.ScissorRectangle);
            device.RasterizerState = rasterizerState;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp,
                DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);

            int hoveredSnippet = FargoSoulsUtil.DrawTaggedText(spriteBatch, font, textSnippets, textPos, Color.White, Vector2.One);

            rasterizerState = device.RasterizerState;
            spriteBatch.End();
            device.ScissorRectangle = scissorRectangle;
            device.RasterizerState = rasterizerState;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp,
                DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);

            if (hoveredSnippet != -1)
            {
                textSnippets[hoveredSnippet].OnHover();
            }
        }
    }
}