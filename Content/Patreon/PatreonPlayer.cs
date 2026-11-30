using Fargowiltas;
using Fargowiltas.Content.NPCs.DevianttNPC.Vanity;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Patreon.BallisticBanana;
using FargowiltasSouls.Content.Patreon.ParadoxWolf;
using FargowiltasSouls.Content.Patreon.Potato;
using FargowiltasSouls.Content.Patreon.Tiger;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Patreon
{
    public class PatreonPlayer : ModPlayer
    {
        public bool nameMessage;

        #region Name Effects
        public bool Gittle;
        public bool Sasha;
        public bool ManliestDove;
        public bool Cat;
        public bool JojoTheGamer;
        public bool Eight3One;
        public bool Northstrider;
        public bool dolvan;
        public int dolvanDeathTimer;
        public bool Exertype;
        public bool AubreyFlower;
        public bool Ariyah;
        public bool LizzyDragon;
        public bool Closet;
        public bool RunkeyMonkeyy;
        public bool Lumina;
        public bool xolr;
        public bool Caradon;
        public bool threedeadgod;
        public bool giftguy;
        public bool quax;

        public bool GooboSr;
        public bool CryptGirl38;
        public bool Acid;
        public bool Nahp;
        public bool Deni;
        public bool Asmodeus;
        public bool Swagatha;
        public bool Miyabi;
        public bool Toad;


        public int LuminaPotionStacks;
        public int MiyabiDashBuffTimer;
        #endregion

        #region Items
        public bool RoombaPet;
        public bool FishMinion;
        public bool CompOrb;
        public int CompOrbDrainCooldown;
        public bool DovePet;
        public bool KingSlimeMinion;
        public bool WolfDashing;
        public bool PiranhaPlantMode;
        public bool PrimeMinion;
        public bool Crimetroid;
        public bool ROB;
        public bool ChibiiRemii;
        public bool RazorContainer;
        public int RazorCD;
        public bool TouhouBuff;
        public bool DragonSupport;
        public bool TigerFood;
        public bool Dartslinger;
        #endregion

        public override void SaveData(TagCompound tag)
        {
            base.SaveData(tag);

            string name = "PatreonSaves" + Player.name;
            var PatreonSaves = new List<string>();

            if (PiranhaPlantMode) PatreonSaves.Add("PiranhaPlantMode");

            tag.Add(name, PatreonSaves);
        }

        public override void LoadData(TagCompound tag)
        {
            base.LoadData(tag);

            string name = "PatreonSaves" + Player.name;
            IList<string> PatreonSaves = tag.GetList<string>(name);

            PiranhaPlantMode = PatreonSaves.Contains("PiranhaPlantMode");
        }

        public override void ResetEffects()
        {
            Gittle = false;
            RoombaPet = false;
            Sasha = false;
            FishMinion = false;
            CompOrb = false;
            ManliestDove = false;
            DovePet = false;
            Cat = false;
            KingSlimeMinion = false;
            WolfDashing = false;
            JojoTheGamer = false;
            Crimetroid = false;
            ROB = false;
            PrimeMinion = false;
            ChibiiRemii = false;
            Northstrider = false;
            RazorContainer = false;
            TouhouBuff = false;
            DragonSupport = false;
            TigerFood = false;
            dolvan = false;
            Dartslinger = false;
            Exertype = false;
            GooboSr = false;
            CryptGirl38 = false;
            Acid = false;
            Nahp = false;
            Deni = false;
            Asmodeus = false;
            Swagatha = false;
            Miyabi = false;
            Toad = false;

            lastNeedsAfterimage = needsAfterimage;
            needsAfterimage = false;

            AubreyFlower = false;
            Ariyah = false;
            LizzyDragon = false;
            Closet = false;
            RunkeyMonkeyy = false;
            Lumina = false;
            xolr = false;
            Caradon = false;
            threedeadgod = false;
            giftguy = false;
            quax = false;

            if (!FargoUtils.AnyBossAlive())
                Lumina_ResetPotionStacks(Player);
        }

        public override void OnEnterWorld()
        {
            nameMessage = true;
        }

        public override void PostUpdateMiscEffects()
        {
            if (CompOrbDrainCooldown > 0)
                CompOrbDrainCooldown -= 1;
            if (RazorCD > 0)
                RazorCD--;
            if (MiyabiDashBuffTimer > 0)
                MiyabiDashBuffTimer--;

            bool nameFound = true;

            switch (Player.name)
            {
                case "iverhcamer":
                    Gittle = true;
                    Player.pickSpeed -= .15f;
                    //shine effect
                    Lighting.AddLight(Player.Center, 0.8f, 0.8f, 0);
                    break;
                case "Sasha":
                    Sasha = true;

                    Player.lavaImmune = true;
                    Player.fireWalk = true;
                    Player.buffImmune[BuffID.OnFire] = true;
                    Player.buffImmune[BuffID.CursedInferno] = true;
                    Player.buffImmune[BuffID.Burning] = true;
                    break;
                case "Dove":
                    ManliestDove = true;
                    break;
                case "cat":
                    Cat = true;

                    if (NPC.downedMoonlord)
                    {
                        Player.maxMinions += 4;
                    }
                    else if (Main.hardMode)
                    {
                        Player.maxMinions += 2;
                    }

                    Player.GetDamage(DamageClass.Summon) += Player.maxMinions * 0.5f;
                    break;
                case "VirtualDefender":
                    JojoTheGamer = true;
                    break;
                case "Northstrider":
                    Northstrider = true;

                    Player.wingsLogic = 3;
                    Player.wings = 3;

                    Player.wingTimeMax = 100;
                    Player.wingAccRunSpeed = 9f;
                    Player.wingRunAccelerationMult = 9f;
                    break;
                case "Eight3One":
                    Eight3One = true;
                    break;
                case "dolvan":
                    dolvan = true;
                    Player.statDefense.FinalMultiplier *= 0;
                    if (Player.active && !Player.dead)
                    {
                        dolvanDeathTimer++;
                    }
                    if (dolvanDeathTimer >= 60 * 60 * 5)//5 minutes
                    {
                        dolvanDeathTimer = 0;
                        Projectile p = Projectile.NewProjectileDirect(Player.GetSource_Death(), Player.Center, Vector2.Zero, ProjectileID.Bomb, 80, 5, Player.whoAmI);
                        p.timeLeft = 3;
                        Player.KillMe(PlayerDeathReason.ByProjectile(Player.whoAmI, p.whoAmI), 10000, Player.direction);
                    }

                    Player.AddBuff(BuffID.Poisoned, 2);
                    Player.AddBuff(BuffID.Darkness, 2);
                    Player.AddBuff(BuffID.Cursed, 2);
                    Player.AddBuff(BuffID.OnFire, 2);
                    Player.AddBuff(BuffID.Bleeding, 2);
                    Player.AddBuff(BuffID.Confused, 2);
                    Player.AddBuff(BuffID.Slow, 2);
                    Player.AddBuff(BuffID.Weak, 2);
                    Player.AddBuff(BuffID.Silenced, 2);
                    Player.AddBuff(BuffID.BrokenArmor, 2);
                    Player.AddBuff(BuffID.Suffocation, 2);
                    Player.AddBuff(ModContent.BuffType<OceanicSealBuff>(), 2);
                    break;
                case "Dartslinger":
                    Dartslinger = true;
                    break;
                case "Exertype":
                    Exertype = true;
                    break;
                case "Sayaka":
                    AubreyFlower = true;
                    Player.lifeRegen += 4;
                    break;
                case "Ariyah":
                    Ariyah = true;
                    break;
                case "lizzy":
                    LizzyDragon = true;
                    break;
                case "closet":
                    Closet = true;
                    break;
                case "RunkeyMonkeyy":
                    RunkeyMonkeyy = true;
                    break;
                case "Lumina":
                    Lumina = true;
                    break;
                case "xolr":
                    xolr = true;
                    break;
                case "Caradon":
                    Caradon = true;

                    Player.GetDamage(DamageClass.Generic) += 0.15f;
                    Player.GetCritChance(DamageClass.Generic) += 15;
                    Player.endurance += 0.15f;
                    Player.GetArmorPenetration(DamageClass.Generic) += 10f;
                    Player.fishingSkill += 20;
                    Player.GetAttackSpeed(DamageClass.Melee) += 0.2f;
                    Player.maxMinions += 1;
                    Player.maxTurrets += 1;
                    Player.whipRangeMultiplier += 0.15f;
                    Player.longInvince = true;
                    Player.pStone = true;
                    Player.shinyStone = true;
                    Player.ammoCost80 = true;
                    if (NPC.downedSlimeKing || NPC.downedBoss1)
                    {
                        Player.accDivingHelm = true;
                        Player.accFlipper = true;
                    }
                    if (Main.hardMode)
                    {
                        Player.accRunSpeed = Math.Max(Player.accRunSpeed, 6.75f);
                        Player.rocketBoots = Player.vanityRocketBoots = ArmorIDs.RocketBoots.TerrasparkBoots;
                        Player.moveSpeed += 0.08f;
                        Player.iceSkate = true;
                        Player.waterWalk = true;
                        Player.fireWalk = true;
                        Player.lavaMax += 420;
                        Player.lavaRose = true;
                    }
                    if (NPC.downedPlantBoss)
                    {
                        Player.discountEquipped = true;
                        Player.hasLuckyCoin = true;
                        Player.goldRing = true;
                    }
                    break;
                case "3deadgod":
                    threedeadgod = true;

                    Player.GetDamage(DamageClass.Generic) -= 0.2f;
                    Player.GetCritChance(DamageClass.Generic) -= 20;
                    Player.statDefense -= 15;
                    Player.endurance -= 0.1f;
                    Player.manaCost += 0.2f;
                    Player.GetAttackSpeed(DamageClass.Melee) -= 0.15f;
                    break;
                case "giftguy":
                    giftguy = true;
                    break;
                case "quax":
                    quax = true;
                    Player.maxMinions += 1;
                    Player.AddBuff(BuffID.Featherfall, 2);
                    Lighting.AddLight(Player.Center, 1f, 0.4f, 0);
                    break;
                case "Goobo Sr.":
                    GooboSr = true;
                    Player.GetDamage(DamageClass.Ranged) += 0.1f;
                    Player.GetCritChance(DamageClass.Ranged) += 5;
                    break;
                case "CryptGirl38":
                    CryptGirl38 = true;
                    Player.GetDamage(DamageClass.Summon) -= 0.5f;
                    break;
                case "Acid":
                    Acid = true;
                    Player.GetDamage(DamageClass.Summon) += 0.1f;
                    Player.maxMinions += 3;
                    Player.maxTurrets += 3;
                    Player.aggro -= 400;
                    break;
                case "Nahp":
                    Nahp = true;
                    Player.moveSpeed += 0.1f;
                    Player.GetCritChance(DamageClass.Generic) += 7;
                    break;
                case "Deni":
                    Deni = true;
                    Player.npcTypeNoAggro[NPCID.Demon] = true;
                    Player.npcTypeNoAggro[NPCID.VoodooDemon] = true;
                    break;
                case "Asmodeus":
                    Asmodeus = true;
                    Player.GetDamage(DamageClass.Magic) += (int)(Player.statManaMax2 / 10) * 0.01f;
                    break;
                case "Swagatha":
                    Swagatha = true;
                    break;
                case "Hoshimi Miyabi": // get yo big ass ears out of the caption GOD
                    Miyabi = true;
                    if (Player.dashDelay == -1)
                        MiyabiDashBuffTimer = 120;
                    if (MiyabiDashBuffTimer > 0)
                    {
                        Player.GetDamage(DamageClass.Melee) += 0.2f;
                        Player.GetCritChance(DamageClass.Melee) += 5;
                        Player.GetAttackSpeed(DamageClass.Melee) += 0.1f;
                    }
                    break;
                case "Toad":
                    Toad = true;
                    break;
                default:
                    nameFound = false;
                    break;
                    
            }

            if (nameMessage)
            {
                nameMessage = false;
                if (nameFound)
                {
                    string text = Language.GetTextValue($"Mods.{Mod.Name}.Message.PatreonNameEffect");
                    Main.NewText($"{text}, {Player.name}!");
                }
            }

            if (CompOrb && Player.itemAnimation > 0)
            {
                Player.manaRegenDelay = Player.maxRegenDelay;
            }

            if (Ariyah)
            {
                needsAfterimage = true;
                numAfterImages = 6;
                afterimageColor1 = Color.Purple;
                afterimageColor2 = Color.HotPink;
                afterImageInterval = 2;
            }

            if (CryptGirl38)
            {
                needsAfterimage = true;
                numAfterImages = 6;
                afterimageColor1 = new Color(190, 13, 255);
                afterImageInterval = 2;
            }

            if (Nahp)
            {
                needsAfterimage = true;
                numAfterImages = 6;
                afterimageColor1 = Color.DarkViolet;
                afterImageInterval = 2;
            }

            if (Miyabi)
            {
                needsAfterimage = true;
                numAfterImages = 6;
                afterimageColor1 = new Color(51, 85, 132);
                afterImageInterval = 2;
            }

            if (Exertype)
            {
                needsAfterimage = true;
                numAfterImages = 5;
                afterimageColor1 = Color.HotPink;
                afterimageColor2 = Color.Orange;

                Player.RemoveAllGrapplingHooks();

                if (Player.controlHook && Player.releaseHook)
                {
                    Vector2 pointPoisition = default;
                    pointPoisition.X = Main.mouseX + Main.screenPosition.X;
                    if (Player.gravDir == 1f)
                    {
                        pointPoisition.Y = Main.mouseY + Main.screenPosition.Y - Player.height;
                    }
                    else
                    {
                        pointPoisition.Y = Main.screenPosition.Y + Main.screenHeight - Main.mouseY;
                    }
                    pointPoisition.X -= Player.width / 2;
                    Player.LimitPointToPlayerReachableArea(ref pointPoisition);
                    if (!(pointPoisition.X > 50f) || !(pointPoisition.X < Main.maxTilesX * 16 - 50) || !(pointPoisition.Y > 50f) || !(pointPoisition.Y < Main.maxTilesY * 16 - 50))
                    {
                        return;
                    }
                    int num = (int)(pointPoisition.X / 16f);
                    int num2 = (int)(pointPoisition.Y / 16f);
                    if (Main.tile[num, num2].WallType == WallID.LihzahrdBrickUnsafe && !NPC.downedPlantBoss && (Main.remixWorld || num2 > Main.worldSurface) || Collision.SolidCollision(pointPoisition, Player.width, Player.height))
                    {
                        return;
                    }
                    Player.Teleport(pointPoisition, 1);
                    NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Player.whoAmI, pointPoisition.X, pointPoisition.Y, 1);

                    int index = Main.rand.Next(FargowiltasSouls.DebuffIDs.Count);
                    Player.AddBuff(FargowiltasSouls.DebuffIDs[index], 600);
                }
            }
        }

        public override void ModifyNursePrice(NPC nurse, int health, bool removeDebuffs, ref int price)
        {
            // Remove Nurse's vanilla price scaling
            if (LizzyDragon)
            {
                int vanillaPriceMult = 1;
                if (NPC.downedGolemBoss)
                    vanillaPriceMult = 200;
                else if (NPC.downedPlantBoss)
                    vanillaPriceMult = 150;
                else if (NPC.downedMechBossAny)
                    vanillaPriceMult = 100;
                else if (Main.hardMode)
                    vanillaPriceMult = 60;
                else if (NPC.downedBoss3 || NPC.downedQueenBee)
                    vanillaPriceMult = 25;
                else if (NPC.downedBoss2)
                    vanillaPriceMult = 10;
                else if (NPC.downedBoss1)
                    vanillaPriceMult = 3;
                price /= vanillaPriceMult;
            }
        }

        public override void ModifyStartingInventory(IReadOnlyDictionary<string, List<Item>> itemsByMod, bool mediumCoreDeath)
        {
            if (!mediumCoreDeath && Player.name.Equals("RunkeyMonkeyy", StringComparison.OrdinalIgnoreCase))
            {
                itemsByMod["Terraria"].RemoveAll(item => item.type == ItemID.CopperShortsword);
                itemsByMod["Terraria"].RemoveAll(item => item.type == ItemID.IronShortsword);
                itemsByMod["Terraria"].Insert(0, new Item(ItemID.BladeofGrass));
            }
        }
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            if (!mediumCoreDeath)
            {
                //post update does not run before this, do not check patreon bools it wont work
                if (Player.name.Equals("Dartslinger", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Blowpipe, prefix: PrefixID.Unreal);
                    yield return new Item(ItemID.PoisonDart, 500);
                    yield return new Item(ItemID.GlommerPetItem);
                }
                if (Player.name.Equals("Sayaka", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Katana, prefix: PrefixID.Legendary);
                }
                if (Player.name.Equals("Ariyah", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.CapricornMask);
                    yield return new Item(ItemID.CapricornChestplate);
                    yield return new Item(ItemID.CapricornLegs);
                    yield return new Item(ItemID.PartyHairDye);
                    yield return new Item(ItemID.PumpkingPetItem);
                    yield return new Item(ItemID.HandOfCreation);
                }
                if (Player.name.Equals("RunkeyMonkeyy", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Grasshopper, 3000);
                }
                if (Player.name.Equals("Goobo Sr.", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Boomstick);
                    yield return new Item(ItemID.Tabi);
                    yield return new Item(ItemID.KingSlimeMask);
                }
                if (Player.name.Equals("CryptGirl38", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.LavaFishingHook);
                    yield return new Item(ItemID.GoldGoldfish);

                    yield return new Item(ModContent.ItemType<MatthewVanity>());
                    yield return new Item(ModContent.ItemType<Bloodress>());
                    yield return new Item(ModContent.ItemType<ShowtimeBow>());
                    yield return new Item(ModContent.ItemType<ChibiHat>());
                }
                if (Player.name.Equals("Acid", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.PapyrusScarab);
                    yield return new Item(ItemID.FleshMask);
                    yield return new Item(ItemID.AcidDye);

                    yield return new Item(ModContent.ItemType<TouhouStaff>());
                }
                if (Player.name.Equals("Nahp", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Tabi);
                    yield return new Item(ItemID.WhiteLunaticHood);
                    yield return new Item(ItemID.WhiteLunaticRobe);
                    yield return new Item(ItemID.PrinceCape);
                    yield return new Item(ItemID.PurpleandBlackDye, 3);
                }
                if (Player.name.Equals("Asmodeus", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.FoodBarbarianWings);
                }
                if (Player.name.Equals("Swagatha", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.PlatinumCoin, 3000);
                    yield return new Item(ItemID.PiggyBank);
                }
                if (Player.name.Equals("Hoshimi Miyabi", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.Katana);
                    yield return new Item(ItemID.WispinaBottle);
                }
                if (Player.name.Equals("Toad", StringComparison.OrdinalIgnoreCase))
                {
                    yield return new Item(ItemID.MushroomHat);
                    yield return new Item(ItemID.MushroomVest);
                    yield return new Item(ItemID.MushroomPants);
                }
            }
        }
        public static void AddDash_Eight3One(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.FargoDash = DashManager.DashType.Crystal;
            modPlayer.CrystalAssassinDiagonal = true;
        }

        public static void Xolr_CheckBaseDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            bool justDashed = modPlayer.XolrDashActive && player.dashType == 1 && modPlayer.xolrDashDelay == 0 && player.dashDelay == -1;
            modPlayer.xolrDashDelay = player.dashDelay;

            if (!justDashed)
                return;

            if (Main.rand.NextFloat() < 0.01f)
            {
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(player.position, player.width, player.height, DustID.Confetti, player.velocity.X * 0.3f, player.velocity.Y * 0.3f);

                FargoSoulsPlayer.Squeak(player.Center, 1f); 

                LocalizedText deathText = Language.GetText("Mods.FargowiltasSouls.DeathMessage.XolrInstakill");
                player.KillMe(PlayerDeathReason.ByCustomReason(deathText.ToNetworkText(player.name)), 10000, player.direction);

            }

        }

        public static void Lumina_ConsumePotion(Player player)
        {
            if (player.Patreon().Lumina)
            {
                player.Patreon().LuminaPotionStacks += 1;
            }
        }
        public static void Lumina_GetHealValue(Player player, ref int healValue)
        {
            if (player.Patreon().Lumina && player.Patreon().LuminaPotionStacks > 1)
            {
                healValue = (int)Math.Ceiling(healValue * Math.Pow(2f / 3, player.Patreon().LuminaPotionStacks - 1));
            }
        }
        public static void Lumina_ResetPotionStacks(Player player)
        {
            if (player.Patreon().Lumina)
                player.Patreon().LuminaPotionStacks = 0;
        }
        public override void UpdateDead()
        {
            Lumina_ResetPotionStacks(Player);
        }

        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (SoulConfig.Instance.PatreonDragon && attempt.inLava && attempt.CanFishInLava
                && Main.hardMode && attempt.legendary && !attempt.crate && Main.rand.NextBool(6))
            {
                // 1/4 should be the chance to equalize with the other drops theoretically
                // in testing i got way more of them than other drops though, so reduced to 1/6
                itemDrop = ModContent.ItemType<DragonSupportStaff>();
                return;
            }
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (CompOrb && CompOrbDrainCooldown <= 0 && item.DamageType != DamageClass.Magic && item.DamageType != DamageClass.Summon)
            {
                CompOrbDrainCooldown = 15;
                float reduce = 1f;
                float mult = 1f;
                CombinedHooks.ModifyManaCost(Player, item, ref reduce, ref mult);
                int cost = (int)(10 * reduce * mult);
                if (Player.CheckMana(item, cost, true, false))
                    Player.manaRegenDelay = Player.maxRegenDelay;
            }
            if (Eight3One && Main.rand.NextBool(20))
                target.AddBuff(ModContent.BuffType<LightningRodBuff>(), 60);
            if (AubreyFlower && item.CountsAsClass<MeleeDamageClass>())
                target.AddBuff(BuffID.Wet, 60 * Main.rand.Next(5, 11));
            if (Ariyah)
                target.AddBuff(BuffID.GelBalloonBuff, 120);
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (CompOrb && CompOrbDrainCooldown <= 0 && proj.DamageType != DamageClass.Magic && proj.DamageType != DamageClass.Summon)
            {
                CompOrbDrainCooldown = 15;
                float reduce = 1f;
                float mult = 1f;
                CombinedHooks.ModifyManaCost(Player, Player.HeldItem, ref reduce, ref mult);
                int cost = (int)(10 * reduce * mult);
                if (Player.CheckMana(Player.HeldItem, cost, true, false))
                    Player.manaRegenDelay = Player.maxRegenDelay;
            }
            if (Eight3One && Main.rand.NextBool(20))
                target.AddBuff(ModContent.BuffType<LightningRodBuff>(), 60);
            if (AubreyFlower && proj.DamageType.CountsAsClass(DamageClass.Melee))
                target.AddBuff(BuffID.Wet, 60 * Main.rand.Next(5, 11));

            if (Ariyah)
                target.AddBuff(BuffID.GelBalloonBuff, 120);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Gittle)
            {
                if (Main.rand.NextBool(10))
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];

                        if (Vector2.Distance(target.Center, npc.Center) < 50)
                        {
                            npc.AddBuff(BuffID.Venom, 300);
                        }
                    }
                }

                if (Fargowiltas.Fargowiltas.CalamityMod != null)
                {
                    target.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
                }
            }
            if (Ariyah)
            {
                target.AddBuff(BuffID.GelBalloonBuff, 300);
            }
            if (GooboSr && hit.DamageType == DamageClass.Ranged)
            {
                target.AddBuff(BuffID.Slimed, 300);

                if (Main.rand.Next(7) == 0)
                {
                    target.AddBuff(BuffID.CursedInferno, 300);
                }
            }
            if (Nahp && hit.DamageType == DamageClass.Ranged && Main.rand.Next(7) == 0)
            {
                target.AddBuff(BuffID.ShadowFlame, 300);
            }
            if (Asmodeus)
            {
                target.AddBuff(BuffID.OnFire3, 300);
            }
            if (Miyabi && hit.DamageType == DamageClass.Melee)
            {
                target.AddBuff(BuffID.Frostburn, 300);
            }
        }

        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (CompOrb && item.DamageType != DamageClass.Magic && item.DamageType != DamageClass.Summon)
            {
                modifiers.FinalDamage *= 1.17f;

                if (Player.manaSick)
                    modifiers.FinalDamage *= 1f - Player.manaSickReduction;
            }
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (CompOrb && proj.DamageType != DamageClass.Magic && proj.DamageType != DamageClass.Summon)
            {
                modifiers.FinalDamage *= 1.17f;

                if (Player.manaSick)
                    modifiers.FinalDamage *= 1f - Player.manaSickReduction;
            }
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            OnHitByEither();
        }

        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            OnHitByEither();
        }

        private void OnHitByEither()
        {
            if (PiranhaPlantMode)
            {
                int index = Main.rand.Next(FargowiltasSouls.DebuffIDs.Count);
                Player.AddBuff(FargowiltasSouls.DebuffIDs[index], 180);
            }

            if (Exertype && Main.rand.NextBool(10))
            {
                Vector2 pos = Player.position;

                Vector2 teleportPos = pos + Main.rand.NextVector2Circular(500 * 16, 500 * 16);

                while (Collision.SolidCollision(teleportPos, Player.width, Player.height) && teleportPos.X > 50 && teleportPos.X < (double)(Main.maxTilesX * 16 - 50) && teleportPos.Y > 50 && teleportPos.Y < (double)(Main.maxTilesY * 16 - 50))
                {
                    teleportPos = pos + Main.rand.NextVector2Circular(500 * 16, 500 * 16);
                }

                Player.Teleport(teleportPos, TeleportationStyleID.RodOfDiscord);
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Player.whoAmI, teleportPos.X, teleportPos.Y, 1);

                for (int i = 0; i < 3; i++)
                {
                    int index = Main.rand.Next(FargowiltasSouls.DebuffIDs.Count);
                    Player.AddBuff(FargowiltasSouls.DebuffIDs[index], 600);
                }
            }
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (SoulConfig.Instance.PatreonWolf)
            {
                if (damageSource.TryGetCausingEntity(out Entity entity) && entity is NPC npc && npc.active && npc.type == NPCID.Wolf)
                {
                    Item.NewItem(Player.GetSource_Death(), Player.Hitbox, ModContent.ItemType<ParadoxWolfSoul>());
                }
            }
            if ((Player.numberOfDeathsPVP + Player.numberOfDeathsPVE) % 5 == 0 && Player.numberOfDeathsPVP + Player.numberOfDeathsPVE > 0 && dolvan)
            {
                Main.NewText("[c/a80000:" + Language.GetTextValue("Mods.FargowiltasSouls.Message.DolvanSorry") + "]");
            }
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            base.HideDrawLayers(drawInfo);

            if (WolfDashing) //dont draw player during dash
            {
                foreach (var layer in PlayerDrawLayerLoader.Layers)
                {
                    layer.Hide();
                }
            }
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (RazorContainer)
            {
                for (int i = 0; i < Main.projectile.Length; i++)
                {
                    Projectile projectile = Main.projectile[i];

                    if (projectile.TypeAlive<RazorBlade>() && hitbox.Distance(projectile.Center) < 100)
                    {
                        if (Player.whoAmI == projectile.owner)
                        {
                            RazorBlade.Launch(Player, projectile);
                        }
                    }
                }
            }
        }
        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (Dartslinger && (item.ammo == AmmoID.Dart || item.useAmmo == AmmoID.Dart))
            {
                damage *= 1.15f;
            }
            base.ModifyWeaponDamage(item, ref damage);

            if (RunkeyMonkeyy && item.type == ItemID.BladeofGrass)
            {
                damage *= 1.1f;
            }

        }

        public override void ModifyLuck(ref float luck)
        {
            if (Caradon)
                luck += 0.2f;
        }

        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (Caradon)
                mult *= 0.7f;
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            Player drawPlayer = drawInfo.drawPlayer;
        }

        //AFTER IMAGE HELL
        private static bool drawingAfterimage = false;
        private static Color afterimageColor = default; //what is being drawn actively
        private static Color afterimageColor1 = default; //saved color 1
        private static Color afterimageColor2 = default; //saved color 2
        private List<float> afterimageRotations = [];
        private List<Vector2> afterimagePositions = [];
        private List<Vector2> afterimageOrigins = [];
        private const int MaxAfterimageLength = 20; //Total maximum length, no individual effect can go above it
        private int numAfterImages;
        private static int afterImageInterval = 1;

        public bool needsAfterimage = false;
        private bool lastNeedsAfterimage = false; //needed bacause checked too early compared to when it's set

        public override void Initialize()
        {
            afterimageRotations = new List<float>();
            afterimagePositions = new List<Vector2>();
            afterimageOrigins = new List<Vector2>();
        }

        public override void PreUpdateBuffs()
        {
            if (!Main.dedServ)
            {
                if (!lastNeedsAfterimage)
                {
                    afterimagePositions.Clear();
                    afterimageRotations.Clear();
                    afterimageOrigins.Clear();
                    return;
                }

                Vector2 pos = Player.position;
                pos.Y += Player.gfxOffY;
                afterimagePositions.Add(pos);
                afterimageRotations.Add(Player.fullRotation);
                afterimageOrigins.Add(Player.fullRotationOrigin);

                if (afterimagePositions.Count > MaxAfterimageLength || afterimagePositions.Count > numAfterImages)
                {
                    afterimagePositions.RemoveAt(0);
                    afterimageRotations.RemoveAt(0);
                    afterimageOrigins.RemoveAt(0);
                }
            }
        }

        private static void On_LegacyPlayerRenderer_DrawPlayerFull(On_LegacyPlayerRenderer.orig_DrawPlayerFull orig, LegacyPlayerRenderer self, Camera camera, Player drawPlayer)
        {
            SpriteBatch spriteBatch = camera.SpriteBatch;

            try
            {
                if (drawPlayer.TryGetModPlayer(out PatreonPlayer modPlayer) &&
                    modPlayer.needsAfterimage)
                {
                    SamplerState samplerState = camera.Sampler;
                    if (drawPlayer.mount.Active && drawPlayer.fullRotation != 0f)
                    {
                        samplerState = LegacyPlayerRenderer.MountedSamplerState;
                    }

                    spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, samplerState, DepthStencilState.None, camera.Rasterizer, null, camera.GameViewMatrix.TransformationMatrix);

                    drawingAfterimage = true;
                    var count = modPlayer.afterimagePositions.Count;
                    //Only draw every second position
                    for (var i = 1; i <= count; i += afterImageInterval)
                    {
                        //Assign a color to afterimageColor here
                        if (afterimageColor2 == default || i % (afterImageInterval * 2) == 0) //switch off colors if set
                        {
                            afterimageColor = afterimageColor1;
                        }
                        else
                        {
                            afterimageColor = afterimageColor2;
                        }

                        self.DrawPlayer(camera, drawPlayer, modPlayer.afterimagePositions[i], modPlayer.afterimageRotations[i], modPlayer.afterimageOrigins[i], (float)(1 - (i / (float)(count + 1))));
                    }
                }
            }
            finally
            {
                if (drawingAfterimage)
                {
                    spriteBatch.End();
                }
                drawingAfterimage = false;
            }

            orig(self, camera, drawPlayer);
        }

        private static void On_PlayerDrawLayers_DrawPlayer_RenderAllLayers(On_PlayerDrawLayers.orig_DrawPlayer_RenderAllLayers orig, ref PlayerDrawSet drawinfo)
        {
            //Runs within LegacyPlayerRenderer.DrawPlayer
            if (drawingAfterimage)
            {
                for (int i = 0; i < drawinfo.DrawDataCache.Count; i++)
                {
                    var data = drawinfo.DrawDataCache[i];
                    data.color = afterimageColor;
                    drawinfo.DrawDataCache[i] = data;
                }
            }

            orig(ref drawinfo);
        }

        public override void Load()
        {
            On_LegacyPlayerRenderer.DrawPlayerFull += On_LegacyPlayerRenderer_DrawPlayerFull;
            On_PlayerDrawLayers.DrawPlayer_RenderAllLayers += On_PlayerDrawLayers_DrawPlayer_RenderAllLayers;
        }

    }
}