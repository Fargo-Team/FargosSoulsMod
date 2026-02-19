using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using System.Collections.Generic;
using System.Security.Cryptography.Pkcs;
using Terraria;
using static FargowiltasSouls.Core.Systems.DashManager;

namespace FargowiltasSouls.Core.ModPlayers
{
    public partial class FargoSoulsPlayer
    {
        #region armor
        public Item MutantSetBonusItem;
        public bool GodEaterImbue;
        public bool AbomMinion;
        public bool PhantasmalRing;
        public bool EridanusSet;
        public bool EridanusEmpower;
        public int EridanusTimer;
        public bool GaiaSet;
        public bool GaiaOffense;
        public bool StyxCharge;
        public bool StyxSet;
        public int StyxMeter;
        public int StyxTimer;
        public int StyxAttackReadyTimer;
        public bool NekomiSet;
        public int NekomiMeter;
        public int NekomiTimer;
        public int NekomiHitCD;
        public int NekomiAttackReadyTimer;
        public const int SuperAttackMaxWindow = 30;
        #endregion

        #region minions
        public bool SquirrelMinion;
        public bool BrainMinion;
        public bool EaterMinion;
        public bool PixieMinion;
        public bool BigBrainMinion;
        public bool DukeFishron;
        public bool GelatinMinion;
        public bool OmniscienceMinion;
        #endregion

        #region mount
        public bool SquirrelMount;
        #endregion

        #region pet
        public bool SeekerOfAncientTreasures;
        public bool AccursedSarcophagus;
        public bool BabySilhouette;
        public bool BabyLifelight;
        public bool BiteSizeBaron;
        public bool Nibble;
        public bool ChibiDevi;
        public bool MutantSpawn;
        public bool BabyAbom;
        public bool PetsActive;
        public bool Eridinis;
        public bool BabyNature;
        public bool MiniCoffin;
        public bool MiniTrojanSquirrel;
        public bool BabyEarth;
        public bool BabyBaron;
        #endregion

        #region enchantments

        // new forces
        public int CosmosMoonCycle;
        public bool CosmosForce;
        public bool LifeForceActive;
        public float AncientShadowCounter;
        public NPC AncientShadowTarget;

        public int TimeSinceHurt;

        //force of timber
        public bool MahoganyCanUseDR;
        public bool WoodEnchantDiscount;
        //force of terra
        public bool GuardRaised;
        public int ParryDebuffImmuneTime;
        public int ShieldCooldownMax;
        public bool LavaWet;
        public float TinCritMax = 25;
        public float TinCrit = 0;
        public int TinProcCD;
        public bool TinCritBuffered;

        public bool ChlorophyteEnchantActive = false;
        public bool MonkEnchantActive = false;
        public bool ShinobiEnchantActive = false;
        public bool CanShinobiTeleport;

        public bool TitaniumDRBuff;
        public bool TitaniumCD;
        public Item SquireEnchantItem;
        public bool ValhallaEnchantActive = false;

        public int NinjaDecrementCD;
        public static int NinjaDecrementMaxCD = 20;

        public Item PlatinumEffect;
        public float MythrilTimer;
        public int MythrilDelay;
        public int MythrilSoundCooldown;
        public int MythrilMaxTime => Player.HasEffect<MythrilEffect>() ? Player.ForceEffect<MythrilEffect>() ? 300 : 180 : 180;
        public float MythrilMaxSpeedBonus => Player.HasEffect<MythrilEffect>() ? Player.ForceEffect<MythrilEffect>() ? 2f : 1.75f : 1.75f;

        public bool GalacticMinionsDeactivated = false;
        public bool GalacticMinionsDeactivatedBuffer = false; // Needed to make sure the item effect is applied during the entirety of the update cycle, so it doesn't miss anything

        public int DeactivatedMinionEffectCount = 0;

        public int CrimsonRegenAmount;

        public List<int> ForbiddenTornados = [];
        public List<int> ShadowOrbs = [];
        public int SnowEnchantBuildup;
        public int SnowDelay;
        public bool GoldEnchMoveCoins;
        public bool GoldShell;
        private int goldHP;
        public float HallowHealTotal;
        public int HuntressStage;
        public int HuntressMissCD;
        public double AdamantiteSpread;
        public bool HeldItemAdamantiteValid;
        public Item AdamantiteItem;

