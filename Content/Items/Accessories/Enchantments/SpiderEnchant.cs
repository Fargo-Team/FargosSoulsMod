using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class SpiderEnchant : BaseEnchant
    {
        public override Color nameColor => new(109, 78, 69);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Pink;
            Item.value = 150000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<SpiderEffect>(Item);
            player.GetCritChance(DamageClass.Generic) += 8;
            if (player.FargoSouls().ForceEffect<SpiderEnchant>())
                player.GetCritChance(DamageClass.Generic) += 7;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.SpiderMask)
            .AddIngredient(ItemID.SpiderBreastplate)
            .AddIngredient(ItemID.SpiderGreaves)
            .AddIngredient(ItemID.QueenSpiderStaff)
            .AddIngredient(ItemID.SpiderStaff)
            .AddIngredient(ItemID.WebSlinger)

                .AddTile<EnchantedTreeSheet>()
            .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Summon;
            tooltipColor = null;
            scaling = null;
            return SpiderEnchantSpiderling.SpiderDamage(Main.LocalPlayer);
        }
    }

    public class SpiderEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<LifeHeader>();
        public override int ToggleItemType => ModContent.ItemType<SpiderEnchant>();
        //public override bool MinionEffect => true;

        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<SpiderEffect>(-1, 0);
        }

        public override void ModifyHitNPCBoth(Player player, NPC target, ref NPC.HitModifiers modifiers, DamageClass damageClass)
        {
            if (player.HasEffectEnchant<SpiderEffect>() && damageClass.CountsAsClass(DamageClass.Summon))
            {
                // summon spiderlings
                if (player.whoAmI == Main.myPlayer && player.GetCooldown<SpiderEffect>() <= 0)
                {
                    player.SetCooldown<SpiderEffect>(30);
                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(player.Hitbox);
                    Vector2 vel = spawnPos.DirectionTo(target.Center) * 5f;
                    Projectile.NewProjectile(player.GetSource_EffectItem<SpiderEffect>(), spawnPos, vel, ModContent.ProjectileType<SpiderEnchantSpiderling>(), SpiderEnchantSpiderling.SpiderDamage(player), 0.5f, Main.myPlayer, ai2: target.whoAmI);
                }
            }
        }
    }
}
