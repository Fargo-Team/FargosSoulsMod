 
using FargowiltasSouls.Content.Buffs.Eternity;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Expert
{
    public class UniverseCore : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Expert.UniverseCore.KEY;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(10, 5));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Expert;
            Item.value = Item.sellPrice(0, 50);
            Item.expert = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().UniverseCore = true;
            player.buffImmune[ModContent.BuffType<FlamesoftheUniverseBuff>()] = true;
        }
    }
}