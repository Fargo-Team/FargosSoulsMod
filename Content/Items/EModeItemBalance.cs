using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{
    public class EmodeItemBalance : ModSystem
    {
        /// <summary>
        /// Applies an Eternity-exclusive balance change to chosen item type. <br />
        /// If the balanceTextKeys include the string "Damage" or "Speed", those effects will be automatically applied.
        /// Default balanceNumber is -1. <br />
        /// Default balanceTextKeys is null. <br />
        /// Default extra is empty. <br />
        /// Number and extra is used on the first tooltip line.
        /// </summary>
        public static EModeChange EmodeBalance(ref Item item, ref float balanceNumber, ref string[] balanceTextKeys, ref string extra) // don't change this method definition in order to not break detours
        {
            return EmodeBalancePerID(item.type, ref balanceNumber, ref balanceTextKeys, ref extra);
        }
        public static EModeChange EmodeBalancePerID(int itemType, ref float balanceNumber, ref string[] balanceTextKeys, ref string extra)
        {
            if (!WorldSavingSystem.EternityMode)
                return EModeChange.None;
            switch (itemType)
            {
                #region Weapons

                #region Gem Staves
                case ItemID.AmethystStaff:
                    balanceTextKeys = ["AmethystStaff"];
                    return EModeChange.Buff;
                case ItemID.TopazStaff:
                    balanceTextKeys = ["TopazStaff"];
                    return EModeChange.Buff;
                case ItemID.SapphireStaff:
                    balanceTextKeys = ["SapphireStaff"];
                    return EModeChange.Buff;
                case ItemID.EmeraldStaff:
                    balanceTextKeys = ["EmeraldStaff"];
                    return EModeChange.Buff;
                case ItemID.AmberStaff:
                    balanceTextKeys = ["AmberStaff"];
                    return EModeChange.Buff;
                case ItemID.RubyStaff:
                    balanceTextKeys = ["RubyStaff"];
                    return EModeChange.Buff;
                #endregion Gem Staves

                case ItemID.Shroomerang:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.2f;
                    return EModeChange.Buff;
                /*case ItemID.Trimarang:
                    balanceTextKeys = ["Trimarang"];
                    return EModeChange.Buff;*/

                case ItemID.IceBlade:
                    balanceTextKeys = ["IceBladeFrostburn"];
                    balanceNumber = 1;
                    return EModeChange.Buff;

                case ItemID.Starfury:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 0.8f;
                    return EModeChange.Nerf;

                case ItemID.Gladius:
                    balanceTextKeys = ["Gladius"];
                    return EModeChange.Buff;

                case ItemID.VampireFrogStaff:
                    balanceTextKeys = ["ImprovedGroundMinion"];
                    return EModeChange.Buff;

                case ItemID.Musket:
                    balanceTextKeys = ["Speed"];
                    balanceNumber = 0.75f;
                    return EModeChange.Nerf;

                case ItemID.TheUndertaker:
                    balanceTextKeys = ["Speed"];
                    balanceNumber = 0.75f;
                    return EModeChange.Nerf;

                case ItemID.ZapinatorGray:
                    balanceTextKeys = ["Zapinator"];
                    return EModeChange.Nerf;


                case ItemID.StarCannon:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 0.6f;
                    return EModeChange.Nerf;

                case ItemID.MoltenFury:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 0.75f;
                    return EModeChange.Nerf;


                case ItemID.DD2FlameburstTowerT1Popper: // Flameburst Rod
                    balanceTextKeys = ["FlameburstSentry"];
                    return EModeChange.Buff;


                /*case ItemID.BeeGun:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.3f;
                    return EModeChange.Buff;*/

                #region Deerclops
                case ItemID.LucyTheAxe:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.2f;
                    return EModeChange.Buff;

                case ItemID.PewMaticHorn:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.1f;
                    return EModeChange.Buff;

                case ItemID.WeatherPain:
                    balanceTextKeys = ["WeatherPain"];
                    return EModeChange.Buff;
                #endregion Deerclops


                case ItemID.BookofSkulls:
                    balanceTextKeys = ["BookofSkulls"];
                    return EModeChange.Buff;

                case ItemID.Handgun:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 0.85f;
                    return EModeChange.Nerf;

                case ItemID.Flamelash:
                    balanceTextKeys = ["AntiSpam"];
                    return EModeChange.Buff;

                case ItemID.PhoenixBlaster:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 0.8f;
                    return EModeChange.Nerf;

                /*case ItemID.Sunfury:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.3f;
                    return EModeChange.Buff;*/

                /*case ItemID.DarkLance:
                    balanceTextKeys = ["Damage"];
                    balanceNumber = 1.2f;
                    return EModeChange.Buff;*/


                case ItemID.SpiderStaff:
                    balanceTextKeys = ["ImprovedGroundMinion"];
                    return EModeChange.Buff;

                case ItemID.SkyFracture:
                    balanceTextKeys = ["Damage", "SkyFracture"];
                    balanceNumber = 1.15f;
                    return EModeChange.Buff;

                /*case ItemID.CoolWhip:
                    balanceTextKeys = ["CoolFlakeFix"];
                    return EModeChange.Neutral;*/

                case ItemID.MedusaHead:
                    balanceTextKeys = ["MedusaHead"];
                    return EModeChange.Buff;

                /*case ItemID.FetidBaghnakhs:
                    balanceTextKeys = ["Speed"];
                    balanceNumber = 0.75f;
                    return EModeChange.Nerf;*/

                case ItemID.DaedalusStormbow:
                    balanceTextKeys = ["Speed"];
                    balanceNumber = 0.7f;
                    return EModeChange.Nerf;

                case ItemID.Cutlass:
                    balanceTextKeys = ["Cutlass"];
                    return EModeChange.Buff;

                case ItemID.ZapinatorOrange:
                        balanceTextKeys = ["Zapinator"];
                        return EModeChange.Nerf;

                    case ItemID.BouncingShield: //sergeant united shield (SUS)
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.3f;
                        return EModeChange.Buff;


                    case ItemID.PirateStaff:
                        balanceTextKeys = ["ImprovedGroundMinion"/*, "CanDamageMidair"*/];
                        return EModeChange.Buff;

                    case ItemID.CoinGun:
                        balanceTextKeys = ["CoinGun"];
                        return EModeChange.Nerf;

                    #region Old One's Army Tier 2
                    case ItemID.DD2FlameburstTowerT2Popper: // Flameburst Cane
                        balanceTextKeys = ["FlameburstSentry"];
                        return EModeChange.Buff;

                    case ItemID.DD2SquireDemonSword: // brand of inferno
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.2f;
                        return EModeChange.Buff;

                    /*case ItemID.DD2SquireBetsySword:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.9f;
                        return EModeChange.Nerf;*/

                    case ItemID.BookStaff: // tome of inf wisdom
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.1f;
                        return EModeChange.Buff;

                    case ItemID.MonkStaffT1: // sleepy octopod
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.7f;
                        return EModeChange.Buff;

                    case ItemID.MonkStaffT2: //ghastly glaive
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.55f;
                        return EModeChange.Buff;
                    #endregion Old One's Army Tier 2

                    case ItemID.RainbowRod:
                        balanceTextKeys = ["AntiSpam"];
                        return EModeChange.Buff;


                    case ItemID.ChlorophyteSaber:
                        balanceTextKeys = ["Damage", "ChlorophyteSaber"];
                        balanceNumber = 1.25f;
                        return EModeChange.Buff;

                    #region Plantera
                    case ItemID.GrenadeLauncher:
                        balanceTextKeys = ["Speed"];
                        balanceNumber = 1.5f;
                        return EModeChange.Buff;

                    case ItemID.NettleBurst:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.5f;
                        return EModeChange.Buff;

                    case ItemID.PygmyStaff:
                        balanceTextKeys = ["PygmyStaff", "ImprovedGroundMinion"];
                        return EModeChange.Buff;

                    case ItemID.FlowerPow:
                        balanceTextKeys = ["FlowerPow"];
                        return EModeChange.Buff;
                    #endregion Plantera

                    case ItemID.ProximityMineLauncher:
                        balanceTextKeys = ["DynamicUpdating"];
                        return EModeChange.Neutral;

                    #region Dungeon (Common)
                    case ItemID.Keybrand:
                        balanceTextKeys = ["Scale"];
                        extra = "0.3";
                        return EModeChange.Buff;

                    case ItemID.MaceWhip: // Morning Star
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.7f;
                        return EModeChange.Nerf;
                    #endregion Dungeon (Common)

                    #region Dungeon (Rare)
                    case ItemID.TacticalShotgun:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.2f;
                        return EModeChange.Buff;

                    case ItemID.RocketLauncher:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.2f;
                        return EModeChange.Buff;

                    case ItemID.SniperRifle:
                        balanceTextKeys = ["SniperRifle"];
                        return EModeChange.Buff;

                    case ItemID.SpectreStaff:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.7f;
                        return EModeChange.Nerf;

                    case ItemID.PaladinsHammer:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.3f;
                        return EModeChange.Buff;
                    #endregion Dungeon (Rare)

                    #region Dungeon (Biome Chests)
                    case ItemID.PiranhaGun:
                        balanceTextKeys = ["DynamicUpdating"];
                        return EModeChange.Neutral;

                    case ItemID.VampireKnives:
                        balanceTextKeys = ["VampireKnives"];
                        return EModeChange.Nerf;

                    case ItemID.ScourgeoftheCorruptor:
                        balanceTextKeys = ["ScourgeoftheCorruptor"];
                        return EModeChange.Buff;
                    #endregion Dungeon (Biome Chests)

                    case ItemID.ToxicFlask:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.2f;
                        return EModeChange.Buff;

                    #region Golem
                    case ItemID.PossessedHatchet:
                        balanceTextKeys = ["PossessedHatchet"];
                        return EModeChange.Buff;

                    case ItemID.Stynger:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.5f;
                        return EModeChange.Buff;

                    case ItemID.GolemFist:
                        balanceTextKeys = ["GolemFist"];
                        return EModeChange.Buff;
                    #endregion Golem

                    case ItemID.FireworksLauncher: //celebration mk1
                        balanceTextKeys = ["Speed"];
                        balanceNumber = 1.3f;
                        return EModeChange.Buff;

                    #region Martian Madness
                    case ItemID.XenoStaff:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.7f;
                        return EModeChange.Nerf;

                    case ItemID.LaserMachinegun:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.75f;
                        return EModeChange.Nerf;

                    case ItemID.ChargedBlasterCannon:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.8f;
                        return EModeChange.Nerf;
                    #endregion Martian Madness

                    #region Pumpkin Moon
                    case ItemID.StakeLauncher:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.3f;
                        return EModeChange.Buff;

                    case ItemID.CandyCornRifle:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.5f;
                        return EModeChange.Buff;

                    case ItemID.JackOLanternLauncher:
                        balanceTextKeys = ["JackOLanternLauncher"];
                        return EModeChange.Buff;

                    case ItemID.BatScepter:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.8f;
                        return EModeChange.Nerf;
                    #endregion Pumpkin Moon

                    #region Frost Moon
                    case ItemID.Razorpine:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.7f;
                        return EModeChange.Nerf;

                    /*case ItemID.ElfMelter:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.1f;
                        return EModeChange.Buff;*/

                    case ItemID.BlizzardStaff:
                        balanceTextKeys = ["Damage", "Speed"];
                        balanceNumber = 0.7f;
                        return EModeChange.Nerf;

                    /*case ItemID.SnowmanCannon:
                        balanceTextKeys = ["Speed"];
                        balanceNumber = 0.85f;
                        return EModeChange.Nerf;*/

                    /*case ItemID.NorthPole:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.12f;
                        return EModeChange.Buff;*/
                    #endregion Frost Moon

                    #region Old One's Army Tier 3
                    case ItemID.DD2FlameburstTowerT3Popper: // Flameburst Staff
                        balanceTextKeys = ["FlameburstSentry"];
                        return EModeChange.Buff;

                    /*case ItemID.MonkStaffT3: //sky dragon fury
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 1.4f;
                        return EModeChange.Buff;*/

                    case ItemID.DD2BetsyBow: //aerial bane
                        balanceTextKeys = ["AerialBane"];
                        return EModeChange.Nerf;

                    case ItemID.ApprenticeStaffT3: //betsys wrath
                        balanceTextKeys = ["BetsysCurse"];
                        return EModeChange.Nerf;
                    #endregion Old One's Army Tier 3


                    case ItemID.DayBreak:
                        balanceTextKeys = ["MeleeDamageBugFix"];
                        return EModeChange.Neutral;

                    case ItemID.SolarEruption:
                        balanceTextKeys = ["Damage", "MeleeDamageBugFix"];
                        balanceNumber = 1.25f;
                        return EModeChange.Neutral;

                    case ItemID.Phantasm:
                    case ItemID.NebulaArcanum:
                    case ItemID.NebulaBlaze:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.8f;
                        return EModeChange.Nerf;

                    case ItemID.StardustDragonStaff:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.67f;
                        return EModeChange.Nerf;


                    case ItemID.MoonlordTurretStaff:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.5f;
                        return EModeChange.Nerf;

                    case ItemID.RainbowCrystalStaff:
                        balanceTextKeys = ["Damage"];
                        balanceNumber = 0.4f;
                        return EModeChange.Nerf;



                    case ItemID.Zenith:
                        if (WorldSavingSystem.DownedMutant || Fargowiltas.Fargowiltas.CalamityMod != null)
                        {
                            balanceTextKeys = ["ZenithNone"];
                            return EModeChange.Neutral;
                        }
                        else
                        {
                            string bossesToKill = "";
                            if (!WorldSavingSystem.DownedAbom)
                            {
                                bossesToKill += $"{Language.GetTextValue("Mods.FargowiltasSouls.NPCs.AbomBoss.DisplayName")}, ";
                            }
                            bossesToKill += $"{Language.GetTextValue("Mods.FargowiltasSouls.NPCs.MutantBoss.DisplayName")}";

                            balanceTextKeys = ["ZenithHitRate"];
                            extra = bossesToKill;
                            return EModeChange.Nerf;
                        }

                #endregion Weapons

                    #region Sword and Spear Reworks
                    case ItemID.CobaltNaginata:
                        balanceNumber = -1;
                        balanceTextKeys = ["SpearRework", "CobaltNaginataRework"];
                        return EModeChange.Buff;
                    case ItemID.CobaltSword:
                        balanceNumber = 1.25f;
                        balanceTextKeys = ["Speed", "CobaltNaginataRework"];
                        return EModeChange.Buff;
                    case ItemID.MythrilHalberd:
                        balanceNumber = -1;
                        balanceTextKeys = ["SpearRework", "MythrilHalberdRework"];
                        return EModeChange.Buff;
                    case ItemID.MythrilSword:
                        balanceNumber = 1.25f;
                        balanceTextKeys = ["Speed", "MythrilHalberdRework"];
                        return EModeChange.Buff;
                    case ItemID.OrichalcumHalberd:
                        balanceNumber = -1;
                        balanceTextKeys = ["SpearRework", "OrichalcumHalberdRework"];
                        return EModeChange.Buff;
                    case ItemID.OrichalcumSword:
                        balanceNumber = 1.25f;
                        balanceTextKeys = ["Speed", "OrichalcumHalberdRework"];
                        return EModeChange.Buff;
                    case ItemID.PalladiumPike:
                        balanceNumber = -1;
                        extra = "0.4";
                        balanceTextKeys = ["SpearRework", "Scale", "PalladiumPikeRework"];
                        return EModeChange.Buff;
                    case ItemID.PalladiumSword:
                        balanceNumber = 1.25f;
                        extra = "0.4";
                        balanceTextKeys = ["Speed", "Scale", "PalladiumPikeRework"];
                        return EModeChange.Buff;

                    case ItemID.CopperBroadsword:
                    case ItemID.TinBroadsword:
                    case ItemID.IronBroadsword:
                    case ItemID.LeadBroadsword:
                    case ItemID.SilverBroadsword:
                    case ItemID.TungstenBroadsword:
                    case ItemID.GoldBroadsword:
                    case ItemID.PlatinumBroadsword:
                        extra = "0.3";
                        balanceTextKeys = ["Scale"];
                        return EModeChange.Buff;

                    case ItemID.Bladetongue:
                        extra = "0.3";
                        balanceTextKeys = ["Scale"];
                        return EModeChange.Buff;

                    case ItemID.AdamantiteSword:
                        balanceNumber = 1.20f;
                        balanceTextKeys = ["Speed", "AdamantiteMelee"];
                        return EModeChange.Buff;
                    case ItemID.TitaniumSword:
                        balanceNumber = 1.20f;
                        balanceTextKeys = ["Speed", "TitaniumMelee"];
                        return EModeChange.Buff;

                    case ItemID.Spear:
                    case ItemID.Trident:
                    case ItemID.Swordfish:
                    case ItemID.ChlorophytePartisan:
                        balanceNumber = 1;
                        balanceTextKeys = ["SpearRework"];
                        return EModeChange.Buff;

                    case ItemID.AdamantiteGlaive:
                        balanceNumber = 1f;
                        balanceTextKeys = ["SpearRework", "AdamantiteMelee"];
                        return EModeChange.Buff;
                    case ItemID.TitaniumTrident:
                        balanceNumber = 1f;
                        balanceTextKeys = ["SpearRework", "TitaniumMelee"];
                        return EModeChange.Buff;

                    /*case ItemID.Excalibur:
                    case ItemID.TrueExcalibur:
                    case ItemID.Gungnir:
                        balanceNumber = 1.2f;
                        balanceTextKeys = ["Speed", "Damage"];
                        return EModeChange.Buff;*/

                    case ItemID.ObsidianSwordfish:
                        balanceNumber = 1;
                        balanceTextKeys = ["SpearRework"];
                        return EModeChange.Buff;
                    #endregion

                    #region Tools

                    case ItemID.RodofDiscord:
                        balanceTextKeys = ["RodofDiscord"];
                        return EModeChange.Nerf;
                    case ItemID.RodOfHarmony:
                        balanceTextKeys = ["RodOfHarmony"];
                        return EModeChange.Neutral;

                    #endregion Tools

                    #region Armor

                    case ItemID.HallowedGreaves:
                    case ItemID.HallowedHeadgear:
                    case ItemID.HallowedHelmet:
                    case ItemID.HallowedHood:
                    case ItemID.HallowedMask:
                    case ItemID.HallowedPlateMail:
                    case ItemID.AncientHallowedGreaves:
                    case ItemID.AncientHallowedHeadgear:
                    case ItemID.AncientHallowedHelmet:
                    case ItemID.AncientHallowedHood:
                    case ItemID.AncientHallowedMask:
                    case ItemID.AncientHallowedPlateMail:
                        balanceTextKeys = ["HolyDodge"];
                        return EModeChange.Nerf;

                    case ItemID.VortexHelmet:
                    case ItemID.VortexBreastplate:
                    case ItemID.VortexLeggings:
                        balanceTextKeys = ["VortexSet"];
                        return EModeChange.Nerf;

                    case ItemID.NebulaHelmet:
                    case ItemID.NebulaBreastplate:
                    case ItemID.NebulaLeggings:
                        balanceTextKeys = ["NebulaSet"];
                        return EModeChange.Nerf;

                    #endregion Armor

                    #region Events

                    /*case ItemID.PumpkinMoonMedallion:
                        balanceNumber = PumpkinMoonBosses.WAVELOCK;
                        if (WorldSavingSystem.MasochistModeReal)
                        {
                            balanceTextKeys = ["MoonsDrops", "MoonsWaves"];
                            return EModeChange.ReworkNerf;
                        }
                        else
                        {
                            balanceTextKeys = ["MoonsDrops"];
                            return EModeChange.ReworkNerf;
                        }
                    case ItemID.NaughtyPresent:
                        balanceNumber = FrostMoonBosses.WAVELOCK;
                        if (WorldSavingSystem.MasochistModeReal)
                        {
                            balanceTextKeys = ["MoonsDrops", "MoonsWaves"];
                            return EModeChange.ReworkNerf;
                        }
                        else
                        {
                            balanceTextKeys = ["MoonsDrops"];
                            return EModeChange.ReworkNerf;
                        }*/
                    case ItemID.DD2ElderCrystal:
                        balanceTextKeys = ["OOAWaves"];
                        return EModeChange.Neutral;

                    #endregion Events

                    #region Potions

                    case ItemID.WarmthPotion:
                        balanceTextKeys = ["WarmthPotionNerf"];
                        return EModeChange.Nerf;

                    case ItemID.FeatherfallPotion:
                        balanceTextKeys = ["FeatherfallPotionNerf"];
                        return EModeChange.Neutral;

                    case ItemID.ManaRegenerationPotion:
                        balanceTextKeys = ["ManaRegenPotion"];
                        return EModeChange.Neutral;

                    case ItemID.WrathPotion:
                        if (NPC.downedBoss2)
                            return EModeChange.None;
                        balanceTextKeys = ["EarlyPotionsWrath"];
                        return EModeChange.Nerf;
                    case ItemID.RagePotion:
                        if (NPC.downedBoss2)
                            return EModeChange.None;
                        balanceTextKeys = ["EarlyPotionsRage"];
                        return EModeChange.Nerf;
                    case ItemID.InfernoPotion:
                        if (NPC.downedBoss2)
                            return EModeChange.None;
                        balanceTextKeys = ["EarlyPotionsInferno"];
                        return EModeChange.Nerf;


                    case ItemID.IronskinPotion:
                        if (Main.hardMode)
                            return EModeChange.None;
                        balanceTextKeys = ["Ironskin"];
                        return EModeChange.Nerf;

                    #endregion Potions

                    #region Accessories

                    case ItemID.JungleRose:
                        balanceTextKeys = ["JungleRose"];
                        return EModeChange.Buff;

                    case ItemID.CrossNecklace:
                        balanceTextKeys = ["CrossNecklaceNerf"];
                        return EModeChange.Nerf;

                    case ItemID.AvengerEmblem:
                        balanceTextKeys = ["AvengerEmblem"];
                        return EModeChange.Buff;

                    case ItemID.SporeSac:
                        balanceTextKeys = ["SporeSac"];
                        return EModeChange.Buff;

                    #endregion Accessories

                    default:
                        if (ContentSamples.ItemsByType[itemType] is Item item && item.ammo == AmmoID.Bullet && item.shoot == ProjectileID.ChlorophyteBullet)
                        {
                            balanceTextKeys = ["ChlorophyteBullet"];
                            return EModeChange.Nerf;
                        }
                        else if (ContentSamples.ItemsByType[itemType].ModItem == null && (ItemID.Sets.IsDrill[itemType] || ItemID.Sets.IsChainsaw[itemType] || itemType == ItemID.ChlorophyteJackhammer))
                        {
                            balanceTextKeys = ["Speed"];
                            balanceNumber = 1.25f;
                            return EModeChange.Buff;
                        }
                        else if (ContentSamples.ItemsByType[itemType] is Item item2 && item2.buffType == BuffID.Tipsy)
                        {
                            balanceTextKeys = ["Tipsy"];
                            return EModeChange.Nerf;
                        }
                        return EModeChange.None;
                    }
        }

        public static string[] HasEmodeChange(Player player, int itemID)
        {
            string extra = string.Empty;
            float balanceNumber = -1;
            string[] balanceTextKeys = null;
            EModeChange balance = EmodeBalancePerID(itemID, ref balanceNumber, ref balanceTextKeys, ref extra);
            return balance != EModeChange.None ? balanceTextKeys : [];
        }

        public static void BalanceWeaponStats(Player player, Item item, ref StatModifier damage)
        {
            if (!WorldSavingSystem.EternityMode)
                return;
            string extra = string.Empty;
            float balanceNumber = -1;
            string[] balanceTextKeys = null;
            EmodeBalance(ref item, ref balanceNumber, ref balanceTextKeys, ref extra);
            if (balanceTextKeys != null)
            {
                for (int i = 0; i < balanceTextKeys.Length; i++)
                {
                    switch (balanceTextKeys[i])
                    {
                        case "Damage":
                        case "DamageNoTooltip":
                            {
                                damage *= balanceNumber;
                                break;
                            }


                        case "Speed":
                        case "SpeedNoTooltip":
                            {
                                player.FargoSouls().AttackSpeed *= balanceNumber;
                                break;
                            }

                    }
                }
            }
        }
        public enum EModeChange
        {
            None,
            Nerf,
            Buff,
            Neutral,
        }
        public static bool ShouldDisplayTooltip(EModeChange change) => ClientConfig.Instance.ItemBalanceTooltip;
        static void ItemBalance(List<TooltipLine> tooltips, EModeChange change, string key, int amount = 0)
        {
            if (!ShouldDisplayTooltip(change))
                return;
            string hexToUse = change == EModeChange.Buff ? "b3ffb3" : change == EModeChange.Nerf ? "ffb3b3" : "ffffb3";
            string info = Language.GetTextValue($"Mods.FargowiltasSouls.EModeBalance.{key}", amount == 0 ? null : amount);
            tooltips.Add(new TooltipLine(FargowiltasSouls.Instance, $"{change}{key}", $"[s:FargowiltasSouls/EModeIcon] [c/{hexToUse}:{info}]"));
        }

        static void ItemBalance(List<TooltipLine> tooltips, EModeChange change, string key, string extra)
        {
            if (!ShouldDisplayTooltip(change))
                return;
            string hexToUse = change == EModeChange.Buff ? "b3ffb3" : change == EModeChange.Nerf ? "ffb3b3" : "ffffb3";
            string info = Language.GetTextValue($"Mods.FargowiltasSouls.EModeBalance.{key}") + extra;
            tooltips.Add(new TooltipLine(FargowiltasSouls.Instance, $"{change}{key}", $"[s:FargowiltasSouls/EModeIcon] [c/{hexToUse}:{info}]"));
        }

        public static void BalanceTooltips(Item item, ref List<TooltipLine> tooltips)
        {

            if (!WorldSavingSystem.EternityMode)
                return;

            if (!ClientConfig.Instance.ItemBalanceTooltip)
                return;

            //if (item.damage > 0 && (item.ammo == AmmoID.Arrow || item.ammo == AmmoID.Bullet || item.ammo == AmmoID.Dart))
            //{
            //    tooltips.Add(new TooltipLine(Mod, "masoAmmoNerf", "[c/ff0000:Eternity Mode:] Contributes 50% less damage to weapons"));
            //}
            string extra = string.Empty;
            float balanceNumber = -1;
            string[] balanceTextKeys = null;
            EModeChange balance = EmodeBalance(ref item, ref balanceNumber, ref balanceTextKeys, ref extra);

            if (balanceTextKeys != null)
            {
                for (int i = 0; i < balanceTextKeys.Length; i++)
                {
                    switch (balanceTextKeys[i])
                    {
                        case "Damage":
                            {
                                EModeChange change = balanceNumber > 1 ? EModeChange.Buff : balanceNumber < 1 ? EModeChange.Nerf : EModeChange.Neutral;
                                int amount = change == EModeChange.Buff ? (int)Math.Round((balanceNumber - 1f) * 100f) : (int)Math.Round((1f - balanceNumber) * 100f);
                                string key = change == EModeChange.Buff ? "DamagePositive" : "Damage";
                                ItemBalance(tooltips, change, key, amount);
                                break;
                            }

                        case "Speed":
                            {
                                EModeChange change = balanceNumber > 1 ? EModeChange.Buff : balanceNumber < 1 ? EModeChange.Nerf : EModeChange.Neutral;
                                int amount = change == EModeChange.Buff ? (int)Math.Round((balanceNumber - 1f) * 100f) : (int)Math.Round((1f - balanceNumber) * 100f);
                                string key = change == EModeChange.Buff ? "SpeedPositive" : "Speed";
                                ItemBalance(tooltips, change, key, amount);
                                break;
                            }

                        case "Scale":
                            {
                                float scaleNumber = float.Parse(extra, System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture);
                                EModeChange change = scaleNumber > 0 ? EModeChange.Buff : scaleNumber < 1 ? EModeChange.Nerf : EModeChange.Neutral;
                                int amount = (int)Math.Round(scaleNumber * 100f);
                                string key = change == EModeChange.Buff ? "ScalePositive" : "Scale";
                                ItemBalance(tooltips, change, key, amount);
                                break;
                            }

                        case "DamageNoTooltip":
                        case "SpeedNoTooltip":
                        case "ScaleNoTooltip":
                            break;

                        default:
                            {
                                if (!SoulConfig.Instance.WeaponReworks && balanceTextKeys[i] == "SpearRework")
                                    continue;
                                EModeChange change = balance;
                                if (balanceNumber != -1 && balanceTextKeys != null && i == 0)
                                {
                                    ItemBalance(tooltips, change, balanceTextKeys[i], (int)balanceNumber);
                                }
                                else if (extra != string.Empty && balanceTextKeys != null && i == 0 && !balanceTextKeys.Any(k => k == "Scale" || k == "ScaleNoTooltip"))
                                {
                                    ItemBalance(tooltips, change, balanceTextKeys[i], extra);
                                }
                                else
                                {
                                    ItemBalance(tooltips, change, balanceTextKeys[i]);
                                }
                                break;
                            }
                    }
                }
            }
            //TODO: mana pot rework
            /*
            if (item.healMana > 0)
            {
                ItemBalance(tooltips, EModeChange.Neutral, "ManaPots");
            }
            */
            if (SwordGlobalItem.BroadswordRework(item))
            {
                ItemBalance(tooltips, EModeChange.Buff, "SwordRework");
            }
            if (item.shoot > ProjectileID.None && ProjectileID.Sets.IsAWhip[item.shoot])
            {
                /*if (!Main.LocalPlayer.HasEffect<TikiEffect>())
                    ItemBalance(tooltips, EModeChange.ReworkNerf, "WhipSpeed");*/
                ItemBalance(tooltips, EModeChange.Nerf, "WhipStack");
            }
            if (item.prefix is PrefixID.Warding or PrefixID.Guarding && !Main.hardMode)
            {
                ItemBalance(tooltips, EModeChange.Nerf, "DefensePrefix");
            }
            if (item.prefix is PrefixID.Hard or PrefixID.Armored)
            {
                ItemBalance(tooltips, EModeChange.Nerf, "ArmoredPrefix");
            }
            if (item.prefix >= PrefixID.Wild && item.prefix <= PrefixID.Violent)
            {
                ItemBalance(tooltips, EModeChange.Neutral, "ViolentPrefix");
            }
        }
    }
}
