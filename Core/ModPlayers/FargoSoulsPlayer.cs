using Fargowiltas;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Achievements.Boss;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Expert;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Armor.Eridanus;
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Content.Items.Dyes;
using FargowiltasSouls.Content.Patreon;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Accessories.PureHeart;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Content.UI.SoulToggler;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;
using Terraria.ModLoader.IO;
using static FargowiltasSouls.Core.Systems.DashManager;

namespace FargowiltasSouls.Core.ModPlayers
{
    public partial class FargoSoulsPlayer : ModPlayer
    {
        public SoulToggleBackend Toggler = new();

        public Dictionary<AccessoryEffect, bool> TogglesToSync = [];

        public Dictionary<int, AccessoryEffect> SkillsToSync = [];

        public List<AccessoryEffect> disabledToggles = [];

        public List<BaseEnchant> EquippedEnchants = [];

        public bool HasEquippedSkill;

        public Vector2 SandsOfTimePosition;
        public int SandsOfTimeChannel;
        public int SandsOfTimeMapFrame;

        public bool IsStandingStill;
        public float AttackSpeed;
        /// <summary>
        /// Caches the attack speed every frame. Ensures that attack speed is properly calculated for any given place during the update loop, by retrieving the last frame's speed otherwise.
        /// </summary>
        public float CachedAttackSpeed;
        public float UseTimeDebt;
        public float WingTimeModifier = 1f;

        public bool FreeEaterSummon = true;
        public int MushroomBounceCD;

        public bool RustRifleReloading = false;
        public float RustRifleReloadZonePos = 0;
        public float RustRifleTimer = 0;

        public int ArmorTailFrameCounter;
        public int ArmorTailFrame;

        public int SquirrelRunTimer;
        public int SquirrelJumpTimer;
        public bool BrambleArmor;
        public int BrambleCooldown;
        public int OldRunDirection;

        public bool AdeptArmor;

        public int LeashHit;

        public int EgyptianFlailCD = 0;
        public int SKSCancelTimer;

        public int The22Incident;
        public bool DevianttIntroduction = false;

        public bool SpawnedCoffinGhost = false;
        public bool IsGrabbedBySpirit = false;
        public int BandageFrameCounter;
        public int BandageFrame;
        public bool Grappled = false;

        public float LockedMana = 0;

        public bool shouldShoot;
        public int useDirection = -1;
        public float useRotation = 0;
        public int swingDirection = -1;

        public static Item? ApprenticeSupportItem;
        public int ApprenticeItemUse;

        public bool FossilQuickswap;
        public bool SpectreQuickswap;
        public bool GoldQuickswap;
        public bool StardustQuickswap;
        public bool GuttedQuickswap;


        public Dictionary<int, bool> KnownBuffsToPurify = [];

        public bool Toggler_OpenAllTabs = false;
        public bool Toggler_ExtraAttacksDisabled = false;
        public bool Toggler_MinionsDisabled = false;
        public bool Toggler_ExtraJumpsDisabled = false;
        public int ToggleRebuildCooldown = 0;
        public int EmodeToggleCooldown = 0;
        public TogglerSettingState Toggler_HoveredState = TogglerSettingState.None;
        public bool Toggler_HoverBuffer = false;

        public bool UsingAnkh => Player.HeldItem.type == ModContent.ItemType<AccursedAnkh>() && Player.ItemAnimationActive;
        public bool ImmuneToDamage =>
            BetsyDashing ||
            GoldShell ||
            Player.GetCooldown<SpectreEffect>() > 0;

        public bool IsStillHoldingInSameDirectionAsMovement
            => (Player.velocity.X > 0 && Player.controlRight)
            || (Player.velocity.X < 0 && Player.controlLeft)
            || Player.dashDelay < 0
            || IsDashingTimer > 0;

        //grapple check needed because grapple state extends dash state forever
        public bool IsInADashState
            => (Player.dashDelay == -1 || IsDashingTimer > 0 || ValhallaVerticalDashing > 0) && Player.grapCount <= 0;

        public bool BossAliveLastFrame = false;

        /// <summary>
        /// The mouse position of the local player. Automatically synced to other multiplayer clients every 20 frames, but it can also be synced manually by calling <see cref="SyncLocalMousePosition"/>, for when a projectile is shot for example. <br/>
        /// Range is automatically clamped within a 1920x1080 screen to prevent things like the multiple monitor Zenith bug. <br/>
        /// <paramref name="minDistance"/> is the minimum distance away from the player center the position must be. You'll want to set this for holdouts if they constantly rotate when the mouse is near the player.
        /// </summary>
        public Vector2 GetLocalMousePosition(int minDistance = 0)
        {
            if (LocalMousePosition.Distance(Player.Center) < minDistance)
                return Player.Center + new Vector2(minDistance, 0).RotatedBy(Player.SafeDirectionTo(LocalMousePosition).ToRotation());
            return LocalMousePosition;
        }

        public Vector2 LocalMousePosition;
        public int MouseSyncTimer;

        public bool SummonCrits;

        public AccessoryEffect[] ActiveSkills = new AccessoryEffect[4];
        public override void SaveData(TagCompound tag)
        {
            var playerData = new List<string>();
            if (MutantsPactSlot) playerData.Add("MutantsPactSlot");
            if (MutantsDiscountCard) playerData.Add("MutantsDiscountCard");
            if (MutantsCreditCard) playerData.Add("MutantsCreditCard");
            if (ReceivedMasoGift) playerData.Add("ReceivedMasoGift");
            if (RabiesVaccine) playerData.Add("RabiesVaccine");
            if (DeerSinew) playerData.Add("DeerSinew");
            if (OrdinaryCarrot) playerData.Add("OrdinaryCarrot");
            if (ConcentratedRainbowMatter) playerData.Add("ConcentratedRainbowMatter");
            if (Toggler_ExtraAttacksDisabled) playerData.Add("Toggler_ExtraAttacksDisabled");
            if (Toggler_MinionsDisabled) playerData.Add("Toggler_MinionsDisabled");
            if (Toggler_ExtraJumpsDisabled) playerData.Add("Toggler_ExtraJumpsDisabled");
            if (HasEquippedSkill) playerData.Add("HasEquippedSkill");

            tag.Add($"{Mod.Name}.{Player.name}.Data", playerData);

            var togglesOff = new List<string>();
            if (Toggler != null && Toggler.Toggles != null)
            {
                foreach (KeyValuePair<AccessoryEffect, Toggle> entry in Toggler.Toggles)
                {
                    if (!Toggler.Toggles[entry.Key].ToggleBool)
                        togglesOff.Add(entry.Key.Name);
                }
            }
            tag.Add($"{Mod.Name}.{Player.name}.TogglesOff", togglesOff);

            var activeSkills = new List<string>();
            foreach (var slot in ActiveSkills)
            {
                if (slot == null)
                    activeSkills.Add("Empty");
                else
                    activeSkills.Add(slot.Name);
            }
            tag.Add($"{Mod.Name}.{Player.name}.ActiveSkills", activeSkills);
            Toggler.Save();
        }

