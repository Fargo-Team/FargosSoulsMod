using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop
{
    public class TrojanSquirrelBackgroundObject : ModSystem    
    {
        public override void Load()
        {
            On_Main.DoDraw_WallsAndBlacks += DrawTrojanSquirrel;
        }

        private void DrawTrojanSquirrel(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
        {
            Asset<Texture2D> trojanSquirrel = FargoTexture.Content.SquirrelWorkshop.TrojanSquirrelBGAsset.Asset;
            Asset<Texture2D> mainRope = FargoTexture.Content.SquirrelWorkshop.TrojanSquirrelBGAssetMainRope.Asset;

            if (!SquirrelWorkshopGenSystem.FinalRoomRectangle.IsEmpty)
            {
                Rectangle roomBounds = SquirrelWorkshopGenSystem.FinalRoomRectangle;
                Rectangle rect = roomBounds with { X = roomBounds.X * 16, Y = roomBounds.Y * 16, Width = roomBounds.Width * 16, Height = roomBounds.Height * 16 };

                Vector2 middleRoom = new(rect.X + (rect.Width * 0.5f), rect.Y + (rect.Height * 0.5f));

                Vector2 drawPosition = new Vector2(middleRoom.X - 96, middleRoom.Y + 8);
                Color color = Lighting.GetColor((int)drawPosition.X / 16, (int)drawPosition.Y / 16);
                Rectangle frame = trojanSquirrel.Frame();

                DrawData trojanAsset = new DrawData(trojanSquirrel.Value, drawPosition - Main.screenPosition, frame, color, 0, frame.Size() / 2f, 1, 0, 0);

                Main.EntitySpriteDraw(trojanAsset with { texture = mainRope.Value });
                if (!NPC.AnyNPCs(ModContent.NPCType<TrojanSquirrel>()) && !WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel])
                {
                    Main.EntitySpriteDraw(trojanAsset);
                }
            }

            orig(self);
            //throw new NotImplementedException();
        }
    }
}
