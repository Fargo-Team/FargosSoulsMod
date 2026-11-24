using Fargowiltas.Content.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    // BackPanel for available skills
    public class UIAvailableActiveSkillPanel : UIFargoPanel
    {
        ActiveSkillUI ParentUI;
        int _offset;
        int rowCount;
        List<UIElement> _items;
        UIScrollbar _scrollbar;

        public int Offset => _offset;

        public UIAvailableActiveSkillPanel(ActiveSkillUI parent)
        {
            _items = [];
            this.ParentUI = parent;
            _offset = 0;
            rowCount = 0;
            OverflowHidden = true;
            SetPadding(4f);
        }

        private void UpdateScrollbar()
        {
            if (_scrollbar != null)
            {
                _scrollbar.SetView(3, rowCount);
            }
        }

        public void ClearItems()
        {
            _items.Clear();
        }

        public void AddItem(UIElement item)
        {
            _items.Add(item);
        }

        public void SetScrollbar(UIScrollbar scrollbar)
        {
            this._scrollbar = scrollbar;
        }

        public bool ChangeOffset(int amount)
        {
            
            int oldOffset = _offset;
            _offset = (int)MathHelper.Clamp(_offset + amount, 0, Math.Max(0, rowCount - 3));
            if (_offset != oldOffset)
                SoundEngine.PlaySound(SoundID.MenuTick);
            else
                return false;
            Recalculate();
            return true;
        }

        public override void ScrollWheel(UIScrollWheelEvent evt)
        {
            base.ScrollWheel(evt);

            // int sign = -Math.Sign(evt.ScrollWheelValue);
            // if (ChangeOffset(sign) && _scrollbar != null)
            //    _scrollbar.ViewPosition += sign;
        }

        public void UpdateOrder()
        {
            _items?.Sort(SortMethod);
            UpdateScrollbar();
        }

        public override void Update(GameTime gameTime)
        {
            if (ContainsPoint(Main.MouseScreen) && ParentUI.DraggedSkill == null && PlayerInput.ScrollWheelDeltaForUI != 0)
            {
                int sign = -Math.Sign(PlayerInput.ScrollWheelDeltaForUI);
                if (ChangeOffset(sign) && _scrollbar != null)
                    _scrollbar.ViewPosition += sign;
            }


            base.Update(gameTime);
        }

        private int SortMethod(UIElement item1, UIElement item2) => item1.CompareTo(item2);

        public override void Recalculate()
        {
            UpdateOrder();
            RemoveAllChildren();
            foreach (UIDraggableSkill item in _items.Cast<UIDraggableSkill>())
            {
                if (item != ParentUI.DraggedSkill)
                    item.ReturnSkillToIndexPos();
                Append(item);
            }
            rowCount = (int)MathF.Ceiling(_items.Count / 5f);

            base.Recalculate();
            UpdateScrollbar();
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (ContainsPoint(Main.MouseScreen))
                PlayerInput.LockVanillaMouseScroll("ActiveSkillUI");

            if (_scrollbar != null)
                _offset = (int)_scrollbar.GetValue();

            base.DrawSelf(spriteBatch);
        }
    }
}
