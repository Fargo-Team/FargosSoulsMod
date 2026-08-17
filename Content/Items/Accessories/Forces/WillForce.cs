using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class WillForce : BaseForce
    {
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<GoldKeyEffect>()];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<GoldEnchant>(),
                ModContent.ItemType<PlatinumEnchant>(),
                ModContent.ItemType<GladiatorEnchant>(),
                ModContent.ItemType<RedRidingEnchant>(),
                ModContent.ItemType<ValhallaKnightEnchant>()
            ];

            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 9));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            SetActive(player);
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            player.AddEffect<WillEffect>(Item);

            // gladi
            player.AddEffect<GladiatorBanner>(Item);
            // gold
            player.AddEffect<GoldEffect>(Item);
            player.AddEffect<GoldKeyEffect>(Item);
            // platinum
            modPlayer.PlatinumEffect = Item;
            modPlayer.PlatinumVisual = !hideVisual;
            // red riding
            player.AddEffect<HuntressEffect>(Item);
            player.AddEffect<RedRidingHuntressEffect>(Item);
            // valhalla
            player.FargoSouls().ValhallaEnchantActive = true;
            player.AddEffect<ValhallaDashEffect>(Item);
            SquireEnchant.SquireEffect(player, Item);

            if (!player.HasEffect<WillEffect>())
            {
                player.AddEffect<GladiatorSpears>(Item);
                player.AddEffect<GoldEffect>(Item);
                player.AddEffect<GoldKeyEffect>(Item);
                player.AddEffect<RedRidingEffect>(Item);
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

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale + 0.15f, SpriteEffects.None, 0);
            return false;
        }
    }
    public class WillEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<WillForce>();

    }
}
