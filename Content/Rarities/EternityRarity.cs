using Daybreak.Common.Features.Rarities;
using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace FargowiltasSouls.Content.Rarities
{
    public class EternityRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => InsideColor;
        public static Color InsideColor { get; private set; }
        public static Color BorderColor { get; private set; }
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            float time = Main.GameUpdateCount * 0.8f % 60 / 60f;
            time *= MathHelper.TwoPi;
            float sin = (float)Math.Sin(time) + 1;
            sin /= 2;


            float yOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * -1);
            float xOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2);

            Color electricblue = new(125, 249, 255);
            Color midnightblue = new(25, 25, 112);

            InsideColor = Color.Lerp(electricblue, Color.Turquoise, sin);
            BorderColor = Color.Lerp(Color.Cyan, Color.CornflowerBlue, sin);

            Utils.DrawBorderStringFourWay(sb, font, text, position.X + xOffset, position.Y + yOffset, BorderColor, BorderColor, origin, scale.X);
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, InsideColor, Color.Black, origin, scale.X);
            /*
            for (int i = 0; i < text.Length; i++)
            {
                string realText = text.Substring(i, 1);

                Vector2 textSize = ChatManager.GetStringSize(font, realText, scale);

                float yOffset = position.Y + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3 + i) * 3;
                Utils.DrawBorderStringFourWay(sb, font, realText, position.X, yOffset, InsideColor, BorderColor, origin, scale.X);
                position.X += textSize.X + scale.X;
            }
            */
        }
    }
}
