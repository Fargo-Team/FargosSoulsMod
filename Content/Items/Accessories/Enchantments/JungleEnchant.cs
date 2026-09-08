using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class JungleEnchant : BaseEnchant
    {
        public override Color nameColor => new(113, 151, 31);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 50000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<JungleHerbEffect>(Item);
            player.AddEffect<JungleDashEffect>(Item);
            player.AddEffect<JungleSporesEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

                .AddIngredient(ItemID.JungleHat)
                .AddIngredient(ItemID.JungleShirt)
                .AddIngredient(ItemID.JunglePants)
                .AddIngredient(ItemID.ThornChakram)
                .AddIngredient(ItemID.IvyWhip)
                .AddRecipeGroup("FargowiltasSouls:AnyStaffofRegrowth")
                //.AddIngredient(ItemID.Buggy);
                //panda pet

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return JungleSporesEffect.BaseDamage(Main.LocalPlayer, false);
        }
    }
    public class JungleDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();

        public static void AddDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.HasDash)
                return;
            modPlayer.HasDash = true;
            modPlayer.FargoDash = DashManager.DashType.Jungle;
        }
        public static void JungleDash(Player player, int direction)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool force = player.ForceEffect<JungleDashEffect>();
            float dashSpeed = 9f;
            if (modPlayer.ChlorophyteEnchantActive || force)
                dashSpeed = 12f;
            if (modPlayer.ChlorophyteEnchantActive && force)
                dashSpeed = 15f;
            player.velocity.X = dashSpeed * direction;
            if (modPlayer.IsDashingTimer < 10)
                modPlayer.IsDashingTimer = 10;
            player.dashDelay = 60;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);
        }
    }
    public class JungleSporesEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();
        public static int BaseDamage(Player player, bool chloro)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            bool force = player.ForceEffect<JungleDashEffect>();
            float dmg;
            if (!chloro) // jungle
            {
                dmg = force ? 35f : 10f;
            }
            else // chloro
            {
                dmg = force ? 80f : 40f;
            }
            return (int)(dmg * player.ActualClassDamage(DamageClass.Generic));
        }
        public static void JungleAttack(Player player, Vector2 pos)
        {
            if (!(player.whoAmI == Main.myPlayer && player.timeSinceLastDashStarted % 5 == 0))
                return;

            var modPlayer = player.FargoSouls();

            if (player.HasEffect<NatureEffect>())
            {
                modPlayer.SnowEnchantBuildup += 1;
            }
            if (!player.HasEffectEnchant<JungleSporesEffect>())
                return;

            if (!modPlayer.ChlorophyteEnchantActive) // jungle
            {
                if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.5f }, player.Center);
                int damage = BaseDamage(player, false);
                damage = (int)(damage * Math.Max(1, player.velocity.Length() / 9f));
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 dir = -player.velocity.SafeNormalize(Vector2.UnitX * -player.direction).RotatedBy(i * MathHelper.PiOver2 * 0.4f);

                    Projectile p = Projectile.NewProjectileDirect(player.GetSource_EffectItem<JungleSporesEffect>(), Main.rand.NextVector2FromRectangle(player.Hitbox) - dir * player.width / 2, dir * 5.5f, ProjectileID.SporeCloud, damage, 0f);
                    if (p != null)
                    {
                        p.penetrate = 2;
                        p.usesIDStaticNPCImmunity = true;
                        p.idStaticNPCHitCooldown = 10;
                        p.FargoSouls().noInteractionWithNPCImmunityFrames = true;
                        p.velocity = p.velocity.RotatedByRandom(MathHelper.PiOver4 / 4);
                        p.velocity *= Main.rand.NextFloat(0.8f, 1.2f);
                        p.DamageType = DamageClass.Generic;
                    }
                }
            }
            else // chloro
            {
                if (player.miscCounter % 8 != 0)
                    return;
                int damage = BaseDamage(player, true);
                damage = (int)(damage * Math.Max(1, player.velocity.Length() / 9f));


                int maxDistance = 500;
                NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(player.Center, maxDistance, true));
                if (target.Alive())
                {
                    Projectile p = Projectile.NewProjectileDirect(player.GetSource_EffectItem<JungleSporesEffect>(), player.Center, 10 * player.SafeDirectionTo(target.Center), ProjectileID.CrystalLeafShot, damage, 1f);
                    if (p != null)
                    {
                        p.DamageType = DamageClass.Generic;
                    }
                }
            }
        }
    }
    public class JungleHerbEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();
    }
}
