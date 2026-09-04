using System;
using System.Collections;
using System.Collections.Generic;
using Fargowiltas.Common.Systems;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    [LegacyName("SquirrelCharm")]
    public class WoodlandCharm : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories", Name);

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new SquirrelCharmDrawAnimation());
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 1);
        }
        public override bool ConsumeItem(Player player) => false;
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.FargoSouls().WoodlandCharmMode += 1;
            player.FargoSouls().WoodlandCharmMode %= 3;
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!Item.social)
            {
                int firstTooltip = tooltips.FindIndex(line => line.Name == "Tooltip1");
                string line = Main.LocalPlayer.FargoSouls().WoodlandCharmMode switch { 0 => "Squirrel", 1 => "Owl", _ => "Bunny" };
                tooltips.Insert(firstTooltip, new TooltipLine(Mod, line, Language.GetTextValue($"Mods.FargowiltasSouls.Items.WoodlandCharm.{line}")));
            }
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            switch (player.FargoSouls().WoodlandCharmMode)
            {
                case 0:
                    if (player.statLifeMax2 < 400)
                    {
                        int increase = Math.Min(40, 400 - player.statLifeMax2);
                        player.statLifeMax2 += increase;
                    }
                    break;
                case 1:
                    player.nightVision = true;
                    //player.findTreasure = true;
                    Main.instance.SpelunkerProjectileHelper.AddSpotToCheck(player.Center);
                    break;
                case 2:
                    player.moveSpeed += 0.25f;
                    break;
            }
            
        }
    }
    public class SquirrelCharmDrawAnimation : DrawAnimation
    {
        public override void Update()
        {   
            if (!Main.gameMenu)
            {
                base.Frame = Main.LocalPlayer.FargoSouls().WoodlandCharmMode;              
            }
            
        }

        public override Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
        {
            return new Rectangle(0, 36 * base.Frame, 26, 36);
        }
    }
}