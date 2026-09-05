using Fargowiltas.Content.Items.Summons.Abom;
using Fargowiltas.Content.Items.Summons.Mutant;
using Fargowiltas.Content.Items.Summons.VanillaCopy;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{
    public class EModeGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public override void Load()
        {
            On_Player.GrantPrefixBenefits += EModePrefixChanges;
        }

        public override void Unload()
        {
            On_Player.GrantPrefixBenefits -= EModePrefixChanges;
        }
        const float newViolentBaseAttackSpeed = 0.005f;
        public const int AdamantiteBuildupMax = 60 * 5;
        public const string FavorablePrefixContext = "RollPrefixFavorably";
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.Cutlass)
            {
                item.shoot = ModContent.ProjectileType<GhostCutlass>();
                item.shootSpeed = 10;
            }
            base.SetDefaults(item);
        }
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            if (source != null && source.Context == FavorablePrefixContext)
            {
                List<int> positives = FargoGlobalItem.PositivePrefixes(item);
                int originalPrefix = item.prefix;
                positives.RemoveAll(p => !item.Prefix(p));
                item.ResetPrefix();
                if (positives.Count > 0)
                {
                    if (positives.Count == 1)
                    {
                        item.Prefix(positives.First());
                    }
                    else
                    {
                        int prefix = Main.rand.Next(positives);
                        item.Prefix(prefix);
                    }
                    return;
                }
                item.Prefix(originalPrefix);
            }
        }
        private static void EModePrefixChanges(On_Player.orig_GrantPrefixBenefits orig, Player self, Item item)
        {
            orig(self, item);
            if (!WorldSavingSystem.EternityMode)
                return;
            if (item.prefix == PrefixID.Guarding && !Main.hardMode)
                self.statDefense -= 1;
            if (item.prefix == PrefixID.Warding && !Main.hardMode)
                self.statDefense -= 2;
            if (item.prefix == PrefixID.Hard)
            {
                self.statDefense -= 1;
                self.endurance += 0.015f;
            }
            if (item.prefix == PrefixID.Armored)
            {
                self.statDefense -= 3;
                self.endurance += 0.03f;
            }
            if (item.prefix >= PrefixID.Wild && item.prefix <= PrefixID.Violent)
            {
                int prefixMultiplier = item.prefix - PrefixID.Wild + 1;
                self.GetAttackSpeed(DamageClass.Melee) -= 0.01f * prefixMultiplier;
                self.FargoSouls().AttackSpeed += newViolentBaseAttackSpeed * prefixMultiplier;
            }
        }
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(item, tooltips);
            if (!WorldSavingSystem.EternityMode)
            {
                return;
            }
            if (item.type is ItemID.DivingHelmet or ItemID.DivingGear or ItemID.JellyfishDivingGear or ItemID.ArcticDivingGear)
            {
                string text = "\n" + Language.GetTextValue("Mods.FargowiltasSouls.Items.Extra.SpaceBreathImmunity");
                foreach (var tooltip in tooltips)
                {
                    if (item.type == ItemID.DivingHelmet && tooltip.Name == $"Tooltip0")
                    {
                        tooltip.Text += text;
                    }
                    if (item.type is ItemID.DivingGear or ItemID.JellyfishDivingGear && tooltip.Name == $"Tooltip1")
                    {
                        tooltip.Text += text;
                    }
                    if (item.type == ItemID.ArcticDivingGear && tooltip.Name == $"Tooltip2")
                    {
                        tooltip.Text += text;
                    }
                }
            }
            if (item.type is ItemID.MeteorHelmet or ItemID.MeteorSuit or ItemID.MeteorLeggings)
            {
                foreach (var tooltip in tooltips)
                {
                    if (tooltip.Name == "SetBonus")
                    {
                        tooltip.Text += "\n" + Language.GetTextValue("Mods.FargowiltasSouls.Items.Extra.SpaceBreathImmunity");
                    }
                }
            }
            EmodeItemBalance.BalanceTooltips(item, ref tooltips);
            int defenseAdjust = item.prefix switch
            {
                PrefixID.Warding => Main.hardMode ? 0 : 2,
                PrefixID.Guarding => Main.hardMode ? 0 : 1,
                PrefixID.Hard => 1,
                PrefixID.Armored => 3,
                _ => 0
            };
            if (defenseAdjust > 0)
            {
                foreach (TooltipLine tooltip in tooltips)
                {
                    if (tooltip.Name == "PrefixAccDefense")
                    {
                        if (item.prefix == PrefixID.Hard || item.prefix == PrefixID.Armored)
                        {
                            float damageReduction = item.prefix == PrefixID.Hard ? 1.5f : 3f;
                            tooltip.Text = Language.GetTextValue("Mods.FargowiltasSouls.Items.Extra.ArmoredPrefix", damageReduction);
                            break;
                        }
                        List<char> text = tooltip.Text.ToList();
                        int newDefense = (int)text[1] - defenseAdjust;
                        text[1] = (char)(newDefense);
                        tooltip.Text = new string(text.ToArray());
                        break;
                    }
                }
            }
            if (item.prefix >= PrefixID.Wild && item.prefix <= PrefixID.Violent)
            {
                foreach (TooltipLine tooltip in tooltips)
                {
                    if (tooltip.Name == "PrefixAccMeleeSpeed")
                    {
                        int prefixMultiplier = item.prefix - PrefixID.Wild + 1;
                        float attackSpeed = (float)System.Math.Round(newViolentBaseAttackSpeed * prefixMultiplier * 100, 1);
                        tooltip.Text = Language.GetTextValue("Mods.FargowiltasSouls.Items.Extra.ViolentPrefix", attackSpeed);
                    }
                }
            }
            if (item.type == ItemID.AvengerEmblem)
            {
                foreach (TooltipLine tooltip in tooltips)
                {
                    if (tooltip.Name == "Tooltip0" && tooltip.Text.Contains("12%"))
                        tooltip.Text = tooltip.Text.Replace("12%", "15%");
                }
            }

            if (BossSummonConsumable.TryGetValue(item.type, out Func<bool> condition) && !condition())
            {
                if (tooltips.TryFindTooltipLine("Consumable", out TooltipLine line))
                {
                    line.Text = $"[s:FargowiltasSouls/InfiniteUntilDefeated] [c/{FargowiltasSouls.EModeColor().Hex3()}:{Language.GetTextValue("Mods.FargowiltasSouls.Items.Extra.ConsumeBossSummon")}]";
                }
            }
        }
        public override void PickAmmo(Item weapon, Item ammo, Player player, ref int type, ref float speed, ref StatModifier damage, ref float knockback)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            //ammo nerf
            //if (ammo.ammo == AmmoID.Arrow || ammo.ammo == AmmoID.Bullet || ammo.ammo == AmmoID.Dart)
            //{
            //    damage -= (int)Math.Round(ammo.damage * player.GetDamage(DamageClass.Ranged).Additive * 0.5, MidpointRounding.AwayFromZero); //always round up
            //}
        }
        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            base.UpdateAccessory(item, player, hideVisual);
            if (!WorldSavingSystem.EternityMode)
            {
                return;
            }
            if (item.type == ItemID.JungleRose)
            {
                player.FargoSouls().HasJungleRose = true;
            }
            if (item.type == ItemID.AvengerEmblem)
            {
                player.GetDamage(DamageClass.Generic) += 0.03f;
            }
        }
        public override void HoldItem(Item item, Player player)
        {
            if (!WorldSavingSystem.EternityMode)
            {
                base.HoldItem(item, player);
                return;
            }
            EModePlayer ePlayer = player.Eternity();
            if ((item.type == ItemID.MythrilHalberd || item.type == ItemID.MythrilSword) && EmodeItemBalance.HasEmodeChange(player, item.type).Contains("MythrilHalberdRework"))
            {
                if (!player.ItemAnimationActive)
                {
                    if (ePlayer.MythrilHalberdTimer < 121)
                        ePlayer.MythrilHalberdTimer++;
                }
                if (player.itemAnimation == 1) //reset on last frame
                {
                    ePlayer.MythrilHalberdTimer = 0;
                }

                if (ePlayer.MythrilHalberdTimer == 120 && player.whoAmI == Main.myPlayer)
                {
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/MythrilCharged") with { Volume = 0.6f }, player.Center);
                }
            }
            else
            {
                ePlayer.MythrilHalberdTimer = 0;
            }
            base.HoldItem(item, player);
        }
        public override bool CanUseItem(Item item, Player player)
        {
            if (!WorldSavingSystem.EternityMode)
            {
                return base.CanUseItem(item, player);
            }

            EModePlayer ePlayer = player.Eternity();

            if (item == player.HeldItem)
                ePlayer.WeaponHitCounter = 0;

            /*
            if (item.type == ItemID.RodOfHarmony && FargoUtils.AnyBossAlive())
            {
                player.hurtCooldowns[0] = 0;
                var defense = player.statDefense;
                float endurance = player.endurance;
                player.statDefense.FinalMultiplier *= 0;
                player.endurance = 0;
                player.Hurt(PlayerDeathReason.ByCustomReason(Language.GetTextValue("Mods.FargowiltasSouls.DeathMessage.RodOfHarmony", player.name)), player.statLifeMax2 / 7, 0, false, false, 0, false);
                player.statDefense = defense;
                player.endurance = endurance;
            }
            */
            //TODO: mana pot rework
            /*
            if (item.healMana > 0)
            {
                return !player.HasBuff(BuffID.ManaSickness);
            }
            */
            return base.CanUseItem(item, player);
        }
        //TODO: mana pot rework
        /*
        public override void GetHealMana(Item item, Player player, bool quickHeal, ref int healValue)
        {
            if (WorldSavingSystem.EternityMode)
            {
                healValue = (int)(healValue * 1.5f);
            }
            base.GetHealMana(item, player, quickHeal, ref healValue);
        }
        */

        public static void SetupBossConsumables()
        {
            BossSummonConsumable = new()
            {
                { ModContent.ItemType<SquirrelCoatofArms>(), () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel] },
                { ItemID.SlimeCrown, () => NPC.downedSlimeKing },
                { ItemID.SuspiciousLookingEye, () => NPC.downedBoss1 },
                //{ ModContent.ItemType<CursedArtifact>(), () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin] },
                { ItemID.WormFood, () => WorldSavingSystem.DownedEater },
                { ItemID.BloodySpine, () => WorldSavingSystem.DownedBrain },
                { ItemID.Abeemination, () => NPC.downedQueenBee },
                { ItemID.DeerThing, () => NPC.downedDeerclops },
                { ModContent.ItemType<SuspiciousSkull>(), () => NPC.downedBoss3 },
                { ModContent.ItemType<DevisCurse>(), () => WorldSavingSystem.DownedDevi },
                { ModContent.ItemType<FleshyDoll>(), () => Main.hardMode },
                { ItemID.QueenSlimeCrystal, () => NPC.downedQueenSlime },
                { ModContent.ItemType<MechLure>(), () => WorldSavingSystem.DownedBoss[(int) WorldSavingSystem.Downed.BanishedBaron] },
                { ItemID.MechanicalWorm, () => NPC.downedMechBoss1 },
                { ItemID.MechanicalEye, () => NPC.downedMechBoss2 },
                { ItemID.MechanicalSkull, () => NPC.downedMechBoss3 },
                { ModContent.ItemType<CrystallineEffigy>(), () => WorldSavingSystem.DownedBoss[(int) WorldSavingSystem.Downed.Lifelight] },
                { ModContent.ItemType<PlanterasFruit>(), () => NPC.downedPlantBoss },
                { ModContent.ItemType<LihzahrdPowerCell2>(), () => NPC.downedGolemBoss },
                { ModContent.ItemType<BetsyEgg>(), () => WorldSavingSystem.DownedBetsy },
                { ModContent.ItemType<TruffleWorm2>(), () => NPC.downedFishron },
                { ModContent.ItemType<PrismaticPrimrose>(), () => NPC.downedEmpressOfLight },
                { ModContent.ItemType<CultistSummon>(), () => NPC.downedAncientCultist },
                { ItemID.CelestialSigil, () => NPC.downedMoonlord },
                { ModContent.ItemType<AbomsCurse>(), () => WorldSavingSystem.downedAbom },
                { ModContent.ItemType<MutantsCurse>(), () => WorldSavingSystem.downedMutant },
                // gfb
                { ItemID.MechdusaSummon, () => NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3 }
            };
        }

        public static Dictionary<int, Func<bool>> BossSummonConsumable = [];

        public override bool ConsumeItem(Item item, Player player)
        {
            if (BossSummonConsumable.TryGetValue(item.type, out Func<bool> condition) && !condition())
            {
                return false;
            }

            return base.ConsumeItem(item, player);
        }
        public override void ModifyItemScale(Item item, Player player, ref float scale)
        {
            if (!WorldSavingSystem.EternityMode)
                return;

            string extra = string.Empty;
            float balanceNumber = -1;
            string[] balanceTextKeys = null;
            EmodeItemBalance.EmodeBalance(ref item, ref balanceNumber, ref balanceTextKeys, ref extra);
            if (balanceTextKeys != null)
            {
                for (int i = 0; i < balanceTextKeys.Length; i++)
                {
                    if (balanceTextKeys[i] == "Scale" || balanceTextKeys[i] == "ScaleNoTooltip")
                        scale += float.Parse(extra, System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture);
                }
            }
        }
        public override bool? UseItem(Item item, Player player)
        {
            if (!WorldSavingSystem.EternityMode)
                return base.UseItem(item, player);
            EModePlayer ePlayer = player.Eternity();

            if (item.type == ItemID.MechdusaSummon && Main.zenithWorld)
            {
                Main.time = 18000;
            }
            return base.UseItem(item, player);
        }
        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (player.Eternity().MythrilHalberdTimer >= 120 && item.type == ItemID.MythrilSword)
            {
                float attackSpeedContrib = player.FargoSouls().AttackSpeed - 1;
                attackSpeedContrib /= 3;
                attackSpeedContrib += 1;
                damage *= 8 * attackSpeedContrib;
            }
        }
        public override void ModifyWeaponCrit(Item item, Player player, ref float crit)
        {
            switch (item.type)
            {
                case ItemID.TopazStaff:
                    if (EmodeItemBalance.HasEmodeChange(player, ItemID.TopazStaff).Contains("TopazStaff"))
                        crit += 6;
                    break;
                default:
                    break;
            }
        }
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!WorldSavingSystem.EternityMode)
                return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
            switch (item.type)
            {
                case ItemID.Cutlass:
                    if (player.ownedProjectileCounts[item.shoot] == 0 && WorldSavingSystem.EternityMode)
                    {
                        Projectile.NewProjectile(source, position, velocity, type, (int)(damage*1.3f), knockback, player.whoAmI, ai2: player.FargoSouls().swingDirection * player.direction);
                        
                    }
                    return false;
                default:
                    break;
            }
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
        public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            EModePlayer ePlayer = player.Eternity();
            switch (item.type)
            {
                case ItemID.OrichalcumSword:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("OrichalcumHalberdRework"))
                        modifiers.SourceDamage *= SpearRework.OrichalcumDoTDamageModifier(target.lifeRegen);
                    break;
                default:
                    break;
            }
        }
        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            EModePlayer ePlayer = player.Eternity();
            switch (item.type)
            {
                case ItemID.CobaltSword:
                    if (ePlayer.WeaponHitCounter < 2 && EmodeItemBalance.HasEmodeChange(player, item.type).Contains("CobaltNaginataRework")) //only twice per swing
                    {
                        Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(player.GetSource_OnHit(target), target.position + Vector2.UnitX * Main.rand.Next(target.width) + Vector2.UnitY * Main.rand.Next(target.height), Vector2.Zero, ModContent.ProjectileType<CobaltExplosion>(), (int)(hit.SourceDamage * 0.4f), 0f, Main.myPlayer);
                        if (p != null)
                            p.FargoSouls().CanSplit = false;
                        ePlayer.WeaponHitCounter++;
                    }
                    break;
                case ItemID.PalladiumSword:
                    if (target.Hostile() && EmodeItemBalance.HasEmodeChange(player, item.type).Contains("PalladiumPikeRework")) //may add more checks here idk
                    {
                        player.AddBuff(BuffID.RapidHealing, 60 * 5);
                        if (player.Eternity().PalladiumHealTimer <= 0)
                        {
                            player.FargoSouls().HealPlayer(1);
                            player.Eternity().PalladiumHealTimer = 30;
                        }
                    }
                    break;
                case ItemID.AdamantiteSword:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("AdamantiteMelee"))
                    {
                        if (ePlayer.WeaponHitCounter < 1)
                        {
                            ePlayer.WeaponHitCounter += 1;
                            ePlayer.AdamantiteWeaponSpeed += 60;
                        }

                        if (ePlayer.AdamantiteWeaponSpeed > AdamantiteBuildupMax)
                            ePlayer.AdamantiteWeaponSpeed = AdamantiteBuildupMax;

                    }
                    break;
            }
        }
        public override float UseSpeedMultiplier(Item item, Player player)
        {
            if (!WorldSavingSystem.EternityMode)
                return base.UseSpeedMultiplier(item, player);
            switch (item.type)
            {
                case ItemID.SapphireStaff:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("SapphireStaff"))
                    {
                        return 1.5f;
                    }
                    break;
                case ItemID.EmeraldStaff:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("EmeraldStaff"))
                    {
                        return 0.75f;
                    }
                    break;
                case ItemID.TitaniumSword:
                case ItemID.TitaniumTrident:
                    if (player.Eternity().TitaniumWeaponSpeed > 0)
                    {
                        return 1.25f;
                    }
                    break;
                case ItemID.AdamantiteSword:
                case ItemID.AdamantiteGlaive:
                    if (player.Eternity().AdamantiteWeaponSpeed > 0)
                    {
                        return 1f + player.Eternity().AdamantiteWeaponSpeed * 0.25f / AdamantiteBuildupMax;
                    }
                    break;
            }
            return base.UseSpeedMultiplier(item, player);
        }
        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            switch (item.type)
            {
                case ItemID.ChlorophyteSaber:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("ChlorophyteSaber"))
                    {
                        velocity *= 2f;
                    }
                    break;

                case ItemID.JackOLanternLauncher:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("JackOLanternLauncher"))
                    {
                        velocity *= 1.5f;
                    }
                    break;
                case ItemID.SapphireStaff:
                    if (EmodeItemBalance.HasEmodeChange(player, item.type).Contains("SapphireStaff"))
                    {
                        velocity = velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                    }
                    break;
            }
        }
    }
}
