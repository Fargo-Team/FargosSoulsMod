 
using FargowiltasSouls.Content.Sky;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.MainMenus
{
    public class FargoMenuScreen : ModMenu
    {
        bool forgor = false;
        public override Asset<Texture2D> Logo => FargoTexture.UI.MenuLogo.Asset;  

        private Asset<Texture2D> LogoGlow => FargoTexture.UI.MenuLogo_Glow.Asset;

        public override int Music => FargowiltasSouls.MusicMod is Mod musicMod
                ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Nein") : MusicID.MenuMusic;

        public override ModSurfaceBackgroundStyle MenuBackgroundStyle => ModContent.GetInstance<MainMenuBackgroundStyle>();

        public override string DisplayName => Language.GetTextValue("Mods.FargowiltasSouls.UI.MainMenu");

        public override void OnSelected()
        {
            ((MainMenuBackgroundStyle)MenuBackgroundStyle).fadeIn = 0;
            //forgor = Main.rand.NextBool(100);
            //SoundEngine.PlaySound(SoundID.Roar);
        }


        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            drawColor = Color.White;
            logoRotation = 0;
            logoScale = 1f;
            logoDrawCenter.Y -= 14;

            var scale = new Vector2(1 + float.Sin(Main.GlobalTimeWrappedHourly * 0.5f) * 0.05f, 1) * logoScale;
            var texture = FargoTexture.UI.MenuLogo.Asset.Value;
            Vector2 origin = texture.Size() * 0.5f;

            spriteBatch.Draw(texture, logoDrawCenter, null, drawColor, logoRotation, origin, scale, SpriteEffects.None, 0);

            texture = FargoTexture.UI.MenuLogo_Bottom.Asset.Value;
            origin = texture.Size() * 0.5f;
            float offset = FargoTexture.UI.MenuLogo.Asset.Value.Height * 0.5f;

            spriteBatch.Draw(texture, logoDrawCenter + Vector2.UnitY.RotatedBy(logoRotation) * offset, null, drawColor, logoRotation, origin, scale, SpriteEffects.None, 0);

            return false;
        }
    }
}