using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.Elements
{
    public class UIFargoPanel : UIPanel
    {
        private static Asset<Texture2D> borderTexture = ModContent.Request<Texture2D>(FargoTexture.UI.FargoPanelBorder.KEY);
        private static Asset<Texture2D> backgroundTexture = ModContent.Request<Texture2D>(FargoTexture.UI.FargoPanelBackground.KEY);

        public UIFargoPanel() : base(backgroundTexture, borderTexture)
        {
            BackgroundColor = Color.White;
            BorderColor = Color.White;
        }
    }
}
