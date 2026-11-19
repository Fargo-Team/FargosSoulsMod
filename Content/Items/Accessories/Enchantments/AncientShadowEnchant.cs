using System.Collections.Generic;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AncientShadowEnchant : BaseEnchant
    {
        public override List<AccessoryEffect> ActiveSkillTooltips => [AccessoryEffectLoader.GetEffect<AncientShadowBolt>()];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(94, 85, 220);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Green;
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
            Player player = Main.LocalPlayer;
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return AncientShadowBolt.BaseDamage(player);
        }
    }
    public class AncientShadowBolt : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<AncientShadowEnchant>();
        public override bool ActiveSkill => true;
        public override void PostUpdateMiscEffects(Player player)
        {
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.IncrementCooldownTowards<AncientShadowBolt>(-1, 0))
            {
                if (player.GetCooldown<AncientShadowBolt>() == 1)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath55 with { Volume = 0.7f, Pitch = 0.5f }, player.Center);
                    for (int i = 0; i < 10; i++)
                    {
                        Dust r = Dust.NewDustPerfect(player.Center, DustID.FireworksRGB, newColor: Color.MediumPurple, Scale: 1f - Main.rand.NextFloat() * 0.3f);
                        r.velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 10 * i) * Main.rand.NextFloat(4f, 6f);
                        r.velocity.Y -= 1.5f;
                    }
                }
            }

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("AncientShadowEnchantCooldown", FargoTexture.Content.Items.Accessories.Enchantments.AncientShadowEnchant.Asset.Value, new(94, 85, 220),
                    () => Main.LocalPlayer.GetCooldown<AncientShadowBolt>() / (60f * 12), default, true, activeFunction: player.HasEffectEnchant<AncientShadowBolt>);
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (player.GetCooldown<AncientShadowBolt>() > 0)
                return;
            if (!player.HasEffectEnchant<AncientShadowBolt>() || player.HasEffect<ShadowForceTendrilEffect>())
                return;

            player.SetCooldown<AncientShadowBolt>(60 * 12);

            SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.4f, Pitch = 0.7f, MaxInstances = 1 }, player.Center);
            for (int i = -1; i < 2; i += 2)
            {
                Vector2 aim = player.Center + player.DirectionTo(Main.MouseWorld) * player.Distance(Main.MouseWorld);
                float travelTime = 45;
                float spd = 3f * (aim - player.Center).Length() / travelTime;
                Projectile.NewProjectile(player.GetSource_EffectItem<AncientShadowBolt>(), player.Center, player.DirectionTo(aim) * spd, ModContent.ProjectileType<ShadowBolt>(),
                    BaseDamage(player), 5, player.whoAmI, ai0: travelTime, ai1: i, ai2: spd);
            }
        }

        public static int BaseDamage(Player player)
        {
            return FargoSoulsUtil.HighestDamageTypeScaling(player, player.ForceEffect<AncientShadowBolt>() ? 500 : 120);
        }
    }
}
