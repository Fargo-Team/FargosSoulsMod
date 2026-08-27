using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.WorldGeneration;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace FargowiltasSouls.Content.Items.Summons
{

    public class InstaCoffinChamber : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", "CursedArtifact");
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
