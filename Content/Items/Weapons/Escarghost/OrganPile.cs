using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Escarghost
{
    public class OrganPile : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Escarghost.OrganPile.KEY;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            ItemID.Sets.StaffMinionSlotsRequired[Item.type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.DamageType = DamageClass.Summon;
            Item.width = 20;
            Item.height = 20;
            Item.mana = 10;
            Item.knockBack = 2f;
            Item.noMelee = true;

            Item.UseSound = SoundID.NPCHit9;
            Item.useAnimation = 36;
            Item.useTime = 36;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Green;

            Item.shoot = ModContent.ProjectileType<OrganPileHeart>();
            Item.buffType = ModContent.BuffType<OrganPileBuff>();
        }

        public static int[] OrganTypes =
        [
            ModContent.ProjectileType<OrganPileHeart>(),
            ModContent.ProjectileType<OrganPileBrain>(),
            ModContent.ProjectileType<OrganPileStomach>()
        ];

        // Find next organ to spawn
        private static int GetNextOrganType(Player player)
        {
            if (player.slotsMinions < player.maxMinions)
            {
                int count = 0;
                for (int i = 0; i < 30; i++) //practical limit of 90 that nobody will reach
                {
                    foreach (int organType in OrganTypes)
                    {
                        if (player.ownedProjectileCounts[organType] == count)
                        {
                            return organType;
                        }
                        else if (organType == ModContent.ProjectileType<OrganPileStomach>())
                            count++;
                    }
                }
            }
            return -1;
        }

        public override bool CanShoot(Player player) => GetNextOrganType(player) != -1 && base.CanShoot(player);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            int organType = GetNextOrganType(player);
            if (organType != -1)
            {
                player.SpawnMinionOnCursor(source, player.whoAmI, organType, Item.damage, 0f, default, -3 * Vector2.UnitY);
            }

            return false;
        }
    }
}
