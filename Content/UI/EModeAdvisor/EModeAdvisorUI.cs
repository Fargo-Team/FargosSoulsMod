using Fargowiltas.Content.UI;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    public class EModeAdvisorUI : FargoUI
    {
        public static string GetText(string suffix) => Language.GetTextValue($"Mods.FargowiltasSouls.UI.EModeAdvisor.{suffix}");

        const float topHeight = 250;
        public override bool MenuToggleSound => true;
        public int BackWidth = 708;
        public int BackHeight = (int)(650 * 0.75f);

        public AdvisorBackPanel BackPanel;
        public UICloseButton CloseButton;
        public AdvisorAccessoryPanel accPanel;
        public AdvisorArrowPanel arrowPanel;
        public AdvisorPortraitPanel portraitPanel;
        public AdvisorSummonPanel summonPanel;
        public AdvisorTipsPanel tipPanel;

        internal IReadOnlyList<AdvisorEntry> entries = [];
        internal int entryIndex = 0;
        public AdvisorEntry Entry => entries[entryIndex];

        public override void OnInitialize()
        {
            RemoveAllChildren();

            Vector2 baseOffset = Main.ScreenSize.ToVector2() / 2f;
            Vector2 offset = new(baseOffset.X - BackWidth / 2, baseOffset.Y - BackHeight / 2);

            BackPanel = new AdvisorBackPanel(2, 15);
            BackPanel.Left.Set(offset.X, 0f);
            BackPanel.Top.Set(offset.Y, 0f);
            BackPanel.Width.Set(BackWidth - 1, 0f);
            BackPanel.Height.Set(BackHeight, 0f);
            BackPanel.PaddingLeft = BackPanel.PaddingRight = BackPanel.PaddingTop = BackPanel.PaddingBottom = 0;
            BackPanel.BackgroundColor = new Color(29, 33, 70) * 0.7f;
            Append(BackPanel);


            base.OnInitialize();
        }

        public override void OnOpen()
        {
            AdvisorEntryManager.RecalculateHighestEntry();
            if (entries.Count == 0)
            {
                entries = AdvisorEntryManager.AdvisorEntries;
                Main.NewText($"[BETA]: Eternity Advisor is not populated with data yet. Expect a lot of missing information!"); // TODO: REMOVE
                RebuildEntryPanel();
            }
            else if (entryIndex > AdvisorEntryManager.HighestIndex) // force back if too far
            {
                ChangeIndex(AdvisorEntryManager.HighestIndex, false);
            }
            else
            {
                moveNext = null;
                RebuildEntryPanel();
            }

            base.OnOpen();
        }

        bool? moveNext = null;
        void ChangeIndex(int newIndex, bool next)
        {
            moveNext = next;
            entryIndex = newIndex;
            RebuildEntryPanel();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            // always center the back panel
            if (BackPanel != null)
            {
                Vector2 baseOffset = Main.ScreenSize.ToVector2() / 2f;
                Vector2 offset = new(baseOffset.X - BackPanel.GetDimensions().Width / 2f, baseOffset.Y - BackPanel.GetDimensions().Height / 2f);

                BackPanel.Left.Set(offset.X, 0f);
                BackPanel.Top.Set(offset.Y, 0f);
            }

            if (BackPanel.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;
        }

        void RebuildAccPanel()
        {
            if (accPanel != null)
                BackPanel.RemoveChild(accPanel);

            accPanel = new AdvisorAccessoryPanel(Entry);
            accPanel.Top.Set(8, 0);
            accPanel.Left.Set(16, 0);
            accPanel.Width.Set(300 + 6 + 120, 0);
            accPanel.Height.Set(250, 0);
            BackPanel.Append(accPanel);
        }

        void RebuildArrows()
        {
            if (arrowPanel != null)
                BackPanel.RemoveChild(arrowPanel);

            arrowPanel = new AdvisorArrowPanel(entryIndex, ChangeIndex, moveNext);
            arrowPanel.Top.Set(topHeight + 18 + 4 + 150 + 6, 0);
            arrowPanel.Left.Set(0, 0);
            arrowPanel.Width.Set(BackWidth - 40, 0);
            arrowPanel.Height.Set(50, 0);
            arrowPanel.HAlign = 0.5f;
            BackPanel.Append(arrowPanel);
        }

        internal void RebuildEntryPanel()
        {

            OnInitialize();

            if (Entry == null)
                return;

            BackPanel.RemoveAllChildren();

            RebuildAccPanel();

            portraitPanel = new AdvisorPortraitPanel(Entry);
            BackPanel.Append(portraitPanel);
            portraitPanel.CreatePortrait();

            RebuildArrows();

            summonPanel = new AdvisorSummonPanel(Entry);
            summonPanel.Top.Set(topHeight - 80 + 14 + 6, 0);
            summonPanel.Left.Set(4 + 300 + 26 + 120 + 6, 0);
            summonPanel.Width.Set(230, 0);
            summonPanel.Height.Set(230, 0);
            BackPanel.Append(summonPanel);

            tipPanel = new AdvisorTipsPanel(Entry.DeviTip.Value, Entry.IsUnlocked());
            tipPanel.Top.Set(250 + 14 + 4, 0);
            tipPanel.Left.Set(16, 0);
            tipPanel.Width.Set(300 + 6 + 120, 0);
            tipPanel.Height.Set(150, 0);
            BackPanel.Append(tipPanel);

            CloseButton = new UICloseButton();
            CloseButton.Left.Set(-24, 1f);
            CloseButton.Top.Set(2, 0);
            CloseButton.OnLeftClick += CloseButton_OnLeftClick;
            BackPanel.Append(CloseButton);
        }

        private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            FargoUIManager.Close<EModeAdvisorUI>();
        }
    }
}