        public override void LoadData(TagCompound tag)
        {
            FargoUIManager.Close<ActiveSkillMenu>();

            var playerData = tag.GetList<string>($"{Mod.Name}.{Player.name}.Data");
            MutantsPactSlot = playerData.Contains("MutantsPactSlot");
            MutantsDiscountCard = playerData.Contains("MutantsDiscountCard");
            MutantsCreditCard = playerData.Contains("MutantsCreditCard");
            ReceivedMasoGift = playerData.Contains("ReceivedMasoGift");
            RabiesVaccine = playerData.Contains("RabiesVaccine");
            DeerSinew = playerData.Contains("DeerSinew");
            OrdinaryCarrot = playerData.Contains("OrdinaryCarrot");
            ConcentratedRainbowMatter = playerData.Contains("ConcentratedRainbowMatter");
            Toggler_ExtraAttacksDisabled = playerData.Contains("Toggler_ExtraAttacksDisabled");
            Toggler_MinionsDisabled = playerData.Contains("Toggler_MinionsDisabled");
            Toggler_ExtraJumpsDisabled = playerData.Contains("Toggler_ExtraJumpsDisabled");
            HasEquippedSkill = playerData.Contains("HasEquippedSkill");

            List<string> disabledToggleNames = tag.GetList<string>($"{Mod.Name}.{Player.name}.TogglesOff").ToList();
            disabledToggles = ToggleLoader.LoadedToggles.Keys.Where(x => disabledToggleNames.Contains(x.Name)).ToList();

            List<string> savedSkills = tag.GetList<string>($"{Mod.Name}.{Player.name}.ActiveSkills").ToList();
            for (int i = 0; i < ActiveSkills.Length; i++)
            {
                if (savedSkills.Count <= i)
                    break;
                ActiveSkills[i] = savedSkills[i] == "Empty" ? null : AccessoryEffectLoader.AccessoryEffects.Find(x => x.Name == savedSkills[i]);
            }
        }
        public override void OnEnterWorld()
        {
            Toggler.TryLoad();
            Toggler.LoadPlayerToggles(Player);
            disabledToggles.Clear();
            CooldownBarManager.Instance.RemoveAllChildren();

            if (WorldSavingSystem.QueueEnableEternityMode)
            {
                WorldSavingSystem.QueueEnableEternityMode = false;
                if (Main.masterMode)
                    MasoDifficultyOption.EnableMasochist();
                else
                    EternityDifficultyOption.EnableEternity();
            }

            if (FargowiltasSouls.SoulsDLC == null)
            {
                List<string> supportedMods = [];
                if (Fargowiltas.Fargowiltas.CalamityMod is Mod calamity)
                {
                    supportedMods.Add(calamity.DisplayName);
                }
                if (Fargowiltas.Fargowiltas.WoTG is Mod wotg)
                {
                    supportedMods.Add(wotg.DisplayName);
                }
                if (supportedMods.Count > 0)
                {
                    string modsString = "";
                    for (int i = 0; i < supportedMods.Count; i++)
                    {
                        modsString += supportedMods[i];
                        if (i + 2 < supportedMods.Count)
                        {
                            modsString += ", ";
                        }
                        else if (i + 1 < supportedMods.Count)
                        {
                            modsString += " and ";
                        }
                    }
                    Main.NewText(Language.GetTextValue($"Mods.{Mod.Name}.Message.NoDLC1", modsString), Color.Green);
                    Main.NewText(Language.GetTextValue($"Mods.{Mod.Name}.Message.NoDLC2"), Color.Green);
                }
            }

            if (ClientConfig.Instance.WikiNotification)
                Main.NewText(Language.GetTextValue($"Mods.{Mod.Name}.Message.Wiki"), Color.Lime);

            if (Toggler.CanPlayMaso)
            {
                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    WorldSavingSystem.CanPlayMaso = true;
                }
                else if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    //Main.NewText("send it");
                    ModPacket packet = Mod.GetPacket();
                    packet.Write((byte)FargowiltasSouls.PacketID.SyncCanPlayMaso);
                    packet.Write(Toggler.CanPlayMaso);
                    packet.Send();
                }
            }

