using Fargowiltas.Assets.Textures;
using Fargowiltas.Common.Configs;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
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
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;
using UISearchBar = Fargowiltas.Content.UI.UISearchBar;
using UIToggle = FargowiltasSouls.Content.UI.Elements.UIToggle;

namespace FargowiltasSouls.Content.UI.SoulToggler
{
    public class SoulTogglerUI : FargoUI
    {
        public override bool MenuToggleSound => true;
        public override string InterfaceLayerName => "Fargos: Soul Toggler";
        public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex - 1;

        UIDragablePanel BackPanel;
        UIFargoPanel InnerPanel;
        UICloseButton CloseButton;
        UIList HeaderList;
        UIScrollbar Scrollbar;
        SettingsText SettingText;
        UISearchBar SearchBar;
        UIElement InnerSettingsPanel;

        UIPanel PresetPanel;
        public FargoUIPresetButton OffButton;
        public FargoUIPresetButton OnButton;
        public FargoUIPresetButton MinimalButton;
        public FargoUIPresetButton SomeEffectsButton;
        public FargoUIPresetButton[] CustomButton = new FargoUIPresetButton[3];
        public FargoUIDisplayAllButton DisplayAllButton;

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
            HeaderList.Height.Set(-120f, 1f);
            HeaderList.Width.Set(-12f, 1f);
            HeaderList.Top.Set(126f, 0f);
            HeaderList.ListPadding = 4;
            HeaderList.HAlign = 0.5f;

            Scrollbar = new UIScrollbar();
            Scrollbar.Width.Set(20f, 0);
            Scrollbar.Left.Set(-14f, 1f);
            Scrollbar.Top.Set(124f, 0f);
            Scrollbar.Height.Set(-124f, 1f);
            HeaderList.SetScrollbar(Scrollbar);

            BackPanel = new UIDragablePanel(Scrollbar);
            BackPanel.Width.Set(BackWidth, 0f);
            BackPanel.Height.Set(BackHeight + 22, 0f);
            BackPanel.Top.Set(offset.Y, 0f);
            BackPanel.Left.Set(offset.X, 0f);

            SearchBar = new UISearchBar(BackWidth - 44, 26);
            SearchBar.Left.Set(6f, 0f);
            SearchBar.HAlign = 0.5f;
            SearchBar.Top.Set(90, 0);
            SearchBar.OnTextChange += SearchBar_OnTextChange;

            InnerPanel = new UIFargoPanel();
            InnerPanel.Width.Set(BackWidth - 12, 0f);
            InnerPanel.Height.Set(BackHeight - 42, 0f);
            InnerPanel.Top.Set(14f, 0f);
            InnerPanel.HAlign = 0.5f;
            InnerPanel.PaddingLeft = 0f;

            InnerSettingsPanel = new UIElement();
            InnerSettingsPanel.Width.Set(0f, 1f);
            InnerSettingsPanel.Height.Set(70f, 0f);
            InnerSettingsPanel.SetPadding(0);

            SettingText = new SettingsText("", 0.75f);
            SettingText.Top.Set(66f, 0f);
            SettingText.Width.Set(0f, 1f);
            SettingText.Height.Set(20f, 0);
            SettingText.TextOriginX = 0.5f;
            InnerSettingsPanel.Append(SettingText);

            CloseButton = new UICloseButton();
            CloseButton.Left.Set(-14, 1f);
            CloseButton.Top.Set(-8, 0);
            CloseButton.OnLeftClick += CloseButton_OnLeftClick;

            BuildPresetPanel();

            InnerPanel.Append(InnerSettingsPanel);
            InnerPanel.Append(Scrollbar);
            InnerPanel.Append(SearchBar);
            InnerPanel.Append(HeaderList);


            BackPanel.Append(InnerPanel);
            BackPanel.Append(CloseButton);
            Append(BackPanel);
        }

