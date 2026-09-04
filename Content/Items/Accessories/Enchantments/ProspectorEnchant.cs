using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class ProspectorEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(95, 117, 151);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 20000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            float speed = modPlayer.ForceEffect<ProspectorEnchant>() ? 1f : .6f;
            AddEffects(player, speed, Item);
        }

        public static void AddEffects(Player player, float pickSpeed, Item item)
        {
            player.pickSpeed -= pickSpeed;
            Item? heldItem = player.HeldItem;
            if (heldItem != null && (ItemID.Sets.IsDrill[heldItem.type] || ItemID.Sets.IsChainsaw[heldItem.type] || heldItem.type == ItemID.ChlorophyteJackhammer))
            {
                player.FargoSouls().AttackSpeed += pickSpeed;
            }
            player.nightVision = true;

            player.AddEffect<MiningSpelunk>(item);
            player.AddEffect<MiningHunt>(item);
            player.AddEffect<MiningDanger>(item);
            player.AddEffect<MiningShine>(item);
            player.AddEffect<MiningArea>(item);

            player.FargoSouls().MiningImmunity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MinerEnchant>())
                .AddRecipeGroup("FargowiltasSouls:AnyMythrilBar", 30)
                .AddRecipeGroup("FargowiltasSouls:AnyRubblemaker")
                .AddIngredient(ItemID.DeadMansSweater) //preparation for it becoming an armor piece OHGOD
                .AddTile<EnchantedTreeSheet>()
                .Register();
        }

        public override void Load()
        {
            base.Load();
            On_Player.ItemCheck_UseMiningTools_ActuallyUseMiningTool += ItemCheck_UseMiningTools_ActuallyUseMiningTool_Detour;
        }
        private void ItemCheck_UseMiningTools_ActuallyUseMiningTool_Detour(On_Player.orig_ItemCheck_UseMiningTools_ActuallyUseMiningTool orig, Player self, Item sItem, out bool canHitWalls, int x, int y)
        {
            orig(self, sItem, out canHitWalls, x, y);

            if (self.HasEffect<MiningArea>() && sItem.pick > 0)
            {
                UseShovel(self, sItem, x, y);
            }
        }
        private void UseShovel(Player user, Item item, int sX, int sY)
        {
            for (int i = sX - 1; i <= sX + 1; i++)
            {
                for (int j = sY - 1; j <= sY + 1; j++)
                {
                    DamageTileWithShovel(user, item, i, j);
                }
            }

            //itemTime = (int)((float)item.useTime * pickSpeed);
        }
        private static void DamageTileWithShovel(Player user, Item item, int x, int y)
        {
            Tile tileSafely = Framing.GetTileSafely(x, y);
            if (TileID.Sets.CanBeDugByShovel[tileSafely.TileType] || TileID.Sets.Stone[tileSafely.TileType])
            {
                int pickPower = 30;
                if (tileSafely.HasTile && (TileID.Sets.Conversion.Grass[tileSafely.TileType] || TileID.Sets.Conversion.JungleGrass[tileSafely.TileType] || tileSafely.TileType == TileID.MushroomGrass || tileSafely.TileType == TileID.AshGrass))
                    user.PickTile(x, y, 100);

                user.PickTile(x, y, pickPower);
            }
        }
    }
    public class MiningArea : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<WorldShaperHeader>();
        public override int ToggleItemType => ModContent.ItemType<ProspectorEnchant>();
        public override void PostUpdateEquips(Player player)
        {
            
        }
    }
}
