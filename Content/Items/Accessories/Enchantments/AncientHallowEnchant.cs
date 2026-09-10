using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AncientHallowEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(150, 133, 100);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.LightPurple;
            Item.value = 180000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            AddEffects(player, Item);
        }
        public static int BaseDamage(Player player) => player.FargoSouls().ForceEffect<AncientHallowEnchant>() ? 350 : 200;
        public static void AddEffects(Player player, Item item)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            bool minion = player.AddEffect<AncientHallowMinion>(item);
            modPlayer.AddMinion(item, minion, ModContent.ProjectileType<HallowSword>(), BaseDamage(player), 2);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("FargowiltasSouls:AnyAncientHallowHead")
                .AddIngredient(ItemID.AncientHallowedPlateMail)
                .AddIngredient(ItemID.AncientHallowedGreaves)
                .AddIngredient(ItemID.SwordWhip) //durendal
                .AddIngredient(ItemID.BouncingShield)
                .AddIngredient(ItemID.MagicMissile)
                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Summon;
            tooltipColor = null;
            scaling = null;
            return (int)(BaseDamage(Main.LocalPlayer) * Main.LocalPlayer.ActualClassDamage(DamageClass.Summon));
        }
    }
    public class AncientHallowMinion : AccessoryEffect
    {
        public override int ToggleItemType => ModContent.ItemType<AncientHallowEnchant>();
        public override Header ToggleHeader => Header.GetHeader<SpiritHeader>();
        public override bool MinionEffect => true;

        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<AncientHallowMinion>(-1, 0);
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("AncientHallowReflect", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "AncientHallowEnchant").Value, new(150, 133, 100),
                    () => Main.LocalPlayer.GetCooldown<AncientHallowMinion>() / (900f), true, activeFunction: player.HasEffect<AncientHallowMinion>);
        }
    }
}
