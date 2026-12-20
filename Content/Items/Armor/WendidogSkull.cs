 
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class WendidogSkull : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.WendidogSkull.KEY;

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 40);
            Item.defense = 7;
        }

        public override void UpdateEquip(Player player)
        {
            player.FargoSouls().WendidogSkull = true;
        }

    }
}