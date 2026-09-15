 
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Vanity.SoulGuyVanity
{
    [AutoloadEquip(EquipType.Legs)]
    public class SoulGuyLegs : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Vanity.SoulGuyVanity.SoulGuyLegs.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[ItemID.FamiliarPants] = Type;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.FamiliarPants;
            ArmorIDs.Legs.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 12;
            Item.rare = ItemRarityID.Cyan;
            Item.vanity = true;
        }
    }
}
