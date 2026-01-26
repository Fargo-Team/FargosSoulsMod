using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AncientShadowEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(94, 85, 220);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Pink;
            Item.value = 100000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<AncientShadowBolt>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

                .AddIngredient(ItemID.AncientShadowHelmet)
                .AddIngredient(ItemID.AncientShadowScalemail)
                .AddIngredient(ItemID.AncientShadowGreaves)
                .AddIngredient(ItemID.WarAxeoftheNight)
                .AddIngredient(ItemID.TentacleSpike)
                .AddIngredient(ItemID.PurpleClubberfish)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Magic;
            tooltipColor = null;
            scaling = null;
            return (int)(AncientShadowBolt.BaseDamage(Main.LocalPlayer));
        }
    }
    public class AncientShadowBolt : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<AncientShadowEnchant>();
        public override bool ExtraAttackEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.AncientShadowCounter < 0)
            {
                float increment = 1f / 8;
                modPlayer.AncientShadowCounter += increment;
                if (-modPlayer.AncientShadowCounter % 1 < increment)
                {
                    float mult = 1f;
                    int damage = BaseDamage(player);
                    damage = (int)(damage * mult);

                    int side = (int)(-modPlayer.AncientShadowCounter % 2);
                    if (side == 0)
                        side = -1;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 aim = (modPlayer.AncientShadowTarget != null && modPlayer.AncientShadowTarget.Alive() && modPlayer.AncientShadowTarget.Hostile()) ? modPlayer.AncientShadowTarget.Center : Main.MouseWorld;
                        Projectile.NewProjectile(player.GetSource_EffectItem<AncientShadowBolt>(), player.Center, player.DirectionTo(aim) * 20, ModContent.ProjectileType<ShadowBolt>(),
                            damage, 0, player.whoAmI, ai1: side);

                        SoundEngine.PlaySound(SoundID.Item103, player.Center);
                    }
                }

                if (modPlayer.AncientShadowCounter >= 0)
                {
                    modPlayer.AncientShadowCounter = 0;
                }
            }
        }
        public override void PostUpdateMiscEffects(Player player)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.AncientShadowCounter >= 0)
                player.IncrementCooldownTowards<AncientShadowBolt>(-1, 0);

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("AncientShadowEnchantCooldown", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "AncientShadowEnchant").Value, new(94, 85, 220),
                    () => Main.LocalPlayer.GetCooldown<AncientShadowBolt>() / (60f * 10), true, activeFunction: player.HasEffect<AncientShadowBolt>);
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (hitInfo.Crit && hitInfo.Damage >= 3 && modPlayer.AncientShadowCounter >= 0)
            {
                // stack effect
                if (modPlayer.AncientShadowCounter >= 4)
                    modPlayer.AncientShadowCounter++;
                else modPlayer.AncientShadowCounter = 4;

                AshadowProc(player, target);
            }
        }
        public static int BaseDamage(Player player) => (int)((player.ForceEffect<AncientShadowBolt>() ? 105 : 20) * player.ActualClassDamage(DamageClass.Magic));
        public static void AshadowProc(Player player, NPC target)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.GetCooldown<AncientShadowBolt>() <= 0)
            {
                static float DamageFormula(float x) => x / MathF.Sqrt(x * x + 1); // decaying linear scaling
                float mult = 3f + 20f * DamageFormula(modPlayer.AncientShadowCounter / 120f);
                if (mult < 4)
                    return;

                modPlayer.AncientShadowTarget = target;
                modPlayer.AncientShadowCounter = -mult;
                player.SetCooldown<AncientShadowBolt>(600);
            }
        }
    }
}