        public bool CanCobaltJump;
        public bool JustCobaltJumped;
        public bool CobaltEnchantActive = false;
        public bool ApprenticeEnchantActive;
        public bool DarkArtistEnchantActive;
        public int Beetles;
        public float BeetleCharge;
        public int BeetleHitCD;
        public int BorealVolleyTimer;
        public int BorealCounter;
        public int BorealDelay;
        public int BorealDamage;
        public int PalmWoodForceCD;
        public bool CrystalEnchantActive = false;

        public int MonkDashing;

        public Projectile CrystalSmokeBombProj = null;
        public bool FirstStrike;
        public bool CrystalAssassinDiagonal;

        public int IFrameDashTimer;
        public bool IFrameDash;
        public int EarthTimer;
        public int EarthAdamantiteCharge;

        //public int RainCD;
        public int RainDRTimer;

        public int DashCD;

        public bool SnowVisual;
        public bool MinionCrits;
        //public bool squireReduceIframes;
        public bool FreezeTime;
        public int freezeLength;

        public bool MoltenAmplified;

        public int HallowRepelTime;
        public float TurtleShellHP = TurtleEffect.TurtleShellMaxHP;
        public bool TurtleShellBroken;
        public bool ShellHide;
        public int ValhallaVerticalDashing;
        public bool WizardEnchantActive;
        public bool WizardTooltips;
        public Item WizardedItem;
        public Item WizardBuffItem;

        public bool MiningImmunity;

        public bool AnglerEnchant;

        public HashSet<int> ForceEffects = [];

        #endregion

        # region soul effects

        //universe soul
        public bool MeleeSoul;
        public bool MagicSoul;
        public bool RangedSoul;
        public bool SummonSoul;
        public bool UniverseSoul;
        public bool UniverseSoulBuffer; // Needed to make sure the item effect is applied during the entirety of the update cycle, so it doesn't miss anything

        //dimension soul
        public bool ColossusSoul;
        public bool SupersonicSoul;
        public bool SupersonicDodge;
        public bool WorldShaperSoul;
        public bool FlightMasterySoul;
        public int FlightSoulWingFrameX;
        public bool BuilderMode;
        public bool DimensionSoul;
        public bool TrawlerSoul;

        public bool TerrariaSoul;

        public bool VoidSoul;
        public bool Eternity;
        public float TinEternityDamage;

        public int MinionSlotsNonstack;
        public int SentrySlotsNonstack;
        #endregion

        #region eternity items

        // supreme deathbringer fairy
        public Item SlimyShieldItem;
        public bool SlimyShieldFalling;
        public bool BerserkedFromAgitation = false;
        public Item QueenStingerItem;
        public Item NecromanticBrewItem;
        public float NecromanticBrewRotation;        
        public bool SkeletronArms;
        public bool SupremeDeathbringerFairy;

        public int IsDashingTimer;
        public bool DeerSinewNerf;

        // pure heart
        public Item RottingHeartItem;
        public int GuttedHeartCD = 60; //should prevent spawning despite disabled toggle when loading into world
        public bool PungentEyeballMinion;
        public bool PungentEyeball;
        public Item GelicWingsItem;
        public bool PureHeart;

        //lithospheric lantern
        public bool LanternGuarding;
        public int RunicRitualManaGoal;
        public int RunicRitualManaStored;
        public int RunicRitualTime;
        public bool CrystalSkullMinion;
        public bool CrystalSkull;
        public bool SecurityWallet;

        // dubious circuitry
        public bool FusedLensCursed;
        public bool FusedLensIchor;
        public bool DubiousCircuitry;
        public bool Supercharged;
        public bool TwinsInstall;
        public bool Probes;

        //verdant doomsayer mask
        public bool PlanterasChild;
        public Item LihzahrdTreasureBoxItem;
        public int GroundPound;
        public bool LunarCultist;

        //heart of the master
        public Item BetsysHeartItem;
        public bool BetsyDashing;
        public bool MutantAntibodies;
        public Item ChaliceofTheMoonItem;
        public bool TrueEyes;
        public bool HeartofTheMaster;
        public bool CirnoGraze;        
        public bool MiniSaucer;        
        public bool PrecisionSeal;
        public bool PrecisionSealNoDashNoJump;

        public bool SoulofTheMaster;

