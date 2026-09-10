using FargowiltasSouls.Assets.Textures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Vanity.SoulGuyVanity
{
    [AutoloadEquip(EquipType.Head)]
    public class SoulGuyHead : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Vanity/SoulGuyVanity", Name);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[ItemID.FamiliarWig] = Type;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.FamiliarWig;
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 18;
            Item.rare = ItemRarityID.Cyan;
            Item.vanity = true;
        }
    }
}
