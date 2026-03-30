using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    public class AdvisorArrowPanel : UIFargoPanel
    {
        public Action<int, bool> OnClick;
        int index;
        AdvisorEntry currEntry;
        AdvisorEntry? prevEntry;
        AdvisorEntry? nextEntry;

        public AdvisorArrowPanel(int index, Action<int, bool> OnClick, bool? hitNext)
        {
            this.index = index;
            this.OnClick = OnClick;

            currEntry = AdvisorEntryManager.GetEntryByIndex(index);
            prevEntry = AdvisorEntryManager.GetNextLowestEntry(currEntry, true);
            nextEntry = AdvisorEntryManager.GetNextHighestEntry(currEntry, true);

            int parentWidth = 300 + 26 + 120 + 200;

            if (prevEntry != null)
            {
                int wait = hitNext.HasValue && !hitNext.Value ? 15 : 0;
                var prevButton = new ArrowIcon(index - 1, false, wait);
                prevButton.Width.Set(40, 0);
                prevButton.Height.Set(40, 0);
                prevButton.Left.Set(0, 0);
                prevButton.Top.Set(0, 0);
                prevButton.ChangePage = OnClick;
                this.Append(prevButton);

                var text = new UIText(prevEntry.GetEntryNameText());
                text.Left.Set(42, 0);
                text.Top.Set(6, 0);
                text.Width.Set(parentWidth, 0);
                text.Height.Set(30, 0);
                text.TextOriginX = 0f;
                text.VAlign = 0.5f;
                this.Append(text);
            }

            var highestEntry = AdvisorEntryManager.HighestUnlockedEntry();
            var nextNext = AdvisorEntryManager.GetNextHighestEntry(highestEntry);
            int hIndex = nextNext != null ? nextNext.SortedIndex : highestEntry.SortedIndex;
            if (nextEntry != null && nextEntry.SortedIndex <= hIndex)
            {
                int wait = hitNext.HasValue && hitNext.Value ? 15 : 0;
                var nextButton = new ArrowIcon(index + 1, true, wait);
                nextButton.Width.Set(40, 0);
                nextButton.Height.Set(40, 0);
                nextButton.Left.Set(parentWidth - 42 - 12, 0);
                nextButton.Top.Set(0, 0);
                nextButton.ChangePage = OnClick;
                this.Append(nextButton);

                var text2 = new UIText(nextEntry.GetEntryNameText());
                text2.Left.Set(42, 0);
                text2.Top.Set(6, 0);
                text2.Width.Set(parentWidth - 42 - 18 - 42, 0);
                text2.Height.Set(30, 0);
                text2.TextOriginX = 1.0f;
                text2.VAlign = 0.5f;
                this.Append(text2);
            }
        }
    }

    internal class ArrowIcon : UIElement
    {
        internal Action<int, bool> ChangePage;
        static Asset<Texture2D> arrowTexture = ModContent.Request<Texture2D>("Terraria/Images/UI/TexturePackButtons");
        static Asset<Texture2D> arrowGlow = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/UI/TexturePackButtons_glow");
        Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
        int index;
        bool next;

        int hoverTime = 0;
        int waitTime = 0;

        internal ArrowIcon(int index, bool next, int waitTime)
        {
            this.index = index;
            this.next = next;
            this.waitTime = waitTime;
            OverrideSamplerState = SamplerState.PointClamp;
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            if (waitTime == 0)
                SoundEngine.PlaySound(SoundID.MenuTick);
            base.MouseOver(evt);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            bool hovering = ContainsPoint(Main.MouseScreen);

            if (hovering && waitTime == 0)
            {
                hoverTime = Math.Min(hoverTime + 1, 10);
            }
            else
                hoverTime = Math.Max(hoverTime - 1, 0);

            int dir = next ? 1 : -1;
            if (hoverTime > 0)
            {
                Vector2 lineScale = new Vector2(0.03f * hoverTime, 11f);
                float rot = next ? MathHelper.Pi : 0;

                spriteBatch.Draw(line.Value, GetOuterDimensions().Center() - new Vector2(dir * lineScale.X * line.Size().X / 2, 0), line.Frame(), Color.Gold * 0.6f, rot, line.Frame().Size() / 2, lineScale, SpriteEffects.None, 0f);
            }

            Rectangle frame = arrowTexture.Value.Frame(2, 2, next ? 1 : 0, 1);
            Rectangle glowFrame = arrowTexture.Value.Frame(2, 2, next ? 1 : 0, 1);
            if (hovering && waitTime == 0)
                spriteBatch.Draw(arrowGlow.Value, GetOuterDimensions().Center() + new Vector2(0, 1), glowFrame, Color.White, 0f, glowFrame.Size() / 2, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(arrowTexture.Value, GetOuterDimensions().Center() + new Vector2(dir * 3 * MathF.Sin(waitTime * MathHelper.Pi / 15), 1), frame, Color.White, 0f, frame.Size() / 2, 1f, SpriteEffects.None, 0f);

            if (waitTime > 0)
                waitTime--;
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            if (waitTime > 0)
                return;

            ChangePage.Invoke(index, next);
            base.LeftClick(evt);
        }
    }
}
