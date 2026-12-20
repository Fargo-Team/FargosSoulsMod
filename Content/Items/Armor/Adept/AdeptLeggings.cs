
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Adept
{
    [AutoloadEquip(EquipType.Legs)]
    public class AdeptLeggings : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Adept.AdeptLeggings.KEY;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 0, 80);
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.07f;
        }
    }
}
