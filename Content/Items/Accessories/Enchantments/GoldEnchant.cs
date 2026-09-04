using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class GoldEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(231, 178, 28);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 150000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<GoldEffect>(Item);
            player.AddEffect<GoldExplosionEffect>(Item);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldHelmet)
                .AddIngredient(ItemID.GoldChainmail)
                .AddIngredient(ItemID.GoldGreaves)
                .AddIngredient(ItemID.RubyStaff)
                .AddIngredient(ItemID.GoldenDelight)
                .AddIngredient(ItemID.HoneyBucket)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return GoldExplosionEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class GoldEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<WillHeader>();
        public override int ToggleItemType => ModContent.ItemType<GoldEnchant>();

        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            target.AddBuff(BuffID.Midas, 120, true);
        }
        public static int GrabRangeBonus(Player player)
        {
            int rangeBonus = 160;
            if (player.ForceEffect<GoldEffect>())
                rangeBonus = 320;
            if (player.FargoSouls().TerrariaSoul)
                rangeBonus = 640;
            return rangeBonus;
        }
    }
    public class GoldExplosionEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<WillHeader>();
        public override int ToggleItemType => ModContent.ItemType<GoldEnchant>();
        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<GoldExplosionEffect>(-1, 0);
        }
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, player.FargoSouls().ForceEffect<GoldEnchant>() ? 200 : 45);

        public static void Proc(NPC npc, Player player)
        {
            if (player.GetCooldown<GoldExplosionEffect>() > 0)
                return;
            //if (!Main.rand.NextBool(4))
                //return;
            if (npc.value <= 0)
                return;
            var position = npc.Center;

            SoundEngine.PlaySound(SoundID.Coins with { Pitch = -0.5f}, position);
            int coinCount = 10;
            if (npc.value >= 100)
                coinCount += 2;
            if (npc.value >= 100 * 100)
                coinCount += 2;
            if (npc.value >= 100 * 100 * 100)
                coinCount += 2;

            int range = 8;
            float rngrot = Main.rand.NextFloat(0, MathHelper.TwoPi);
            float arc = MathHelper.TwoPi / coinCount;
            int var = player.ForceEffect<GoldExplosionEffect>() ? 1 : 0;
            for (int i = 0; i < coinCount; i++)
            {
                int variant = var;
                if (i % 3 == 0)
                    variant++;

                Vector2 vel = Vector2.UnitX.RotatedBy((arc * i) + Main.rand.NextFloat(-0.4f, 0.4f)).RotatedBy(rngrot) * (range + Main.rand.NextFloat(-0.5f, 0.5f));
                vel.Y -= 5;
                vel *= Main.rand.NextFloat(0.8f, 1.2f);
                Projectile.NewProjectile(player.GetSource_EffectItem<GoldExplosionEffect>(), position, vel, ModContent.ProjectileType<CoinProjectile>(), BaseDamage(player), 5f, ai0: variant);
            }

            player.SetCooldown<GoldExplosionEffect>(60);
        }
    }
}
