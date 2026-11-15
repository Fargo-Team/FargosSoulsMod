 
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("SkullCharm")]
    public class CrystalSkull : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.CrystalSkull.KEY;
        public override bool Eternity => true;


        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 38;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 6);
        }
        public static void ActiveEffects(Player player, Item item, bool hasDownsides, bool minions = true)
        {
            player.buffImmune[BuffID.Dazed] = true;
            player.buffImmune[BuffID.Webbed] = true;
            player.aggro -= 400;
            player.FargoSouls().CrystalSkull = true;
            if (minions)
                player.AddEffect<PungentMinion>(item);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.endurance -= 0.15f;
            ActiveEffects(player, Item, true);
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return PungentMinion.BaseDamage(Main.LocalPlayer);
        }
    }
    public class PungentMinion : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<LithosphericHeader>();
        public override int ToggleItemType => ModContent.ItemType<CrystalSkull>();
        public override bool MinionEffect => true;
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 20);
        public override void PostUpdateEquips(Player player)
        {
            if (player.FargoSouls().SoulofTheMaster)
                return;

            if (!player.HasEffect<LithosphericEffect>())
                player.AddBuff(ModContent.BuffType<Buffs.Minions.CrystalSkullBuff>(), 5);
            else
                player.AddBuff(ModContent.BuffType<Buffs.Minions.LithosphericLanternBuff>(), 5);
        }
    }
}