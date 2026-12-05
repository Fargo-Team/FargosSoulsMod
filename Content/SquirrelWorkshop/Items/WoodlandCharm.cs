using Fargowiltas.Common.Systems;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Items
{
    [LegacyName("SquirrelCharm")]
    public class WoodlandCharm : SoulsItem
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.WoodlandCharm.KEY;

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
            player.FargoSouls().WoodlandCharmEquipped = true;
            switch (player.FargoSouls().WoodlandCharmMode)
            {
                case 0:
                    if (player.statLifeMax2 < 400)
                    {
                        int increase = Math.Min(60, 400 - player.statLifeMax2);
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
                    if (player.velocity.Y == 0) //jump height reduction in 
                    {
                        player.runAcceleration *= 2f;
                        player.runSlowdown *= 2f;
                    }
                    else
                    {
                        player.runAcceleration *= 1.3f;
                        player.runSlowdown *= 1.3f;
                    }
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

    public class WoodlandCharmPlayer : ModPlayer
    {
        public override bool HoverSlot(Item[] inventory, int context, int slot)
        {
            if (Main.mouseRight && Main.mouseRightRelease
                && inventory[slot].type == ModContent.ItemType<WoodlandCharm>()
                && (context == ItemSlot.Context.EquipAccessory
                 || context == ItemSlot.Context.ModdedAccessorySlot))
            {
                Player.FargoSouls().WoodlandCharmMode += 1;
                Player.FargoSouls().WoodlandCharmMode %= 3;
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
            return false;
        }
    }
}