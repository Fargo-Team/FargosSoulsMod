using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class FleshHand : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", Name);

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(0, 4);
            Item.rare = ItemRarityID.LightRed;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FleshHandHeld>();
            Item.shootSpeed = 20f;
            Item.noUseGraphic = true;

            Item.channel = true;
        }

        public override void HoldItem(Player player)
        {
            if (player.HandPosition != null && player.ownedProjectileCounts[Item.shoot] < 1)
            {
                Dust d = Dust.NewDustPerfect(player.HandPosition.Value - player.velocity, DustID.Blood, Scale: 1.7f);
                d.position += new Vector2(2 * player.direction, -2);
                d.velocity *= 0.4f;
                d.fadeIn = 1;
                d.velocity += player.velocity;

                if (Main.rand.NextBool(4))
                    d.scale = 1.2f;
                else d.noGravity = true;

                if (Main.rand.NextBool(60))
                {
                    Dust.NewDustPerfect(player.HandPosition.Value - player.velocity, DustID.Scarecrow, Scale: 1f);
                }
            }
        }
    }
}