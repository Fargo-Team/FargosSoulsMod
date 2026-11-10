 
using System.Collections.Generic;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [AutoloadEquip(EquipType.Neck)]
    public class BetsysHeart : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.BetsysHeart.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<BetsyDashEffect>()];


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(gold: 7);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.OgreSpit] = true;
            player.buffImmune[BuffID.WitheredWeapon] = true;
            player.buffImmune[BuffID.WitheredArmor] = true;
            player.FargoSouls().BetsysHeartItem = Item;
            player.AddEffect<BetsyDashEffect>(Item);
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Melee;
            tooltipColor = null;
            scaling = null;
            return BetsyDashEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class BetsyDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<BetsysHeart>();
        public static int BaseDamage(Player player) => (int)player.GetTotalDamage(DamageClass.Melee).ApplyTo(250);
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SpecialDashCooldown", FargoTexture.Content.Items.Accessories.Eternity.BetsysHeart.Asset.Value, Color.OrangeRed,
                    () => 1 - Main.LocalPlayer.GetCooldown<SpecialDashEffect>() / FargoSoulsUtil.SecondsToFrames(5), new(1, -1), activeFunction: () => player.FargoSouls().BetsysHeartItem != null);
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (stunned)
                return;
            player.FargoSouls().SpecialDashKey(2);
        }
    }
}
