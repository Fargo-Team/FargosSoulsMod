using Fargowiltas.Content.UI;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    /// <summary>
    /// UIElement pertaining to a bound skill in the Active Skill menu.
    /// </summary>
    public class UIActiveBindElement : UIPanel
    {
        int Slot;
        public UIBindSkillSlot BindSlot;
        UIText BindKey;

        public UIActiveBindElement(int slot, ActiveSkillUI parent)
        {
            this.Slot = slot;

            float boxWidth = 42;
            BindSlot = new UIBindSkillSlot(slot, parent);
            BindSlot.Top.Set(10f, 0f);
            BindSlot.Width.Set(boxWidth, 0f);
            BindSlot.Height.Set(boxWidth, 0f);
            BindSlot.HAlign = 0.5f;

            BindKey = new UIText(string.Empty);
            BindKey.Top.Set(60f, 0f);
            BindKey.TextOriginX = BindKey.HAlign = 0.5f;
            BindKey.Width.Set(0, 1f);
            BindKey.Height.Set(20f, 0f);
            Append(BindSlot);
            Append(BindKey);
        }

        public AccessoryEffect GetEffect() => BindSlot.GetEffect();

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);

            BindKey.SetText(GetBindKeyText());

            if (GetEffect() != null && ContainsPoint(Main.MouseScreen) && Main.mouseRight && Main.mouseRightRelease)
            {
                SoundEngine.PlaySound(SoundID.MenuOpen);
                IngameFancyUI.OpenKeybinds();
            }
        }

        private string GetBindKeyText()
        {
            var keys = FargowiltasSouls.ActiveSkillKeys[Slot].GetAssignedKeys();
            string keyText = "";
            foreach (var key in keys)
                keyText += $"{key} ";
            if (string.IsNullOrEmpty(keyText))
                keyText += $"[c/CC7777:{Language.GetTextValue("Mods.FargowiltasSouls.UI.ActiveSkillsUI.Unbound")}]";
            return keyText.Replace("Mouse", "M");
        }
    }
}