        //bionomic cluster
        public bool SandsofTime;
        public bool NymphsPerfume;
        public bool NymphsPerfumeRespawn;
        public int NymphsPerfumeRestoreLife;
        public bool RainbowSlime;
        public bool TimsConcoction;
        public bool TimsInspect;

        public bool ReceivedMasoGift;

        public bool Graze;
        public float GrazeRadius;
        public bool WasHurtBySomething;

        //sibling items
        public double DeviGrazeBonus;
        public bool DeviGraze;
        public Item DevianttHeartItem;
        public Item AnabasisCellItem;
        public bool AnabasisCellRevived;
        public bool AbomRebirth;
        public bool BurningDesire;
        public Item MutantEyeItem;
        public bool MutantEyeVisual;

        #endregion

        #region consumable perma
        public bool MutantsDiscountCard;
        public bool MutantsCreditCard;
        public bool MutantsPactSlot;
        public bool DeerSinew;
        public bool OrdinaryCarrot;
        public bool ConcentratedRainbowMatter;
        public bool RabiesVaccine;
        #endregion

        #region buffs
        public bool Ambrosia;
        public bool SpecialDash;
        #endregion

        #region debuffs
        public bool Hexed;
        public int HexedInflictor = -1;
        public bool Unstable;
        private int unstableCD;
        public bool Fused;
        public bool FusedSpawnedBomb;
        public bool Shadowflame;
        public bool Daybroken;
        public bool Oiled;
        public bool DeathMarked;
        public bool DeathMarkedSkullPresent;
        public bool noDodge;
        public bool NoMomentum;
        public bool Bloodthirsty;
        public bool Unlucky;
        public bool DisruptedFocus;
        public bool BaronsBurden;
        public bool BleedingOut;

        public bool Smite;
        public bool Anticoagulation;
        public bool BloodDrinker;
        public bool IvyVenom;
        public bool Neurotoxin;
        public bool GodEater;               //defense removed, endurance removed, colossal DOT
        public bool FlamesoftheUniverse;    //activates various vanilla debuffs
        public int StatLifePrevious = -1;   //used for mutantNibble
        public bool Asocial;                //disables minions, disables pets
        public bool WasAsocial;
        public bool HidePetToggle0 = true;
        public bool HidePetToggle1 = true;
        public bool BoneFracture;
        public bool Defenseless;
        public int DefenselessLostDefense;
        public int DefenseRecoveryTimer;
        public bool Rotting;                //inflicts DOT and almost every stat reduced
        public bool SqueakyToy;             //all attacks do one damage and make squeaky noises
        public bool Atrophied;              //melee speed and damage reduced. maybe Player cannot fire melee projectiles?
        public bool Jammed;                 //ranged damage and speed reduced, all non-custom ammo set to baseline ammos
        public bool Slimed;
        public byte lightningRodTimer;
        public bool ReverseManaFlow;
        public bool CurseoftheMoon;
        public bool OceanicMaul;
        public int MaxLifeReduction;
        public int CurrentLifeReduction;
        public int LifeReductionUpdateTimer;
        public bool Midas;
        public bool HadMutantPresence;
        public bool MutantPresence;
        public bool MutantPresenceBuffer;
        public bool MutantDesperation;
        public int PresenceTogglerTimer;
        public bool MutantFang;
        public bool Swarming;
        public bool LowGround;
        public int FallthroughTimer;
        public bool Illuminated;
        public bool Mash;
        public bool GrabDamage;
        public bool[] MashPressed = new bool[4];
        public float MashCounter;
        public float FramesSinceLastMash;
        public bool Berserked;
        public bool Stunned;
        public bool HaveCheckedAttackSpeed;
        public bool HasJungleRose;
        public bool Quicksanding;


        public int ReallyAwfulDebuffCooldown;
        #endregion

        #region expert accessories
        public bool UniverseCore;
        public Item SquirrelCharm;
        public bool OxygenTank;
        #endregion

        #region misc effects

        public int shieldTimer;
        public int shieldCD;
        public int shieldHeldTime;
        public bool wasHoldingShield;
        public int LightslingerHitShots;
        public int ChargeSoundDelay = 0;

        public int NoUsingItems;

        public bool HasDash;
        private DashType fargoDash;
        public DashType FargoDash
        {
            get => fargoDash;
            set
            {
                fargoDash = value;
                if (value != DashType.None)
                    HasDash = true;
            }
        }

        public int WeaponUseTimer;
        #endregion

    }
}
