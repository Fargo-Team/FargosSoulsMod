using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class SupremeDeathbringerFairy : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.SupremeDeathbringerFairy.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<SupremeDashEffect>()];

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.DuplicatableItems[Type] = DupeType.Dupable;
        }


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<ZenithRarity>();
            Item.value = Item.sellPrice(0, 4);
            //Item.defense = 2;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer fargoPlayer = player.FargoSouls();
            fargoPlayer.SupremeDeathbringerFairy = true;

            //slimy shield
            player.buffImmune[BuffID.Slimed] = true;

            player.AddEffect<SlimeFallEffect>(Item);
            player.AddEffect<PlatformFallthroughEffect>(Item);

            //agitating lens
            player.buffImmune[ModContent.BuffType<BerserkedBuff>()] = true;
            player.AddEffect<LensDashBoost>(Item);
            //player.AddEffect<AgitatingLensInstall>(Item);

            //queen stinger
            player.buffImmune[ModContent.BuffType<SwarmingBuff>()] = true;
            player.npcTypeNoAggro[210] = true;
            player.npcTypeNoAggro[211] = true;
            player.npcTypeNoAggro[42] = true;
            player.npcTypeNoAggro[231] = true;
            player.npcTypeNoAggro[232] = true;
            player.npcTypeNoAggro[233] = true;
            player.npcTypeNoAggro[234] = true;
            player.npcTypeNoAggro[235] = true;
            fargoPlayer.QueenStingerItem = Item;
            player.AddEffect<SupremeDashEffect>(Item);
            //if (player.honey)
            //player.GetArmorPenetration(DamageClass.Generic) += 5;

            //necromantic brew
            player.buffImmune[ModContent.BuffType<BoneFractureBuff>()] = true;
            fargoPlayer.NecromanticBrewItem = Item;
            player.AddEffect<SkeleMinionEffect>(Item);

            // deerclawps
            player.buffImmune[BuffID.Slow] = true;
            player.buffImmune[BuffID.Frozen] = true;
            player.AddEffect<DeerclawpsDashDR>(Item);
            player.AddEffect<DeerclawpsEffect>(Item);
            player.AddEffect<SpinDashVisual>(Item);
        }

        public override void UpdateVanity(Player player)
        {
            player.AddEffect<SpinDashVisual>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<SlimyShield>()
            .AddIngredient<AgitatingLens>()
            .AddIngredient<QueenStinger>()
            .AddIngredient<Deerclawps>()
            .AddIngredient<NecromanticBrew>()
            .AddIngredient(ItemID.HellstoneBar, 10)
            .AddIngredient<DeviatingEnergy>(5)

            .AddTile(TileID.DemonAltar)

            .Register();
        }

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return 0;
        }
    }
    public class SupremeDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<SupremeDeathbringerFairy>();
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 22); //all sdf projectiles inherit from this damage
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("SpecialDashCooldown", FargoTexture.Content.Items.Accessories.Eternity.SupremeDeathbringerFairy.Asset.Value, Color.LightGray,
                    () => 1 - Main.LocalPlayer.GetCooldown<SpecialDashEffect>() / FargoSoulsUtil.SecondsToFrames(6), new(-2, 0), activeFunction: () => player.FargoSouls().QueenStingerItem != null);
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (stunned)
                return;
            player.FargoSouls().SpecialDashKey(1);
        }
    }
}