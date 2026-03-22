using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class EgyptianFlail : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<EgyptianFlailProjectile>(), 10, 2, 4, 40);
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 2);
        }

        public static int maxCooldown = 60 * 4;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (Main.myPlayer == player.whoAmI) 
            {
                for (float i = -10f; i <= 10f; i += 10f)
                {
                    Projectile.NewProjectile(source, player.Center, velocity, ModContent.ProjectileType<EgyptianFlailProjectile>(), damage, knockback, player.whoAmI, i, modPlayer.EgyptianFlailCD);
                }
            }
            return false;
        }

        public override void HoldItem(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.EgyptianFlailCD <= 0 && player.HandPosition != null)
            {
                Dust d = Dust.NewDustPerfect(player.HandPosition.Value - player.velocity, DustID.Shadowflame, Scale: 1.5f);
                d.velocity *= 0f;
                d.noGravity = true;
                d.fadeIn = 1;
                d.velocity += player.velocity;

                if (Main.rand.NextBool(2))
                {
                    d.position += Utils.RandomVector2(Main.rand, -4f, 4f);
                    d.scale += Main.rand.NextFloat();
                }
                else if (Main.rand.NextBool(2))
                    d.velocity = Main.rand.NextVector2Circular(3, 3);
            }
        }

        public override bool MeleePrefix()
        {
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }
}
