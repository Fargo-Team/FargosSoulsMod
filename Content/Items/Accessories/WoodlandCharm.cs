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

                    // ahhhh ugly ass vanilla code yes :D
                    if (player.miscCounter % 10 == 0)
                    {
                        int tileRange = 20;
                        int num798 = (int)player.Center.X / 16;
                        int num799 = (int)player.Center.Y / 16;
                        for (int num800 = num798 - tileRange; num800 <= num798 + tileRange; num800++)
                        {
                            for (int num801 = num799 - tileRange; num801 <= num799 + tileRange; num801++)
                            {
                                if (Main.rand.NextBool(4) && new Vector2(num798 - num800, num799 - num801).Length() < (float)tileRange && num800 > 0 && num800 < Main.maxTilesX - 1 && num801 > 0 && num801 < Main.maxTilesY - 1 && Main.tile[num800, num801] != null && Main.tile[num800, num801].HasTile && Main.IsTileSpelunkable(num800, num801))
                                {
                                    int num802 = Dust.NewDust(new Vector2(num800 * 16, num801 * 16), 16, 16, DustID.TreasureSparkle, 0f, 0f, 150, default, 0.3f);
                                    Main.dust[num802].fadeIn = 0.75f;
                                    Dust dust2 = Main.dust[num802];
                                    dust2.velocity *= 0.1f;
                                    Main.dust[num802].noLight = true;
                                }
                            }
                        }
                    }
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