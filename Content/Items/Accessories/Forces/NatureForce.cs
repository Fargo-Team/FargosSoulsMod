using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class NatureForce : BaseForce
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<CrimsonEnchant>(),
                ModContent.ItemType<MoltenEnchant>(),
                ModContent.ItemType<RainEnchant>(),
                ModContent.ItemType<FrostEnchant>(),
                ModContent.ItemType<ChlorophyteEnchant>(),
                ModContent.ItemType<ShroomiteEnchant>()
            ];

            FargoSoulsSets.Items.HasPassiveInventoryEffects[Type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            SetActive(player);
            player.AddEffect<NatureEffect>(Item);
            player.AddEffect<NatureSporeCloudEffect>(Item);

            // crimson
            player.AddEffect<CrimsonEffect>(Item);
            // molten
            player.AddEffect<MoltenEffect>(Item);
            // rain
            //player.AddEffect<RainUmbrellaEffect>(Item);
            // frost
            player.AddEffect<FrostEffect>(Item);
            // chloro
            //player.AddEffect<ChloroMinion>(Item);
            player.FargoSouls().ChlorophyteEnchantActive = true;
            player.AddEffect<JungleHerbEffect>(Item);
            player.AddEffect<JungleDashEffect>(Item);
            player.AddEffect<JungleSporesEffect>(Item);
            player.AddEffect<JungleDashCooldownEffect>(Item);
            // shroomite
            player.AddEffect<ShroomiteHealEffect>(Item);
            if (player.HasEffect<ShroomiteHealEffect>())
                player.AddEffect<ShroomiteMushroomPriority>(Item);
            player.AddEffect<ShroomiteShroomEffect>(Item);
        }
        public override void UpdateVanity(Player player)
        {
            player.AddEffect<LightningImmunity>(Item);
        }
        public override void UpdateInventory(Player player)
        {
            player.AddEffect<LightningImmunity>(Item);
        }
        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            float bonus = 4f * Main.LocalPlayer.statLife / 50;
            int i = tooltips.FindIndex(line => line.Name == "Tooltip4");
            if (i != -1)
                tooltips[i].Text = string.Format(tooltips[i].Text, bonus);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<CrucibleCosmosSheet>();
            recipe.Register();
        }
    }
    public class NatureEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<NatureForce>();
        public override void PostUpdateEquips(Player player)
        {

        }

    }

    public class NatureSporeCloudEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<NatureForce>();
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 110);
        public static int DamageFormula(Player player)
        {
            int damage = BaseDamage(player);
            float buildup = (float)player.FargoSouls().SnowEnchantBuildup / SPORE_CAP;
            damage += (int)(damage * buildup * MULT_CAP);
            return damage;
        }
        public const int MULT_CAP = 16;
        public const int SPORE_DELAY = 70;
        public const int SPORE_CAP = SPORE_DELAY * MULT_CAP;
        public override void PostUpdateEquips(Player player)
        {
            if (Main.myPlayer != player.whoAmI)
                return;
            var modPlayer = player.FargoSouls();
            if (modPlayer.RainDRTimer > 0)
                player.endurance += 0.1f;
            if (modPlayer.TerrariaSoul)
            {
                if (modPlayer.WeaponUseTimer > 0)
                    modPlayer.AncientShadowCounter += 2f / 60;
                return;
            }

            if (player.ownedProjectileCounts[ModContent.ProjectileType<NatureSporeCloud>()] <= 0)
            {
                modPlayer.SnowEnchantBuildup++;
                if (modPlayer.WeaponUseTimer <= 0)
                    modPlayer.SnowEnchantBuildup++;
            }

            if (modPlayer.SnowEnchantBuildup > SPORE_CAP)
                modPlayer.SnowEnchantBuildup = SPORE_CAP;

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("NatureSporeCharge", FargoAssets.GetTexture2D("Content/Items/Accessories/Forces", "NatureForce").Value, Color.LimeGreen,
                    () => (float)Main.LocalPlayer.FargoSouls().SnowEnchantBuildup / SPORE_CAP, true, 60 * 10, activeFunction: () => Main.LocalPlayer.HasEffect<NatureSporeCloudEffect>() && !Main.LocalPlayer.FargoSouls().TerrariaSoul);


            player.IncrementCooldown<NatureSporeCloudEffect>(1);
            if (player.GetCooldown<NatureSporeCloudEffect>() > SPORE_DELAY + 15)
            {
                float knockBack = 2f;
                float num = 320f;
                NPC npc = null;
                for (int i = 0; i < 200; i++)
                {
                    NPC npc2 = Main.npc[i];
                    if (npc2 != null && npc2.active && npc2.CanBeChasedBy(player, false) && Collision.CanHit(player, npc2))
                    {
                        float num2 = Vector2.Distance(npc2.Center, player.Center);
                        if (num2 < num)
                        {
                            num = num2;
                            npc = npc2;
                        }
                    }
                }
                if (npc != null)
                {
                    player.SetCooldown<NatureSporeCloudEffect>(0);

                    Vector2 spawnPos = npc.Center + npc.DirectionTo(player.Center) * 28;
                    spawnPos += Main.rand.NextVector2Circular(38, 38);
                    float buildup = (float)modPlayer.SnowEnchantBuildup / SPORE_CAP;

                    int damage = DamageFormula(player);

                    Projectile.NewProjectile(GetSource_EffectItem(player), spawnPos, Vector2.Zero, ModContent.ProjectileType<NatureSporeCloud>(), damage, knockBack, player.whoAmI, 0f, -1, ai2: buildup);

                    modPlayer.SnowEnchantBuildup -= SPORE_CAP / 2;
                    if (modPlayer.SnowEnchantBuildup < 0)
                        modPlayer.SnowEnchantBuildup = 0;
                }
            }
        }
    }
}
