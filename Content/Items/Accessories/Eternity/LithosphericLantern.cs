using System.Collections.Generic;
using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("LumpOfFlesh")]
    [LegacyName("LithosphericCluster")]
    public class LithosphericLantern : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.LithosphericLantern.KEY;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<DreadShellEffect>()];
        public override bool Eternity => true;


        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(7, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.ItemNoGravity[Item.type] = true; //intentionally not set for inactive version            
            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;

            FargoItemSets.DuplicatableItems[Type] = DupeType.Dupable;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<ZenithRarity>();
            Item.value = Item.sellPrice(0, 6);
        }

        public static void PassiveEffect(Player player, Item item)
        {
            SecurityWallet.PassiveEffects(player, item);
            WyvernFeather.PassiveEffects(player, item);
            RunicCandle.PassiveEffects(player);
            //WretchedPouch.PassiveEffects(player, item);
            //SkullCharm.PassiveEffects(player, item);
            //DreadShell.PassiveEffects(player, item);
        }
        public static void ActiveEffect(Player player, Item item, bool minions = true)
        {
            PassiveEffect(player, item);
            player.AddEffect<LithosphericEffect>(item);
            //SecurityWallet.ActiveEffects(player, item);
            WyvernFeather.ActiveEffects(player, item);
            //RunicCandle.ActiveEffects(player, item);
            WretchedPouch.ActiveEffects(player, item);
            CrystalSkull.ActiveEffects(player, item, false, minions);
            DreadShell.ActiveEffects(player, item);
        }

        public override void UpdateInventory(Player player) => PassiveEffect(player, Item);
        public override void UpdateVanity(Player player) => PassiveEffect(player, Item);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ActiveEffect(player, Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<CrystalSkull>()
            .AddIngredient<DreadShell>()
            .AddIngredient<WretchedPouch>()
            .AddIngredient<WyvernFeather>()
            .AddIngredient<RunicCandle>()
            .AddIngredient<SecurityWallet>()
            .AddIngredient(ItemID.SpectreBar, 10)
            .AddIngredient(ItemID.SoulofNight, 15)
            .AddIngredient<DeviatingEnergy>(10)

            .AddTile(TileID.MythrilAnvil)
            .DisableDecraft()
            .Register();
        }
        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<LithosphericLanternInactive>());
            return false;
        }
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<LithosphericLanternInactive>());
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return LithosphericEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class LithosphericLanternInactive : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.LithosphericLanternInactive.KEY;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<DreadShellEffect>()];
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
            Item.rare = ModContent.RarityType<ZenithRarity>();
            Item.value = Item.sellPrice(0, 6);
        }

        public override void UpdateInventory(Player player) { return; }//PassiveEffect(player, Item);
        public override void UpdateVanity(Player player) { return; }//PassiveEffect(player, Item);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            LithosphericLantern.ActiveEffect(player, Item);
        }
        public override bool? UseItem(Player player) => true;

        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<LithosphericLantern>());
            return false;
        }

        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<LithosphericLantern>());
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return LithosphericEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class LithosphericEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<LithosphericLantern>();
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, player.FargoSouls().SoulofTheMaster ? 300 : 70);
    }
}
