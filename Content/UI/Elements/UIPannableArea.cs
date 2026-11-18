using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using static Terraria.GameContent.UI.Elements.UIList;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class UIPannableArea : UIPanel
    {
        private readonly UIInnerList _innerArea = new();
        private readonly List<UIElement> _items = [];

        private Vector2 _panOffset;
        private bool _pressed;
        private bool _dragging;
        private Vector2 _dragStartMouse;
        private Vector2 _dragStartPan;
        public float DragThreshold = 4f;
        public bool DragFromChildren = true;
        public float MaxPanDistance = float.PositiveInfinity;
        public bool IsDragging => _dragging;

        public Vector2 PanOffset
        {
            get => _panOffset;
            set
            {
                Vector2 clamped = ClampPan(value);
                if (clamped == _panOffset)
                    return;
                _panOffset = clamped;
                ApplyPan();
            }
        }

        public UIPannableArea()
        {
            SetPadding(0f);

            _innerArea.OverflowHidden = false;
            _innerArea.Width.Set(0f, 1f);
            _innerArea.Height.Set(0f, 1f);
            OverflowHidden = true;
            Append(_innerArea);
        }

        public void Add(UIElement item)
        {
            _items.Add(item);
            _innerArea.Append(item);
        }

        public bool Remove(UIElement item)
        {
            _innerArea.RemoveChild(item);
            return _items.Remove(item);
        }

        public void Clear()
        {
            _innerArea.RemoveAllChildren();
            _items.Clear();
        }

        public void ResetView() => PanOffset = Vector2.Zero;

        public Vector2 ContentToScreen(Vector2 contentPos) => _innerArea.GetDimensions().Position() + contentPos;

        public Vector2 ScreenToContent(Vector2 screenPos) => screenPos - _innerArea.GetDimensions().Position();

        protected Vector2 ClampPan(Vector2 pan)
        {
            float length = pan.Length();
            if (length > MaxPanDistance)
                pan *= MaxPanDistance / length;
            return pan;
        }

        private void ApplyPan()
        {
            _innerArea.Left.Set(_panOffset.X, 0f);
            _innerArea.Top.Set(_panOffset.Y, 0f);
            _innerArea.Recalculate();
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);

            bool onEmptySpace = evt.Target == this || evt.Target == _innerArea;
            if (!DragFromChildren && !onEmptySpace)
                return;

            _pressed = true;
            _dragging = false;
            _dragStartMouse = UserInterface.ActiveInstance.MousePosition;
            _dragStartPan = _panOffset;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (IsMouseHovering)
                Main.LocalPlayer.mouseInterface = true;

            if (!_pressed)
                return;

            if (!Main.mouseLeft)
            {
                _pressed = false;
                _dragging = false;
                return;
            }

            Vector2 delta = UserInterface.ActiveInstance.MousePosition - _dragStartMouse;
            if (!_dragging && delta.LengthSquared() >= DragThreshold * DragThreshold)
                _dragging = true;

            if (_dragging)
            {
                PanOffset = _dragStartPan + delta;
                Main.LocalPlayer.mouseInterface = true;
            }
        }
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
        }

        protected override void DrawChildren(SpriteBatch spriteBatch)
        {
            base.DrawChildren(spriteBatch);
        }
    }
}