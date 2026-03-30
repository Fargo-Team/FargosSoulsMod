using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    /// <summary>
    /// Displays an adivsor entry's summon information.
    /// </summary>
    public class AdvisorSummonPanel : UIFargoPanel
    {
        AdvisorEntry entry;
        LocalizedText displayText;

        public AdvisorSummonPanel(AdvisorEntry entry)
        {
            this.entry = entry;
            displayText = entry.OverrideSummonMethodText != null ? Language.GetText(entry.OverrideSummonMethodText) : entry.SummonMethod;

            SetPadding(2);

            UIText title = new UIText(EModeAdvisorUI.GetText("Summon"));
            title.Left.Set(0, 0);
            title.Top.Set(6, 0);
            title.Height.Set(30, 0);
            title.HAlign = 0.5f;

            UITextScroll info = new UITextScroll(FontAssets.MouseText.Value, displayText.Value);
            info.Top.Set(32, 0);
            info.Height.Set(-32, 1f);
            info.Width.Set(-4, 1f);

            if (entry.IsUnlocked())
            {
                Append(title);
                Append(info);
            }

        }

        Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);

            if (!entry.IsUnlocked())
                return;

            Vector2 scale = new Vector2(0.15f, 3f);
            Rectangle frame = line.Frame();
            Vector2 pos = GetDimensions().Position() + new Vector2(GetDimensions().Width / 2, 32);
            spriteBatch.Draw(line.Value, pos + new Vector2(frame.Width * 0.075f, 0), frame, Color.White * 0.7f, 0f, frame.Size() / 2, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(line.Value, pos - new Vector2(frame.Width * 0.075f, 0), frame, Color.White * 0.7f, 0f, frame.Size() / 2, scale, SpriteEffects.FlipHorizontally, 0f);
        }
    }
}
