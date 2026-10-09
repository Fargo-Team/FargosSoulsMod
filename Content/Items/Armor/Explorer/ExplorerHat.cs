using Daybreak.Common.Features.Models;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Sounds;
 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.UI.Elements;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Squirrel
{
    [AutoloadEquip(EquipType.Head)]
    public class ExplorerHat : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Explorer.ExplorerHat.KEY;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.defense = 1;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 2f;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<ExplorerVest>() && legs.type == ModContent.ItemType<ExplorerBoots>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = getSetBonusString();
            ExplorerSetBonus(player, Item);
        }

        public static string getSetBonusString()
        {
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Explorer");
        }
        public static int threshold => 60 * 5;
        public static void ExplorerSetBonus(Player player, Item item)
        {
            int hurtTimer = player.FargoSouls().TimeSinceHurt;
            player.GetModPlayer<ExplorerPlayer>().SetBonus = true;

            if (hurtTimer < threshold)
            {
                if (player.whoAmI == Main.myPlayer)
                    CooldownBarManager.Activate("ExplorerTimer", FargoTexture.Content.Items.Armor.Explorer.ExplorerHat.Asset.Value, Color.SandyBrown,
                    () => (float)Main.LocalPlayer.FargoSouls().TimeSinceHurt / threshold, activeFunction: () => Main.LocalPlayer.GetModPlayer<ExplorerPlayer>().SetBonus, displayAtFull: false);
            }

            if (hurtTimer >= threshold)
            {
                player.pickSpeed -= 0.2f; // 20% pick speed

                float mult = 1.15f; // movespeed
                player.maxRunSpeed *= mult;
                player.accRunSpeed *= mult;
                player.runAcceleration *= mult;
                player.runSlowdown *= mult;

                player.lifeRegen += 2; // band of regen is +2
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnyCopperBar", 12)
            .AddIngredient(ItemID.Leather, 5)
            .AddIngredient(ItemID.AntlionMandible, 5)
            .AddIngredient(ItemID.ShellPileBlock, 5)
            .AddTile(TileID.Anvils)

            .Register();
        }
    }
    public class ExplorerPlayer : ModPlayer
    {
        public bool SetBonus;


        public override void ResetEffects()
        {
            SetBonus = false;
        }
    }
}