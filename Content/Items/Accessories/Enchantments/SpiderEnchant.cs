using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Linq;
using Terraria;
using Terraria.Audio;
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
        public override bool ExtraAttackEffect => true;

        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<SpiderEffect>(-1, 0);
        }

        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            int spiderling = ModContent.ProjectileType<SpiderEnchantSpiderling>();
            bool summonCrit = damageClass.CountsAsClass(DamageClass.Summon) && (hitInfo.Crit || (!player.CanSummonsCrit() && Main.rand.Next(100) < player.GetTotalCritChance(DamageClass.Summon)));
            bool otherCrit = !damageClass.CountsAsClass(DamageClass.Summon) && hitInfo.Crit && Main.rand.NextBool(5);
            if (player.HasEffectEnchant<SpiderEffect>() && (summonCrit || otherCrit)
                && (projectile == null || projectile.type != spiderling) && FargoSoulsUtil.HostCheck && player.GetCooldown<SpiderEffect>() <= 0)
            {
                if (Main.projectile.Where(p => p.TypeAlive(spiderling) && p.owner == player.whoAmI).Count() >= 10)
                    return;

                player.SetCooldown<SpiderEffect>(3);
                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(target.Hitbox);
                SoundEngine.PlaySound(SoundID.NPCHit29 with { Pitch = 0.1f }, spawnPos);

                Vector2 vel = new(Main.rand.Next(-7, 7), -Main.rand.NextFloat(6, 12));
                Projectile.NewProjectile(player.GetSource_EffectItem<SpiderEffect>(), spawnPos, vel, spiderling, SpiderEnchantSpiderling.SpiderDamage(player), 0.5f, Main.myPlayer, ai2: target.whoAmI);

                if (!hitInfo.Crit)
                {
                    hitInfo.HideCombatText = true;
                    CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), Color.RosyBrown, $"{hitInfo.Damage}", true);
                }
            }
        }
    }
}
