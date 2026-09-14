 
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Materials
{
    public class Eridanium : SoulsItem, IFloatingLootItem
    {
        public override string Texture => FargoTexture.Content.Items.Materials.Eridanium.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 30;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ModContent.RarityType<EridanusRarity>();
            Item.width = 12;
            Item.height = 12;
            Item.value = Item.sellPrice(0, 5, 0, 0);
        }
    }
}
