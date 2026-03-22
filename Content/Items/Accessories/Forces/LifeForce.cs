using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    [AutoloadEquip(EquipType.Wings)]
    public class LifeForce : BaseForce
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<CactusEnchant>(),
                ModContent.ItemType<PumpkinEnchant>(),
                ModContent.ItemType<BeeEnchant>(),
                ModContent.ItemType<SpiderEnchant>(),
                ModContent.ItemType<TurtleEnchant>(),
                ModContent.ItemType<BeetleEnchant>()
            ];
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new Terraria.DataStructures.WingStats(1200, 14.5f);

            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(5, 4, 7));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;
        }
        public override void UpdateInventory(Player player) => player.AddEffect<CactusPassiveEffect>(Item);
        public override void UpdateVanity(Player player) => player.AddEffect<CactusPassiveEffect>(Item);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            SetActive(player);
            player.AddEffect<LifeForceEffect>(Item);
            modPlayer.LifeForceActive = true;
            // Cactus Enchant
            player.AddEffect<CactusEffect>(Item);
            player.AddEffect<CactusPassiveEffect>(Item);
            // Pumpkin Enchant
            if (!player.HasEffect<LifeForceEffect>())
                player.AddEffect<PumpkinEffect>(Item);
            // Bee Enchant
            player.AddEffect<BeeEffect>(Item);
            player.strongBees = true;
            // Spider Enchant
            player.AddEffect<SpiderEffect>(Item);
            // Turtle Enchant
            player.AddEffect<TurtleEffect>(Item);
            // Beetle Enchant

            if (player.HasEffect<LifeForceEffect>())
                player.AddEffect<BeetleEffect>(Item);
            else
                BeetleEnchant.AddEffects(player, Item);

            //hover
            if (player.wingTime > 0 && player.controlDown && player.controlJump && !player.mount.Active)
            {
                player.position.Y -= player.velocity.Y;
                if (player.velocity.Y > 0.1f)
                    player.velocity.Y = 0.1f;
                else if (player.velocity.Y < -0.1f)
                    player.velocity.Y = -0.1f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }
        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {

            player.wingsLogic = ArmorIDs.Wing.LongTrailRainbowWings;
            ascentWhenFalling = 0.85f;
            ascentWhenRising = 0.175f;
            maxCanAscendMultiplier = 1f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.135f;
            if (player.controlUp)
            {
                ascentWhenFalling *= 4f;
                ascentWhenRising *= 4f;
                constantAscend *= 4f;
            }
        }

        public override void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
        {
            if (acceleration < 0.7f)
            {
                acceleration = 0.7f;
            }
        }
    }
    public class LifeForceEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<LifeForce>();
    }
}
