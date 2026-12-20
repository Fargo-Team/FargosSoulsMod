using FargowiltasSouls.Content.Bosses.BanishedBaron;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class MechLure : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Summons.MechLure.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.rare = ItemRarityID.Orange;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.noUseGraphic = true;
            Item.shoot = ProjectileType<MechLureProjectile>();
            Item.shootSpeed = 10f;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(0, 2);
        }

        public override void AddRecipes()
        {
            CreateRecipe() //change
                .AddRecipeGroup("FargowiltasSouls:AnyMythrilBar", 4)
                .AddIngredient(ItemID.EnchantedNightcrawler, 3)
                .AddIngredient(ItemID.SoulofFlight, 5)
                .AddIngredient(ItemID.ArmoredCavefish, 1)
                .AddTile(TileID.MythrilAnvil)
                .DisableDecraft()
                .Register();
        }

        public override bool CanUseItem(Player Player)
        {
            if (Player.ZoneBeach && Player.wet)
                return !NPC.AnyNPCs(NPCType<BanishedBaron>()) && Player.ownedProjectileCounts[Item.shoot] <= 0; //not (x or y)
            return false;
        }

        public override bool? UseItem(Player player)
        {
            return true;
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            string text = Language.GetTextValue("Mods.FargowiltasSouls.Items.MechLure.TooltipTravelingMerchant");
            int id = TownNPCProfiles.GetHeadIndexSafe(ContentSamples.NpcsByNetId[NPCID.TravellingMerchant]);
            tooltips.Add(new TooltipLine(Mod, "TooltipTravelingMerchant",
                $"[h:{id}] [c/AAAAAA:{text}]"));
        }
    }
}
