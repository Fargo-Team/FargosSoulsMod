using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("FrigidGemstone")]
    public class FrigidGrasp : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<FrigidGraspKeyEffect>()];

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
            Item.defense = 4;
        }
        public static void ActiveEffects(Player player, Item item)
        {
            player.AddEffect<FrigidGraspKeyEffect>(item);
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
            return FrigidGraspKeyEffect.BaseDamage(Main.LocalPlayer);
        }
    }

    public class FrigidGraspKeyEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<FrigidGrasp>();
        public static int BaseDamage(Player player) => (int)(30 * player.ActualClassDamage(DamageClass.Magic));
        public override void ActiveSkillHeld(Player player, bool stunned)
        {
            if (stunned)
                return;
            player.FargoSouls().FrigidGraspKey();
        }
    }
}