            PalladiumDisable = 5;
        }
        public override void ResetEffects()
        {
            HasDash = false;
            FargoDash = DashType.None;

            AttackSpeed = 1f;

            if (NoUsingItems > 0)
                NoUsingItems--;

            SupersonicDodge = false;
            ZephyrusBootEffects = false;
            AeolusBootEffects = false;

            //            Wood = false;

            WingTimeModifier = 1f;

            if (Player.Alive())
                SpawnedCoffinGhost = false;

            IsGrabbedBySpirit = false;

            QueenStingerItem = null;
            EridanusSet = false;
            BrambleArmor = false;
            AdeptArmor = false;
            GaiaSet = false;
            /*if (!Player.HasBuff<RunicRitualBuff>())
            {
                RunicRitualManaGoal = 0;
                RunicRitualManaStored = 0;
                RunicRitualTime = 0;
            }*/

            SquirrelMinion = false;
            SoulMinion = false;
            BrainMinion = false;
            EaterMinion = false;
            PixieMinion = false;
            BigBrainMinion = false;
            DukeFishron = false;

            SquirrelMount = false;

            SeekerOfAncientTreasures = false;
            AccursedSarcophagus = false;
            BabyLifelight = false;
            BabySilhouette = false;
            BiteSizeBaron = false;
            Nibble = false;
            ChibiDevi = false;
            MutantSpawn = false;
            BabyAbom = false;
            Eridinis = false;
            BabyNature = false;
            MiniCoffin = false;
            MiniTrojanSquirrel = false;
            BabyEarth = false;
            BabyBaron = false;

            //            #region enchantments 
            PetsActive = true;
            //CrimsonRegen = false;
            LifeForceActive = false;
            CosmosForce = false;
            FirstStrike = false;
            ShellHide = false;
            GoldShell = false;
            LavaWet = false;

            WoodEnchantDiscount = false;
            ApprenticeEnchantActive = false;
            DarkArtistEnchantActive = false;
            CrystalEnchantActive = false;
            ChlorophyteEnchantActive = false;

            MonkEnchantActive = false;
            ShinobiEnchantActive = false;
            PlatinumEffect = null;
            PlatinumVisual = false;
            CobaltEnchantActive = false;
            SquireEnchantItem = null;
            ValhallaEnchantActive = false;
            TitaniumDR = false;
            TitaniumCD = false;
            CrystalAssassinDiagonal = false;
            MoltenAmplified = false;
            SummonCrits = false;

            //            #endregion

            MiningImmunity = false;

            //souls
            MeleeSoul = false;
            MagicSoul = false;
            RangedSoul = false;
            SummonSoul = false;
            ColossusSoul = false;
            SupersonicSoul = false;
            WorldShaperSoul = false;
            FlightMasterySoul = false;
            BuilderMode = false;
            DimensionSoul = false;
            if (!UniverseSoulBuffer)
            {
                UniverseSoul = false;
            }
            UniverseSoulBuffer = false;
            UniverseCore = false;
            AnglerEnchant = false;
            TrawlerSoul = false;
            TerrariaSoul = false;
            VoidSoul = false;
            Eternity = false;

            MinionSlotsNonstack = 0;
            SentrySlotsNonstack = 0;

            DeactivatedMinionEffectCount = 0;
            if (!GalacticMinionsDeactivatedBuffer)
            {
                GalacticMinionsDeactivated = false;
            }
            GalacticMinionsDeactivatedBuffer = false;

            ForceEffects?.Clear();

            //maso
            SlimyShieldItem = null;
            RottingHeartItem = null;
            NecromanticBrewItem = null;
            DeerSinewNerf = false;
            PureHeart = false;
            PungentEyeballMinion = false;
            CrystalSkullMinion = false;
            FusedLensCursed = false;
            FusedLensIchor = false;
            TwinsInstall = false;
            DubiousCircuitry = false;
            Supercharged = false;
            Probes = false;
            PlanterasChild = false;
            CrystalSkull = false;
            PungentEyeball = false;
            LanternGuarding = false;
            LihzahrdTreasureBoxItem = null;
            BetsysHeartItem = null;
            BetsyDashing = false;
            MutantAntibodies = false;
            ChaliceofTheMoonItem = null;
            LunarCultist = false;
            TrueEyes = false;
            AnabasisCellItem = null;
            SoulofTheMaster = false;
            HeartofTheMaster = false;
            SandsofTime = false;
            SecurityWallet = false;
            NymphsPerfume = false;
            RainbowSlime = false;
            SkeletronArms = false;
            MiniSaucer = false;
            SupremeDeathbringerFairy = false;
            GodEaterImbue = false;
            MutantSetBonusItem = null;
            AbomMinion = false;
            PhantasmalRing = false;
            OmniscienceMinion = false;
            JungleKeyMinion = false;
            TimsConcoction = false;
            DeviGraze = false;
            Graze = false;
            GrazeRadius = 100f;
            DevianttHeartItem = null;
            BurningDesire = false;
            MutantEyeItem = null;
            MutantEyeVisual = false;
            AbomRebirth = false;
            WasHurtBySomething = false;
            if (!Player.dead)
                PrecisionSeal = false;
            GelicWingsItem = null;

            Ambrosia = false;
            SpecialDash = false;

            //debuffs
            Hexed = false;
            Unstable = false;
            Fused = false;
            if (!Fused)
                FusedSpawnedBomb = false;
            Shadowflame = false;
            Daybroken = false;
            Oiled = false;
            Slimed = false;
            noDodge = false;
            NoMomentum = false;
            Bloodthirsty = false;
            DisruptedFocus = false;
            BaronsBurden = false;
            BleedingOut = false;

            Smite = false;
            Anticoagulation = false;
            BloodDrinker = false;
            GodEater = false;
            FlamesoftheCosmos = false;
            IvyVenom = false;
            Neurotoxin = false;
            Asocial = false;
            BoneFracture = false;
            Defenseless = false;
            Rotting = false;
            SqueakyToy = false;
            Atrophied = false;
            Jammed = false;
            ReverseManaFlow = false;
            CurseoftheMoon = false;
            OceanicMaul = false;
            DeathMarked = false;
            Midas = false;
            if (!MutantPresenceBuffer)
            {
                if (MutantPresence == false)
                    PresenceTogglerTimer = 0;
                MutantPresence = MutantPresence && Player.HasBuff(ModContent.BuffType<MutantPresenceBuff>());
            }
            MutantPresenceBuffer = false;
            HadMutantPresence = MutantPresence;
            MutantDesperation = false;
            MutantFang = false;
            Swarming = false;
            LowGround = false;
            Illuminated = false;
            WendidogSkull = false;
            //LihzahrdBlessing = false;
            Berserked = false;
            Stunned = false;
            HasJungleRose = false;
            Quicksanding = false;
            HaveCheckedAttackSpeed = false;
            SquirrelCharm = null;
            OxygenTank = false;
            //IronEnchantShield = false;
            WizardedItem = null;
            WizardBuffItem = null;

            EquippedEnchants.Clear();

            WizardTooltips = false;

            if (WizardEnchantActive)
            {
                WizardEnchantActive = false;
                List<Item> accessories = [];
                for (int i = 3; i < 10; i++)
                    if (Player.IsItemSlotUnlockedAndUsable(i))
                        accessories.Add(Player.armor[i]);
                AccessorySlotLoader loader = LoaderManager.Get<AccessorySlotLoader>();
                ModAccessorySlotPlayer modSlotPlayer = Player.GetModPlayer<ModAccessorySlotPlayer>();
                for (int i = 0; i < modSlotPlayer.SlotCount; i++)
                    if (loader.ModdedIsItemSlotUnlockedAndUsable(i, Player))
                        accessories.Add(loader.Get(i, Player).FunctionalItem);
                for (int i = 0; i < accessories.Count - 1; i++)
                {
                    if (!accessories[i].IsAir && (accessories[i].type == ModContent.ItemType<WizardEnchant>() || accessories[i].type == ModContent.ItemType<CosmoForce>()))
                    {
                        WizardEnchantActive = true;
                        Item ench = accessories[i + 1];
                        if (ench != null && !ench.IsAir && ench.ModItem != null && ench.ModItem is BaseEnchant)
                        {
                            WizardedItem = ench;
                            WizardBuffItem = accessories[i];
                        }
                        break;
                    }
                }
            }

            if (!Mash && MashCounter > 0)
                MashCounter--;
            Mash = false;
            GrabDamage = false;

            if (Player.grapCount <= 0)
                Grappled = false;

            if (!Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()) && !EModeGlobalNPC.mutantBoss.IsWithinBounds(Main.maxNPCs))
                The22Incident = 0;

            if (Main.myPlayer == Player.whoAmI)
            {
                LocalMousePosition = Main.MouseWorld;
                Player.LimitPointToPlayerReachableArea(ref LocalMousePosition);

                if (++MouseSyncTimer >= 20)
                {
                    SyncLocalMousePosition(-1, Main.myPlayer);
                    MouseSyncTimer = 0; //set to 0 in the packet but just in case
                }
            }

            GelatinMinions = new(0);
        }
        public override void OnRespawn()
        {
            if (WorldSavingSystem.EternityMode)
                NymphsPerfumeRestoreLife = 6;
        }
        public override void ModifyScreenPosition()
        {
            Projectile ghost = Main.projectile.FirstOrDefault(p => p.TypeAlive<CoffinPlayerSoul>() && p.owner == Player.whoAmI);
            if (ghost != null && ghost.Alive())
            {
                Main.screenPosition = ghost.Center - (new Vector2(Main.screenWidth, Main.screenHeight) / 2);
            }
        }
        public override void UpdateDead()
        {
            bool wasSandsOfTime = SandsofTime;

            ResetEffects();

            SandsofTime = wasSandsOfTime;

            DevianttIntroduction = false;

            if (!SpawnedCoffinGhost && Main.IsNPCActiveAndOneOfTypes(WorldUpdatingSystem.ActiveCursedCoffin, ModContent.NPCType<CursedCoffin>()))
            {
                SpawnedCoffinGhost = true;
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ModContent.ProjectileType<CoffinPlayerSoul>(), 0, 0, Player.whoAmI);
            }

            if (SandsofTime && !FargoUtils.AnyBossAlive() && Player.respawnTimer > 10)
                Player.respawnTimer -= Eternity ? 6 : 1;

            //maso disables respawning during mp boss
            /*if (WorldSavingSystem.MasochistModeReal && FargoUtils.AnyBossAlive())
            {
                if (Player.respawnTimer < 10)
                    Player.respawnTimer = 10;

                if (Main.netMode == NetmodeID.MultiplayerClient && Main.npc[FargoSoulsGlobalNPC.boss].HasValidTarget && Main.npc[FargoSoulsGlobalNPC.boss].HasPlayerTarget)
                    Player.Center = Main.player[Main.npc[FargoSoulsGlobalNPC.boss].target].Center;
            }*/

            PalladiumDisable = 5;

            ReallyAwfulDebuffCooldown = 0;
            WingTimeModifier = 1f;
            FreeEaterSummon = true;

            AnabasisCellRevived = false;

            EridanusTimer = 0;
            RunicRitualManaGoal = 0;
            RunicRitualManaStored = 0;
            RunicRitualTime = 0;

            //debuffs
            unstableCD = 0;
            lightningRodTimer = 0;

            BuilderMode = false;
            NoUsingItems = 0;

            FreezeTime = false;
            freezeLength = 0;

            Falling = false;
            IsDashingTimer = 0;
            GroundPound = 0;
            Player.SetCooldown<NymphPerfumeEffect>(30);
            Player.SetCooldown<WretchedPouchEffect>(0);


            DeviGrazeBonus = 0;
            Player.SetCooldown<BombKeyEffect>(60);

            MythrilTimer = 0;
            MythrilDelay = 20;

            Mash = false;
            GrabDamage = false;
            WizardEnchantActive = false;
            MashCounter = 0;

            MaxLifeReduction = 0;
            CurrentLifeReduction = 0;

            The22Incident = 0;

            DefenselessLostDefense = 0;
            DefenseRecoveryTimer = 0;
        }



        public override void ModifyLuck(ref float luck)
        {
            if (Unlucky)
                luck -= 1.0f;

            Unlucky = false;

            if (PlatinumEffect?.type == ModContent.ItemType<PlatinumEnchant>())
                luck += ForceEffect(PlatinumEffect.type) ? 0.4f : 0.2f;
        }

        internal List<int> prevDyes = null;

        public void ManageLifeReduction()
        {
            if (MaxLifeReduction > 100)
                MaxLifeReduction = 100;

            if (OceanicMaul && LifeReductionUpdateTimer <= 0)
                LifeReductionUpdateTimer = 1; //trigger life reduction behaviour

            if (LifeReductionUpdateTimer > 0)
            {
                const int threshold = 30;
                if (LifeReductionUpdateTimer++ > threshold)
                {
                    LifeReductionUpdateTimer = 1;

                    if (OceanicMaul) //with maul, real max life gradually decreases to the desired point
                    {
                        //if (MutantFang) //update faster
                        //LifeReductionUpdateTimer = threshold - 10;

                        int newLifeReduction = CurrentLifeReduction + 5;
                        if (newLifeReduction > MaxLifeReduction)
                            newLifeReduction = MaxLifeReduction;
                        if (newLifeReduction > Player.statLifeMax2 - 100) //i.e. max life wont go below 100
                            newLifeReduction = Player.statLifeMax2 - 100;

                        if (CurrentLifeReduction < newLifeReduction)
                        {
                            CurrentLifeReduction = newLifeReduction;
                            CombatText.NewText(Player.Hitbox, Color.DarkRed, Language.GetTextValue($"Mods.{Mod.Name}.Buffs.OceanicMaulBuff.LifeDown"));

                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = -0.2f, PitchVariance = 0.4f }, Player.Center);
                            for (int i = 0; i < 12; i++)
                            {
                                int d = Dust.NewDust(Player.position + Player.velocity, Player.width, Player.height, DustID.Blood, Scale: 2f);
                                Main.dust[d].velocity *= 2f;
                            }
                        }
                    }
                    else //after maul wears off, real max life gradually recovers to normal value
                    {
                        CurrentLifeReduction -= 5;
                        if (MaxLifeReduction > CurrentLifeReduction)
                            MaxLifeReduction = CurrentLifeReduction;
                        CombatText.NewText(Player.Hitbox, Color.DarkGreen, Language.GetTextValue($"Mods.{Mod.Name}.Buffs.OceanicMaulBuff.LifeUp"));

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.NPCDeath9 with { Pitch = 0.2f, PitchVariance = 0.4f }, Player.Center);
                        for (int i = 0; i < 12; i++)
                        {
                            Dust d = Dust.NewDustDirect(Player.position + Player.velocity, Player.width, Player.height, DustID.Blood, Alpha: 150, Scale: 2f);
                            d.noGravity = true;
                            d.position += Main.rand.NextVector2Square(-40, 41);
                            d.velocity = (Player.Center + Player.velocity - d.position) * 0.1f;
                        }
                    }
                }
            }

            if (CurrentLifeReduction > 0)
            {
                if (CurrentLifeReduction > Player.statLifeMax2 - 100) //i.e. max life wont go below 100
                    CurrentLifeReduction = Player.statLifeMax2 - 100;
                Player.statLifeMax2 -= CurrentLifeReduction;
                //if (Player.statLife > Player.statLifeMax2) Player.statLife = Player.statLifeMax2;
            }
            else if (!OceanicMaul) //deactivate behaviour
            {
                CurrentLifeReduction = 0;
                MaxLifeReduction = 0;
                LifeReductionUpdateTimer = 0;
            }
        }
        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Player.HasEffect<NinjaEffect>() && item.IsWeapon())
            {
                if (Player.IncrementCooldownTowards<NinjaEffect>(-1, 0))
                {
                    //velocity *= 2f;
                    //knockback *= 2f;
                    NinjaDecrementCD = NinjaDecrementMaxCD;
                }
            }
        }
        public override void ModifyWeaponCrit(Item item, ref float crit)
        {
            if (Player.HasEffect<NinjaEffect>() && item.IsWeapon())
            {
                if (Player.GetCooldown<NinjaEffect>() >= 1)
                {
                    crit += Player.ForceEffect<NinjaEffect>() ? 30 : 16;
                }
            }
        }
        public override float UseSpeedMultiplier(Item item)
        {
            int useTime = item.useTime;
            int useAnimate = item.useAnimation;

            if (useTime <= 0 || useAnimate <= 0 || item.damage <= 0)
                return base.UseSpeedMultiplier(item);

            if (!HaveCheckedAttackSpeed)
            {
                HaveCheckedAttackSpeed = true;

                AttackSpeed += Player.AccessoryEffects().ModifyUseSpeed(item);

                if (Berserked)
                {
                    AttackSpeed += .1f;
                }

                //if (MagicSoul && item.CountsAsClass(DamageClass.Magic))
                //{
                //    AttackSpeed += .2f;
                //}

                if (Player.HasEffect<MythrilEffect>())
                {
                    MythrilEffect.CalcMythrilAttackSpeed(this, item);
                }

                if (Player.HasEffect<AdamantiteEffect>())
                {
                    AdamantiteEffect.CalcAdamantiteAttackSpeed(Player, item);
                }

                float originalAttackSpeed = AttackSpeed;
                float originalUseTime = useTime / AttackSpeed;
                if (UseTimeDebt > 1f)
                {
                    //when accummulated enough debt, pay it off. use time will round down this tick.
                    UseTimeDebt -= 1f;
                }
                else //normally, force use time to round up
                {
                    //modify attack speed so it rounds up
                    int useTimeRoundUp = (int)Math.Round(useTime / AttackSpeed, MidpointRounding.ToPositiveInfinity);
                    //Main.NewText($"pre {useTime / AttackSpeed}, target {useTimeRoundUp}");
                    while (useTime / AttackSpeed < useTimeRoundUp)
                        AttackSpeed -= .01f; //small increments to avoid skipping past any integers
                    //Main.NewText($"result {useTime / AttackSpeed}");

                    float newUseTime = useTime / AttackSpeed;
                    UseTimeDebt += newUseTime - originalUseTime; //track the sub-1 unit "debt" of shorter useTime
                }
                //Main.NewText($"oldASpd: {originalAttackSpeed}, newASpd: {AttackSpeed}, oldUT: {originalUseTime}, newUT: {(useTime / AttackSpeed)}, debt: {UseTimeDebt}");

                //checks so weapons dont break
                while (useTime / AttackSpeed < 1)
                {
                    AttackSpeed -= .01f;
                }

                while (useAnimate / AttackSpeed < 3)
                {
                    AttackSpeed -= .01f;
                }

                if (AttackSpeed < .1f)
                    AttackSpeed = .1f;
            }

            if (item.shoot >= ProjectileID.None && ProjectileID.Sets.IsAWhip[item.shoot] && AttackSpeed > 1)
            {
                Player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += AttackSpeed - 1f;
                return 1f;
            }
            CachedAttackSpeed = AttackSpeed;
            return AttackSpeed;
        }
        public override void OnConsumeMana(Item item, int manaConsumed)
        {
            if (ReverseManaFlow)
            {
                LockedMana += manaConsumed;
            }
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            Vector2 screenCenter = Main.screenPosition + Vector2.UnitX * Main.screenWidth / 2 + Vector2.UnitY * Main.screenHeight / 2;
            if (SandsOfTimePosition != Vector2.Zero && drawInfo.shadow == 0f && screenCenter.Distance(SandsOfTimePosition) < 2000)
            {
                for (int i = 0; i < 4; i++)
                {
                    Rectangle pos = new((int)SandsOfTimePosition.X, (int)SandsOfTimePosition.Y, drawInfo.drawPlayer.width, drawInfo.drawPlayer.height);
                    Dust d = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(pos), DustID.SandstormInABottle, Alpha: 150, Scale: 1.5f);
                    d.noGravity = true;
                }
            }

            if (Shadowflame)
            {
                if (Main.rand.Next(5) < 4 && drawInfo.shadow == 0f)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(Player.position.X - 2f, Player.position.Y - 2f), Player.width + 4, Player.height + 4, DustID.Shadowflame, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 180, Scale: 1.95f);
                    d.noGravity = true;
                    d.velocity *= 0.75f;
                    d.velocity.X *= 0.75f;
                    d.velocity.Y -= 1f;
                    if (Main.rand.NextBool(4))
                    {
                        d.noGravity = false;
                        d.scale *= 0.5f;
                    }
                    drawInfo.DustCache.Add(d.dustIndex);
                }
                fullBright = true;
            }

            if (Daybroken)
            {
                if (!Main.rand.NextBool(4) && drawInfo.shadow == 0f)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(Player.position.X - 2f, Player.position.Y - 2f), Player.width + 4, Player.height + 4, DustID.OrangeTorch, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, Scale: 3.5f);
                    d.noGravity = true;
                    d.velocity *= 2.8f;
                    d.velocity.Y -= 0.5f;
                    if (Main.rand.NextBool(4))
                    {
                        d.noGravity = false;
                        d.scale *= 0.5f;
                    }
                    drawInfo.DustCache.Add(d.dustIndex);
                }
                Lighting.AddLight(Player.Center, 1f, 0.3f, 0.1f);
                fullBright = true;
            }

            if (Midas)
            {
                r *= 0.85f;
                b *= 0.3f;
            }

            if (Oiled)
            {
                if (Main.rand.NextBool() && drawInfo.shadow == 0f)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(Player.position.X - 2f, Player.position.Y - 2f), Player.width + 4, Player.height + 2, DustID.TintableDust, Alpha: 175, newColor: new(0, 0, 0, 250), Scale: 1.4f);
                    if (Main.rand.NextBool())
                        d.alpha += Main.rand.NextBool() ? 50 : 25;
                    d.velocity *= 0.2f;
                    d.velocity.Y += 0.2f;
                    d.customData = Player;
                }
                r *= 0.4f;
                g *= 0.4f;
                b *= 0.4f;
            }

            if (Rotting)
            {
                if (drawInfo.shadow == 0f && Main.rand.NextBool(2))
                {
                    int type = Main.rand.NextBool(60) ? DustID.PoisonStaff : Main.rand.NextBool(3) ? DustID.Blood : DustID.BrownMoss;
                    int dust = Dust.NewDust(Player.position + Player.velocity, Player.width, Player.height / 2, type, Player.velocity.X * 0.1f, Player.velocity.Y * 0.1f, 0, default, 1f);
                    Main.dust[dust].noGravity = !Main.rand.NextBool(4);
                    Main.dust[dust].velocity.X *= 0.3f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    drawInfo.DustCache.Add(dust);
                }
            }

            if (Berserked)
            {
                if (drawInfo.shadow == 0f && Main.rand.NextBool(5) && !Main.gamePaused)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(Player.Hitbox with { Height = Player.height / 2 });
                    Vector2 vel = new(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(4, 6) * -Player.gravDir);
                    Particle p = new SparkParticle(pos, vel, Color.DarkRed, 0.25f, 45, false);
                    p.RotationSpeed = -vel.X;
                    p.Spawn();
                }
            }

            if (BoneFracture)
            {
                if (drawInfo.shadow == 0f && Main.rand.NextBool(16))
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Bone, Alpha: 100);
                    drawInfo.DustCache.Add(d.dustIndex);
                }
            }

            if (Smite)
            {
                if (drawInfo.shadow == 0f)
                {
                    Color color = Main.DiscoColor;
                    int index2 = Dust.NewDust(Player.position, Player.width, Player.height, DustID.GemDiamond, 0.0f, 0.0f, 100, color, 1f);
                    Main.dust[index2].velocity *= 2f;
                    Main.dust[index2].noGravity = true;
                    drawInfo.DustCache.Add(index2);
                }
            }

            if (Anticoagulation || BloodDrinker)
            {
                if (drawInfo.shadow == 0f && (!BloodDrinker || Main.rand.NextBool(3)))
                {
                    int d = Dust.NewDust(Player.position + Player.velocity, Player.width, Player.height, DustID.VampireHeal, Scale: Main.rand.NextFloat(1.5f, 2f));
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 0.5f;
                    Main.dust[d].velocity.Y -= 5;
                    Main.dust[d].fadeIn = 2f;
                    drawInfo.DustCache.Add(d);
                }
                Lighting.AddLight(Player.Center, TorchID.Crimson);
            }

            if (Hexed)
            {
                if (Main.rand.NextBool(3) && drawInfo.shadow == 0f)
                {
                    Color c = Color.Lerp(Color.DarkRed, Color.Red, Main.rand.NextFloat());
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.HealingPlus, newColor: c, Scale: 1.6f);
                    d.velocity.X /= 2f;
                    d.noGravity = true;
                    d.position.Y += 4f;
                    drawInfo.DustCache.Add(d.dustIndex);
                }
                fullBright = true;
            }

            if (IvyVenom)
            {
                int index = Player.FindBuffIndex(ModContent.BuffType<IvyVenomBuff>());
                if (index != -1)
                {
                    float timemult = MathHelper.Lerp(1, 5, (float)Player.buffTime[index] / (20 * 60));
                    int frequency = (int)Math.Abs(timemult * 2 - 13);
                    if (Main.rand.NextBool(frequency) && drawInfo.shadow == 0f)
                    {
                        Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.JungleSpore, Alpha: 100, Scale: 0.5f);
                        d.noGravity = true;
                        d.fadeIn = 1.5f;
                        d.velocity *= 2;
                        drawInfo.DustCache.Add(d.dustIndex);

                        if (Main.rand.NextBool(3) && !Main.dedServ)
                        {
                            Gore l = Gore.NewGoreDirect(Player.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Player.Hitbox), -Player.velocity, GoreID.TreeLeaf_Jungle);
                            l.timeLeft = 1;
                            l.alpha = 50;
                            l.scale = 1.3f;
                        }
                    }
                }
                r *= 0.5f;
                b *= 0.4f;
            }

            if (Neurotoxin)
            {
                if (drawInfo.shadow == 0f)
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.JungleSpore, Alpha: 100, Scale: 1f);
                    d.noGravity = true;
                    d.fadeIn = 1.5f;
                    d.velocity *= 2;
                    drawInfo.DustCache.Add(d.dustIndex);

                    if (Main.rand.NextBool(3) && !Main.dedServ)
                    {
                        Gore l = Gore.NewGoreDirect(Player.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Player.Hitbox), -Player.velocity, GoreID.TreeLeaf_Jungle);
                        l.timeLeft = 1;
                        l.alpha = 50;
                        l.scale = 1.3f;
                    }
                }
                r *= 0.3f;
                b *= 0.25f;
            }

            if (GodEater)
            {
                if (Player.miscCounter % 2 == 0 && drawInfo.shadow == 0f && !Main.gamePaused)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(Player.Hitbox) + (Player.position - Player.oldPosition);
                    Color c = Color.Lerp(Color.Magenta, Color.OrangeRed, Main.rand.NextFloat());
                    new ElectricSpark(pos, -pos.DirectionTo(Player.Center) * Main.rand.NextFloat(5, 10) + (Player.position - Player.oldPosition), c, Main.rand.NextFloat(1, 1.5f), Main.rand.Next(90, 120), true, c).Spawn();

                    new SparkParticle(pos, Vector2.UnitY * Main.rand.NextFloat(-2, 2), c, 1f, 30, true, c).Spawn();
                }
                r *= 0.15f;
                g *= 0.03f;
                b *= 0.09f;
                fullBright = true;
                Lighting.AddLight(Player.Center, TorchID.Purple);
            }

            if (FlamesoftheCosmos)
            {
                if (!Main.gamePaused && drawInfo.shadow == 0)
                {
                    if (Main.rand.NextBool(5))
                    {
                        Vector2 pos = Main.rand.NextVector2FromRectangle(Player.Hitbox);
                        new FlameParticle(pos, Main.rand.NextVector2Circular(1, 1), Main.DiscoColor, 0.8f, 30).Spawn();
                    }

                    if (Main.rand.NextBool(5))
                    {
                        var metaball = ModContent.GetInstance<CosmosMetaball>();
                        Vector2 pos = Main.rand.NextVector2FromRectangle(Player.Hitbox) + Player.velocity;
                        metaball.CreateParticle(pos, Main.rand.NextVector2Circular(1, 1) - Vector2.UnitY * Main.rand.NextFloat(1, 2), 2, 30, -Main.rand.NextFloat() / 12);
                    }
                }

                fullBright = true;
                Lighting.AddLight(Player.Center, TorchID.Rainbow);
            }

            if ((CurseoftheMoon || MutantFang) && drawInfo.shadow == 0f)
            {
                if ((Player.miscCounter % 50 > 40 && Main.rand.NextBool(MutantFang ? 4 : 6)) || Player.miscCounter % 50 == 40)
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, MutantFang ? ModContent.DustType<MutantFangDust>() : ModContent.DustType<MoonCurseDust>(), Alpha: 255, Scale: 3f);
                    float scale = Main.rand.NextFloat(1, 2);
                    d.customData = Player;
                    d.fadeIn = Main.rand.NextFloat(MathHelper.TwoPi);
                    d.position = Player.Center + (100 * scale * Vector2.UnitX.RotatedBy(d.fadeIn));
                    d.scale = scale;
                    drawInfo.DustCache.Add(d.dustIndex);
                }

                Dust e = Dust.NewDustPerfect(Player.EyePosition() + (Vector2.UnitY * 2), DustID.Vortex, Scale: 0.7f);
                e.rotation = -MathHelper.PiOver4;
                e.noGravity = true;
                e.velocity *= 0;
                e.customData = Player;
                drawInfo.DustCache.Add(e.dustIndex);

                Lighting.AddLight(Player.Center, TorchID.UltraBright);
            }

            if (DeathMarked)
            {
                if (drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(Player.position, Player.width, Player.height, DustID.Wraith, Alpha: 150, Scale: 1.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.5f;
                    drawInfo.DustCache.Add(dust);
                }
                r *= 0.8f;
                g *= 0.8f;
                b *= 0.8f;
                //fullBright = true;
            }

            if (GoldShell && Main.rand.NextBool(30) && drawInfo.shadow == 0f)
            {
                int d = Dust.NewDust(Player.position, Player.width, Player.height, DustID.TintableDustLighted, 0f, 0f, 254, Color.White, 0.5f);
                Main.dust[d].velocity *= 0.1f;
                Main.dust[d].velocity.Y -= 0.2f;
                drawInfo.DustCache.Add(d);
            }

            if (LavaWet)
            {
                if (drawInfo.shadow == 0f && Main.rand.NextBool(3))
                {
                    if (Main.rand.NextBool(6))
                    {
                        int dust = Dust.NewDust(Player.position, Player.width, Player.height, DustID.Lava, Alpha: 150, Scale: 1.5f);
                        Main.dust[dust].noGravity = true;
                        drawInfo.DustCache.Add(dust);
                    }
                    else
                    {
                        int dust = Dust.NewDust(Player.position, Player.width, Player.height, DustID.OrangeTorch, Alpha: 150, Scale: 2f);
                        if (Main.dust[dust].velocity.Y < 0)
                            Main.dust[dust].velocity.Y = 0;
                        Main.dust[dust].customData = 1; //tile collision
                        drawInfo.DustCache.Add(dust);
                    }
                }
            }

            if (Supercharged)
            {
                drawInfo.drawPlayer.electrified = true; //sprite visual
                if (Main.rand.NextBool(6) && drawInfo.shadow == 0f && !Main.gamePaused)
                {
                    Vector2 dir = Main.rand.NextVector2Circular(20, 15);
                    new RectangleParticle(Player.Center + dir, Player.velocity * 0.7f + dir, Color.Teal, Main.rand.NextFloat(0.1f, 0.25f), 50, true).Spawn();
                }
            }

            if (TwinsInstall)
            {
                if (Main.rand.NextBool(1) && drawInfo.shadow == 0f && !Main.gamePaused)
                {
                    bool windleft = Main.windSpeedCurrent < 0;
                    Vector2 spawnpos = Player.Top + new Vector2(windleft ? -10 : 10, 0);
                    Vector2 dir = new(Main.rand.NextFloat(0, 2), Main.rand.NextFloat(-18, -22));
                    Color color = Color.Lerp(Color.Green, Color.Yellow, Main.rand.NextFloat());
                    float offset = windleft ? (-MathHelper.PiOver2 + Main.rand.NextFloatDirection() * 0.51f) : MathHelper.Pi * 2 + Main.rand.NextFloatDirection() * 0.51f;
                    Particle p = new SmokeParticle(spawnpos, Player.velocity * 0.7f + dir, color, 50, Main.rand.NextFloat(0.4f, 0.8f), 0.05f, offset, false);
                    if (!Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()))
                        p.Velocity.X += Main.windSpeedCurrent * 5;
                    p.Spawn();
                }
            }
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (!item.noMelee && !item.noUseGraphic)
            {
                FargoSoulsGlobalProjectile.FlaskLikeVisuals(Player, new(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, Vector2.UnitX * Player.direction);
            }
        }

        public void ConcentratedRainbowMatterTryAutoHeal()
        {
            if (ConcentratedRainbowMatter
                && Player.statLife < Player.statLifeMax2
                && Player.potionDelay <= 0
                && Player.HasEffect<RainbowHealEffect>())
            {
                Item potion = Player.QuickHeal_GetItemToUse();
                if (potion != null)
                {
                    int heal = Player.GetHealLife(potion); //GetHealMultiplier(potion.healLife);
                    float threshold = ClientConfig.Instance.RainbowHealThreshold / 100f;
                    if (Player.statLife < Player.statLifeMax2 * threshold && //heal when low
                                                                             //Player.statLife < Player.statLifeMax2 - heal && //only heal when full benefit (no wasted overheal)
                        Main.npc.Any(n => n.active && n.damage > 0 && !n.friendly //only heal when danger nearby (not after respawn in safety)
                            && Player.Distance(n.Center) < 1200 && (n.noTileCollide || Collision.CanHitLine(Player.Center, 0, 0, n.Center, 0, 0))))
                    {
                        Player.QuickHeal();
                    }
                }
            }
        }


        private PlayerDeathReason DeathByLocalization(string key)
        {
            LocalizedText DeathText = Language.GetText($"Mods.FargowiltasSouls.DeathMessage.{key}");
            return PlayerDeathReason.ByCustomReason(DeathText.ToNetworkText(Player.name));
        }

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            bool retVal = true;

            bool dodgable = true;
            if ((damageSource.SourceProjectileLocalIndex != -1 && !Main.projectile[damageSource.SourceProjectileLocalIndex].IsDamageDodgable()) || (damageSource.SourceNPCIndex != -1 && !Main.npc[damageSource.SourceNPCIndex].IsDamageDodgeable()))
                dodgable = false;

            if (Player.statLife <= 0 && dodgable) //revives
            {
                if (Player.whoAmI == Main.myPlayer && retVal && AbomRebirth)
                {
                    if (!WasHurtBySomething)
                    {
                        Player.statLife = 1;
                        return false; //short circuits the rest, this is deliberate
                    }
                }
                if (Player.whoAmI == Main.myPlayer && retVal && Player.HasEffect<SpectreEffect>() && !Player.HasBuff<FossilReviveCDBuff>())
                {
                    SpectreEffect.SpectreRevive(Player);
                    retVal = false;
                }
                if (Player.whoAmI == Main.myPlayer && retVal && Player.HasEffect<FossilEffect>() && !Player.HasBuff<FossilReviveCDBuff>())
                {
                    FossilEffect.FossilRevive(Player);
                    retVal = false;
                }

                if (Player.whoAmI == Main.myPlayer && retVal && MutantSetBonusItem != null && Player.FindBuffIndex(ModContent.BuffType<MutantRebirthBuff>()) == -1)
                {
                    TryCleanseDebuffs();
                    Player.statLife = Player.statLifeMax2;
                    Player.HealEffect(Player.statLifeMax2);
                    Player.immune = true;
                    Player.immuneTime = 180;
                    Player.hurtCooldowns[0] = 180;
                    Player.hurtCooldowns[1] = 180;
                    string text = Language.GetTextValue($"Mods.{Mod.Name}.Message.Revived");
                    Main.NewText(text, Color.LimeGreen);
                    Player.AddBuff(ModContent.BuffType<MutantRebirthBuff>(), FargoSoulsUtil.SecondsToFrames(120));
                    retVal = false;
                }

                if (Player.whoAmI == Main.myPlayer && retVal && AnabasisCellItem != null && !AnabasisCellRevived)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.StyxRevive, Player.Center);
                    AnabasisCellRevived = true;
                    int heal = 1;
                    Player.statLife = heal;
                    Player.HealEffect(heal);
                    Player.immune = true;
                    Player.immuneTime = 120;
                    Player.hurtCooldowns[0] = 120;
                    Player.hurtCooldowns[1] = 120;
                    string text = Language.GetTextValue($"Mods.{Mod.Name}.Message.Revived");
                    CombatText.NewText(Player.Hitbox, Color.Yellow, text, true);
                    Main.NewText(text, Color.Yellow);
                    Player.AddBuff(ModContent.BuffType<AbomRebirthBuff>(), 900);
                    retVal = false;
                    /*
                    for (int i = 0; i < 24; i++)
                    {
                        Projectile.NewProjectile(Player.GetSource_Accessory(AnabasisCellItem), Player.Center, Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(4f, 16f),
                            ModContent.ProjectileType<StyxArmorScythe2>(), 0, 10f, Main.myPlayer, -60 - Main.rand.Next(60), -1);
                    }
                    */
                }
            }

            //killed by damage over time
            //no need to add new debuffs here, effectively unused due to emode preventing death from DoT
            if (damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
            {
                //if (Anticoagulation)
                //damageSource = DeathByLocalization("Anticoagulation");

                if (Rotting)
                    damageSource = DeathByLocalization("Rotting");

                if (IvyVenom)
                    damageSource = PlayerDeathReason.ByOther(9);

                if (Neurotoxin)
                    damageSource = PlayerDeathReason.ByOther(9);

                if (Shadowflame)
                    damageSource = DeathByLocalization("Shadowflame");

                if (Daybroken)
                    damageSource = PlayerDeathReason.ByOther(8);

                if (GodEater || FlamesoftheCosmos || CurseoftheMoon || MutantFang)
                    damageSource = DeathByLocalization("DivineWrath");
            }

            /*if (MutantPresence)
            {
                damageSource = PlayerDeathReason.ByCustomReason(Player.name + " was penetrated.");
            }*/

            if (StatLifePrevious > 0 && Player.statLife > StatLifePrevious)
                StatLifePrevious = Player.statLife;

            if (!retVal)
            {
                //if (!Main.dedServ)
                //SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/Revive"), Player.Center);

                if (Player.whoAmI == Main.myPlayer && MutantSetBonusItem != null)
                    Projectile.NewProjectile(Player.GetSource_Accessory(MutantSetBonusItem), Player.Center, -Vector2.UnitY, ModContent.ProjectileType<GiantDeathray>(), (int)(7000 * Player.ActualClassDamage(DamageClass.Magic)), 10f, Player.whoAmI);
            }


            if (Main.myPlayer == Player.whoAmI && WorldSavingSystem.EternityMode && retVal)
            {
                if (Player.statLife <= 0)
                {
                    if (FargoUtils.AnyBossAlive())
                    {
                        ModContent.GetInstance<FiftyDeathToEternityBossAchievement>().IntCondition.Value++;
                    }
                }
            }

            return retVal;
        }
        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (GaiaOffense) //set armor and accessory shaders to gaia shader if set bonus is triggered
            {
                int gaiaShader = GameShaders.Armor.GetShaderIdFromItemId(ModContent.ItemType<GaiaDye>());
                drawInfo.cBody = gaiaShader;
                drawInfo.cHead = gaiaShader;
                drawInfo.cLegs = gaiaShader;
                drawInfo.cWings = gaiaShader;
                drawInfo.cHandOn = gaiaShader;
                drawInfo.cHandOff = gaiaShader;
                drawInfo.cShoe = gaiaShader;
            }

            if (GuardRaised)
            {
                drawInfo.drawPlayer.shieldRaised = true;
                if (shieldTimer > 0)
                {
                    int shader = 0;
                    if (Player.HasEffect<PumpkingsCapeEffect>())
                        shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.PixieDye);
                    else if (Player.HasEffect<LithosphericEffect>())
                        shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.PurpleOozeDye);
                    else if (Player.HasEffect<DreadShellEffect>())
                        shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.BloodbathDye);
                    else if (Player.HasEffect<SilverEffect>())
                        shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.ReflectiveSilverDye);

                    if (shader != 0)
                    {
                        drawInfo.cBody = shader;
                        drawInfo.cHead = shader;
                        drawInfo.cLegs = shader;
                        drawInfo.cWings = shader;
                        drawInfo.cHandOn = shader;
                        drawInfo.cHandOff = shader;
                        drawInfo.cShoe = shader;
                        drawInfo.cBack = shader;
                        drawInfo.cBackpack = shader;
                        drawInfo.cShield = shader;
                        drawInfo.cNeck = shader;
                        drawInfo.cHandOn = shader;
                        drawInfo.cHandOff = shader;
                        drawInfo.cBalloon = shader;
                        drawInfo.cBalloonFront = shader;
                        drawInfo.cFace = shader;
                        drawInfo.cFaceHead = shader;
                        drawInfo.cFront = shader;
                    }
                }
            }

            if (Player.body == EquipLoader.GetEquipSlot(Mod, "StyxChestplate", EquipType.Body))
            {
                drawInfo.bodyGlowMask = ModContent.ItemType<StyxChestplate>();
                drawInfo.bodyGlowColor = Color.White;
                drawInfo.armGlowColor = Color.White;
            }
            if (Player.body == EquipLoader.GetEquipSlot(Mod, "GaiaPlate", EquipType.Body))
            {
                drawInfo.bodyGlowMask = ModContent.ItemType<GaiaPlate>();
                drawInfo.bodyGlowColor = Color.White;
                drawInfo.armGlowColor = Color.White;
            }
            if (Player.body == EquipLoader.GetEquipSlot(Mod, "EridanusBattleplate", EquipType.Body))
            {
                drawInfo.bodyGlowMask = ModContent.ItemType<EridanusBattleplate>();
                drawInfo.bodyGlowColor = Color.White;
                drawInfo.armGlowColor = Color.White;
            }

            if (Berserked && drawInfo.shadow == 0f)
            {
                drawInfo.colorEyes = Color.Red;
            }

            if (Player.legs == EquipLoader.GetEquipSlot(Mod, "SquirrelGreaves", EquipType.Legs) && !drawInfo.headOnlyRender)
            {
                drawInfo.bodyVect += new Vector2(0, 2) * Player.gravDir;
                Player.headPosition += new Vector2(0, -2) * Player.gravDir;
            }
        }




        public override void OnExtraJumpStarted(ExtraJump jump, ref bool playSound)
        {
            if (Player.HasEffect<CobaltEffect>() && Player.whoAmI == Main.myPlayer)
            {
                Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(Player.GetSource_EffectItem<CobaltEffect>(), Player.Center, Vector2.Zero, ModContent.ProjectileType<CobaltExplosion>(), AncientCobaltEffect.BaseDamage(Player) / 2, 0f, Main.myPlayer);
                if (p != null)
                    p.FargoSouls().CanSplit = false;
            }
            if (Player.HasEffect<GelicWingSpikes>())
            {
                if (Player.whoAmI == Main.myPlayer && jump is UnicornMountJump)
                {
                    int dam = 25;
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Vector2 baseVel = Vector2.UnitX.RotatedBy(MathHelper.ToRadians(-10 * j));
                        int max = 4;
                        int ai2 = Player.FargoSouls().PureHeart ? 1 : 0;
                        for (int i = 0; i < max; i++)
                        {
                            Vector2 vel = Main.rand.NextFloat(5f, 10f) * j * baseVel.RotatedBy(-MathHelper.PiOver4 * 0.8f / max * i * j);
                            Projectile.NewProjectile(Player.GetSource_Accessory(Player.EffectItem<GelicWingSpikes>()), Player.Bottom - Vector2.UnitY * 8, vel, ModContent.ProjectileType<GelicWingSpike>(), FargoSoulsUtil.HighestDamageTypeScaling(Player, dam), 5f, Main.myPlayer, 0, 0, ai2);
                        }
                    }
                }
            }
        }
        public override void ModifyExtraJumpDurationMultiplier(ExtraJump jump, ref float duration)
        {
            if (Player.HasEffect<CobaltEffect>())
                duration *= 1.2f;
        }
        public void AddPet(bool toggle, bool vanityToggle, int buff, int proj)
        {
            if (vanityToggle)
            {
                PetsActive = false;
                return;
            }

            if (Player.whoAmI == Main.myPlayer && toggle && Player.FindBuffIndex(buff) == -1 && Player.ownedProjectileCounts[proj] < 1)
            {
                Projectile p = Main.projectile[Projectile.NewProjectile(Player.GetSource_Misc("Pet"), Player.Center.X, Player.Center.Y, 0f, -1f, proj, 0, 0f, Player.whoAmI)];
                p.netUpdate = true;
            }
        }
        public void AddMinion(Item item, bool toggle, int proj, int damage, float knockback)
        {
            if (Player.whoAmI != Main.myPlayer) return;
            if (Player.ownedProjectileCounts[proj] < 1 && Player.whoAmI == Main.myPlayer && toggle)
            {
                FargoSoulsUtil.NewSummonProjectile(Player.GetSource_Accessory(item), Player.Center, -Vector2.UnitY, proj, damage, knockback, Main.myPlayer);
            }
        }

        private void KillPets()
        {
            int petId = Player.miscEquips[0].buffType;
            int lightPetId = Player.miscEquips[1].buffType;

            Player.buffImmune[petId] = true;
            Player.buffImmune[lightPetId] = true;

            Player.ClearBuff(petId);
            Player.ClearBuff(lightPetId);

            //memorizes Player selections
            if (!WasAsocial)
            {
                HidePetToggle0 = Player.hideMisc[0];
                HidePetToggle1 = Player.hideMisc[1];

                WasAsocial = true;
            }

            //disables pet and light pet too!
            if (!Player.hideMisc[0])
            {
                Player.TogglePet();
            }

            if (!Player.hideMisc[1])
            {
                Player.ToggleLight();
            }

            Player.hideMisc[0] = true;
            Player.hideMisc[1] = true;
        }

        public static void Squeak(Vector2 center, float volume = 1f)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(new SoundStyle($"FargowiltasSouls/Assets/Sounds/SqueakyToy/squeak{Main.rand.Next(1, 7)}") with { Volume = volume }, center);
        }

        //        public override void CatchFish(Item fishingRod, Item bait, int power, int liquidType, int poolSize, int worldLayer, int questFish, ref int caughtType, ref bool junk)
        //        {
        //            if (bait.type == ModContent.ItemType<TruffleWormEX>())
        //            {
        //                caughtType = 0;
        //                bool spawned = false;
        //                for (int i = 0; i < 1000; i++)
        //                {
        //                    if (Main.projectile[i].active && Main.projectile[i].bobber
        //                        && Main.projectile[i].owner == Player.whoAmI && Player.whoAmI == Main.myPlayer)
        //                    {
        //                        Main.projectile[i].ai[0] = 2f; //cut fishing lines
        //                        Main.projectile[i].netUpdate = true;

        //                        if (!spawned && Main.projectile[i].wet && WorldSavingSystem.EternityMode && !NPC.AnyNPCs(NPCID.DukeFishron)) //should spawn boss
        //                        {
        //                            spawned = true;
        //                            if (Main.netMode == NetmodeID.SinglePlayer) //singlePlayer
        //                            {
        //                                EModeGlobalNPC.spawnFishronEX = true;
        //                                NPC.NewNPC((int)Main.projectile[i].Center.X, (int)Main.projectile[i].Center.Y + 100,
        //                                    NPCID.DukeFishron, 0, 0f, 0f, 0f, 0f, Player.whoAmI);
        //                                EModeGlobalNPC.spawnFishronEX = false;
        //                                Main.NewText("Duke Fishron EX has awoken!", 50, 100, 255);
        //                            }
        //                            else if (Main.netMode == NetmodeID.MultiPlayerClient) //MP, broadcast(?) packet from spawning Player's client
        //                            {
        //                                var netMessage = mod.GetPacket();
        //                                netMessage.Write((byte)FargowiltasSouls.PacketID.SpawnFishronEX);
        //                                netMessage.Write((byte)Player.whoAmI);
        //                                netMessage.Write((int)Main.projectile[i].Center.X);
        //                                netMessage.Write((int)Main.projectile[i].Center.Y + 100);
        //                                netMessage.Send();
        //                            }
        //                            else if (Main.netMode == NetmodeID.Server)
        //                            {
        //                                ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromLiteral("???????"), Color.White);
        //                            }
        //                        }
        //                    }
        //                }
        //                if (spawned)
        //                {
        //                    bait.stack--;
        //                    if (bait.stack <= 0)
        //                        bait.SetDefaults(0);
        //                }
        //            }
        //        }


        public int frameCounter = 0;
        public int frameSnow = 1;
        public int frameMutantAura = 0;
        //public int frameMutantLightning = 0;

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (ImmuneToDamage || (ShellHide && Player.GetCooldown<TurtleEffect>() >= 70))
            {
                foreach (var layer in PlayerDrawLayerLoader.Layers)
                {
                    if (!GoldShell || (layer.FullName != "FargowiltasSouls/GoldShellDrawLayer" && Player.GetCooldown<GoldKeyEffect>() > 30))
                        layer.Hide();
                }
            }
            else if (SpecialDash)
            {
                foreach (var layer in PlayerDrawLayerLoader.Layers)
                {
                    if (layer == PlayerDrawLayers.MountBack || layer == PlayerDrawLayers.MountFront)
                    {
                        layer.Hide();
                    }
                }
            }

            if (drawInfo.drawPlayer.FargoSouls().IsGrabbedBySpirit)
            {
                foreach (var layer in PlayerDrawLayerLoader.Layers)
                {
                    if (layer.FullName != "FargowiltasSouls/BandagedPlayerLayer")
                        layer.Hide();
                }
            }


            /*if (drawInfo.drawPlayer.wings == EquipLoader.GetEquipSlot(Mod, "FlightMasterySoul", EquipType.Wings))
            {
                foreach (var layer in PlayerDrawLayerLoader.Layers)
                {
                    if (layer == Terraria.DataStructures.PlayerDrawLayers.Wings)
                    {
                        //layer.Hide();
                    }
                }
            }*/

            //if (SquirrelMount)
            //{
            //    foreach (PlayerDrawLayer layer in PlayerDrawLayerLoader.Layers)
            //    {
            //        layer.


            //        if (layer != PlayerLayer.MountBack && PlayerLayer != PlayerLayer.MountFront && PlayerLayer != PlayerLayer.MiscEffectsFront && PlayerLayer != PlayerLayer.MiscEffectsBack)
            //        {
            //            PlayerLayer.visible = false;
            //        }
            //    }
            //}
            if (SwordGlobalItem.BroadswordRework(drawInfo.heldItem) && drawInfo.drawPlayer.ItemAnimationActive)
            {

                Terraria.DataStructures.PlayerDrawLayers.HeldItem.Hide();
            }
        }

        public int GetHealMultiplier(int heal)
        {
            float multiplier = 1f;
            bool squire = SquireEnchantItem != null;
            bool valhalla = ValhallaEnchantActive;
            if ((squire || valhalla))
            {
                bool forceEffect = SquireEnchantItem != null && SquireEnchantItem.ModItem is BaseEnchant && (ForceEffect<SquireEnchant>() || ForceEffect<ValhallaKnightEnchant>());
                if (Eternity)
                    multiplier = 5f;
                else if (forceEffect && valhalla)
                    multiplier = 1.25f;
                else if (valhalla || (forceEffect && squire))
                    multiplier = 1.15f;
                else if (squire)
                    multiplier = 1.10f;
            }

            if (MutantPresence)
                multiplier *= 0.8f;

            heal = (int)(heal * multiplier);

            return heal;
        }
        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            healValue = GetHealMultiplier(healValue);
            if (Player.HasEffect<ShroomiteHealEffect>())
                if (item.type == ItemID.Mushroom && healValue < 75)
                    healValue = 50;

            PatreonPlayer.Lumina_GetHealValue(Player, ref healValue);

            if (Player.HasEffect<HallowEffect>())
            {

                if (FargowiltasSouls.DrawingTooltips)
                {
                    float mult = Player.ForceEffect<HallowEffect>() ? 1.7f : 1.4f;
                    healValue = (int)(healValue * mult);
                }

                else
                    healValue = 0;
            }
        }

        public override void GetHealMana(Item item, bool quickHeal, ref int healValue)
        {
            if (BrambleArmor)
                healValue /= 2;
        }
        public void HealPlayer(int amount)
        {
            amount = GetHealMultiplier(amount);
            Player.statLife += amount;
            if (Player.statLife > Player.statLifeMax2)
                Player.statLife = Player.statLifeMax2;
            Player.HealEffect(amount);
        }

        public override void CopyClientState(ModPlayer clientClone)
        {
            FargoSoulsPlayer modPlayer = clientClone as FargoSoulsPlayer;
            modPlayer.Toggler = Toggler;
        }

        public void SyncToggle(AccessoryEffect effect)
        {
            if (!TogglesToSync.ContainsKey(effect))
                TogglesToSync.Add(effect, Player.GetToggle(effect).ToggleBool);
        }

        public void SyncActiveSkill(int index)
        {
            if (!SkillsToSync.ContainsKey(index))
                SkillsToSync.Add(index, ActiveSkills[index]);
        }

        /// <summary>
        /// Syncs <see cref="LocalMousePosition"/> to other clients in multiplayer. 
        /// </summary>
        public static void SyncLocalMousePosition(int toWho = -1, int fromWho = -1)
        {
            if (Main.gameMenu)
                return;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = FargowiltasSouls.Instance.GetPacket();
                packet.Write((byte)FargowiltasSouls.PacketID.SyncLocalMousePosition);
                packet.WriteVector2(Main.player[fromWho].FargoSouls().LocalMousePosition);
                Main.player[fromWho].FargoSouls().MouseSyncTimer = 0;
                packet.Send();
            }
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket defaultPacket = Mod.GetPacket();
            defaultPacket.Write((byte)FargowiltasSouls.PacketID.SyncDefaultToggles);
            defaultPacket.Write((byte)Player.whoAmI);
            defaultPacket.Write(Toggler_ExtraAttacksDisabled);
            defaultPacket.Write(Toggler_MinionsDisabled);
            defaultPacket.Write(Toggler_ExtraJumpsDisabled);
            defaultPacket.Send(toWho, fromWho);

            foreach (KeyValuePair<AccessoryEffect, bool> toggle in TogglesToSync)
            {
                ModPacket packet = Mod.GetPacket();

                packet.Write((byte)FargowiltasSouls.PacketID.SyncOneToggle);
                packet.Write((byte)Player.whoAmI);
                packet.Write(toggle.Key.FullName);
                packet.Write(toggle.Value);

                packet.Send(toWho, fromWho);
            }

            TogglesToSync.Clear();

            foreach (KeyValuePair<int, AccessoryEffect> skill in SkillsToSync)
            {
                ModPacket packet = Mod.GetPacket();

                packet.Write((byte)FargowiltasSouls.PacketID.SyncActiveSkill);
                packet.Write((byte)Player.whoAmI);
                packet.Write(skill.Key);
                int skillIndex = skill.Value == null ? -1 : skill.Value.Index;
                packet.Write(skillIndex);

                packet.Send(toWho, fromWho);
            }

            SkillsToSync.Clear();

            if (newPlayer)
            {
                SyncLocalMousePosition(toWho, fromWho);
            }
        }
        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            FargoSoulsPlayer modPlayer = clientPlayer as FargoSoulsPlayer;
            if (modPlayer.Toggler.Toggles != Toggler.Toggles)
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)FargowiltasSouls.PacketID.SyncTogglesOnJoin);
                packet.Write((byte)Player.whoAmI);
                packet.Write((byte)Toggler.Toggles.Count);

                for (int i = 0; i < Toggler.Toggles.Count; i++)
                {
                    packet.Write(Toggler.Toggles.Values.ElementAt(i).ToggleBool);
                }

                packet.Send();
            }
        }

        public void AddBuffNoStack(int buff, int duration)
        {
            if (!Player.HasBuff(buff) && ReallyAwfulDebuffCooldown <= 0)
            {
                Player.AddBuff(buff, duration);
                int d = Player.FindBuffIndex(buff);
                if (d != -1) //if debuff successfully applied
                    ReallyAwfulDebuffCooldown = Player.buffTime[d] + 240;
            }
        }

        public void TryAdditionalAttacks(int damage, DamageClass damageType)
        {

        }

        public Rectangle GetPrecisionHurtbox()
        {
            Rectangle hurtbox = Player.Hitbox;
            hurtbox.X += hurtbox.Width / 2;
            hurtbox.Y += hurtbox.Height / 2;
            hurtbox.Width = Math.Min(hurtbox.Width, hurtbox.Height);
            hurtbox.Height = Math.Min(hurtbox.Width, hurtbox.Height);
            hurtbox.X -= hurtbox.Width / 2;
            hurtbox.Y -= hurtbox.Height / 2;
            return hurtbox;
        }
        public bool ForceEffect(ModItem modItem, bool allowPaused = false)
        {
            bool CheckForces(int type)
            {
                int force = BaseEnchant.Force[type];
                if (force <= 0)
                    return BaseEnchant.CraftsInto[type] > 0 && CheckForces(BaseEnchant.CraftsInto[type]); //check force of enchant it crafts into, recursively
                return ForceEffects.Contains(force);
            }
            bool CheckWizard(int type)
            {
                if (WizardedItem != null && !WizardedItem.IsAir && WizardedItem.type == type)
                    return true;
                return BaseEnchant.CraftsInto[type] > 0 && CheckWizard(BaseEnchant.CraftsInto[type]);
            }
            if (TerrariaSoul)
                return true;

            if (CosmosForce)
                return true;

            if ((Main.gamePaused && !allowPaused) || modItem == null || modItem.Item == null || modItem.Item.IsAir)
                return false;

            if (modItem is BaseSoul || modItem is BaseForce)
                return true;

            if (modItem is BaseEnchant)
            {
                if (CheckWizard(modItem.Item.type) || CheckForces(modItem.Item.type))
                    return true;
            }


            return false;
        }
        public bool ForceEffect<T>(bool allowPaused = false) where T : BaseEnchant => ForceEffect(ModContent.GetInstance<T>(), allowPaused);
        public bool ForceEffect(int? enchType, bool allowPaused = false)
        {
            if (enchType == null || enchType <= 0)
                return false;

            ModItem item = ModContent.GetModItem((int)enchType);
            return item != null && ForceEffect(item, allowPaused);
        }
        public override void PreSavePlayer()
        {
            SquireEnchant.ResetMountStats(this);
        }

    }
}
