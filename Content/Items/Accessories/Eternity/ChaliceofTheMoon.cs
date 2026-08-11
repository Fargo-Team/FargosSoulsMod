using Fargowiltas;
using Fargowiltas.Common.Systems;
using Fargowiltas.Common.Systems.Collections;
using Fargowiltas.Content.Buffs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Projectiles.Accessories.HeartOfTheMaster;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("GalacticGlobe")]
    public class ChaliceofTheMoon : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override bool Eternity => true;
        public override void SetStaticDefaults()
        {
            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;

            FargoItemSets.DuplicatableItems[Type] = DupeType.Dupable;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            //Item.defense = 10;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 8);
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<MoonChaliceCup>();
            Item.useTime = 180;
            Item.useAnimation = 180;
        }
        public override void UpdateInventory(Player player)
        {
            player.AddEffect<ChalicePotionEffect>(Item);
        }
        public override void UpdateVanity(Player player)
        {
            player.AddEffect<ChalicePotionEffect>(Item);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[ModContent.BuffType<CurseoftheMoonBuff>()] = true;
            //player.buffImmune[ModContent.BuffType<PoweroftheCosmosBuff>()] = true;

            player.AddEffect<ChalicePotionEffect>(Item);
            player.AddEffect<MasoTrueEyeMinion>(Item);

            player.FargoSouls().ChaliceofTheMoonItem = Item;
            player.FargoSouls().WingTimeModifier += 1f;
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Summon;
            tooltipColor = null;
            scaling = null;
            return (int)(MasoTrueEyeMinion.BaseDamage(Main.LocalPlayer) * Main.LocalPlayer.ActualClassDamage(DamageClass.Summon));
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {

        }
        public override bool CanShoot(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1 && base.CanShoot(player);
        }
    }
    public class ChalicePotionEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<HeartHeader>();
        public override int ToggleItemType => ModContent.ItemType<ChaliceofTheMoon>();
        public static List<int> ChaliceBuffs =
        [
            // potions
            BuffID.Ironskin,
            BuffID.Regeneration,
            BuffID.Swiftness,
            BuffID.ManaRegeneration,
            BuffID.MagicPower,
            BuffID.AmmoReservation,
            BuffID.Archery,
            BuffID.Builder,
            BuffID.Crate,
            BuffID.Endurance,
            BuffID.Fishing,
            BuffID.Gills,
            BuffID.Lucky,
            BuffID.Heartreach,
            BuffID.Lifeforce,
            BuffID.Mining,
            BuffID.ObsidianSkin,
            BuffID.Rage,
            BuffID.Wrath,
            BuffID.Sonar,
            BuffID.Summoning,
            BuffID.Thorns,
            BuffID.Titan,
            BuffID.Warmth,
            BuffID.WaterWalking,
            BuffID.WellFed3,
            // buff stations
            BuffID.Sharpened,
            BuffID.AmmoBox,
            BuffID.Clairvoyance,
            BuffID.Bewitched,
            BuffID.WarTable
           // BuffID.Honey
        ];
        public override void SetStaticDefaults()
        {
            ChaliceBuffs.Add(ModContent.BuffType<Omnistation>());
        }
        public override void PostUpdateEquips(Player player)
        {
            Dictionary<int, PotionToggle> toggles = player.TryGetModPlayer(out FargoPlayer fPlayer) ? fPlayer.PotionToggler.Toggles : null!;
            foreach (int buff in ChaliceBuffs)
            {
                if (toggles != null && toggles.Values.FirstOrDefault(v => v.BuffID == buff) is PotionToggle toggle)
                {
                    fPlayer.ActivePotions.Add(buff);
                    if (!toggle.ToggleBool)
                        continue;
                }
                int duration = buff == BuffID.Lucky ? 60 * 60 * 15 : 2;
                player.AddBuff(buff, duration);
            }
        }
    }
    public class MasoTrueEyeMinion : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<HeartHeader>();
        public override int ToggleItemType => ModContent.ItemType<ChaliceofTheMoon>();
        public override bool MinionEffect => true;
        public static int BaseDamage(Player player) => 60;
        public override void PostUpdateEquips(Player player)
        {
            if (!player.HasBuff<SouloftheMasochistBuff>())
                player.AddBuff(ModContent.BuffType<TrueEyesBuff>(), 2);
        }
    }
    public class MinionsDeactivatedEffect : AccessoryEffect
    {
        public static void DeactivateMinions(FargoSoulsPlayer modPlayer, Item item)
        {
            if (modPlayer.Player.AddEffect<MinionsDeactivatedEffect>(item))
                modPlayer.GalacticMinionsDeactivated = modPlayer.GalacticMinionsDeactivatedBuffer = true;
        }
        public override Header ToggleHeader => Header.GetHeader<HeartHeader>();
        public override int ToggleItemType => EffectItem(Main.LocalPlayer) != null ? EffectItem(Main.LocalPlayer).type : -1;
    }
}
