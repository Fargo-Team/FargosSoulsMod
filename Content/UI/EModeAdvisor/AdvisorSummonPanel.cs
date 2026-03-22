using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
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
    public class AdvisorSummonPanel : UIPanel
    {
        AdvisorEntry entry;
        LocalizedText displayText;

        public AdvisorSummonPanel(AdvisorEntry entry)
        {
            this.entry = entry;

            SetPadding(2);

            UIText title = new UIText(EModeAdvisorUI.GetText("Summon"));
            title.Left.Set(0, 0);
            title.Top.Set(6, 0);
            title.Height.Set(30, 0);
            title.HAlign = 0.5f;
            if (entry.IsUnlocked())
                Append(title);

            displayText = entry.OverrideSummonMethodText != null ? Language.GetText(entry.OverrideSummonMethodText) : entry.SummonMethod;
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

            // Have to manual draw text because wrapped uitext kills item tags
            string info = displayText.Value;
            TextSnippet[] textSnippets = ChatManager.ParseMessage(info, Color.White).ToArray();
            ChatManager.ConvertNormalSnippets(textSnippets);
            int hoveredSnippet = -1;

            Vector2 textPos = GetOuterDimensions().Position() + new Vector2(6, 40);

            foreach (Vector2 direction in ChatManager.ShadowDirections)
            {
                ChatManager.DrawColorCodedStringShadow(spriteBatch, FontAssets.MouseText.Value, textSnippets, textPos + (0.1f * direction),
                    Color.Black, 0f, Vector2.Zero, Vector2.One, Width.Pixels - (7 * 2), 1);
            }
            Vector2 size = ChatManager.DrawColorCodedString(spriteBatch, FontAssets.MouseText.Value, textSnippets,
                textPos, Color.White, 0f, Vector2.Zero, Vector2.One, out hoveredSnippet, Width.Pixels - (7 * 2), false);

            if (hoveredSnippet != -1)
                textSnippets[hoveredSnippet].OnHover();
        }
    }
}
