using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class GoldEnchant : BaseEnchant
    {
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<GoldKeyEffect>()];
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
        private void ResetGold(Player player)
        {
            player.FargoSouls().GoldQuickswap = true;
            player.AddBuff(ModContent.BuffType<GoldenStasisCDBuff>(), 10 * 60);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<GoldEffect>(Item);
            player.AddEffect<GoldKeyEffect>(Item);
            if (!player.FargoSouls().GoldQuickswap)
            {
                if (player.HasBuff<GoldenStasisCDBuff>() && (player.buffTime[player.FindBuffIndex(ModContent.BuffType<GoldenStasisCDBuff>())] < 10 * 60))
                {
                    ResetGold(player);
                }
                else
                {
                    ResetGold(player);
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldHelmet)
                .AddIngredient(ItemID.GoldChainmail)
                .AddIngredient(ItemID.GoldGreaves)
                .AddIngredient(ItemID.RubyStaff)
                .AddIngredient(ItemID.GoldenDelight)
                .AddIngredient(ItemID.GoldWatch)

                .AddTile<EnchantedTreeSheet>()
                .Register();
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
    }
    public class GoldKeyEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<GoldEnchant>();
        public override bool ActiveSkill => true;
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            player.FargoSouls().GoldKey(stunned);
        }

        public override void PostUpdateEquips(Player player)
        {
            if (player.GetCooldown<GoldKeyEffect>() > 10 || player.FargoSouls().GoldShell)
                GoldShellUpdate(player);
        }

        public static void GoldShellUpdate(Player player)
        {
            player.controlJump = false;
            player.controlDown = false;
            player.controlLeft = false;
            player.controlRight = false;
            player.controlUp = false;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.controlThrow = false;
            player.controlMount = false;
            player.gravDir = 1;
            player.pulley = false;
            if (player.grapCount > 0)
                player.RemoveAllGrapplingHooks();

            if (player.mount.Active)
                player.mount.Dismount(player);

            player.maxFallSpeed *= 1.5f;
            player.slowFall = false;
            player.SetCooldown<PlatformFallthroughEffect>(8);
            player.aggro -= 800;

            Lighting.AddLight(player.Center + player.velocity, TorchID.Yellow);

            if (player.GetCooldown<GoldKeyEffect>() > 30)
                player.velocity.X *= 0.9f;
        }
    }
}
