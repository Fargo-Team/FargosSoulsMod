using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class SisypheanFist : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);
        private int delay = 0;
        private bool LastMouse = false;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.width = 20;
            Item.height = 20;
            Item.useTime = 30;
            Item.useAnimation = 20;
            Item.channel = true;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ModContent.ProjectileType<SandstoneBoulder>();
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.value = Item.sellPrice(0, 2);
        }

        public override void HoldItem(Player player)
        {
            if (LastMouse && !Main.mouseLeft && delay == 0)
            {
                delay = (int)MathF.Ceiling(85f / player.FargoSouls().CachedAttackSpeed);
            }
            if (delay > 0)
            {
                delay--;
            }
            LastMouse = Main.mouseLeft;
            base.HoldItem(player);
        }

        public override bool CanUseItem(Player player)
        {
            // Stupid grounded checks
            bool grounded = player.velocity.Y == 0 && !player.mount.Active && player.gravDir > 0 && player.grapCount == 0;

            Tile tile = Framing.GetTileSafely(player.Bottom);
            Tile tile2 = Framing.GetTileSafely(player.BottomLeft);
            Tile tile3 = Framing.GetTileSafely(player.BottomRight);
            bool notPlatforms = !isPlatform(tile.TileType) && !isPlatform(tile2.TileType) && !isPlatform(tile3.TileType);

            return grounded && notPlatforms && delay <= 0 && base.CanUseItem(player);

            static bool isPlatform(int tileType)
            {
                return tileType == TileID.Platforms || tileType == TileID.PlanterBox;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }
}
