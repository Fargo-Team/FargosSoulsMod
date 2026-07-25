using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Terraria.UI.Chat;
using UIToggle = FargowiltasSouls.Content.UI.Elements.UIToggle;
using UISearchBar = Fargowiltas.Content.UI.UISearchBar;

namespace FargowiltasSouls.Content.UI.SoulToggler
{
    public class SoulTogglerUI : FargoUI
    {
        UIDragablePanel BackPanel;
        UIFargoPanel InnerPanel;
        UICloseButton CloseButton;
        UIList HeaderList;
        UIScrollbar Scrollbar;
        public UIText SettingText;
        UISearchBar SearchBar;
        UIPanel InnerSettingsPanel;

        const int BackWidth = 450;
        const int BackHeight = (int)(1.6f * BackWidth);

        bool BuildList = true;
        bool ForceBuildOpen = false;
        int BuildCooldown = 0;

        public override void OnInitialize()
        {
            Vector2 baseOffset = CombinedUI.CenterRight;
            Vector2 offset = new(baseOffset.X, baseOffset.Y - BackHeight / 2f);

            RemoveAllChildren();

            HeaderList = new UIList();
            HeaderList.Height.Set(-80f, 1f);
            HeaderList.Width.Set(-12f, 1f);
            HeaderList.Top.Set(86f, 0f);
            HeaderList.ListPadding = 4;
            HeaderList.HAlign = 0.5f;

            Scrollbar = new UIScrollbar();
            Scrollbar.Width.Set(20f, 0);
            Scrollbar.Left.Set(-14f, 1f);
            Scrollbar.Height.Set(0f, 1f);
            HeaderList.SetScrollbar(Scrollbar);

            BackPanel = new UIDragablePanel(Scrollbar);
            BackPanel.Width.Set(BackWidth, 0f);
            BackPanel.Height.Set(BackHeight, 0f);
            BackPanel.Top.Set(offset.Y, 0f);
            BackPanel.Left.Set(offset.X, 0f);

            SearchBar = new UISearchBar(BackWidth - 34, 26);
            SearchBar.Left.Set(-6, 0);
            SearchBar.Top.Set(-6, 0);
            SearchBar.OnTextChange += SearchBar_OnTextChange;

            InnerPanel = new UIFargoPanel();
            InnerPanel.Width.Set(BackWidth - 12, 0f);
            InnerPanel.Height.Set(BackHeight - 42, 0f);
            InnerPanel.Top.Set(22f, 0f);
            InnerPanel.HAlign = 0.5f;
            InnerPanel.PaddingLeft = 0f;

            InnerSettingsPanel = new UIPanel();
            InnerSettingsPanel.Width.Set(1f, 0f);
            InnerSettingsPanel.Height.Set(70f, 0f);
            InnerSettingsPanel.SetPadding(0);

            SettingText = new UIText("", 0.75f);
            SettingText.Top.Set(56f, 0f);
            SettingText.Width.Set(0f, 1f);
            SettingText.Height.Set(20f, 0);
            SettingText.TextOriginX = 0.5f;
            InnerSettingsPanel.Append(SettingText);

            CloseButton = new UICloseButton();
            CloseButton.Left.Set(-14, 1f);
            CloseButton.Top.Set(-8, 0);
            CloseButton.OnLeftClick += CloseButton_OnLeftClick;

            InnerPanel.Append(InnerSettingsPanel);
            InnerPanel.Append(Scrollbar);
            InnerPanel.Append(HeaderList);
            

            BackPanel.Append(InnerPanel);
            BackPanel.Append(SearchBar);
            BackPanel.Append(CloseButton);
            Append(BackPanel);
        }

        private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            FargoUIManager.Close<SoulTogglerUI>();
        }

        public override void OnOpen()
        {
            base.OnOpen();

            BuildList = true;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            
            if (BuildList && BuildCooldown <= 0)
            {
                RebuildList();
                BuildCooldown = 30;
            }

            if (BuildCooldown > 0)
                BuildCooldown--;

            InnerPanel.BackgroundColor = Color.Lerp(Color.Purple, Color.Black, 0.5f + 0.2f * MathF.Sin(Main.GlobalTimeWrappedHourly / 3f));
        }

        public override void OnClose()
        {
            base.OnClose();

            BuildList = true;
        }

        private void SearchBar_OnTextChange(string oldText, string currentText)
        { 
            BuildList = true;
            ForceBuildOpen = true;
            Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs = true;
        }

