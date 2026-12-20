using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    public abstract class BaseSoul : SoulsItem
    {
        public override string Texture => $"{Mod.Name}/Assets/Textures/Content/Items/Accessories/Souls/{Name}";
        public abstract float DrawScaleMultiplier { get; }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.value = 1000000;
            Item.rare = ModContent.RarityType<CosmosRarity>();
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale * DrawScaleMultiplier, SpriteEffects.None, 0);
            return false;
        }
    }
}
