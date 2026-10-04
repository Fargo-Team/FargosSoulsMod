
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Adept
{
    [AutoloadEquip(EquipType.Head)]
    public class AdeptGlasses : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Adept.AdeptGlasses.KEY;

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 0, 80);
            Item.defense = 3;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.07f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<AdeptRobe>() && legs.type == ModContent.ItemType<AdeptLeggings>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Adept");
            player.GetDamage(DamageClass.Summon) += 0.10f;
            player.FargoSouls().AdeptArmor = true;
        }
    }
}
