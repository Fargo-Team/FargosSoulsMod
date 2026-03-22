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

namespace FargowiltasSouls.Content.Rarities
{
    public class EridanusRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;
        public static Color InsideColor { get; private set; }
        public static Color BorderColor { get; private set; }
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            InsideColor = new(224, 206, 99);
            BorderColor = new(160, 38, 88);
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, InsideColor, BorderColor, origin, scale.X);
        }
    }
}
