using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.UI.EModeAdvisor
{
    public class AdvisorBackPanel : UIPanel
    {
        private static readonly Asset<Texture2D> ringsTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI/Advisor","AdvisorBackRings"));
        private static readonly Asset<Texture2D> borderTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI/Advisor", "AdvisorBackBorder"));
        private static readonly Asset<Texture2D> backgroundTexture = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("UI/Advisor", "AdvisorBackBackground"));

        int _cornerSize;
        int _barSize;
        
        public AdvisorBackPanel(int barSize, int cornerSize) : base(backgroundTexture, borderTexture, barSize, cornerSize) 
        {
            BackgroundColor = Color.White;
            BorderColor = Color.White;
            _barSize = barSize;
            _cornerSize = cornerSize;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            BackgroundColor = Color.White;
            BorderColor = Color.White;

            for (int i = 3; i >= 0; i--)
            {

                DrawPanel(spriteBatch, backgroundTexture.Value, Color.Lerp(BackgroundColor, Color.Black, 0.15f * i), 2 * i);

                DrawPanel(spriteBatch, borderTexture.Value, Color.Lerp(BorderColor, Color.Black, 0.15f * i), 2 * i);
            }

            

            Vector2 ringPos = GetDimensions().Position().Floor() - new Vector2(0, ringsTexture.Size().Y - 2);
            spriteBatch.Draw(ringsTexture.Value, ringPos, ringsTexture.Frame(3), Color.White);

            int count = 13;
            for (int i = 0; i < count; i++)
            {
                Rectangle middleFrame = ringsTexture.Frame(3, frameX: 1);
                spriteBatch.Draw(ringsTexture.Value, ringPos + new Vector2((i+1) * middleFrame.Size().X - i, 0), middleFrame, Color.White);
            }

            spriteBatch.Draw(ringsTexture.Value, ringPos + new Vector2((count + 1) * ringsTexture.Frame(3).Size().X - count, 0), ringsTexture.Frame(3, frameX: 2), Color.White);

        }

        private void DrawPanel(SpriteBatch spriteBatch, Texture2D texture, Color color, int offset)
        {
            CalculatedStyle dimensions = GetDimensions();
            Point position = new Point((int)dimensions.X, (int)dimensions.Y + offset);
            Point point2 = new Point(position.X + (int)dimensions.Width - _cornerSize, position.Y + (int)dimensions.Height - _cornerSize + offset);
            int width = point2.X - position.X - _cornerSize;
            int height = point2.Y - position.Y - _cornerSize;
            // top-left corner
            spriteBatch.Draw(texture, new Rectangle(position.X, position.Y, _cornerSize, _cornerSize), new Rectangle(0, 0, _cornerSize, _cornerSize), color);
            // top-right corner
            spriteBatch.Draw(texture, new Rectangle(point2.X, position.Y, _cornerSize, _cornerSize), new Rectangle(_cornerSize + _barSize, 0, _cornerSize, _cornerSize), color);
            // bottom-left corner
            spriteBatch.Draw(texture, new Rectangle(position.X, point2.Y, _cornerSize, _cornerSize), new Rectangle(0, _cornerSize + _barSize, _cornerSize, _cornerSize), color);
            // bottom-right corner
            spriteBatch.Draw(texture, new Rectangle(point2.X, point2.Y, _cornerSize, _cornerSize), new Rectangle(_cornerSize + _barSize, _cornerSize + _barSize, _cornerSize, _cornerSize), color);
            // top bar
            spriteBatch.Draw(texture, new Rectangle(position.X + _cornerSize, position.Y, width, _cornerSize), new Rectangle(_cornerSize, 0, _barSize, _cornerSize), color);
            // 
            spriteBatch.Draw(texture, new Rectangle(position.X + _cornerSize, point2.Y, width, _cornerSize), new Rectangle(_cornerSize, _cornerSize + _barSize, _barSize, _cornerSize), color);
            //
            spriteBatch.Draw(texture, new Rectangle(position.X, position.Y + _cornerSize, _cornerSize, height), new Rectangle(0, _cornerSize, _cornerSize, _barSize), color);
            //
            spriteBatch.Draw(texture, new Rectangle(point2.X, position.Y + _cornerSize, _cornerSize, height), new Rectangle(_cornerSize + _barSize, _cornerSize, _cornerSize, _barSize), color);
            // middle
            spriteBatch.Draw(texture, new Rectangle(position.X + _cornerSize, position.Y + _cornerSize, width, height), new Rectangle(_cornerSize, _cornerSize, _barSize, _barSize), color);
        }
    }
}
