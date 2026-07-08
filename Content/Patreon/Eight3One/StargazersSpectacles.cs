using System;
using System.Linq;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Eight3One
{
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

            if (player.IncrementCooldownTowards<StargazerEffect>(-1, 0))
            {
                player.GetDamage(DamageClass.Generic) += 0.1f;
                player.GetCritChance(DamageClass.Generic) += 5;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 15)
                .AddIngredient(ItemID.HallowedBar, 15)
                .AddIngredient(ItemID.SoulofMight, 5)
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
        public static int BaseDamage(Player player) => (int)(30 * player.ActualClassDamage(DamageClass.Magic));
        public override void ModifyHitNPCBoth(Player player, NPC target, ref NPC.HitModifiers modifiers, DamageClass damageClass)
        {
            int starCount = player.ownedProjectileCounts[ModContent.ProjectileType<OrbitingStar>()];
            if (starCount > 0)
                modifiers.CritDamage += 0.1f * starCount;
        }

        //for the sake of code simplicity, kills and respawns all old stars to update their rotation values
        //if healLife is -1, only respawns old stars instead
        //TODO: do this the non sociopathic way (the sociopathic way?)
        public static void StargazerSpawnStars(Player player, int healLife)
        {
            int oldStars = 0;
            int[] oldLife = new int[10];
            foreach (Projectile p in Main.projectile.Where(p => p != null && p.Alive() && p.type == ModContent.ProjectileType<OrbitingStar>() && p.owner == player.whoAmI))
            {
                oldLife[oldStars] = (int)p.ai[2];
                oldStars++;
                p.Kill();
            }
            int totalStars = healLife == -1 ? oldStars : Math.Min((healLife / 50) + 1 + oldStars, 10); //capped at 10
            for (int i = 0; i < totalStars; i++)
            {
                int starHealth = oldLife[i] > 0 ? healLife / 2 : oldLife[i];
                Projectile.NewProjectile(player.GetSource_Accessory(player.EffectItem<StargazerEffect>()), player.Center, Vector2.Zero, ModContent.ProjectileType<OrbitingStar>(), BaseDamage(player) * 2, 6, player.whoAmI, i, totalStars, starHealth);
            }
        }
    }
}
