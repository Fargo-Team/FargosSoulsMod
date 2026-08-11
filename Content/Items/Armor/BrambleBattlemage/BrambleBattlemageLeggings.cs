using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.BrambleBattlemage
{
    [AutoloadEquip(EquipType.Legs)]
    public class BrambleBattlemageLeggings : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/BrambleBattlemage", Name);

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.04f;
            player.GetDamage(DamageClass.Magic) += 0.04f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Planks>(25)
            .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 12)
            .AddIngredient(ItemID.Silk, 12)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
}