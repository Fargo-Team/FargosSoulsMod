using Daybreak.Common.Features.Rarities;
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
    public class ZenithRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => InsideColor;
        public static Color InsideColor { get; private set; }
        public static Color BorderColor { get; private set; }
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            float time = Main.GameUpdateCount * 0.5f % 60 / 60f;
            time *= MathHelper.TwoPi;
            float sin = (float)Math.Sin(time) + 1;
            sin /= 2;

            Color zenithGray = new(22, 24, 48);
            Color zenithGreen = new(110, 203, 189);
            Color zenithDarkGray = new(22, 24, 48);
            Color zenithYellow = new(225, 237, 159);
            BorderColor = Color.Lerp(zenithGray, zenithDarkGray, sin);
            InsideColor = Color.Lerp(zenithGreen, zenithYellow, sin);

            for (int i = 0; i < text.Length; i++)
            {
                string realText = text.Substring(i, 1);

                Vector2 textSize = ChatManager.GetStringSize(font, realText, scale);

                float yOffset = position.Y + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2 + i) * 1.5f;
                Utils.DrawBorderStringFourWay(sb, font, realText, position.X, yOffset, InsideColor, BorderColor, origin, scale.X);
                position.X += textSize.X + scale.X;
            }
        }
    }
}
