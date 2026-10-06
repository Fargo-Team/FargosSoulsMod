 
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Bosses.Champions.Earth;
using FargowiltasSouls.Content.Bosses.Champions.Life;
using FargowiltasSouls.Content.Bosses.Champions.Nature;
using FargowiltasSouls.Content.Bosses.Champions.Shadow;
using FargowiltasSouls.Content.Bosses.Champions.Spirit;
using FargowiltasSouls.Content.Bosses.Champions.Terra;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using FargowiltasSouls.Content.Bosses.Champions.Will;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class SigilOfChampions : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Summons.SigilOfChampions.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.maxStack = 1;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.value = Item.buyPrice(1);
        }

        public override bool CanUseItem(Player player)
        {
            List<int> bosses = new([
                ModContent.NPCType<CosmosChampion>(),
                ModContent.NPCType<EarthChampion>(),
                ModContent.NPCType<LifeChampion>(),
                ModContent.NPCType<NatureChampion>(),
                ModContent.NPCType<ShadowChampion>(),
                ModContent.NPCType<SpiritChampion>(),
                ModContent.NPCType<TerraChampion>(),
                ModContent.NPCType<TimberChampion>(),
                ModContent.NPCType<WillChampion>()
            ]);

            for (int i = 0; i < Main.maxNPCs; i++) //no using during another champ fight
            {
                if (Main.npc[i].active && i == EModeGlobalNPC.championBoss && bosses.Contains(Main.npc[i].type))
                    return false;
            }
            return true;
        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        private void PrintChampMessage(string key)
        {
            //using the raw name SigilOfChampions here because ChampionySigil runs this code too, can't use "Name"
            Main.NewText(Language.GetTextValue($"Mods.{Mod.Name}.Items.SigilOfChampions.Message.{key}"), new Color(175, 75, 255));
        }

        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed)
                SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (player.ZoneUndergroundDesert)
            {
                if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                    PrintChampMessage("Spirit");
                else
                    FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<SpiritChampion>());
            }
            else if (player.ZoneUnderworldHeight)
            {
                if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                    PrintChampMessage("Earth");
                else
                    FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<EarthChampion>());
            }
            else if (player.Center.Y >= Main.worldSurface * 16) //is underground
            {
                if (player.ZoneSnow)
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Nature");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<NatureChampion>());
                }
                else
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Terra");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<TerraChampion>());
                }
            }
            else //above ground
            {
                if (player.ZoneSkyHeight)
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Cosmos");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<CosmosChampion>());
                }
                else if (player.ZoneBeach)
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Will");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<WillChampion>());
                }
                else if (player.ZoneHallow && Main.dayTime)
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Life");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<LifeChampion>());
                }
                else if ((player.ZoneCorrupt || player.ZoneCrimson) && !Main.dayTime) //night
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Shadow");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<ShadowChampion>());
                }
                else if (!player.ZoneHallow && !player.ZoneCorrupt && !player.ZoneCrimson
                    && !player.ZoneDesert && !player.ZoneSnow && !player.ZoneJungle && Main.dayTime) //purity day
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Timber");
                    else
                        FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<TimberChampion>());
                }
                else //nothing to summon
                {
                    if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                        PrintChampMessage("Nothing");
                }
            }

            return true;
        }

        public override void SafeModifyTooltips(List<TooltipLine> list)
        {
            foreach (TooltipLine line2 in list)
            {
                if (line2.Mod == "Terraria" && line2.Name == "ItemName")
                {
                    line2.OverrideColor = Main.DiscoColor;
                }
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.Acorn, 5)
            .AddRecipeGroup("IronBar", 5)
            .AddIngredient(ItemID.HellstoneBar, 5)
            .AddIngredient(ItemID.FrostCore, 2)
            .AddIngredient(ItemID.SoulofLight, 5)
            .AddIngredient(ItemID.SoulofNight, 5)
            .AddIngredient(ItemID.AncientBattleArmorMaterial, 2)
            .AddIngredient(ItemID.Coral, 5)
            .AddIngredient(ItemID.LunarBar, 5)
            .DisableDecraft()
            .AddTile(TileID.LunarCraftingStation)

            .Register();
        }
    }
}