        private void BuildPresetPanel()
        {
            PresetPanel = new UIPanel();
            PresetPanel.Left.Set(0, 0);
            PresetPanel.Top.Set(BackPanel.Height.Pixels - 32 - 16, 0);
            PresetPanel.Width.Set(BackWidth - 20, 0);
            PresetPanel.Height.Set(32, 0);
            PresetPanel.PaddingTop = PresetPanel.PaddingBottom = 0;
            PresetPanel.PaddingLeft = PresetPanel.PaddingRight = 0;
            PresetPanel.BackgroundColor = new Color(74, 95, 172);

            OffButton = new FargoUIPresetButton(FargoMutantAssets.UI.Toggler.PresetOff.Value, (toggles) =>
            {
                toggles.SetAll(false);
            }, () => Language.GetTextValue("Mods.FargowiltasSouls.UI.TurnAllTogglesOff"), () => Main.LocalPlayer.FargoSouls().Toggler);
            OffButton.Top.Set(6, 0);
            OffButton.Left.Set(8, 0);

            OnButton = new FargoUIPresetButton(FargoMutantAssets.UI.Toggler.PresetOn.Value, (toggles) =>
            {
                toggles.SetAll(true);
            }, () => Language.GetTextValue("Mods.FargowiltasSouls.UI.TurnAllTogglesOn"), () => Main.LocalPlayer.FargoSouls().Toggler);
            OnButton.Top.Set(6, 0);
            OnButton.Left.Set(30, 0);

            SomeEffectsButton = new FargoUIPresetButton(FargoMutantAssets.UI.Toggler.PresetMinimal.Value, (toggles) =>
            {
                toggles.SomeEffects();
            }, () => Language.GetTextValue("Mods.FargowiltasSouls.UI.SomeEffectsPreset"), () => Main.LocalPlayer.FargoSouls().Toggler);
            SomeEffectsButton.Top.Set(6, 0);
            SomeEffectsButton.Left.Set(52, 0);

            MinimalButton = new FargoUIPresetButton(FargoMutantAssets.UI.Toggler.PresetMinimal.Value, (toggles) =>
            {
                toggles.MinimalEffects();
            }, () => Language.GetTextValue("Mods.FargowiltasSouls.UI.MinimalEffectsPreset"), () => Main.LocalPlayer.FargoSouls().Toggler);
            MinimalButton.Top.Set(6, 0);
            MinimalButton.Left.Set(74, 0);

            const int xOffset = 74; //ensure this matches the Left.Set of preceding button
            for (int i = 0; i < SoulToggleBackend.CustomPresetCount; i++)
            {
                int slot = i + 1;
                CustomButton[i] = new FargoUIPresetButton(FargoMutantAssets.UI.Toggler.PresetCustom.Value,
                toggles => toggles.LoadCustomPreset(slot),
                toggles => toggles.SaveCustomPreset(slot),
                () => Language.GetTextValue("Mods.FargowiltasSouls.UI.CustomPreset", slot), () => Main.LocalPlayer.FargoSouls().Toggler);
                CustomButton[i].Top.Set(6, 0);
                CustomButton[i].Left.Set(xOffset + 22 * slot, 0);
                PresetPanel.Append(CustomButton[i]);

                if (slot == SoulToggleBackend.CustomPresetCount) //after last panel is loaded, load reload button
                {
                    DisplayAllButton = new FargoUIDisplayAllButton(FargoMutantAssets.UI.Toggler.DisplayAllButton.Value,
                        () => Language.GetTextValue("Mods.FargowiltasSouls.UI.DisplayAll"),
                        () => Language.GetTextValue("Mods.FargowiltasSouls.UI.DisplayEquipped"));
                    DisplayAllButton.OnLeftClick += DisplayAllButton_OnLeftClick;
                    DisplayAllButton.Top.Set(6, 0);
                    DisplayAllButton.Left.Set(xOffset + 22 * (slot + 1), 0);
                    PresetPanel.Append(DisplayAllButton);
                }

            }

            PresetPanel.Append(OffButton);
            PresetPanel.Append(OnButton);
            PresetPanel.Append(SomeEffectsButton);
            PresetPanel.Append(MinimalButton);

            BackPanel.Append(PresetPanel);
        }

