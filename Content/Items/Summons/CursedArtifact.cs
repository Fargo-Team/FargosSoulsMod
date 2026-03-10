using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using static Terraria.ModLoader.ModContent;
using Terraria.Audio;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.WorldGeneration;
using Microsoft.Xna.Framework;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Assets.Textures;
using Terraria.DataStructures;
using FargowiltasSouls.Content.Tiles;

namespace FargowiltasSouls.Content.Items.Summons
{

    public class CursedArtifact : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", Name);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 14));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            Item.ResearchUnlockCount = 1;
        }

        public override bool IsLoadingEnabled(Mod mod) => CursedCoffin.Enabled;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Orange;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.noUseGraphic = false;

            Item.value = Item.sellPrice(0, 0, 50);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                //.AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 4)
                .AddIngredient(ItemID.ClayBlock, 15)
                .AddIngredient(ItemID.FossilOre, 8)
                .AddRecipeGroup("FargowiltasSouls:AnyGem", 4)
                .AddTile(TileID.DemonAltar)
                //.DisableDecraft()
                .Register();
        }

        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {

            return true;
        }
        public override bool ConsumeItem(Player player)
        {
            return player.altFunctionUse == 2;
        }

        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Point topCenter = Main.MouseWorld.ToTileCoordinates();
                CoffinArena.Place(topCenter);
                CoffinArena.PlaceOpening(topCenter);
                return true;
            }
            if (!NPC.AnyNPCs(NPCType<CursedCoffinInactive>())) 
            {
                Vector2 coffinArenaCenter = CoffinArena.FightCenter;
                SoundEngine.PlaySound(CursedCoffin.ShotSFX with { Pitch = -0.75f }, coffinArenaCenter);
                int n = NPC.NewNPC(player.GetSource_ItemUse(Item), (int)coffinArenaCenter.X, (int)coffinArenaCenter.Y, ModContent.NPCType<CursedCoffinInactive>());
                return true;
            }
            return false;
        }
    }
}
