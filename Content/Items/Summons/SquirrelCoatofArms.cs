using FargowiltasSouls.Assets.Sounds;
 
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class SquirrelCoatofArms : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Summons.SquirrelCoatofArms.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
            Item.useAnimation = 30;
            Item.UseSound = FargosSoundRegistry.TrojanSummon;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool? UseItem(Player player)
        {
            FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<TrojanSquirrel>());
            return true;
        }

        public override bool CanUseItem(Player player)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<TrojanSquirrel>()))
                return false;

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Planks>(10)
                .AddRecipeGroup("FargowiltasSouls:AnySquirrel")
                .AddTile(TileID.WorkBenches)
                .DisableDecraft()
                .Register();
        }
    }
}