        private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            FargoUIManager.Close<SoulTogglerUI>();
        }
        private void DisplayAllButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            DisplayAllButton.DisplayAll = !DisplayAllButton.DisplayAll;
            BuildList = true;
        }

        public override void OnLoad()
        {
            CombinedUI.AddUI<SoulTogglerUI>(Language.GetText("Mods.FargowiltasSouls.UI.SoulToggler"), 3);
        }
        public override void UpdateUI()
        {
            if (!Main.playerInventory && FargoClientConfig.Instance.HideTogglerWhenInventoryIsClosed)
                FargoUIManager.Close<SoulTogglerUI>();
        }

        public override void OnOpen()
        {
            //OnInitialize();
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
            if (FargoClientConfig.Instance.ToggleSearchReset)
            {
                SearchBar.Input = "";
            }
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

            Player player = Main.LocalPlayer;
            SoulToggleBackend toggler = player.FargoSouls().Toggler;
            AccessoryEffectPlayer effectPlayer = player.AccessoryEffects();

            player.FargoSouls().Toggler_HoveredState = TogglerSettingState.None;
            player.FargoSouls().Toggler_HoverBuffer = false;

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
                setting.SetText = SetSettingText;
                setting.Width.Set(0f, 1f / count);
                setting.Left.Set(0f, i / count);
                InnerSettingsPanel.Append(setting);
            }

            SettingText.SetText("");
            InnerSettingsPanel.Append(SettingText);
        }

        public void RebuildList()
        {
            RebuildSettings();

            HeaderList.Clear();
            Player player = Main.LocalPlayer;
            SoulToggleBackend toggler = player.FargoSouls().Toggler;
            AccessoryEffectPlayer effectPlayer = player.AccessoryEffects();

            bool alwaysDisplay = DisplayAllButton.DisplayAll;

            bool SearchMatches(string[] words) => words.Any(s => s.StartsWith(SearchBar.Input, StringComparison.OrdinalIgnoreCase));

            IEnumerable<Header> LoadedHeaders = ToggleLoader.LoadedHeaders;

            var deactivatedMinions = AccessoryEffectLoader.GetEffect<MinionsDeactivatedEffect>();

            List<SoulTogglerHeader> headers = [];

            List<Item> uniqueItems = effectPlayer.EffectItems.Where(i => i != null && i.type >= ItemID.None).DistinctBy(item => item.type).OrderBy(i => i.type).ToList();


            foreach (var item in uniqueItems)
            {
                SoulTogglerHeader listHeader = new SoulTogglerHeader($"[i:{item.type}] " + item.Name, item.ModItem?.Mod.Name ?? "FargowiltasSouls", item.type);

                string[] headerWords = item.Name.Split(' ');
                IEnumerable<Toggle> headerToggles = toggler.Toggles.Values.Where((toggle) =>
                {
                    string[] words = toggle.GetRawToggleName().Split(' ');
                    return
                    (effectPlayer.Equipped(toggle.Effect) || alwaysDisplay) &&
                    toggle.Effect.HasToggle &&
                    effectPlayer.EffectItems[toggle.Effect.Index]?.type == item.type &&
                    toggle.Effect.Index != deactivatedMinions.Index &&
                    (string.IsNullOrEmpty(SearchBar.Input) || SearchMatches(words) || SearchMatches(headerWords));
                });
                if (headerToggles.Any())
                {
                    if (ForceBuildOpen)
                        listHeader.InstantOpen();
                    foreach (Toggle toggle in headerToggles.OrderBy(i => i.Effect.ToggleDescription))
                    {
                        listHeader.ToggleList.Add(new UIToggle(toggle.Effect, toggle.Mod));
                    }
                    headers.Add(listHeader);
                }
            }

            /*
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
                        listHeader.ToggleList.Add(new UIToggle(toggle.Effect, toggle.Mod));
                    }
                    headers.Add(listHeader);
                }
            }
            */


            HeaderList.AddRange(headers);
            InnerPanel.Append(HeaderList);
            InnerPanel.Append(Scrollbar);

            BuildList = false;
            ForceBuildOpen = false;
        }

        private void ToggleTabs()
        {
            bool state = Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs;
            foreach (SoulTogglerHeader header in HeaderList.Cast<SoulTogglerHeader>())
            {
                if (header.IsOpened == state)
                {
                    header.ToggleOpen();
                }
            }
            Main.LocalPlayer.FargoSouls().Toggler_OpenAllTabs = !state;
        }

        private void SetSettingText(string text)
        {
            SettingText?.ChangeText(text);
        }

        private class SettingsText : UIText
        {
            bool removeBuffer;

            public SettingsText(string text, float textScale = 1f) : base(text, textScale)
            {
                removeBuffer = false;
            }

            public override void Update(GameTime gameTime)
            {
                base.Update(gameTime);

                FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();

                if (modPlayer.Toggler_HoveredState != TogglerSettingState.None)
                {
                    if (modPlayer.Toggler_HoverBuffer)
                    {
                        modPlayer.Toggler_HoverBuffer = false;
                    }
                    else
                    {
                        modPlayer.Toggler_HoveredState = TogglerSettingState.None;
                    }
                }
                else if (removeBuffer)
                {
                    removeBuffer = false;
                }
                else
                {
                    SetText("");
                }
            }

            public void ChangeText(string text)
            {
                SetText(text);
                removeBuffer = true;
            }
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
            Height.Set(TotalHeight, 0);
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
            if (headerDisplay != null) // patch tMod build error, ignore propagation in this case
                headerDisplay.HoverTime = 17;
        }

        public void InstantClose()
        {
            IsOpened = false;
            timeSinceOpen = 0;
            if (headerDisplay != null) // patch tMod build error, ignore propagation in this case
                headerDisplay.HoverTime = 0;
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
            int dist = ContainsPoint(new(Main.mouseX, GetDimensions().Center().Y)) ? (int)(MathF.Abs(Main.mouseY - GetDimensions().Center().Y) / 10f) : 99999999;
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