        public void RebuildSettings()
        {
            InnerSettingsPanel.RemoveAllChildren();
            InnerSettingsPanel.Append(SettingText);

            Player player = Main.LocalPlayer;
            SoulToggleBackend toggler = player.FargoSouls().Toggler;
            AccessoryEffectPlayer effectPlayer = player.AccessoryEffects();

            bool hasMinions = false;
            bool hasExtraAttacks = false;
            bool hasExtraJumps = false;
            foreach (ExtraJump jump in ExtraJumpLoader.OrderedJumps)
            {
                ExtraJumpState state = player.GetJumpState(jump);
                if (state.Enabled)
                {
                    hasExtraJumps = true;
                    break;
                }
            }

            for (int i = 0; i < AccessoryEffectLoader.AccessoryEffects.Count; i++)
            {
                if (effectPlayer.EquippedEffects[i] && AccessoryEffectLoader.AccessoryEffects[i].MinionEffect)
                    hasMinions = true;
                if (effectPlayer.EquippedEffects[i] && AccessoryEffectLoader.AccessoryEffects[i].ExtraAttackEffect)
                    hasExtraAttacks = true;
                if (effectPlayer.EquippedEffects[i] && AccessoryEffectLoader.AccessoryEffects[i].ExtraJumpEffect)
                    hasExtraJumps = true;
            }

            var deactivatedMinions = AccessoryEffectLoader.GetEffect<MinionsDeactivatedEffect>();

            // settings
            List<SoulTogglerSetting> settings = [];
            settings.Add(new ToggleTabsSetting(ToggleTabs));
            if (effectPlayer.EquippedEffects[deactivatedMinions.Index])
                settings.Add(new ToggleGalacticMinions(deactivatedMinions));
            else if (hasMinions)
                settings.Add(new ToggleMinions());
            if (hasExtraAttacks)
                settings.Add(new ToggleExtraAttacks());
            if (hasExtraJumps)
                settings.Add(new ToggleExtraJumps());
            float count = settings.Count;
            for (int i = 0; i < count; i++)
            {
                SoulTogglerSetting setting = settings[i];
                setting.Width.Set(0f, 1f / count);
                setting.Left.Set(0f, i / count);
                InnerSettingsPanel.Append(setting);
            }
        }

        public void RebuildList()
        {
            RebuildSettings();

            HeaderList.Clear();
            Player player = Main.LocalPlayer;
            SoulToggleBackend toggler = player.FargoSouls().Toggler;
            AccessoryEffectPlayer effectPlayer = player.AccessoryEffects();

            bool alwaysDisplay = false;

            bool SearchMatches(string[] words) => words.Any(s => s.StartsWith(SearchBar.Input, StringComparison.OrdinalIgnoreCase));

            IEnumerable<Header> LoadedHeaders = ToggleLoader.LoadedHeaders;

            var deactivatedMinions = AccessoryEffectLoader.GetEffect<MinionsDeactivatedEffect>();

            Main.NewText($"--REBUILD--");
            List<SoulTogglerHeader> headers = [];
            foreach (Header header in LoadedHeaders.OrderBy(h => h.Priority))
            {
                SoulTogglerHeader listHeader = new SoulTogglerHeader(header.HeaderDescription, header.Mod.Name, header.Item);

                string[] headerWords = header.GetRawToggleName().Split(' ');
                IEnumerable<Toggle> headerToggles = toggler.Toggles.Values.Where((toggle) =>
                {
                    string[] words = toggle.GetRawToggleName().Split(' ');
                    return
                    (effectPlayer.Equipped(toggle.Effect) || alwaysDisplay) &&
                    toggle.Header == header &&
                    toggle.Effect.Index != deactivatedMinions.Index &&
                    (string.IsNullOrEmpty(SearchBar.Input) || SearchMatches(words) || SearchMatches(headerWords));
                });
                if (headerToggles.Any())
                {
                    if (ForceBuildOpen)
                        listHeader.InstantOpen();
                    foreach (Toggle toggle in headerToggles)
                    {
                        Main.NewText(toggle.GetRawToggleName());
                        listHeader.ToggleList.Add(new UIToggle(toggle.Effect, toggle.Mod));
                    }
                    headers.Add(listHeader);
                    Main.NewText($"{header.GetRawToggleName()}: {headers.Count}");
                }
            }

            Main.NewText($"TOTAL: {headers.Count}");

            HeaderList.AddRange(headers);

            Main.NewText($"List Count: {HeaderList.Count}");
            InnerPanel.Append(HeaderList);
            InnerPanel.Append(SettingText);
            InnerPanel.Append(Scrollbar);

            BuildList = false;
            ForceBuildOpen = false;
        }

