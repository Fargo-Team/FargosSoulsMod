using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("MysticSkull")]
    public class RunicCandle : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;


        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
        }

        public static void PassiveEffects(Player player)
        {
            player.buffImmune[BuffID.Suffocation] = true;
            player.manaFlower = true;
            player.manaRegenBuff = true;
        }
        public override void UpdateInventory(Player player) => PassiveEffects(player);

        public override void UpdateVanity(Player player) => PassiveEffects(player);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            PassiveEffects(player);
        }

        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandleInactive>());
            return false;
        }

        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandleInactive>());
        }
    }
    [LegacyName("MysticSkullInactive")]
    public class RunicCandleInactive : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;

        public override void SetStaticDefaults()
        {

            Item.ResearchUnlockCount = 0;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
        }

        static void Effects(Player player)
        {
            player.buffImmune[BuffID.Suffocation] = true;
            player.manaFlower = true;
        }

        public override void UpdateVanity(Player player) => Effects(player);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Effects(player);
        }

        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandle>());
            return false;
        }

        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandle>());
        }
    }
}