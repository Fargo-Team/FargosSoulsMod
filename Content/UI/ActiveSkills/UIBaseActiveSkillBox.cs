using Fargowiltas.Content.UI;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.ActiveSkills;

public abstract class UIBaseActiveSkillBox : UIFargoPanel
{
    public abstract AccessoryEffect GetEffect();

    public void DrawItem(SpriteBatch spriteBatch, Vector2 center, float opacity = 1f, float scale = 1f)
    {
        int item = -1;
        if (GetEffect() != null)
        {
            if (GetEffect().ToggleItemType > 0)
                item = GetEffect().ToggleItemType;
            else if (GetEffect().EffectItem(Main.LocalPlayer) != null && GetEffect().EffectItem(Main.LocalPlayer).type > ItemID.None)
                item = GetEffect().EffectItem(Main.LocalPlayer).type;

            if (item > 0 && !Main.LocalPlayer.AccessoryEffects().Equipped(GetEffect()))
                opacity *= 0.5f;
        }


        if (item > 0)
        {
            ItemSlot.DrawItemIcon(new Item(item), ItemSlot.Context.InventoryItem, spriteBatch, center, scale, Width.Pixels, Color.White * opacity);
        }
    }

    public string GetHoverTooltip()
    {
        string baseTooltip = GetEffect() == null ? string.Empty : $"{GetEffect().ActiveSkillDisplayName} [i:{GetEffect().ToggleItemType}]\n{GetEffect().ActiveSkillTooltip}";
        return ModifyTooltip(baseTooltip);
    }

    public virtual string ModifyTooltip(string origTooltip)
    {
        return origTooltip;
    }
}
