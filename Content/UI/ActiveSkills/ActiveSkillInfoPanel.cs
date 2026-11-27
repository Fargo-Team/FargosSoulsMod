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
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    public class ActiveSkillInfoPanel : UIPanel
    {
        ActiveSkillUI ParentUI;
        UIText NameText;
        string TooltipText;

        public ActiveSkillInfoPanel(ActiveSkillUI parent)
        {
            this.ParentUI = parent;
            SetPadding(4);

            NameText = new UIText(string.Empty);
            NameText.Width.Set(0, 1f);
            NameText.Height.Set(30f, 0f);
            NameText.Top.Set(4f, 0f);
            NameText.TextOriginX = 0.5f;

            Append(NameText);
        }

        public AccessoryEffect GetEffect() => ParentUI.HoveredEffect;

        public bool ShouldDraw = false;

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (ShouldDraw)
            {
                base.DrawSelf(spriteBatch);

                TooltipText = GetTooltipText();

                Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                Rectangle lineFrame = line.Value.Frame();
                Vector2 lineOrigin = lineFrame.Size() / 2;
                Vector2 scale = new Vector2(0.2f, 2f);
                Vector2 pos = new Vector2(GetDimensions().Center().X, GetDimensions().Y + 34f);
                Color lineColor = FargowiltasSouls.EModeColor();

                float textWidth = 26f;
                spriteBatch.Draw(line.Value, pos + 0.1f * GetDimensions().Width * Vector2.UnitX + textWidth * Vector2.UnitX, lineFrame, lineColor, 0f, lineOrigin, scale, SpriteEffects.None, 0);
                spriteBatch.Draw(line.Value, pos - 0.1f * GetDimensions().Width * Vector2.UnitX - textWidth * Vector2.UnitX, lineFrame, lineColor, MathHelper.Pi, lineOrigin, scale, SpriteEffects.None, 0);
                
                if (GetEffect() != null)
                    FargoSoulsUtil.DrawTaggedText(spriteBatch, FontAssets.MouseText.Value, TooltipText, GetInnerDimensions().Position() + new Vector2(0, 40), Color.White, new(0.7f), GetInnerDimensions().Width);
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (GetEffect() != null)
            {
                NameText.SetText(GetEffect().ActiveSkillDisplayName);

                ShouldDraw = true;
            }
            else if (GetEffect() == null)
            {
                NameText.SetText(string.Empty);
                ShouldDraw = false;
            }
        }

        private string GetTooltipText()
        {
            string tooltipText = string.Empty;
            if (GetEffect() != null)
            {
                int item = GetEffect().ToggleItemType;

                string unequipped = Language.GetTextValue($"{ParentUI.locPath}.DisabledUnequipped");
                if (!Main.LocalPlayer.AccessoryEffects().Equipped(GetEffect()))
                    tooltipText += $"[c/BC5252:{unequipped}]\n";

                bool isBound = false;
                for (int i = 0; i < 3; i++)
                {
                    if (Main.LocalPlayer.FargoSouls().ActiveSkills[i] == GetEffect())
                    {
                        tooltipText += GetBindText(i);
                        isBound = true;
                        break;
                    }
                }
                if (!isBound)
                {
                    tooltipText += $"{Language.GetTextValue($"{ParentUI.locPath}.SkillUnequipped")}\n[c/CCCC55:{FargoSoulsUtil.GetControlText("LeftClick")}: {Language.GetTextValue($"{ParentUI.locPath}.DragSkill")}]\n\n";
                }
                tooltipText += GetEffect().ActiveSkillTooltip;
            }
            return tooltipText;
        }

        private string GetBindText(int slot)
        {
            string res = string.Empty;
            if (FargowiltasSouls.ActiveSkillKeys[slot].GetAssignedKeys().Count == 0)
            {
                res += $"[c/CC5555:{Language.GetTextValue($"{ParentUI.locPath}.SkillUnbound")}]\n";
            }
            else
            {
                res += $"[c/55CC55:{Language.GetTextValue($"{ParentUI.locPath}.SkillBound", FargowiltasSouls.ActiveSkillKeys[slot].GetAssignedKeys()[0])}]\n";
            }
            res += $"[c/CCCC55:{FargoSoulsUtil.GetControlText("LeftClick")}: {Language.GetTextValue($"{ParentUI.locPath}.UnbindSkill")}]\n";
            res += $"[c/CCCC55:{FargoSoulsUtil.GetControlText("RightClick")}: {Language.GetTextValue("Mods.FargowiltasSouls.UI.OpenKeybinds")}]\n\n";

            return res;
        }
    }
}
