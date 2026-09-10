using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.MainMenus
{   
    /* le baron
    public class BaronMenuScreen : ModMenu
    {
        public override Asset<Texture2D> Logo => FargoAssets.UI.MainMenu.MenuLogo;

        private static Asset<Texture2D> LogoGlow => FargoAssets.UI.MainMenu.MenuLogoGlow;

        public override string DisplayName => Language.GetTextValue("Mods.FargowiltasSouls.UI.BaronMenu");

        private static Asset<Texture2D> BackgroundBase;
        private static Asset<Texture2D> BackgroundClouds;
        private static Asset<Texture2D> BackgroundOcean;
        private static Asset<Texture2D> BackgroundBaron;

        public override void Load()
        {
            BackgroundBase = FargoAssets.GetTexture2D("UI/MainMenus", "BaronMenuBase");
            BackgroundClouds = FargoAssets.GetTexture2D("UI/MainMenus", "BaronMenuClouds");
            BackgroundOcean = FargoAssets.GetTexture2D("UI/MainMenus", "BaronMenuOcean");
            BackgroundBaron = FargoAssets.GetTexture2D("UI/MainMenus", "BaronMenuBaron");
        }

        public override bool PreDrawLogo(SpriteBatch sb, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            Main.time = Main.dayLength;
            Main.dayTime = false;
            float bgScale = 0.55f;
            sb.Draw(BackgroundBase.Value, Vector2.Zero, null, Color.White, 0, Vector2.Zero, bgScale, SpriteEffects.None, 0);
            sb.Draw(BackgroundClouds.Value, Vector2.Zero, null, Color.White, 0, Vector2.Zero, bgScale, SpriteEffects.None, 0);
            sb.Draw(BackgroundOcean.Value, Vector2.Zero, null, Color.White, 0, Vector2.Zero, bgScale, SpriteEffects.None, 0);
            sb.Draw(BackgroundBaron.Value, Vector2.Zero, null, Color.White, 0, Vector2.Zero, bgScale, SpriteEffects.None, 0);
            sb.Draw(Logo.Value, logoDrawCenter, null, drawColor, logoRotation, LogoGlow.Value.Size() / 2, logoScale, SpriteEffects.None, 0f);
            return false;
        }

        public override void PostDrawLogo(SpriteBatch spriteBatch, Vector2 logoDrawCenter, float logoRotation, float logoScale, Color drawColor)
        {
            base.PostDrawLogo(spriteBatch, logoDrawCenter, logoRotation, logoScale, drawColor);

            spriteBatch.Draw(LogoGlow.Value, logoDrawCenter, null, Color.White, logoRotation, LogoGlow.Value.Size() / 2, logoScale, SpriteEffects.None, 0f);
        }
    }
    */
}
