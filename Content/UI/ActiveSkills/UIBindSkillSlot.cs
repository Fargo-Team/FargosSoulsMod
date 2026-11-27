using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader.UI;
using Terraria.UI;
using UIFargoPanel = Fargowiltas.Content.UI.UIFargoPanel;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    public class UIBindSkillSlot : UIBaseActiveSkillBox
    {
        ActiveSkillUI ParentUI;
        int Slot;

        public UIBindSkillSlot(int slot, ActiveSkillUI parent)
        {
            this.Slot = slot;
            this.ParentUI = parent;
        }

        public override AccessoryEffect GetEffect() => Main.LocalPlayer.FargoSouls().ActiveSkills[Slot];

        public void OnClicked()
        {
            var heldSkill = ParentUI.DraggedSkill;
            FargoSoulsPlayer modPlayer = Main.LocalPlayer.FargoSouls();
            if (heldSkill == null)
            {
                if (modPlayer.ActiveSkills[Slot] != null)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    modPlayer.ActiveSkills[Slot] = null;
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        modPlayer.SyncActiveSkill(Slot);
                }
                ParentUI.ShouldRefresh = true;
            }
            else
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                modPlayer.ActiveSkills[Slot] = heldSkill.Effect;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    modPlayer.SyncActiveSkill(Slot);
                ParentUI.DraggedSkill = null;
                ParentUI.ShouldRefresh = true;
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            bool hovering = Parent.ContainsPoint(Main.MouseScreen);
            if (hovering && Main.mouseLeft && Main.mouseLeftRelease)
            {
                OnClicked();
            }

            base.DrawSelf(spriteBatch);

            if (hovering && GetEffect() == null && ParentUI.DraggedSkill != null)
            {
                ParentUI.DraggedSkill.DrawItem(spriteBatch, GetInnerDimensions().Center(), 0.5f);
            }
            DrawItem(spriteBatch, GetInnerDimensions().Center(), 1f, hovering ? 1.1f : 1f);
            
            if (hovering && GetEffect() != null)
            {
                ParentUI.ClaimHover(GetEffect());
            }
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);
        }
    }
}
