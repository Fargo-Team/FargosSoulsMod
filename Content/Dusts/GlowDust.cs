using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class GlowDust : ModDust
    {
        public override string Texture => "FargowiltasSouls/Assets/Textures/Misc/ColorlessDust";
        public override bool PreDraw(Dust dust)
        {
            var Asset = AssetReferences.Assets.Textures.Misc.ColorlessDust.Asset;

            Main.EntitySpriteDraw(Asset.Value, dust.position - Main.screenPosition, Asset.Frame(), dust.color.MultiplyRGBA(new(1f, 1f, 1f, 0f)), dust.rotation, new(3, 3), dust.scale, SpriteEffects.None);
            return false;
        }
    }
}
