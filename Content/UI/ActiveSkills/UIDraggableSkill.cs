using Fargowiltas;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.ActiveSkills
{
    public class UIDraggableSkill : UIBaseActiveSkillBox
    {
        ActiveSkillUI ParentUI;
        public AccessoryEffect Effect;
        public int Index;
        public bool IsDragging = false;

        public UIDraggableSkill(AccessoryEffect effect, int index, float width, ActiveSkillUI parent)
        {
            this.Effect = effect;
            this.Index = index;
            this.ParentUI = parent;

            Width.Set(width, 0f);
            Height.Set(width, 0f);

            ReturnSkillToIndexPos();
        }

        public override AccessoryEffect GetEffect() => Effect;

        public override void Draw(SpriteBatch spriteBatch)
        {
            bool hovering = ContainsPoint(Main.MouseScreen);
            if (!IsDragging)
            {
                base.Draw(spriteBatch);
            }

            DrawItem(spriteBatch, GetInnerDimensions().Center(), scale: hovering ? 1.05f : 1f);
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            CheckDrag();
            base.LeftClick(evt);
        }

        public void ReturnSkillToIndexPos()
        {
            int offset = ParentUI.SkillPanel.Offset;

            int boxPerRow = 5;
            float boxX = (Index % boxPerRow);
            int boxY = (int)MathF.Floor(Index / boxPerRow) - offset;
            float height = Height.Pixels;

            float precent = 0.25f * boxX;
            HAlign = precent;
            Left.Set(0f, 0f);
            Top.Set((boxY * (6 + height)), 0f);
        }

        private void CheckDrag()
        {
            if (!IsDragging && !ContainsPoint(Main.MouseScreen))
                return;

            if (ParentUI.DraggedSkill == this)
            {
                EndDrag();
            }
            else if (ParentUI.DraggedSkill != null)
            {
                ParentUI.DraggedSkill.EndDrag();
            }
            else if (ContainsPoint(Main.MouseScreen))
            {
                StartDrag();
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (IsDragging)
            {
                SetDragPosition(Main.MouseScreen);

                if (Main.mouseLeft)
                    EndDrag();
            }

            if (ContainsPoint(Main.MouseScreen))
            {
                ParentUI.ClaimHover(GetEffect());
            }
        }

        public void StartDrag()
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            IsDragging = true;
            ParentUI.DraggedSkill = this;
            SetDragPosition(Main.MouseScreen);
        }

        public void EndDrag()
        {
            IsDragging = false;
            ParentUI.DraggedSkill = null;
            ReturnSkillToIndexPos();
        }

        public void SetDragPosition(Vector2 pos)
        {
            float xOffset = pos.X - ParentUI.DragArea.Left.Pixels;
            float yOffset = pos.Y - ParentUI.DragArea.Top.Pixels;

            if ((xOffset < 0 || xOffset > ParentUI.DragArea.Width.Pixels) || (yOffset < 0 || yOffset > ParentUI.DragArea.Height.Pixels))
            {
                EndDrag();
                return;
            }

            HAlign = 0f;
            Top.Set(pos.Y - Parent.GetDimensions().Y, 0f);
            Left.Set(pos.X - Parent.GetDimensions().X, 0f);
        }

        public override int CompareTo(object obj)
        {
            if (obj is UIDraggableSkill skill)
                return Index.CompareTo(skill.Index);
            return base.CompareTo(obj);
        }
    }
}
