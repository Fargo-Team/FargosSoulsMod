using Fargowiltas;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{
    public class Masochist : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => "FargowiltasSouls/Content/Items/Placeholder";

        public string mode;
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public static bool CanPlayMaso => WorldSavingSystem.CanPlayMaso || Main.LocalPlayer.active && Main.LocalPlayer.FargoSouls().Toggler.CanPlayMaso;

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);

            if (CanPlayMaso)
            {
                TooltipLine line = new(Mod, "tooltip", Language.GetTextValue($"Mods.{Mod.Name}.Items.{Name}.ExtraTooltip"));
                tooltips.Add(line);
            }
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Blue;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.material = false;
        }

        public override bool? UseItem(Player player)
        {
            if ((Main.netMode == NetmodeID.SinglePlayer || Main.myPlayer == player.whoAmI) && CanToggleEternity())
                FargoUIManager.Toggle<DifficultySelectionMenu>();
            return true;
        }
        public static bool CanToggleEternity() // exists for DLC compat
        {
            return !FargoUtils.AnyBossAlive();
        }

        public override void AddRecipes()
        {
            Recipe.Create(ModContent.TryFind("FargowiltasMusic", "MainMenuMusicBox", out ModItem box) ? box.Type : ItemID.MusicBox)
            .AddIngredient(this)
            .AddIngredient(ItemID.MusicBox)
            .Register();
        }
    }
}