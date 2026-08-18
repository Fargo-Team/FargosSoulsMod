using Fargowiltas.Common.Systems;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    public class SquirrelCharm : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories", Name);

        public override void SetStaticDefaults()
        {
            //SoulsItemSets.HasPassiveInventoryEffects[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 1);
        }
        public override LocalizedText DisplayName => base.DisplayName;
        public override bool ConsumeItem(Player player) => false;
        public override bool CanRightClick()
        {
            return true;
        }
        public override void RightClick(Player player)
        {
            player.FargoSouls().SquirrelCharmMode += 1;
            player.FargoSouls().SquirrelCharmMode %= 3;
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            string line = Main.LocalPlayer.FargoSouls().SquirrelCharmMode switch { 0 => "Squirrel", 1 => "Owl", _ => "Bunny" };
            tooltips.Add(new TooltipLine(Mod, line, Language.GetTextValue($"Mods.FargowiltasSouls.Items.SquirrelCharm.{line}")));
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            switch (player.FargoSouls().SquirrelCharmMode)
            {
                case 0:
                    if (player.statLifeMax2 < 400)
                    {
                        int increase = Math.Min(40, 400 - player.statLifeMax2);
                        player.statLifeMax2 += increase;
                    }
                    break;
                case 1:
                    player.AddBuff(BuffID.Spelunker, 2);
                    player.AddBuff(BuffID.Shine, 2);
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
            base.Frame = Main.LocalPlayer.FargoSouls().SquirrelCharmMode;
        }

        public override Rectangle GetFrame(Texture2D texture, int frameCounterOverride = -1)
        {
            return texture.Frame(1, 1, 0, base.Frame);
        }
    }
}