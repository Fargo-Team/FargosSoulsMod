using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class SpectreEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

        }

        public override Color nameColor => new(172, 205, 252);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Lime;
            Item.value = 250000;
        }

        private void ResetSpectre(Player player)
        {
            player.FargoSouls().SpectreQuickswap = true;
            player.AddBuff(ModContent.BuffType<FossilReviveCDBuff>(), 10 * 60);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<SpectreEffect>(Item);
            player.AddEffect<SpectreOnHitEffect>(Item);
            if (!player.FargoSouls().SpectreQuickswap)
            {
                if (player.HasBuff<FossilReviveCDBuff>() && (player.buffTime[player.FindBuffIndex(ModContent.BuffType<FossilReviveCDBuff>())] < 10 * 60))
                {
                    ResetSpectre(player);
                }
                else
                {
                    ResetSpectre(player);
                }
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("FargowiltasSouls:AnySpectreHead")
            .AddIngredient(ItemID.SpectreRobe)
            .AddIngredient(ItemID.SpectrePants)
            .AddIngredient<FossilEnchant>()
            .AddIngredient(ItemID.SpectreStaff)
            .AddIngredient(ItemID.AbigailsFlower)

                .AddTile<EnchantedTreeSheet>()
            .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Magic;
            tooltipColor = null;
            scaling = null;
            return SpectreOnHitEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class SpectreEffect : AccessoryEffect
    {

        public override Header ToggleHeader => null;
        public static void SpectreRevive(Player player)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(FargosSoundRegistry.SpectreRevive, player.Center);
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            static Projectile[] XWay(int num, IEntitySource spawnSource, Vector2 pos, int type, float speed, int damage, float knockback, int player)
            {
                Projectile[] projs = new Projectile[num];
                double spread = 2 * Math.PI / num;
                for (int i = 0; i < num; i++)
                    projs[i] = FargoSoulsUtil.NewProjectileDirectSafe(spawnSource, pos, new Vector2(speed, speed).RotatedBy(spread * i), type, damage, knockback, player);
                return projs;
            }

            void Revive(int healAmount, int reviveCooldown)
            {
                player.statLife = healAmount;
                player.HealEffect(healAmount);

                player.immune = true;
                player.immuneTime = 120;
                player.hurtCooldowns[0] = 120;
                player.hurtCooldowns[1] = 120;

                int max = player.buffType.Length;
                for (int i = 0; i < max; i++)
                {
                    int timeLeft = player.buffTime[i];
                    if (timeLeft <= 0)
                        continue;

                    int buffType = player.buffType[i];
                    if (buffType <= 0)
                        continue;

                    if (timeLeft > 5
                        && Main.debuff[buffType]
                        && !Main.buffNoTimeDisplay[buffType]
                        && !BuffID.Sets.NurseCannotRemoveDebuff[buffType])
                    {
                        player.DelBuff(i);

                        i--;
                        max--; //just in case, to prevent being stuck here forever
                    }
                }

                if (player.HasEffectEnchant<SpectreEffect>() && !modPlayer.TerrariaSoul && !modPlayer.Eternity)
                    player.SetCooldown<SpectreEffect>(FargoSoulsUtil.SecondsToFrames(5));

                string text = Language.GetTextValue($"Mods.{FargowiltasSouls.Instance.Name}.Message.Revived");
                CombatText.NewText(player.Hitbox, Color.LightCyan, text, true);
                Main.NewText(text, Color.LightCyan);

                player.AddBuff(ModContent.BuffType<FossilReviveCDBuff>(), reviveCooldown);
            }
            ;

            if (modPlayer.Eternity)
            {
                Revive(player.statLifeMax2 / 2 > 300 ? player.statLifeMax2 / 2 : 300, 10800);
                //if (player.HasEffect<SpectreOnHitEffect>())
                //   XWay(30, player.GetSource_Misc("FossilEnchant"), player.Center, ModContent.ProjectileType<FossilBone>(), 15, spiritDamage, 0, player.whoAmI);
            }
            else if (modPlayer.TerrariaSoul)
            {
                Revive(300, 14400);
                //if (player.HasEffect<SpectreOnHitEffect>())
                //    XWay(25, player.GetSource_Misc("FossilEnchant"), player.Center, ModContent.ProjectileType<FossilBone>(), 15, spiritDamage, 0, player.whoAmI);
            }
            else
            {
                bool forceEffect = modPlayer.ForceEffect<SpectreEnchant>();
                Revive(forceEffect ? 200 : 100, 18000);
                if (player.HasEffect<SpectreOnHitEffect>())
                    XWay(forceEffect ? 20 : 10, player.GetSource_EffectItem<SpectreEffect>(), player.Center, ModContent.ProjectileType<SpectreSpirit>(), 15, SpectreOnHitEffect.BaseDamage(player), 0, player.whoAmI);
            }
        }
        public static void GhostUpdate(Player player)
        {
            player.immune = true;
            player.immuneTime = 90;
            player.hurtCooldowns[0] = 90;
            player.hurtCooldowns[1] = 90;
            player.stealth = 1;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.cursed = true;
            player.controlThrow = false;
            player.controlMount = false;
            player.GrantInfiniteFlight();

            player.controlHook = false;
            player.RemoveAllGrapplingHooks();
            player.releaseHook = true;
            if (player.mount.Active)
                player.mount.Dismount(player);
            //fargoPlayer.Stunned = true;
            player.FargoSouls().NoUsingItems = 2;

            if (player.ownedProjectileCounts[ModContent.ProjectileType<SpectreGhostProj>()] <= 0)
                Projectile.NewProjectile(player.GetSource_EffectItem<SpectreEffect>(), player.Center.X, player.Center.Y, 0f, 0f, ModContent.ProjectileType<SpectreGhostProj>(), 0, 0, Main.myPlayer);
            player.moveSpeed *= 1.3f;
        }
    }
    public class SpectreOnHitEffect : AccessoryEffect
    {

        public override Header ToggleHeader => Header.GetHeader<SpiritHeader>();
        public override int ToggleItemType => ModContent.ItemType<SpectreEnchant>();
        public static int BaseDamage(Player player) => (int)((player.ForceEffect<SpectreEffect>() ? 320 : 160) * player.ActualClassDamage(DamageClass.Magic));
        public int damageCopy;
        public override void OnHurt(Player player, Player.HurtInfo info)
        {
            if (player.FargoSouls().TerrariaSoul)
                return;
            damageCopy += info.Damage;
            for (int i = 0; i < 5; i++)
            {
                if (damageCopy < 40)
                    break;
                damageCopy -= 40 + (10 * i);

                float velX = Main.rand.Next(-5, 6) * 3f;
                float velY = Main.rand.Next(-5, 6) * 3f;
                Projectile.NewProjectile(GetSource_EffectItem(player), player.position.X + velX, player.position.Y + velY, velX, velY, ModContent.ProjectileType<SpectreSpirit>(), BaseDamage(player), 0f, player.whoAmI);
            }
        }
        public override void PostUpdateEquips(Player player)
        {
            if (damageCopy > 40 && !player.immune)
            {
                damageCopy -= damageCopy;
            }
        }
    }
}