        private void ToggleTabs()
        {
            bool state = Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs;
            Main.NewText(state);
            foreach (SoulTogglerHeader header in HeaderList.Cast<SoulTogglerHeader>())
            {
                if (header.IsOpened == state)
                {
                    header.ToggleOpen();
                }
            }
            Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs = !state;
        }
    }

    internal class SoulTogglerHeader : UIElement
    {
        HeaderDisplay headerDisplay;

        string text;
        string Mod;
        int item;

        public bool IsOpened;
        int timeSinceOpen;

        int BaseHeight = 24;
        int TotalHeight;

        public SoulTogglerHeader(string text, string Mod, int item)
        {
            this.text = text;
            this.Mod = Mod;
            this.item = item;

            ToggleList = [];

            IsOpened = Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs;
            timeSinceOpen = 60 * 30;

            TotalHeight = BaseHeight;

            Width.Set(0, 1f);
            PaddingLeft = 0f;
            MarginLeft = 0f;

            headerDisplay = new HeaderDisplay(this);
            headerDisplay.Width.Set(0, 1f);

            ToggleList = new UIList();
            ToggleList.ListPadding = 4;
            ToggleList.Top.Set(BaseHeight + 6, 0f);
            ToggleList.Width.Set(0, 1f);
            Append(ToggleList);

            Append(headerDisplay);
        }

        public void InstantOpen()
        {
            IsOpened = true;
            timeSinceOpen = 60 * 30;
            headerDisplay?.HoverTime = 17;
        }

        public void InstantClose()
        {
            IsOpened = false;
            timeSinceOpen = 0;
            headerDisplay?.HoverTime = 0;
        }

        private class HeaderDisplay : UIElement
        {
            SoulTogglerHeader parent;
            public int HoverTime = 0;

            public HeaderDisplay(SoulTogglerHeader parent)
            {
                this.parent = parent;
                this.MarginLeft = 0;
            }

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                Height.Set(parent.BaseHeight, 0);

                bool hover = IsMouseHovering || parent.IsOpened;
                Color textColor = hover ? Color.Yellow : Color.White;

                float time = HoverTime / 5f;
                var line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                Rectangle frame = line.Frame();
                Vector2 pos = GetInnerDimensions().Position() + new Vector2(0f, GetInnerDimensions().Height * 0.5f);
                Vector2 scale = new Vector2(time * 0.05f, (GetOuterDimensions().Height / frame.Height) + 2);
                float frontRatio = 3f;

                Color lineColor = Color.Cyan;

                spriteBatch.Draw(line.Value, pos + frontRatio * scale.X * frame.Width / 2 * Vector2.UnitX, frame, lineColor * 0.5f, 0f, frame.Size() / 2, new Vector2(frontRatio, 1f) * scale, SpriteEffects.None, 0f);

                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, parent.text, GetDimensions().Position() + 2 * Vector2.UnitX, textColor, 0f, Vector2.Zero, 1.1f * Vector2.One);
            }
            public override void LeftClick(UIMouseEvent evt)
            {
                base.LeftClick(evt);
                parent.ToggleOpen();
            }

            public override void Update(GameTime gameTime)
            {
                base.Update(gameTime);

                int target = 0;
                if (IsMouseHovering || parent.IsOpened)
                {
                    target = parent.IsOpened ? 17 : 10;

                    if (HoverTime == 1)
                        SoundEngine.PlaySound(SoundID.MenuTick);
                }
                if (HoverTime > target)
                {
                    HoverTime--;
                }
                else if (HoverTime < target)
                {
                    HoverTime++;
                }
            }
        }

        public UIList ToggleList = new UIList();

        float scale = 1f;
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            Height.Set(TotalHeight, 0);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            int dist = ContainsPoint(new (Main.mouseX, GetDimensions().Center().Y)) ? (int)(MathF.Abs(Main.mouseY - GetDimensions().Center().Y) / 10f) : 99999999;
            scale = IsOpened ? 1.2f : MathF.Max(1, 1 + 0.2f * (MathF.Pow(5, -0.03f * dist * dist)));

            HandleToggles();

            base.DrawSelf(spriteBatch);
        }

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            base.DrawChildren(spriteBatch);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);
        }

        public void ToggleOpen()
        {
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();

            IsOpened = !IsOpened;
            timeSinceOpen = 0;
            SoundStyle soundID = !IsOpened ? SoundID.MenuClose : SoundID.MenuOpen;
            SoundEngine.PlaySound(soundID);

            if (!IsOpened)
                modPlayer.Toggler_OpenAllTabs = false;
        }

        private void HandleToggles()
        {
            float progress = timeSinceOpen++ / 10f;
            if (!IsOpened)
                progress = 1 - progress;
            progress = MathHelper.Clamp(progress, 0, 1);

            int count = ToggleList.Count;
            float togglesHeight = (count * (progress * (ToggleList.ListPadding + 18f)) + 2f);
            TotalHeight = (int)((BaseHeight) + togglesHeight + 4);

            ToggleList.Height.Set(togglesHeight, 0f);
            int i = 1;
            foreach (UIToggle toggle in ToggleList.Cast<UIToggle>())
            {
                toggle.Left.Set(14f, 0);
                toggle.Opacity = progress;
                toggle.Height.Set(progress * 18f, 0f);
                i++;
            }
        }
    }
}
