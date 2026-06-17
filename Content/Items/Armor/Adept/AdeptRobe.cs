using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Adept
{
    [AutoloadEquip(EquipType.Body)]
    public class AdeptRobe : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Adept", Name);

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 1);
            Item.defense = 7;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.maxTurrets += 1;
        }
    }
}
