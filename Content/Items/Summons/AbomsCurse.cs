using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class AbomsCurse : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", Name);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 10));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.ItemNoGravity[Item.type] = true;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;

            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 48;
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.maxStack = Item.CommonMaxStack;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = FargosSoundRegistry.AbomSpawnSound;
            Item.consumable = true;
            Item.value = Item.buyPrice(gold: 8);
        }

        public override bool CanUseItem(Player player)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<AbomBoss>()))
                return false;

            return player.Center.Y / 16 < Main.worldSurface;
        }

        public override bool? UseItem(Player player)
        {
            FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<AbomBoss>());
            return true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.GoblinBattleStandard)
            .AddIngredient(ItemID.PirateMap)
            .AddIngredient(ItemID.PumpkinMoonMedallion)
            .AddIngredient(ItemID.NaughtyPresent)
            .AddIngredient(ItemID.SnowGlobe)
            .AddIngredient(ItemID.DD2ElderCrystal)
            .AddIngredient(ItemID.LunarBar, 5)
            .DisableDecraft()
            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}