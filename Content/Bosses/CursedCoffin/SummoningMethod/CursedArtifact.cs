using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.WorldGeneration;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod
{ 
    public class CursedArtifact : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.CursedArtifact.KEY;
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 16));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            Item.ResearchUnlockCount = 1;

            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<InstaCoffinChamber>();
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Orange;
            Item.consumable = false;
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

        public override bool CanUseItem(Player player)
        {

            return true;
        }

        public override bool? UseItem(Player player)
        {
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

    public class InstaCoffinChamber : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.CursedArtifact.KEY;
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 16));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            Item.ResearchUnlockCount = 1;

            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<CursedArtifact>();
        }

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

        public override bool CanUseItem(Player player)
        {

            return true;
        }
        public override bool ConsumeItem(Player player)
        {
            return true;
        }

        public override bool? UseItem(Player player)
        {
            Point topCenter = Main.MouseWorld.ToTileCoordinates();
            CoffinArena.Place(topCenter);
            CoffinArena.PlaceOpening(topCenter);
            return true;
        }
    }
}
