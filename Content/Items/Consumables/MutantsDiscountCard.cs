using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Consumables
{
    public class MutantsDiscountCard : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Consumables", Name);
        public override bool Eternity => true;

        public override void SetStaticDefaults()
        {
            DrawAnimationVertical drawAnim = new(1, 3);
            drawAnim.NotActuallyAnimating = true;

            Main.RegisterItemAnimation(Type, drawAnim);

            ItemID.Sets.FoodParticleColors[Type] = [
                Color.Black,
                Color.Red,
                Color.Blue,
                Color.Orange
                ];
            Item.ResearchUnlockCount = 20;
            ItemID.Sets.IsFood[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(20, 20, BuffID.WellFed3, 60 * 60 * 8); // Yes, this is intentional.
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 1);
        }

        public override bool CanUseItem(Player player)
        {
            return !player.FargoSouls().MutantsDiscountCard;
        }

        public override bool? UseItem(Player player)
        {
            player.FargoSouls().MutantsDiscountCard = true;
            return true;
        }
    }
}