 
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("FrigidGemstone")]
    [LegacyName("FrigidGrasp")]
    public class FreezingLungs : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.FreezingLungs.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<FreezingLungsKeyEffect>()];

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 7));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 44;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
            Item.defense = 4;
        }
        public static void ActiveEffects(Player player, Item item)
        {
            player.AddEffect<FreezingLungsKeyEffect>(item);
            player.buffImmune[BuffID.Frostburn] = true;
            player.buffImmune[BuffID.Chilled] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ActiveEffects(player, Item);
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Magic;
            tooltipColor = null;
            scaling = null;
            return FreezingLungsKeyEffect.BaseDamage(Main.LocalPlayer);
        }
    }

    public class FreezingLungsKeyEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<FreezingLungs>();
        public static int BaseDamage(Player player) => (int)player.GetTotalDamage(DamageClass.Magic).ApplyTo(30);
        public override void ActiveSkillHeld(Player player, bool stunned)
        {
            if (stunned)
                return;
            player.FargoSouls().FreezingLungsKey();
        }
    }
}