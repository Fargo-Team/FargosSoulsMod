using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Eight3One
{
    [AutoloadEquip(EquipType.Face)]
    public class StargazersSpectacles : PatreonModItem
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 11));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(0, 10);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<StargazerEffect>(Item);

            if (player.ownedProjectileCounts[ModContent.ProjectileType<OrbitingStar>()] > 0)
            {
                player.GetDamage(DamageClass.Generic) += 0.1f;
                player.GetCritChance(DamageClass.Generic) += 5;
            }

            //using cooldown as the spin float between stars since it needs to be synced between all stars
            player.IncrementCooldownTowards<StargazerEffect>(0.04f, MathHelper.Pi);
            if (player.GetCooldown<StargazerEffect>() >= MathHelper.Pi)
            {
                player.SetCooldown<StargazerEffect>(-MathHelper.Pi);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 15)
                .AddIngredient(ItemID.HallowedBar, 15)
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddIngredient(ItemID.Lens, 2)
                .AddIngredient(ItemID.Ruby)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

    public class StargazerEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public static int BaseDamage(Player player) => (int)(60 * player.ActualClassDamage(DamageClass.Magic));
        public override void ModifyHitNPCBoth(Player player, NPC target, ref NPC.HitModifiers modifiers, DamageClass damageClass)
        {
            int starCount = player.ownedProjectileCounts[ModContent.ProjectileType<OrbitingStar>()];
            if (starCount > 0)
                modifiers.CritDamage += 0.1f * starCount;
        }

        public static void StargazerSpawnStars(Player player, int healLife)
        {
            int starCap = 8;
            int totalStars = Math.Min(Math.Max(healLife / 50, 1), starCap);
            int currentStars = 0;
            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == ModContent.ProjectileType<OrbitingStar>() && p.owner == player.whoAmI))
            {
                currentStars++;
                p.ai[1] = 60;
            }
            if (currentStars + totalStars > starCap)
                totalStars = Math.Max(starCap - currentStars, 0);

            for (int i = 0; i < totalStars; i++)
            {
                Projectile.NewProjectile(player.GetSource_Accessory(player.EffectItem<StargazerEffect>()), player.Center, Vector2.Zero, ModContent.ProjectileType<OrbitingStar>(), BaseDamage(player), 12, player.whoAmI, ai1: 60, ai2: healLife * 2);
            }
        }
    }
}
