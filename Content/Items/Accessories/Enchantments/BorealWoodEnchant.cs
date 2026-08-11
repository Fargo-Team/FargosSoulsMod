using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class BorealWoodEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(139, 116, 100);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<BorealEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BorealWoodHelmet)
                .AddIngredient(ItemID.BorealWoodBreastplate)
                .AddIngredient(ItemID.BorealWoodGreaves)
                .AddIngredient(ItemID.Shiverthorn)
                .AddRecipeGroup("FargowiltasSouls:PlumOrCherry")
                .AddIngredient(ItemID.Snowball, 300)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            Player player = Main.LocalPlayer;
            scaling = BorealEffect.BaseDamage(player, player.HeldItem.damage + player.FindAmmo([player.HeldItem.useAmmo]).damage);
            if (scaling < 0) scaling = 0;
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            return 50;
        }
    }
    public class BorealEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TimberHeader>();
        public override int ToggleItemType => ModContent.ItemType<BorealWoodEnchant>();
        public override bool ExtraAttackEffect => true;
        public static int BaseDamage(Player player, int baseDamage)
        {
            float snowballDamage = baseDamage / 2;
            if (player.HeldItem != null && player.HeldItem.IsWeaponWithDamageClass())
            {
                snowballDamage = FargoSoulsUtil.HighestDamageTypeScaling(player, (int)snowballDamage) / player.ActualClassDamage(player.HeldItem.DamageType);
                float softcap = player.ForceEffect<BorealEffect>() ? 60f : 12f;
                if (snowballDamage > softcap) // diminishing returns
                    snowballDamage = (float)Math.Round(((2f * softcap) + snowballDamage) / 3f); // (https://www.desmos.com/calculator/vyaqqoegxq)
            }
            return (int)snowballDamage;
        }
        public override void TryAdditionalAttacks(Player player, int damage, DamageClass damageType)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.GetCooldown<BorealEffect>() <= 0 && modPlayer.BorealVolleyTimer <= 0 && HasEffectEnchant(player))
            {
                //this is used purely to count distinct "item uses", effect should only activate every 4 item uses
                //for channeled weapons itll use their assigned use time that normally doesnt do anything
                player.SetCooldown<BorealEffect>((int)Math.Round(player.HeldItem.useTime + player.HeldItem.reuseDelay / player.FargoSouls().AttackSpeed));
                modPlayer.BorealCounter++;

                if (modPlayer.BorealCounter >= 4 && player.whoAmI == Main.myPlayer)
                {
                    modPlayer.BorealCounter = 0;
                    modPlayer.BorealVolleyTimer = Math.Max((int)player.GetCooldown<BorealEffect>(), player.HeldItem.channel ? 20 : 12) * (int)(player.ForceEffect<BorealEffect>() ? 3f : 2f) / 2;

                    //bandaid for flails grabbing internal base damage and sucking ass
                    damage *= (int)ItemID.Sets.ToolTipDamageMultiplier[player.HeldItem.type];
                    modPlayer.BorealDamage = damage; //storing damage since grabbing from held item is weird for some things
                }
            }
        }
        public override void PostUpdateMiscEffects(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool wiz = player.ForceEffect<BorealEffect>();
            player.IncrementCooldownTowards<BorealEffect>(-1, 0);
            if (modPlayer.BorealVolleyTimer > 0)
            {
                if (modPlayer.BorealDelay == 0)
                    modPlayer.BorealDelay = modPlayer.BorealVolleyTimer / (wiz ? 6 : 3);

                if (modPlayer.BorealVolleyTimer % modPlayer.BorealDelay == 0 && player.whoAmI == Main.myPlayer)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f, MaxInstances = 1 }, player.Center);
                    Vector2 vel = (Vector2.Normalize(Main.MouseWorld - player.Center) * 12f).RotatedByRandom(MathHelper.Pi / 20);
                    Projectile.NewProjectile(player.GetSource_EffectItem<BorealEffect>(), player.Center, vel, ModContent.ProjectileType<BorealSnowball>(), BaseDamage(player, modPlayer.BorealDamage), 1f, Main.myPlayer, -10);
                }
            }
            else modPlayer.BorealDelay = 0;
        }
    }
}
