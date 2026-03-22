using Daybreak.Common.Features.Rarities;
using FargowiltasSouls.Content.Buffs.Eternity;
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

namespace FargowiltasSouls.Content.Rarities
{
    public class AbominableRarity : ModRarity, IRarityTextRenderer
    {
        public static Color AbomColor = Color.DarkOrange;
        public static Color BorderColor = Color.Orange;
        public override Color RarityColor => AbomColor;
        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            float time = Main.GameUpdateCount * 0.5f % 60 / 60f;
            time *= MathHelper.TwoPi;
            float sin = (float)Math.Sin(time) + 1;
            sin /= 2;

            Color purple = new(250, 153, 245);
            BorderColor = Color.Lerp(Color.Black, Color.Purple, sin);
            AbomColor = Color.Lerp(Color.DarkOrange, purple, sin);
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, AbomColor, BorderColor, origin, scale.X);
        }
    }
}
