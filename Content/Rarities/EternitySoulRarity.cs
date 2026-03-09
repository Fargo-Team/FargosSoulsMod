using Daybreak.Common.Features.Rarities;
using Daybreak.Common.Rendering;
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
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Rarities
{
    public class EternitySoulRarity : ModRarity, IRarityTextRenderer
    {
        public override Color RarityColor => Color.White;

        void IRarityTextRenderer.RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth, float spread)
        {
            bool popup = drawContext.DrawKind == RarityDrawContext.Kind.PopupText;
            sb.PrepareForShaders(null, popup? false : true);
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.Text");
            shader.TrySetParameter("mainColor", new Color(42, 42, 99));
            shader.TrySetParameter("secondaryColor", FargowiltasSouls.EModeColor());
            shader.Apply("PulseUpwards");
            Utils.DrawBorderStringFourWay(sb, font, text, position.X, position.Y, Color.White, Color.Black, origin, scale.X);
            //draw the tooltip manually
            sb.ResetToDefaultUI();
        }
    }
}
