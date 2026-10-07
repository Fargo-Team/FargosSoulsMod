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
            Item.defense = 2;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<ExplorerVest>() && legs.type == ModContent.ItemType<ExplorerLeggings>();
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

        public static void ExplorerSetBonus(Player player, Item item)
        {
            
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
}