using Daybreak.Common.Features.ModPanel;
using FargowiltasSouls.Assets.Textures;
using Luminance.Assets;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent;
using Microsoft.Xna.Framework;
using Terraria.UI;
using Terraria;
using Terraria.Localization;

namespace FargowiltasSouls.Content.UI
{
    internal sealed class SoulsPanelStyle : ModPanelStyle
    {       
        public class SoulsModIcon : UIImage
        {
            private readonly Asset<Texture2D> ModIcon;
            private int Frame;
            private int FrameCounter;
            public SoulsModIcon() : base(TextureAssets.MagicPixel.Value)
            {
                ModIcon = FargoAssets.GetTexture2D("UI", "ModIcon", AssetRequestMode.ImmediateLoad).Asset;
            }

            public override void Update(GameTime gameTime)
            {
                base.Update(gameTime);

                if (++FrameCounter >= 6)
                {
                    FrameCounter = 0;
                    if (++Frame >= 14)
                        Frame = 0;
                }
            }

            public override void Draw(SpriteBatch spriteBatch)
            {
                CalculatedStyle dim = GetDimensions();

                Rectangle rect = new(0, (ModIcon.Height() / 14) * Frame, ModIcon.Width(), ModIcon.Height() / 14);

                spriteBatch.Draw(ModIcon.Value, dim.ToRectangle(), rect, Color.White);
            }
        }

        public override UIImage? ModifyModIcon(UIPanel element, UIImage modIcon, ref int modIconAdjust)
        {
            return new SoulsModIcon()
            {
                Left = modIcon.Left,
                Top = modIcon.Top,
                Width = modIcon.Width,
                Height = modIcon.Height 
            };

        }

        public override UIText ModifyModName(UIPanel element, UIText modName)
        {
            string text = Language.GetTextValue("Mods.FargowiltasSouls.UI.ModName");
            return new UIText(text + $"v{Mod.Version}")
            {
                Left = modName.Left,
                Top = modName.Top
            };
        }
    }
}
