 
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [AutoloadEquip(EquipType.Face)]
    [LegacyName("ChaliceoftheMoon")]
    public class VerdantDoomsayerMask : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.VerdantDoomsayerMask.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<DiveEffect>(),
             AccessoryEffectLoader.GetEffect<BulbKeyEffect>()];

        public override void SetStaticDefaults()
        {
            ArmorIDs.Face.Sets.DrawInFaceHeadLayer[Item.faceSlot] = true;
        }


        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 54;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<ZenithRarity>();
            Item.value = Item.sellPrice(0, 7);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer fargoPlayer = player.FargoSouls();

            //magical bulb
            MagicalBulb.AddEffects(player, Item);

            //lihzahrd treasure
            player.buffImmune[ModContent.BuffType<DaybrokenBuff>()] = true;
            player.buffImmune[ModContent.BuffType<FusedBuff>()] = true;
            player.noKnockback = true;
            fargoPlayer.LihzahrdTreasureBoxItem = Item;
            player.AddEffect<LihzahrdGroundPound>(Item);
            player.AddEffect<DiveEffect>(Item);
            player.AddEffect<LihzahrdBoulders>(Item);

            //celestial rune
            player.buffImmune[ModContent.BuffType<MarkedforDeathBuff>()] = true;
            player.AddEffect<CelestialRuneAttacks>(Item);

            //chalice
            player.buffImmune[ModContent.BuffType<AtrophiedBuff>()] = true;
            player.buffImmune[ModContent.BuffType<JammedBuff>()] = true;
            player.buffImmune[ModContent.BuffType<ReverseManaFlowBuff>()] = true;
            player.buffImmune[ModContent.BuffType<AntisocialBuff>()] = true;

        }
        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<MagicalBulb>()
            .AddIngredient<LihzahrdTreasureBox>()
            .AddIngredient<CelestialRune>()
            .AddIngredient(ItemID.FragmentSolar, 1)
            .AddIngredient(ItemID.FragmentVortex, 1)
            .AddIngredient(ItemID.FragmentNebula, 1)
            .AddIngredient(ItemID.FragmentStardust, 1)
            .AddIngredient<DeviatingEnergy>(10)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            damageClass = CelestialRune.GetRuneClassDamage(player);

            int damage = (int)(CelestialRuneAttacks.BaseDamage(Main.LocalPlayer) * player.ActualClassDamage(damageClass));
            if (damageClass.CountsAsClass(DamageClass.Summon))
                damage /= (int)player.ActualClassDamage(DamageClass.Summon);
            if (damageClass.CountsAsClass(DamageClass.Ranged))
                damage *= 2;
            if (damageClass.CountsAsClass(DamageClass.Magic))
                damage = (int)(damage * 0.66f);

            tooltipColor = null;
            scaling = null;
            return damage;
        }
    }
}
