using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;
using UIFargoPanel = Fargowiltas.Content.UI.UIFargoPanel;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    public class ActiveSkillUI : FargoUI
    {
        public override bool MenuToggleSound => true;
        public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex + 1;
        public override string InterfaceLayerName => "Fargos: Active Skill Menu";
        public const int BackWidth = 300;
        public const int BackHeight = 360;

        public UICloseButton CloseButton;

        public UIElement DragArea;
        UIPanel BackPanel;

        UIPanel BindPanel;
        UIFargoPanel SkillBackPanel;
        public UIAvailableActiveSkillPanel SkillPanel;
        ActiveSkillInfoPanel InfoPanel;

        public bool ShouldRefresh;

        public UIDraggableSkill? DraggedSkill = null;
        public const int DragBuffer = 50;

        /// <summary>
        /// The current highlighted effect. Will be displayed in the info panel.
        /// </summary>
        public AccessoryEffect? HoveredEffect = null;
        bool HoverBuffer = false;

        public override void OnLoad()
        {
            CombinedUI.AddUI<ActiveSkillUI>(Language.GetText("Mods.FargowiltasSouls.UI.ActiveSkillMenu"), 4);
        }
        public override void UpdateUI()
        {
            if (Main.gameMenu || !Main.playerInventory)
                FargoUIManager.Close<ActiveSkillUI>();
        }
        public override void OnOpen()
        {
            Main.playerInventory = true;
            UpdateSkillList();
        }
        public override void OnClose()
        {
            //if (DragPanel.dragging)
            //    DragPanel.DragEnd(Main.MouseScreen);

            HoverBuffer = false;
            HoveredEffect = null;
            InfoPanel.ShouldDraw = false;
            UpdateWidth();
        }

        public string locPath => "Mods.FargowiltasSouls.UI.ActiveSkillsUI";

        public override void OnInitialize()
        {
            var config = ClientConfig.Instance;
            var baseOffset = CombinedUI.CenterRight;
            if (config.ActiveSkillMenuX == 0f)
            {
                config.ActiveSkillMenuX = baseOffset.X;
                config.OnChanged();
            }
            if (config.ActiveSkillMenuY == 0f)
            {
                config.ActiveSkillMenuY = baseOffset.Y - 72;
                config.OnChanged();
            }

            Vector2 offset = new(config.ActiveSkillMenuX, config.ActiveSkillMenuY);

            DragArea = new UIElement();
            DragArea.Left.Set(offset.X - DragBuffer, 0f);
            DragArea.Top.Set(offset.Y - DragBuffer, 0);
            DragArea.Width.Set(BackWidth + (2 * DragBuffer), 0);
            DragArea.Height.Set(BackHeight + (2 * DragBuffer), 0);
            DragArea.SetPadding(0f);

            BackPanel = new UIPanel();
            BackPanel.Width.Set(BackWidth, 0);
            BackPanel.Height.Set(BackHeight, 0);
            BackPanel.HAlign = BackPanel.VAlign = 0.5f;
            BackPanel.BackgroundColor = new Color(29, 33, 70) * 0.7f;

            float bindPanelHeight = 150f;

            BindPanel = new UIPanel();
            BindPanel.Top.Set(0f, 0f);
            BindPanel.Width.Set(BackWidth - BackPanel.PaddingLeft - BackPanel.PaddingRight, 0f);
            BindPanel.Height.Set(bindPanelHeight, 0f);

            float skillPanelHeight = 180f;

            SkillBackPanel = new UIFargoPanel();
            SkillBackPanel.Width.Set(BackWidth - BackPanel.PaddingLeft - BackPanel.PaddingRight, 0);
            SkillBackPanel.Height.Set(skillPanelHeight, 0);
            SkillBackPanel.Top.Set(bindPanelHeight + 6f, 0);

            SkillPanel = new UIAvailableActiveSkillPanel(this);
            SkillPanel.Top.Set(14f, 0f);
            SkillPanel.Width.Set(-20, 1f);
            SkillPanel.Height.Set(-10f, 1f);

            UIScrollbar scrollbar = new UIScrollbar();
            scrollbar.Height.Set(-12, 1f);
            scrollbar.Width.Set(30, 0);
            scrollbar.VAlign = 0.5f;
            scrollbar.Left.Set(-14f, 1f);

            SkillPanel.SetScrollbar(scrollbar);

            float infoWidth = 250f;

            InfoPanel = new ActiveSkillInfoPanel(this);
            InfoPanel.Width.Set(infoWidth, 0f);
            InfoPanel.Height.Set(BackHeight - 12f, 0f);
            InfoPanel.Left.Set(-infoWidth, 1f);
            InfoPanel.Top.Set(0f, 0f);

            CloseButton = new UICloseButton();
            CloseButton.Left.Set(8, 0f);
            CloseButton.Top.Set(4, 0);
            CloseButton.OnLeftClick += CloseButton_OnLeftClick;

            /*
            var keybindsTexture = Main.Assets.Request<Texture2D>("Images/UI/Settings_Inputs", (AssetRequestMode)1);
            OpenKeybindsButton = new UIOpenKeybindsButton(keybindsTexture, keybindsTexture.Frame(2, 2))
            {
                VAlign = 0f,
                HAlign = 0f
            };
            OpenKeybindsButton.Left.Set(-100, 1f);
            OpenKeybindsButton.Top.Set(30f, 0f);
            OpenKeybindsButton.OnLeftClick += OpenKeybindsButton_OnLeftClick;
            */

            Append(DragArea);
            DragArea.Append(BackPanel);
            BackPanel.Append(BindPanel);
            BackPanel.Append(InfoPanel);
            BackPanel.Append(SkillBackPanel);
            AddTitles();
            SkillBackPanel.Append(SkillPanel);
            SkillBackPanel.Append(scrollbar);
            BackPanel.Append(CloseButton);
            // BackPanel.Append(OpenKeybindsButton);

            UpdateSkillList();

            base.OnInitialize();
        }

        public void UpdateWidth()
        {
            float totalWidth = BackWidth;
            if (InfoPanel.ShouldDraw)
            {
                totalWidth += InfoPanel.Width.Pixels + 9f;
            }

            BackPanel.Width.Set(totalWidth, 0f);
            DragArea.Width.Set(totalWidth + 2 * (DragBuffer), 0f);
        }

        private void AddTitles()
        {
            //var title = new UIText(Language.GetTextValue($"{locPath}.ActiveSkills"));
            //title.HAlign = 0.5f;
            //title.Top.Set(-6, 0);
            //BindPanel.Append(title);

            var title2 = new UIText(Language.GetTextValue($"{locPath}.AvailableSkills"));
            title2.HAlign = 0.5f;
            title2.Top.Set(-4, 0);
            SkillBackPanel.Append(title2);
        }

        private void CloseButton_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
        {
            FargoUIManager.Close<ActiveSkillUI>();
        }

        public void UpdateSkillList()
        {
            if ((Main.gameMenu || Main.dedServ))
            {
                FargoUIManager.Close<ActiveSkillUI>();
                return;
            }
            BindPanel.RemoveAllChildren();
            SkillPanel.RemoveAllChildren();

            var title = new UIText(Language.GetTextValue($"{locPath}.ActiveSkills"));
            title.HAlign = 0.5f;
            title.Top.Set(-6, 0);
            BindPanel.Append(title);

            DraggedSkill?.EndDrag();
            DraggedSkill = null;

            FargoSoulsPlayer sPlayer = Main.LocalPlayer.FargoSouls();
            AccessoryEffectPlayer aPlayer = Main.LocalPlayer.AccessoryEffects();

            // Equipped boxes
            float spacing = 12;
            float boxWidth = 42;
            float boxXAmt = 3;
            for (int x = 0; x < boxXAmt; x++)
            {
                var panel = new UIActiveBindElement(x, this);
                panel.HAlign = 0.5f * x;
                panel.Top.Set(spacing, 0);
                panel.Width.Set(0f, 0.33f);
                panel.Height.Set(120f, 0f);
                BindPanel.Append(panel);
            }

            var equippedEffects = aPlayer.EquippedEffects;
            Queue<AccessoryEffect> skillList = [];
            // Available boxes
            for (int i = 0; i < AccessoryEffectLoader.AccessoryEffects.Count; i++)
            {
                var effect = AccessoryEffectLoader.AccessoryEffects[i];
                if (equippedEffects[i] && effect.ActiveSkill && !sPlayer.ActiveSkills.Contains(effect))
                {
                    skillList.Enqueue(effect);
                }

            }

            int j = 0;
            SkillPanel.ClearItems();
            while (skillList.Count > 0)
            {
                var skill = skillList.Dequeue();
                var panel = new UIDraggableSkill(skill, j, boxWidth, this);
                SkillPanel.AddItem(panel);
                j++;
            }
            SkillPanel.Recalculate();
        }

        public override void Update(GameTime gameTime)
        {
            bool hovering = BackPanel.ContainsPoint(Main.MouseScreen);
            if (hovering)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            if (!hovering && (Main.mouseLeft || Main.mouseRight))
            {
                if (Main.LocalPlayer.mouseInterface)
                    ShouldRefresh = true;
            }
            if (ShouldRefresh)
            {
                UpdateSkillList();
                ShouldRefresh = false;
            }

            // update hover status
            if (HoverBuffer)
            {
                HoverBuffer = false;
            }
            else if (HoveredEffect != null)
                HoveredEffect = null;

            // Let dragged skill immediately claim the hover
            if (DraggedSkill != null)
            {
                ClaimHover(DraggedSkill.GetEffect());
            }

            base.Update(gameTime);
            UpdateWidth();
        }

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            //if (DraggedSkill != null)
            //{
            //    ClaimHover(DraggedSkill.GetEffect());
            //}

            base.DrawChildren(spriteBatch);

            DraggedSkill?.Draw(spriteBatch);

        }

        public void ClaimHover(AccessoryEffect Effect)
        {
            // only one effect can claim the hover
            if (HoverBuffer)
                return;

            HoverBuffer = true;
            HoveredEffect = Effect;
        }
    }
}
