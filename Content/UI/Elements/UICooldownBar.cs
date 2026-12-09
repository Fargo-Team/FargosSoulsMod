using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class UICooldownBar : UIPanel
    {
        public bool Active = true;

        public string NameKey;
        public Texture2D BarTexture;
        public Texture2D FillTexture;
        public Texture2D TicksTexture;
        public Texture2D ItemTexture;
        public int ItemType = -1;
        public Color FillColor;
        public Func<float> FillRatio;
        public Vector2 ItemOffset;
        public bool DisplayAtFull;
        public int FadeDelay;
        public Func<bool> ActiveFunction;
        public int AnimationFrames;

        public float Opacity = 0f;
        public int FadeTimer = 0;
        private int AnimationTimer;

        public UICooldownBar(string nameKey, Texture2D barTexture, Texture2D fillTexture, Texture2D ticksTexture, Texture2D itemTexture, Color fillColor, Func<float> fillRatio, Vector2 itemOffset, bool displayAtFull, int fadeDelay, Func<bool> activeFunction, int animationFrames)
        {
            Active = true;
            NameKey = nameKey;
            BarTexture = barTexture;
            FillTexture = fillTexture;
            TicksTexture = ticksTexture;
            ItemTexture = itemTexture;
            FillColor = fillColor;
            FillRatio = fillRatio;
            ItemOffset = itemOffset;
            DisplayAtFull = displayAtFull;
            FadeDelay = fadeDelay;
            ActiveFunction = activeFunction;
            AnimationFrames = animationFrames;

            Width.Set(CooldownBarManager.BarWidth, 0);
            Height.Set(CooldownBarManager.BarHeight, 0);
        }
        public UICooldownBar(string nameKey, Texture2D barTexture, Texture2D fillTexture, Texture2D ticksTexture, int itemType, Color fillColor, Func<float> fillRatio, Vector2 itemOffset, bool displayAtFull, int fadeDelay, Func<bool> activeFunction, int animationFrames)
        {
            Active = true;
            NameKey = nameKey;
            BarTexture = barTexture;
            FillTexture = fillTexture;
            TicksTexture = ticksTexture;
            ItemTexture = TextureAssets.Item[itemType].Value;
            ItemType = itemType;
            FillColor = fillColor;
            FillRatio = fillRatio;
            ItemOffset = itemOffset;
            DisplayAtFull = displayAtFull;
            FadeDelay = fadeDelay;
            ActiveFunction = activeFunction;
            AnimationFrames = animationFrames;

            Width.Set(CooldownBarManager.BarWidth, 0);
            Height.Set(CooldownBarManager.BarHeight, 0);
        }
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            float fillRatio = FillRatio.Invoke();
            fillRatio = MathHelper.Clamp(fillRatio, 0f, 1f);
            if (!Active || fillRatio <= 0 || (!DisplayAtFull && fillRatio >= 1) || !ActiveFunction.Invoke())
            {
                if (++FadeTimer > FadeDelay || !ActiveFunction.Invoke())
                    Opacity -= 0.02f;
                if (FadeTimer > FadeDelay)
                    FadeTimer = FadeDelay;
            }
            else
            {
                FadeTimer = 0;
                if (Opacity < 0)
                    Opacity = 0;
                Opacity += 0.1f;
            }
            Opacity = MathHelper.Clamp(Opacity, -1, 1f);
            if (Opacity < -0.5f)
                Active = false;
            float opacity = MathHelper.Clamp(Opacity, 0, 1f);
            //base.DrawSelf(spriteBatch);
            //float fillRatio = FillRatio.Invoke();
            fillRatio = MathHelper.Clamp(fillRatio, 0f, 1f);

            CalculatedStyle style = GetDimensions();

            // Drawing
            Vector2 position = style.Position();
            // bar
            spriteBatch.Draw(BarTexture, position - new Vector2(32, 14), BarTexture.Bounds, Color.White * opacity, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);

            // fill
            Rectangle fillRectangle = new(0, 0, FillTexture.Width, FillTexture.Height);
            fillRectangle.Width = (int)(fillRectangle.Width * fillRatio);

            spriteBatch.Draw(FillTexture, position - new Vector2(-18, -8), fillRectangle, FillColor * opacity, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);

            if (ClientConfig.Instance.CooldownBarInformationStyle is CooldownInformationStyle.Ticks or CooldownInformationStyle.Both)
                spriteBatch.Draw(TicksTexture, position - new Vector2(-18, -8), null, Color.White * opacity, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);

            if (ClientConfig.Instance.CooldownBarInformationStyle is CooldownInformationStyle.Percentage or CooldownInformationStyle.Both)
            {
                float percentRatio = (FillRatio.Invoke() / 1f) * 100f;
                percentRatio = Math.Clamp(percentRatio, 0, 100);
                string text = (int)percentRatio + "%";

                Vector2 textPos = position +
                    new Vector2(42, ClientConfig.Instance.CooldownBarInformationStyle == CooldownInformationStyle.Both ? -12 : 4);

                ChatManager.DrawColorCodedStringWithShadow(
                    Main.spriteBatch,
                    FontAssets.ItemStack.Value,
                    text.ToString(),
                    textPos,
                    (fillRatio >= 1 || (!DisplayAtFull && fillRatio <= 0) ? Color.Lime : Color.White) * opacity,
                    0f,
                    Vector2.Zero,
                    Vector2.One);
            }

            // item
            float itemScale = MathHelper.Lerp(1f, 34f / ItemTexture.Width, 0.75f);
            Rectangle itemFrame = ItemTexture.Bounds;
            if (AnimationFrames > 1)
            {
                AnimationTimer++;
                AnimationTimer %= 5 * AnimationFrames;
                int frame = AnimationTimer / 5;
                int frameHeight = (ItemTexture.Height / AnimationFrames);
                itemFrame = new(0, frame * frameHeight, ItemTexture.Width, frameHeight);
            }
            if (ItemType > -1)
            {
                Main.GetItemDrawFrame(ItemType, out Texture2D texture, out Rectangle frame);
                spriteBatch.Draw(texture, position + new Vector2(-7f,13) + ItemOffset, frame, Color.White * opacity, 0f, frame.Size()/2, MathHelper.Lerp(1f, 34f / frame.Width, 0.75f), SpriteEffects.None, 0);
                //Main.DrawItemIcon(spriteBatch, ContentSamples.ItemsByType[ItemType],  - Main.screenPosition, frame, Color.White * opacity, 0f, Vector2.Zero, itemScale);
            }
            else
                spriteBatch.Draw(ItemTexture, position + new Vector2(-24.5f, -6) + ItemOffset, itemFrame, Color.White * opacity, 0f, Vector2.Zero, itemScale, SpriteEffects.None, 0);
        }
    }
}
