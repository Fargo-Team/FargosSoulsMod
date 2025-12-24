using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.PlayerDrawLayers
{
    public class BloodthirstyDrawLayer : PlayerDrawLayer
    {
        //no bloodthirsty check here since it needs to wear off slowly after debuff expires
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.whoAmI == Main.myPlayer && drawInfo.drawPlayer.Alive() && drawInfo.shadow == 0;

        public override Position GetDefaultPosition() => new Between();

        public float screenObstruction;
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            FargoSoulsPlayer modPlayer = drawPlayer.FargoSouls();

            float targetvalue = 0f;
            float amount = 0.1f;
            if (modPlayer.Bloodthirsty)
            {
                targetvalue = 0.5f;
                amount = 0.2f;
            }
            screenObstruction = MathHelper.Lerp(screenObstruction, targetvalue, amount);

            //go my evil vanilla drawing
            if (screenObstruction != 0f)
            {
                Color color = Color.Lerp(Color.Black, Color.Red, 0.2f) * screenObstruction;
                Texture2D orb = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/RedObfuscation", AssetRequestMode.ImmediateLoad).Value;
                int num = orb.Width;
                int num2 = 10;
                Rectangle rect = Main.LocalPlayer.getRect();
                rect.Inflate((num - rect.Width) / 2, (num - rect.Height) / 2 + num2 / 2);
                rect.Offset(-(int)Main.screenPosition.X, -(int)Main.screenPosition.Y + (int)Main.player[Main.myPlayer].gfxOffY - num2);
                Rectangle destinationRectangle = Rectangle.Union(new Rectangle(0, 0, 1, 1), new Rectangle(rect.Right - 1, rect.Top - 1, 1, 1));
                Rectangle destinationRectangle2 = Rectangle.Union(new Rectangle(Main.screenWidth - 1, 0, 1, 1), new Rectangle(rect.Right, rect.Bottom - 1, 1, 1));
                Rectangle destinationRectangle3 = Rectangle.Union(new Rectangle(Main.screenWidth - 1, Main.screenHeight - 1, 1, 1), new Rectangle(rect.Left, rect.Bottom, 1, 1));
                Rectangle destinationRectangle4 = Rectangle.Union(new Rectangle(0, Main.screenHeight - 1, 1, 1), new Rectangle(rect.Left - 1, rect.Top, 1, 1));
                DrawData r1 = new(TextureAssets.MagicPixel.Value, destinationRectangle, new Rectangle(0, 0, 1, 1), color);
                DrawData r2 = new(TextureAssets.MagicPixel.Value, destinationRectangle2, new Rectangle(0, 0, 1, 1), color);
                DrawData r3 = new(TextureAssets.MagicPixel.Value, destinationRectangle3, new Rectangle(0, 0, 1, 1), color);
                DrawData r4 = new(TextureAssets.MagicPixel.Value, destinationRectangle4, new Rectangle(0, 0, 1, 1), color);
                DrawData obfuscation = new(orb, rect, color);

                drawInfo.DrawDataCache.Add(r1);
                drawInfo.DrawDataCache.Add(r2);
                drawInfo.DrawDataCache.Add(r3);
                drawInfo.DrawDataCache.Add(r4);
                drawInfo.DrawDataCache.Add(obfuscation);
            }
        }
    }
}
