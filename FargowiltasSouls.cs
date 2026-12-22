global using FargowiltasSouls.Core.ModPlayers;
global using FargowiltasSouls.Core.Toggler;
global using Color = Microsoft.Xna.Framework.Color;
global using FargoTexture = FargowiltasSouls.Core.AssetReferences.Assets.Textures;
global using OpCodes = Mono.Cecil.Cil.OpCodes;
global using Player = Terraria.Player;
global using Point = Microsoft.Xna.Framework.Point;
global using Rectangle = Microsoft.Xna.Framework.Rectangle;
global using ShaderEffect = FargowiltasSouls.Core.AssetReferences.Assets.Effects.Shaders;
global using Vector2 = Microsoft.Xna.Framework.Vector2;
using Fargowiltas.Common.Systems.Collections;
using Fargowiltas.Content.NPCs.MutantNPC;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Bosses.DragonSnatcher;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Content.Items.Dyes;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Content.NPCs;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Dungeon;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.OOA;
using FargowiltasSouls.Content.Patreon.Volknet;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using FargowiltasSouls.Content.Quests;
using FargowiltasSouls.Content.Sky;
using FargowiltasSouls.Content.Sky.Mutant;
using FargowiltasSouls.Content.SquirrelWorkshop;
using FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries;
using FargowiltasSouls.Content.UI.MainMenus;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.ModSupport;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static Terraria.GameContent.Creative.CreativePowers;

[assembly: InternalsVisibleTo("Fargowiltas")]
[assembly: InternalsVisibleTo("FargowiltasMusic")]
[assembly: InternalsVisibleTo("FargoSeeds")]
[assembly: InternalsVisibleTo("FargowiltasCrossmod")]
[assembly: InternalsVisibleTo("FargowiltasSoulsDLC")]
[assembly: InternalsVisibleTo("Satanist")]
[assembly: InternalsVisibleTo("SecretsOfTheSouls")]
namespace FargowiltasSouls
{
    public partial class FargowiltasSouls : Mod
    {
        internal static DeviQuestTracker questTracker;

        public static Mod MutantMod;
        public static Mod BOBW;
        public static Mod MusicMod;
        public static Mod SoulsDLC;
        //public static Mod CalamityMod; // Replaced with Fargowiltas.Fargowiltas.CalamityMod
        public static Mod MusicDisplay;
        public static Mod RedemptionMod;
        public static Mod CalamityFables;
        public static Mod SpiritReforged;
        public static Mod RemnantsMod;
        public static Mod RecipeBrowser;

        /// <summary>
        /// Toggles unfinished contentpieces.
        /// Disable locally when building for Patreon Betas.
        /// </summary>
        public static bool LoadWIP => true;


        //internal static ModKeybind FreezeKey;
        //internal static ModKeybind GoldKey;
        //internal static ModKeybind SmokeBombKey;
        //internal static ModKeybind SpecialDashKey;
        //internal static ModKeybind BombKey;
        internal static ModKeybind PrecisionSealKey;
        //internal static ModKeybind MagicalBulbKey;
        //internal static ModKeybind FrigidSpellKey;
        //internal static ModKeybind DebuffInstallKey;
        //internal static ModKeybind AmmoCycleKey;

        internal static ModKeybind ActiveSkill1Key;
        internal static ModKeybind ActiveSkill2Key;
        internal static ModKeybind ActiveSkill3Key;
        internal static ModKeybind ActiveSkill4Key; // Unused
        internal static ModKeybind ActiveSkillMenuKey;
        internal static ModKeybind SoulToggleKey;

        public static List<TitleLinkButton> fargoTitleLinks = new List<TitleLinkButton>();
        internal static ModKeybind[] ActiveSkillKeys { get => [ActiveSkill1Key, ActiveSkill2Key, ActiveSkill3Key, ActiveSkill4Key]; }


        public static List<int> DebuffIDs;
        public static List<int> DefenseReducingDebuffs;

        internal static FargowiltasSouls Instance;

        internal bool LoadedNewSprites;

        internal static float OldMusicFade;

        public UserInterface CustomResources;

        internal static Dictionary<int, int> ModProjDict = [];

        public static bool DrawingTooltips = false;

        private static bool MoveDeerclopsChecklistEntry = true;

        internal static string? RecipeBrowserQueryItemKey = null;
        internal static ModPlayer? RecipeBrowserPlayer = null;

        internal struct TextureBuffer
        {
            public static readonly Dictionary<int, Asset<Texture2D>> NPC = [];
            public static readonly Dictionary<int, Asset<Texture2D>> NPCHeadBoss = [];
            public static readonly Dictionary<int, Asset<Texture2D>> Gore = [];
            public static readonly Dictionary<int, Asset<Texture2D>> Golem = [];
            public static readonly Dictionary<int, Asset<Texture2D>> Dest = [];
            public static readonly Dictionary<int, Asset<Texture2D>> GlowMask = [];
            public static readonly Dictionary<int, Asset<Texture2D>> Extra = [];
            public static readonly Dictionary<int, Asset<Texture2D>> Projectile = [];
            public static Asset<Texture2D> Ninja = null;
            public static Asset<Texture2D> Probe = null;
            public static Asset<Texture2D> BoneArm = null;
            public static Asset<Texture2D> BoneArm2 = null;
            public static Asset<Texture2D> BoneLaser = null;
            public static Asset<Texture2D> BoneEyes = null;
            public static Asset<Texture2D> Chain12 = null;
            public static Asset<Texture2D> Chain26 = null;
            public static Asset<Texture2D> Chain27 = null;
            public static Asset<Texture2D> Wof = null;
            public static Asset<Texture2D> EyeLaser = null;
        }

        public override void Load()
        {
            Instance = this;
            ModLoader.TryGetMod("Fargowiltas", out MutantMod);
            ModLoader.TryGetMod("FargoSeeds", out BOBW);
            ModLoader.TryGetMod("FargowiltasMusic", out MusicMod);
            ModLoader.TryGetMod("FargowiltasCrossmod", out SoulsDLC);
            ModLoader.TryGetMod("MusicDisplay", out MusicDisplay);
            ModLoader.TryGetMod("Redemption", out RedemptionMod);
            ModLoader.TryGetMod("CalamityFables", out CalamityFables);
            ModLoader.TryGetMod("Remnants", out RemnantsMod);
            ModLoader.TryGetMod("RecipeBrowser", out RecipeBrowser);
            ModLoader.TryGetMod("SpiritReforged", out SpiritReforged);

            TrojanSquirrel.LoadHeadIcon();
            DeviBoss.LoadHeadIcon();
            AbomBoss.LoadHeadIcon();

            List<TitleLinkButton> titleLinks = fargoTitleLinks;
            titleLinks.Add(MakeSimpleButton("TitleLinks.Discord", "https://discord.gg/fargo", 0));
            titleLinks.Add(MakeSimpleButton("TitleLinks.Wiki", "https://fargosmods.wiki.gg", 1));
            titleLinks.Add(MakeSimpleButton("Mods.FargowiltasSouls.UI.TitleLinks.Patreon", "https://www.patreon.com/c/fargoteam", 2));
            titleLinks.Add(MakeSimpleButton("Mods.FargowiltasSouls.UI.TitleLinks.Github", "https://github.com/Fargowilta", 3));

            SkyManager.Instance["FargowiltasSouls:EridanusSky"] = new EridanusSky();

            SkyManager.Instance["FargowiltasSouls:AbomBoss1"] = new AbomSkyP1();
            SkyManager.Instance["FargowiltasSouls:AbomBoss"] = new AbomSky();

            SkyManager.Instance["FargowiltasSouls:MutantBoss1"] = new MutantSkyP1();
            SkyManager.Instance["FargowiltasSouls:MutantBoss"] = new MutantSky();
            SkyManager.Instance["FargowiltasSouls:MutantBoss2"] = new MutantSky2();

            SkyManager.Instance["FargowiltasSouls:MoonLordSky"] = new MoonLordSky();

            SkyManager.Instance["FargowiltasSouls:CultistSky"] = new CultistSky();

            SkyManager.Instance["FargowiltasSouls:DeviSky"] = new DeviSky();

            SkyManager.Instance["FargowiltasSouls:BaronSky"] = new BaronSky();

            SkyManager.Instance["FargowiltasSouls:LifelightSky"] = new LifelightSky();

            Filters.Scene["CrystalDestructionVortex2"] = new Filter(new ScreenShaderData("FilterCrystalDestructionVortex").UseImage("Images/Misc/noise"), EffectPriority.VeryHigh);

            PrecisionSealKey = KeybindLoader.RegisterKeybind(this, "PrecisionSeal", "LeftShift");
            ActiveSkill1Key = KeybindLoader.RegisterKeybind(this, "ActiveSkill1", "Z");
            ActiveSkill2Key = KeybindLoader.RegisterKeybind(this, "ActiveSkill2", "X");
            ActiveSkill3Key = KeybindLoader.RegisterKeybind(this, "ActiveSkill3", "C");
            ActiveSkillMenuKey = KeybindLoader.RegisterKeybind(this, "ActiveSkillMenu", "N");
            SoulToggleKey = KeybindLoader.RegisterKeybind(this, "EffectToggle", ".");

            FargoUIManager.LoadUI();
            AdvisorCategoryManager.SetupCategories();

            questTracker = new DeviQuestTracker();

            if (Main.netMode != NetmodeID.Server)
            {
                #region shaders
                //loading shaders from refs
                GameShaders.Misc["LCWingShader"] = new MiscShaderData(AssetReferences.Assets.Effects.Armor.LifeChampionShader.Asset, "LCWings");
                GameShaders.Armor.BindShader(ModContent.ItemType<LifeDye>(), new ArmorShaderData(AssetReferences.Assets.Effects.Armor.LifeChampionShader.Asset, "LCArmor").UseColor(new Color(1f, 0.647f, 0.839f)).UseSecondaryColor(Color.Goldenrod));

                GameShaders.Misc["WCWingShader"] = new MiscShaderData(AssetReferences.Assets.Effects.Armor.WillChampionShader.Asset, "WCWings");
                GameShaders.Armor.BindShader(ModContent.ItemType<WillDye>(), new ArmorShaderData(AssetReferences.Assets.Effects.Armor.WillChampionShader.Asset, "WCArmor").UseColor(Color.DarkOrchid).UseSecondaryColor(Color.LightPink).UseImage("Images/Misc/noise"));

                GameShaders.Misc["GaiaShader"] = new MiscShaderData(AssetReferences.Assets.Effects.Armor.GaiaShader.Asset, "GaiaGlow");
                GameShaders.Armor.BindShader(ModContent.ItemType<GaiaDye>(), new ArmorShaderData(AssetReferences.Assets.Effects.Armor.GaiaShader.Asset, "GaiaArmor").UseColor(new Color(0.44f, 1, 0.09f)).UseSecondaryColor(new Color(0.5f, 1f, 0.9f)));

                GameShaders.Misc["FargowiltasSouls:QueenSlime"] = new MiscShaderData(Main.PixelShaderRef, "QueenSlime");
                GameShaders.Misc["FargowiltasSouls:QueenSlime"].UseImage1(Assets.Request<Texture2D>("Assets/Textures/EModeResprites/QueenSlimePalettes/EternityQueenSlime"));
                GameShaders.Misc["FargowiltasSouls:QueenSlime"].UseImage2("Images/Extra_" + 179);

                GameShaders.Misc["FargowiltasSouls:KingSlime"] = new MiscShaderData(Main.PixelShaderRef, "QueenSlime");
                GameShaders.Misc["FargowiltasSouls:KingSlime"].UseImage1(Assets.Request<Texture2D>("Assets/Textures/EModeResprites/QueenSlimePalettes/EternityKingSlime"));
                GameShaders.Misc["FargowiltasSouls:KingSlime"].UseImage2("Images/Extra_" + 179);

                Filters.Scene["FargowiltasSouls:Solar"] = new Filter(Filters.Scene["MonolithSolar"].GetShader(), EffectPriority.Medium);
                Filters.Scene["FargowiltasSouls:Vortex"] = new Filter(Filters.Scene["MonolithVortex"].GetShader(), EffectPriority.Medium);
                Filters.Scene["FargowiltasSouls:Nebula"] = new Filter(Filters.Scene["MonolithNebula"].GetShader(), EffectPriority.Medium);
                Filters.Scene["FargowiltasSouls:Stardust"] = new Filter(Filters.Scene["MonolithStardust"].GetShader(), EffectPriority.Medium);

                var edgeShader = FargowiltasSouls.Instance.Assets.Request<Effect>("Assets/Effects/Shaders/MaskEdge", AssetRequestMode.ImmediateLoad);
                GameShaders.Misc["FargowiltasSouls:MaskEdge"] = new MiscShaderData(edgeShader, "EdgePass");
                var maskShader = FargowiltasSouls.Instance.Assets.Request<Effect>("Assets/Effects/Shaders/Masking", AssetRequestMode.ImmediateLoad);
                GameShaders.Misc["FargowiltasSouls:Masking"] = new MiscShaderData(maskShader, "MaskingPass");
                #endregion shaders
            }
        }

        public override void Unload()
        {
            static void RestoreSprites(Dictionary<int, Asset<Texture2D>> buffer, Asset<Texture2D>[] original)
            {
                foreach (KeyValuePair<int, Asset<Texture2D>> pair in buffer)
                    original[pair.Key] = pair.Value;

                buffer.Clear();
            }

            RestoreSprites(TextureBuffer.NPC, TextureAssets.Npc);
            RestoreSprites(TextureBuffer.NPCHeadBoss, TextureAssets.NpcHeadBoss);
            RestoreSprites(TextureBuffer.Gore, TextureAssets.Gore);
            RestoreSprites(TextureBuffer.Golem, TextureAssets.Golem);
            RestoreSprites(TextureBuffer.Dest, TextureAssets.Dest);
            RestoreSprites(TextureBuffer.GlowMask, TextureAssets.GlowMask);
            RestoreSprites(TextureBuffer.Extra, TextureAssets.Extra);
            RestoreSprites(TextureBuffer.Projectile, TextureAssets.Projectile);

            if (TextureBuffer.Ninja != null)
                TextureAssets.Ninja = TextureBuffer.Ninja;
            if (TextureBuffer.Probe != null)
                TextureAssets.Probe = TextureBuffer.Probe;
            if (TextureBuffer.BoneArm != null)
                TextureAssets.BoneArm = TextureBuffer.BoneArm;
            if (TextureBuffer.BoneArm2 != null)
                TextureAssets.BoneArm2 = TextureBuffer.BoneArm2;
            if (TextureBuffer.BoneLaser != null)
                TextureAssets.BoneLaser = TextureBuffer.BoneLaser;
            if (TextureBuffer.BoneEyes != null)
                TextureAssets.BoneEyes = TextureBuffer.BoneEyes;
            if (TextureBuffer.Chain12 != null)
                TextureAssets.Chain12 = TextureBuffer.Chain12;
            if (TextureBuffer.Chain26 != null)
                TextureAssets.Chain26 = TextureBuffer.Chain26;
            if (TextureBuffer.Chain27 != null)
                TextureAssets.Chain27 = TextureBuffer.Chain27;
            if (TextureBuffer.Wof != null)
                TextureAssets.Wof = TextureBuffer.Wof;

            ToggleLoader.Unload();

            SoulToggleKey = null;
            PrecisionSealKey = null;

            ActiveSkill1Key = null;
            ActiveSkill2Key = null;
            ActiveSkill3Key = null;
            ActiveSkillMenuKey = null;

            DebuffIDs?.Clear();
            DefenseReducingDebuffs?.Clear();

            ModProjDict.Clear();

            Instance = null;

        }

        public override object Call(params object[] args) => SoulsModCalls.HandleModCall(args); // Our mod calls can be found in ModCalls.cs.

        //bool sheet
        public override void PostSetupContent()
        {
            try
            {
                // have to do in post setup or it won't work
                EModeGlobalItem.SetupBossConsumables();

                //CalamityCompatibility = new CalamityCompatibility(this).TryLoad() as CalamityCompatibility;
                //ThoriumCompatibility = new ThoriumCompatibility(this).TryLoad() as ThoriumCompatibility;
                //SoACompatibility = new SoACompatibility(this).TryLoad() as SoACompatibility;
                //MasomodeEXCompatibility = new MasomodeEXCompatibility(this).TryLoad() as MasomodeEXCompatibility;
                //BossChecklistCompatibility = (BossChecklistCompatibility)new BossChecklistCompatibility(this).TryLoad();

                //if (BossChecklistCompatibility != null)
                //    BossChecklistCompatibility.Initialize();

                if (Fargowiltas.Fargowiltas.WikiThisMod is Mod wikithis && !Main.dedServ)
                {
                    wikithis.Call("AddModURL", this, "https://fargosmods.wiki.gg/wiki/{}");

                    // You can also use call ID for some calls!
                    //wikithis.Call(0, this, "https://examplemod.wiki.gg/wiki/{}");

                    // Alternatively, you can use this instead, if your wiki is on terrariamods.fandom.com
                    //wikithis.Call(0, this, "https://terrariamods.fandom.com/wiki/Example_Mod/{}");
                    //wikithis.Call("AddModURL", this, "https://terrariamods.fandom.com/wiki/Example_Mod/{}");

                    // If there wiki on other languages (such as russian, spanish, chinese, etch), then you can also call that:
                    //wikithis.Call(0, this, "https://examplemod.wiki.gg/zh/wiki/{}", GameCulture.CultureName.Chinese)

                    // If you want to replace default icon for your mod, then call this. Icon should be 30x30, either way it will be cut.
                    //wikithis.Call("AddWikiTexture", this, ModContent.Request<Texture2D>(pathToIcon));
                    //wikithis.Call(3, this, ModContent.Request<Texture2D>(pathToIcon));
                }

                if (RecipeBrowser is Mod recipeBrowser)
                {
                    RecipeBrowserQueryItemKey = (RecipeBrowser.GetType().GetField("QueryHoveredItemHotKey", FargoSoulsUtil.UniversalBindingFlags)?.GetValue(RecipeBrowser) as ModKeybind)?.FullName;
                    RecipeBrowser.TryFind("RecipeBrowserPlayer", out RecipeBrowserPlayer);
                }

                DebuffIDs =
                [
                    BuffID.Bleeding,
                    BuffID.OnFire,
                    BuffID.Rabies,
                    BuffID.Confused,
                    BuffID.Weak,
                    BuffID.BrokenArmor,
                    BuffID.Darkness,
                    BuffID.Slow,
                    BuffID.Cursed,
                    BuffID.Poisoned,
                    BuffID.Silenced,
                    BuffID.CursedInferno,
                    BuffID.Frostburn,
                    BuffID.Chilled,
                    BuffID.Frozen,
                    BuffID.Burning,
                    BuffID.Suffocation,
                    BuffID.Ichor,
                    BuffID.Venom,
                    BuffID.Blackout,
                    BuffID.Slimed,
                    BuffID.Electrified,
                    BuffID.MoonLeech,
                    BuffID.Rabies,
                    BuffID.Webbed,
                    BuffID.Stoned,
                    BuffID.Dazed,
                    BuffID.Obstructed,
                    BuffID.VortexDebuff,
                    BuffID.WitheredArmor,
                    BuffID.WitheredWeapon,
                    BuffID.OgreSpit,
                    BuffID.OnFire3,
                    BuffID.Frostburn2,
                    BuffID.Starving,
                    BuffID.Shimmer,
                    ModContent.BuffType<AnticoagulationBuff>(),
                    ModContent.BuffType<BerserkedBuff>(),
                    ModContent.BuffType<BloodthirstyBuff>(),
                    ModContent.BuffType<ClippedWingsBuff>(),
                    ModContent.BuffType<CurseoftheMoonBuff>(),
                    ModContent.BuffType<DefenselessBuff>(),
                    ModContent.BuffType<FlamesoftheUniverseBuff>(),
                    ModContent.BuffType<HallowIlluminatedBuff>(),
                    ModContent.BuffType<FusedBuff>(),
                    ModContent.BuffType<HexedBuff>(),
                    ModContent.BuffType<IvyVenomBuff>(),
                    ModContent.BuffType<BoneFractureBuff>(),
                    ModContent.BuffType<LightningRodBuff>(),
                    ModContent.BuffType<MarkedforDeathBuff>(),
                    ModContent.BuffType<MidasBuff>(),
                    ModContent.BuffType<OceanicMaulBuff>(),
                    ModContent.BuffType<OceanicSealBuff>(),
                    ModContent.BuffType<OiledBuff>(),
                    ModContent.BuffType<RottingBuff>(),
                    ModContent.BuffType<ShadowflameBuff>(),
                    ModContent.BuffType<SmiteBuff>(),
                    ModContent.BuffType<SqueakyToyBuff>(),
                    ModContent.BuffType<StunnedBuff>(),
                    ModContent.BuffType<SwarmingBuff>(),
                    ModContent.BuffType<UnstableBuff>(),
                    ModContent.BuffType<AbomFangBuff>(),
                    ModContent.BuffType<AbomPresenceBuff>(),
                    ModContent.BuffType<MutantFangBuff>(),
                    ModContent.BuffType<MutantPresenceBuff>(),
                    ModContent.BuffType<AbomRebirthBuff>(),
                    ModContent.BuffType<TimeFrozenBuff>(),
                    ModContent.BuffType<TwinsInstallBuff>(),
                    ModContent.BuffType<BleedingOutBuff>()
                ];
                DefenseReducingDebuffs =
                [
                    BuffID.Weak,
                    BuffID.BrokenArmor,
                    BuffID.Ichor,
                    BuffID.WitheredArmor,
                    BuffID.BetsysCurse,
                    ModContent.BuffType<CurseoftheMoonBuff>(),
                    ModContent.BuffType<BerserkedBuff>(), //technically only reduces dr but eh
                    ModContent.BuffType<DefenselessBuff>(),
                    ModContent.BuffType<FlamesoftheUniverseBuff>(),
                    ModContent.BuffType<OceanicMaulBuff>(),
                    ModContent.BuffType<TwinsInstallBuff>()
                ];

                const int k = 1000;
                FargoNPCSets.SwarmHealth[ModContent.NPCType<RoyalSubject>()] = 5100;
                FargoNPCSets.SwarmHealth[ModContent.NPCType<GelatinSubject>()] = 10 * k;
                FargoNPCSets.SwarmHealth[ModContent.NPCType<CrystalLeaf>()] = 80 * k;

                BossChecklistCompatibility();

                MutantModCalls();
                BoBWCalls();

                MenuLoader.LastSelectedModMenu = ModContent.GetInstance<FargoMenuScreen>().FullName;
            }
            catch (Exception e)
            {
                Logger.Warn("FargowiltasSouls PostSetupContent Error: " + e.StackTrace + e.Message);
            }
        }

        public void MutantModCalls()
        {
            //mutant shop
            Mod fargos = MutantMod;
            fargos.Call("AddSummon", 0.5f, "FargowiltasSouls", "SquirrelCoatofArms", new Func<bool>(() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel]), Item.buyPrice(0, 4));
            fargos.Call("AddSummon", 2.79f, "FargowiltasSouls", "CursedArtifact", new Func<bool>(() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin]), Item.buyPrice(0, 9));
            fargos.Call("AddSummon", 6.9f, "FargowiltasSouls", "DevisCurse", new Func<bool>(() => WorldSavingSystem.DownedDevi), Item.buyPrice(0, 17, 50));
            fargos.Call("AddSummon", 8.7f, "FargowiltasSouls", "MechLure", new Func<bool>(() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron]), Item.buyPrice(0, 22));
            fargos.Call("AddSummon", 11.49f, "FargowiltasSouls", "CrystallineEffigy", new Func<bool>(() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.Lifelight]), Item.buyPrice(0, 45));
            fargos.Call("AddSummon", 18.009f, "FargowiltasSouls", "SigilOfChampions", new Func<bool>(() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CosmosChampion]), Item.buyPrice(5));
            fargos.Call("AddSummon", 18.01f, "FargowiltasSouls", "AbomsCurse", new Func<bool>(() => WorldSavingSystem.DownedAbom), Item.buyPrice(10));
            fargos.Call("AddSummon", 18.02f, "FargowiltasSouls", "MutantsCurse", new Func<bool>(() => WorldSavingSystem.DownedMutant), Item.buyPrice(20));

            //stat sheet
            fargos.Call("AddPermaUpgrade", new Item(ModContent.ItemType<RabiesVaccine>()), () => Main.LocalPlayer.FargoSouls().RabiesVaccine);
            fargos.Call("AddPermaUpgrade", new Item(ModContent.ItemType<MutantsDiscountCard>()), () => Main.LocalPlayer.FargoSouls().MutantsDiscountCard);
            fargos.Call("AddPermaUpgrade", new Item(ModContent.ItemType<MutantsCreditCard>()), () => Main.LocalPlayer.FargoSouls().MutantsCreditCard);
            fargos.Call("AddPermaUpgrade", new Item(ModContent.ItemType<OrdinaryCarrot>()), () => Main.LocalPlayer.FargoSouls().OrdinaryCarrot);
            fargos.Call("AddPermaUpgrade", new Item(ModContent.ItemType<ConcentratedRainbowMatter>()), () => Main.LocalPlayer.FargoSouls().ConcentratedRainbowMatter);

            //symbols
            fargos.Call("AddSymbolPath", Name, $"{Name}/Assets/Textures/Symbols");
        }
        public void BoBWCalls()
        {
            string genToggle = "AddToggle";
            string newFeature = "Mods.FargoSeeds.WorldGenMenu.Header.NewFeatures";
            string ui = "Mods.FargowiltasSouls.UI.";

            Action<bool> chestLootChanges = (value) =>
            {
                WorldGenSystem.ToggleWaterChestBait = value;
                // Add more here when necessary
            };
            BOBW?.Call(genToggle, this, ui + "ChestLootChanges", ui + "TogglesChestLootChanges", newFeature, chestLootChanges, FargoSoulsUtil.VanillaTextureItem(ItemID.ApprenticeBait), 5f, true);

            Action<bool> setWorkshop = (value) => SquirrelWorkshopGenSystem.ShouldGenerate = value;
            BOBW?.Call(genToggle, this, ui + "SquirrelWorkshop", ui + "TogglesSquirrelWorkshop", newFeature, setWorkshop, FargoTexture.UI.BestiaryIcons.SquirrelWorkshopBestiaryIcon.KEY, 10f, true);

            Action<bool> setSnatcher = (value) => SnatcherWorldGeneration.ShouldGenerate = value;
            BOBW?.Call(genToggle, this, ui + "SnatcherDen", ui + "TogglesSnatcherDen", newFeature, setSnatcher, FargoTexture.Content.Bosses.DragonSnatcher.Drops.DragonSnatcherMask.KEY, 10f, true);
        }

        public static void ManageMusicTimestop(bool playMusicAgain)
        {
            if (Main.dedServ)
                return;

            if (playMusicAgain)
            {
                if (OldMusicFade > 0)
                {
                    Main.musicFade[Main.curMusic] = OldMusicFade;
                    OldMusicFade = 0;
                }
            }
            else
            {
                if (OldMusicFade == 0)
                {
                    OldMusicFade = Main.musicFade[Main.curMusic];
                }
                else
                {
                    for (int i = 0; i < Main.musicFade.Length; i++)
                        Main.musicFade[i] = 0f;
                }
            }
        }

        static float ColorTimer;

        public static Color EModeColor()
        {
            Color mutantColor = new(28, 222, 152);
            Color abomColor = new(255, 224, 53);
            Color deviColor = new(255, 51, 153);

            ColorTimer += 0.5f;

            if (ColorTimer >= 300)
                ColorTimer = 0;

            if (ColorTimer < 100)
                return Color.Lerp(mutantColor, abomColor, ColorTimer / 100);
            else if (ColorTimer < 200)
                return Color.Lerp(abomColor, deviColor, (ColorTimer - 100) / 100);
            else
                return Color.Lerp(deviColor, mutantColor, (ColorTimer - 200) / 100);
        }

        internal enum PacketID : byte
        {
            RequestPearlwoodStar,
            SyncCultistDamageCounterToServer,
            RequestDeviGift,
            SpawnFishronEX,
            SyncFishronEXLife,
            SyncTogglesOnJoin,
            SyncOneToggle,
            SyncDefaultToggles,
            SyncActiveSkill,
            SyncCanPlayMaso, //unused, can be replaced with something else if neccessary.
            SyncNanoCoreMode,
            HealNPC,
            SyncSnatcherGrab,
            SyncCursedSpiritGrab,
            SyncCursedSpiritRelease,
            SyncAntlionGrab,
            SyncTuskRip,
            SyncMultiTileTransform,
            ToggleEternityMode,
            WakeUpDeviantt,
            WakeUpMutant,
            SyncSoulVortexHit,
            ClearNPCBuffFromClient,
            RequestDeviQuestReward,
            GoblinDodgeRoll,
            SyncLocalMousePosition,
            RequestShadowChestRemoval,
            SpawnNPCFromClient,
            SyncShadowChestsList,
            SendCombatText,
            SyncShadowChestSingle,
            SyncLeaf,
            SyncInvasionMaxProgress,
            SyncBaseballBatHeavyKnockback,
            IncrementProjectileNumHit,
            SyncShadowMimicInteract,

            RequestSquirrelWorkshopSync,
            SquirrelWorkshopSync
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            byte data = reader.ReadByte();
            if (Enum.IsDefined(typeof(PacketID), data))
            {
                switch ((PacketID)data)
                {

                    case PacketID.RequestPearlwoodStar: //client to server
                        if (Main.netMode == NetmodeID.Server)
                        {
                            int p = reader.ReadByte();
                            int n = reader.ReadByte();
                            bool tersoul = reader.ReadBoolean();
                            Item.NewItem(Main.player[p].GetSource_OnHit(Main.npc[n]), tersoul ? Main.player[p].Hitbox : Main.npc[n].Hitbox, ItemID.ManaCloakStar);
                        }
                        break;

                    case PacketID.SyncCultistDamageCounterToServer: //client to server
                        if (Main.netMode == NetmodeID.Server)
                        {
                            int cult = reader.ReadByte();

                            LunaticCultist cultist = Main.npc[cult].GetGlobalNPC<LunaticCultist>();
                            cultist.MeleeDamageCounter += reader.ReadInt32();
                            cultist.RangedDamageCounter += reader.ReadInt32();
                            cultist.MagicDamageCounter += reader.ReadInt32();
                            cultist.MinionDamageCounter += reader.ReadInt32();
                        }
                        break;

                    case PacketID.RequestDeviGift: //devi gifts
                        if (Main.netMode == NetmodeID.Server)
                        {
                            Player player = Main.player[reader.ReadByte()];
                            player.QuickSpawnItem(new EntitySource_WorldEvent(), ModContent.ItemType<DevianttStarterBag>());
                        }
                        break;

                    case PacketID.SpawnFishronEX: //server side spawning fishron EX
                        if (Main.netMode == NetmodeID.Server)
                        {
                            byte target = reader.ReadByte();
                            int x = reader.ReadInt32();
                            int y = reader.ReadInt32();
                            EModeGlobalNPC.spawnFishronEX = true;
                            NPC.NewNPC(NPC.GetBossSpawnSource(target), x, y, NPCID.DukeFishron, 0, 0f, 0f, 0f, 0f, target);
                            EModeGlobalNPC.spawnFishronEX = false;
                            ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", Language.GetTextValue("Mods.FargowiltasSouls.NPCs.DukeFishronEX.DisplayName")), new Color(50, 100, 255));
                        }
                        break;

                    case PacketID.SyncFishronEXLife: //confirming fish EX max life
                        {
                            int f = reader.ReadInt32();
                            Main.npc[f].lifeMax = reader.ReadInt32();
                        }
                        break;

                    case PacketID.SyncTogglesOnJoin: //sync toggles on join
                        {
                            Player player = Main.player[reader.ReadByte()];
                            FargoSoulsPlayer modPlayer = player.FargoSouls();
                            byte count = reader.ReadByte();
                            List<AccessoryEffect> keys = ToggleLoader.LoadedToggles.Keys.ToList();

                            for (int i = 0; i < count; i++)
                            {
                                modPlayer.Toggler.Toggles[keys[i]].ToggleBool = reader.ReadBoolean();
                            }
                        }
                        break;

                    case PacketID.SyncOneToggle: //sync single toggle
                        {
                            Player player = Main.player[reader.ReadByte()];
                            player.SetToggleValue(AccessoryEffectLoader.GetEffect(reader.ReadString()), reader.ReadBoolean());
                        }
                        break;
                    case PacketID.SyncActiveSkill:
                        {
                            Player player = Main.player[reader.ReadByte()];
                            int slotIndex = reader.ReadInt32();
                            int skillIndex = reader.ReadInt32();
                            AccessoryEffect skill = skillIndex < 0 ? null : AccessoryEffectLoader.AccessoryEffects[skillIndex];

                            player.FargoSouls().ActiveSkills[slotIndex] = skill;

                        }
                        break;
                    case PacketID.SyncDefaultToggles:
                        {
                            Player player = Main.player[reader.ReadByte()];
                            FargoSoulsPlayer modPlayer = player.FargoSouls();
                            modPlayer.Toggler_ExtraAttacksDisabled = reader.ReadBoolean();
                            modPlayer.Toggler_MinionsDisabled = reader.ReadBoolean();
                            modPlayer.Toggler_ExtraJumpsDisabled = reader.ReadBoolean();
                        }
                        break;

                    case PacketID.SyncNanoCoreMode:
                        {
                            Player player = Main.player[reader.ReadByte()];
                            player.GetModPlayer<NanoPlayer>().NanoCoreMode = reader.ReadInt32();
                        }
                        break;

                    case PacketID.HealNPC:
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            int heal = reader.ReadInt32();
                            if (npc != null)
                            {
                                npc.life += heal;
                                if (npc.life > npc.lifeMax)
                                    npc.life = npc.lifeMax;
                                npc.HealEffect(heal);
                                npc.netUpdate = true;
                            }
                        }
                        break;

                    case PacketID.SyncSnatcherGrab: // client to server
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            if (npc.TryGetGlobalNPC(out Snatchers snatcher))
                            {
                                snatcher.BittenPlayer = reader.ReadByte();
                                snatcher.BiteTimer = reader.ReadInt32();
                                npc.netUpdate = true;
                            }
                        }
                        break;
                    case PacketID.SyncCursedSpiritGrab: // client to server
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            if (npc.ModNPC is CursedSpirit spirit)
                            {
                                spirit.BittenPlayer = reader.ReadByte();
                                spirit.BiteTimer = reader.ReadInt32();
                                npc.netUpdate = true;

                                NPC owner = FargoSoulsUtil.NPCExists(spirit.Owner, ModContent.NPCType<CursedCoffin>());
                                if (owner.TypeAlive<CursedCoffin>())
                                {
                                    // Forces Coffin to enter grab punish state
                                    (owner.ModNPC as CursedCoffin)?.ForceGrabPunish = 1;
                                    owner.netUpdate = true;
                                }
                            }
                        }
                        break;

                    case PacketID.SyncCursedSpiritRelease: // client to server
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            if (npc.ModNPC is CursedSpirit spirit)
                            {
                                Player victim = Main.player[reader.ReadByte()];
                                spirit.BittenPlayer = -1;
                                spirit.BiteTimer = -90; //cooldown

                                // dash away otherwise it's bullshit

                                npc.velocity = -npc.SafeDirectionTo(victim.Center) * 12;
                                victim.immune = true;
                                victim.immuneTime = Math.Max(victim.immuneTime, 30);
                                victim.hurtCooldowns[0] = Math.Max(victim.hurtCooldowns[0], 30);
                                victim.hurtCooldowns[1] = Math.Max(victim.hurtCooldowns[1], 30);

                                npc.netUpdate = true;
                                spirit.Timer = 0;
                                spirit.AI3 = 0;

                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                            }
                        }
                        break;


                    case PacketID.SyncTuskRip: // client to server
                        {
                            NPC target = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            Player player = FargoSoulsUtil.PlayerExists(reader.ReadByte());
                            IEnumerable<Projectile> embeddedShrapnel = Main.projectile.Where(p => p.TypeAlive<BaronTuskShrapnel>() && p.owner == player.whoAmI && (p.ModProjectile as BaronTuskShrapnel)?.EmbeddedNPC == target);
                            foreach (Projectile proj in embeddedShrapnel)
                            {
                                proj.ai[1] = 2;
                                proj.netUpdate = true;
                            }
                        }
                        break;
                    case PacketID.SyncMultiTileTransform:
                        {
                            int i = reader.ReadInt32();
                            int j = reader.ReadInt32();
                            WorldGen.KillTile(i, j);
                        }
                        break;

                    case PacketID.ToggleEternityMode:
                        {
                            Player player = FargoSoulsUtil.PlayerExists(reader.ReadByte());
                            int diff = reader.ReadByte();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                string toggle = diff == 2 ? "Master" : diff == 1 ? "Expert" : "None";
                                if (diff != 0)
                                {
                                    bool changed = false;
                                    if (Main.GameModeInfo.IsJourneyMode)
                                    {
                                        float value = diff == 2 ? 1f : 0.66f;
                                        var slider = CreativePowerManager.Instance.GetPower<DifficultySliderPower>();
                                        typeof(CreativePowers.DifficultySliderPower).GetMethod("SetValueKeyboardForced", FargoSoulsUtil.UniversalBindingFlags).Invoke(slider, [value]);
                                    }
                                    else
                                    {
                                        switch (diff)
                                        {
                                            case 1:
                                                if (Main.GameMode != GameModeID.Expert)
                                                    changed = true;
                                                Main.GameMode = GameModeID.Expert;
                                                break;
                                            case 2:
                                                if (Main.GameMode != GameModeID.Master)
                                                    changed = true;
                                                Main.GameMode = GameModeID.Master;
                                                break;
                                        }
                                    }
                                    if (changed)
                                        FargoSoulsUtil.PrintLocalization($"Mods.Fargowiltas.Items.ModeToggle.{toggle}", new Color(175, 75, 255));
                                }

                                if (diff == 0)
                                    ModeHandler.HandleModeToggling(ModeHandler.ModeType.None, true, player.Center);

                                if (diff != 0)
                                {
                                    //WorldSavingSystem.SpawnedDevi = true;
                                    ModeHandler.HandleModeToggling(ModeHandler.ModeType.Eternity, true, player.Center);
                                }
                                if (diff == 2)
                                {
                                    //WorldSavingSystem.SpawnedDevi = true;
                                    ModeHandler.HandleModeToggling(ModeHandler.ModeType.Masochist, true, player.Center);
                                }

                                NetMessage.SendData(MessageID.WorldData); //sync world
                            }
                        }
                        break;
                    case PacketID.WakeUpDeviantt:
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            if (npc.ModNPC is UnconsciousDeviantt)
                            {
                                if (Main.netMode == NetmodeID.Server)
                                    UnconsciousDeviantt.WakeUp(npc);
                            }
                        }
                        break;
                    case PacketID.WakeUpMutant:
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            if (npc.ModNPC is ReleasedMutant && Main.netMode == NetmodeID.Server)
                            {
                                npc.Transform(ModContent.NPCType<Mutant>());
                                WorldSavingSystem.HaveForcedMutantFromKS = true;
                                NetMessage.SendData(MessageID.WorldData);
                            }
                        }
                        break;
                    case PacketID.SyncSoulVortexHit:
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            int ai2 = reader.ReadInt32();
                            float ai3 = reader.ReadSingle();
                            Vector2 velocity = reader.ReadVector2();
                            if (npc != null && npc.active && npc.ModNPC is SoulVortex && Main.netMode == NetmodeID.Server)
                            {
                                npc.ai[2] = ai2;
                                npc.ai[3] = ai3;
                                npc.velocity = velocity;
                                npc.netUpdate = true;
                            }
                        }
                        break;
                    case PacketID.ClearNPCBuffFromClient:
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte());
                            int buffType = reader.ReadByte();
                            if (npc != null)
                            {
                                int index = npc.FindBuffIndex(buffType);
                                if (index > -1)
                                    npc.DelBuff(index);
                            }
                        }
                        break;
                    case PacketID.GoblinDodgeRoll: // client to server
                        {
                            NPC npc = FargoSoulsUtil.NPCExists(reader.ReadByte(), new int[] { NPCID.DD2GoblinT1, NPCID.DD2GoblinT2, NPCID.DD2GoblinT3 });
                            DD2Goblin goblin = npc.GetGlobalNPC<DD2Goblin>();
                            goblin.State = -1;
                            goblin.Timer = -1;
                            npc.HideStrikeDamage = true;
                            npc.netUpdate = true;
                        }
                        break;

                    case PacketID.SyncLocalMousePosition:
                        {
                            Vector2 mousePos = reader.ReadPackedVector2();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                Player player = Main.player[whoAmI];
                                player.FargoSouls().LocalMousePosition = mousePos;

                                ModPacket packet = Instance.GetPacket();
                                packet.Write((byte)PacketID.SyncLocalMousePosition);
                                packet.WritePackedVector2(mousePos);
                                packet.Write((byte)whoAmI);
                                packet.Send(-1, whoAmI);
                            }
                            else
                            {
                                int mouser = reader.ReadByte();
                                Player player = Main.player[mouser];
                                player.FargoSouls().LocalMousePosition = mousePos;
                            }
                        }
                        break;
                    case PacketID.RequestDeviQuestReward:
                        if (Main.netMode == NetmodeID.Server)
                        {
                            Player player = Main.player[reader.ReadByte()];
                            string key = reader.ReadString();
                            DeviQuest? quest = DeviQuestRegistry.GetQuest(key);
                            if (quest == null)
                                break;
                            quest.GiveQuestRewards(player);
                        }
                        break;

                    case PacketID.RequestShadowChestRemoval:
                        {
                            int i = reader.ReadInt32();
                            int j = reader.ReadInt32();
                            bool clearTile = reader.ReadBoolean();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket packet = Instance.GetPacket();
                                packet.Write((byte)PacketID.RequestShadowChestRemoval);
                                packet.Write(i);
                                packet.Write(j);
                                packet.Write(clearTile);
                                packet.Send(-1, whoAmI);
                                LockedShadowChestTile.RemoveChest(i, j);
                                if (clearTile)
                                {
                                    for (int h = i; h <= i + 1; h++)
                                    {
                                        for (int k = j; k <= j + 1; k++)
                                        {
                                            Tile t = Framing.GetTileSafely(h, k);
                                            t.ClearTile();
                                        }
                                    }
                                    Main.chest[Chest.FindChest(i, j)] = null;
                                }
                                
                            }
                            else
                            {
                                LockedShadowChestTile.RemoveChest(i, j);
                                if (clearTile)
                                {
                                    for (int h = i; h <= i + 1; h++)
                                    {
                                        for (int k = j; k <= j + 1; k++)
                                        {
                                            Tile t = Framing.GetTileSafely(h, k);
                                            t.ClearTile();
                                        }
                                    }
                                    Main.chest[Chest.FindChest(i, j)] = null;
                                }
                                
                            }
                        }
                        break;

                    case PacketID.SpawnNPCFromClient:
                        {
                            if (Main.netMode == NetmodeID.Server)
                            {
                                int spawnerClient = reader.ReadByte();
                                Vector2 spawn = reader.ReadVector2();
                                int type = reader.ReadInt32(); // Make sure to cast int if you're sending an NPCID
                                byte Start = reader.ReadByte();
                                float ai0 = reader.ReadSingle();
                                float ai1 = reader.ReadSingle();
                                float ai2 = reader.ReadSingle();
                                float ai3 = reader.ReadSingle();
                                byte Target = reader.ReadByte();
                                string source = reader.ReadString();
                                switch (source) // Have to handle source with arbitrary strings. CARE for packet size here
                                {
                                    case "GetSource_TileInteraction":
                                        {
                                            int i = reader.ReadInt32();
                                            int j = reader.ReadInt32();
                                            string context = reader.ReadString();
                                            int n = NPC.NewNPC(Main.player[spawnerClient].GetSource_TileInteraction(i, j, context), (int)spawn.X, (int)spawn.Y, type, Start, ai0, ai1, ai2, ai3, Target);
                                        }
                                        break;

                                    default:
                                        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral($"Failed to spawn NPC from client, report to Habble if you're seeing this."), Color.Red);
                                        break;
                                }
                            }
                        }
                        break;

                    case PacketID.SyncShadowChestsList:
                        {
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket sendBack = Instance.GetPacket();
                                sendBack.Write((byte)PacketID.SyncShadowChestsList);
                                sendBack.Write((byte)LockedShadowChestSystem.ShadowChests.Count);
                                foreach (KeyValuePair<Point16, bool> pair in LockedShadowChestSystem.ShadowChests)
                                {
                                    sendBack.Write(pair.Key.X);
                                    sendBack.Write(pair.Key.Y);
                                    sendBack.Write(pair.Value);
                                }
                                sendBack.Send(whoAmI);
                            }
                            else
                            {
                                byte chestCount = reader.ReadByte();
                                LockedShadowChestSystem.ShadowChests = new(0);
                                for (int i = 0; i < chestCount; i++)
                                {
                                    LockedShadowChestSystem.ShadowChests.Add(new(reader.ReadInt16(), reader.ReadInt16()), reader.ReadBoolean());
                                }
                            }
                        }
                        break;

                    case PacketID.SendCombatText:
                        {
                            Rectangle location = new(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
                            Color color = reader.ReadRGB();
                            color.A = reader.ReadByte();
                            string str = reader.ReadString();
                            bool dramatic = reader.ReadBoolean();
                            bool dot = reader.ReadBoolean();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket combatTextToOthers = GetPacket();
                                combatTextToOthers.Write((byte)FargowiltasSouls.PacketID.SendCombatText);
                                combatTextToOthers.Write(location.X);
                                combatTextToOthers.Write(location.Y);
                                combatTextToOthers.Write(location.Width);
                                combatTextToOthers.Write(location.Height);
                                combatTextToOthers.Write(color.R);
                                combatTextToOthers.Write(color.G);
                                combatTextToOthers.Write(color.B);
                                combatTextToOthers.Write(color.A);
                                combatTextToOthers.Write(str);
                                combatTextToOthers.Write(false);
                                combatTextToOthers.Write(false);
                                combatTextToOthers.Send(-1, whoAmI);
                            }
                            else
                            {
                                CombatText.NewText(location, color, str, dramatic, dot);
                            }
                        }
                        break;

                    case PacketID.SyncShadowChestSingle:
                        {
                            int x = reader.ReadInt32();
                            int y = reader.ReadInt32();
                            bool hide = reader.ReadBoolean();
                            LockedShadowChestTile.ChestVisibility(x, y, hide);
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket hideOthers = GetPacket();
                                hideOthers.Write((byte)PacketID.SyncShadowChestSingle);
                                hideOthers.Write(x);
                                hideOthers.Write(y);
                                hideOthers.Write(hide);
                                hideOthers.Send(-1, whoAmI);
                            }
                        }
                        break;

                    case PacketID.SyncLeaf:
                        {
                            int i = reader.ReadInt32();
                            int j = reader.ReadInt32();
                            Entity entity = Main.player[reader.ReadByte()];
                            Vector2 playerbottom = reader.ReadVector2();
                            float oldVelocityY = reader.ReadSingle();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket packet = GetPacket();
                                packet.Write((byte)PacketID.SyncLeaf);
                                packet.Write(i);
                                packet.Write(j);
                                packet.Write((byte)entity.whoAmI);
                                packet.WriteVector2(playerbottom);
                                packet.Write(oldVelocityY);
                                packet.Send(-1, whoAmI);
                            }
                            else
                            {
                                Gore.NewGoreDirect(entity.GetSource_TileInteraction(i, j), playerbottom, new Vector2(0, oldVelocityY), GoreID.TreeLeaf_Normal);
                            }
                        }
                        break;
                    case PacketID.SyncInvasionMaxProgress:
                        {
                            int progress = reader.Read7BitEncodedInt();
                            Main.invasionProgressMax = progress;
                        }
                        break;
                    case PacketID.SyncBaseballBatHeavyKnockback:
                        {
                            if (Main.netMode == NetmodeID.Server)
                            {
                                int npcIndex = reader.ReadByte();
                                Vector2 velocity = reader.ReadPackedVector2();
                                int damage = reader.ReadInt32();
                                int time = reader.ReadByte();
                                int playerIndex = reader.ReadByte();

                                NPC npc = Main.npc[npcIndex];
                                npc.velocity += velocity;
                                var gnpc = npc.FargoSouls();
                                gnpc.HeavyKnockbackDamage = damage;
                                gnpc.HeavyKnockbackTimer = time;
                                gnpc.HeavyKnockbackPlayer = playerIndex;
                                npc.netUpdate = true;
                            }
                            else
                            {
                                // Don't dot hat
                            }
                        }
                        break;
                    case PacketID.IncrementProjectileNumHit:
                        {
                            if (Main.netMode == NetmodeID.Server)
                            {
                                int toClient = reader.ReadByte();
                                short identity = reader.ReadInt16();
                                sbyte increment = reader.ReadSByte();

                                ModPacket packet = GetPacket();
                                packet.Write((byte)PacketID.IncrementProjectileNumHit);
                                packet.Write(identity);
                                packet.Write(increment);
                                packet.Send(toClient);
                            }
                            else
                            {
                                int identity = reader.ReadInt16();
                                int increment = reader.ReadSByte();

                                int projIndex = FargoSoulsUtil.GetProjectileByIdentity(Main.myPlayer, identity);
                                if (projIndex != -1)
                                {
                                    Main.projectile[projIndex].numHits += increment;
                                }
                            }
                        }
                        break;
                    case PacketID.SyncShadowMimicInteract:
                        {
                            byte index = reader.ReadByte();
                            int life = reader.ReadInt32();
                            if (FargoSoulsUtil.NPCExists(index, NPCID.Mimic) is NPC npc && npc.TryGetGlobalNPC(out ShadowMimic global))
                            {
                                npc.life = life;
                                global.AttackTimer = -1;
                            }
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket packet = GetPacket();
                                packet.Write(index);
                                packet.Write(Main.npc[index].life);
                                packet.Send(-1, whoAmI);
                            }
                        }
                        break;

                    case PacketID.RequestSquirrelWorkshopSync: // joining client -> server, request rectangles
                        {
                            byte playerID = reader.ReadByte();
                            if (Main.netMode == NetmodeID.Server)
                            {
                                ModPacket packet = GetPacket();
                                packet.Write((byte)PacketID.SquirrelWorkshopSync);
                                packet.Write(SquirrelWorkshopGenSystem.SquirrelWorkshopRooms.Count);

                                foreach (Rectangle rectangle in SquirrelWorkshopGenSystem.SquirrelWorkshopRooms)
                                {
                                    packet.Write(rectangle.X);
                                    packet.Write(rectangle.Y);
                                    packet.Write(rectangle.Width);
                                    packet.Write(rectangle.Height);

                                }

                                Rectangle finalRoom = SquirrelWorkshopGenSystem.FinalRoomRectangle;
                                packet.Write(finalRoom.X);
                                packet.Write(finalRoom.Y);
                                packet.Write(finalRoom.Width);
                                packet.Write(finalRoom.Height);

                                packet.Send(playerID);
                            }
                        }
                        break;
                    case PacketID.SquirrelWorkshopSync: // send rectangles from server -> joining client
                        {
                            int count = reader.ReadInt32();
                            SquirrelWorkshopGenSystem.SquirrelWorkshopRooms.Clear();

                            for (int i = 0; i < count; i++)
                            {
                                int x = reader.ReadInt32();
                                int y = reader.ReadInt32();
                                int width = reader.ReadInt32();
                                int height = reader.ReadInt32();

                                SquirrelWorkshopGenSystem.SquirrelWorkshopRooms.Add(new Rectangle(x, y, width, height));
                            }

                            int finalX = reader.ReadInt32();
                            int finalY = reader.ReadInt32();
                            int finalWidth = reader.ReadInt32();
                            int finalHeight = reader.ReadInt32();

                            SquirrelWorkshopGenSystem.FinalRoomRectangle = new Rectangle(finalX, finalY, finalWidth, finalHeight);

                        }
                        break;
                    default:
                        break;
                }
            }
        }

        public static bool NoInvasion(NPCSpawnInfo spawnInfo)
        {
            return !spawnInfo.Invasion && (!Main.pumpkinMoon && !Main.snowMoon || spawnInfo.SpawnTileY > Main.worldSurface || Main.dayTime) &&
                   (!Main.eclipse || spawnInfo.SpawnTileY > Main.worldSurface || !Main.dayTime);
        }

        public static bool NoBiome(NPCSpawnInfo spawnInfo)
        {
            Player player = spawnInfo.Player;
            return player.ZonePurity && !player.ZoneJungle && !player.ZoneDungeon && !player.ZoneCorrupt && !player.ZoneCrimson && !player.ZoneHallow && !player.ZoneSnow && !player.ZoneUndergroundDesert;
        }

        public static bool NoZoneAllowWater(NPCSpawnInfo spawnInfo) => !spawnInfo.Sky && !spawnInfo.Player.ZoneMeteor && !spawnInfo.SpiderCave;

        public static bool NoZone(NPCSpawnInfo spawnInfo) => NoZoneAllowWater(spawnInfo) && !spawnInfo.Water;

        public static bool NormalSpawn(NPCSpawnInfo spawnInfo)
        {
            return !spawnInfo.PlayerInTown && NoInvasion(spawnInfo);
        }

        public static bool NoZoneNormalSpawn(NPCSpawnInfo spawnInfo) => NormalSpawn(spawnInfo) && NoZone(spawnInfo);

        public static bool NoZoneNormalSpawnAllowWater(NPCSpawnInfo spawnInfo) => NormalSpawn(spawnInfo) && NoZoneAllowWater(spawnInfo);

        public static bool NoBiomeNormalSpawn(NPCSpawnInfo spawnInfo) => NormalSpawn(spawnInfo) && NoBiome(spawnInfo) && NoZone(spawnInfo);

        public static TitleLinkButton MakeSimpleButton(string textKey, string linkUrl, int horizontalFrameIndex)
        {
            //yummy vanilla code 
            Asset<Texture2D> val = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/UI/TitleLinkButtons", AssetRequestMode.ImmediateLoad);
            Rectangle value = val.Frame(4, 2, horizontalFrameIndex);
            Rectangle value2 = val.Frame(4, 2, horizontalFrameIndex, 1);
            value.Width--;
            value.Height--;
            value2.Width--;
            value2.Height--;
            return new TitleLinkButton
            {
                TooltipTextKey = textKey,
                LinkUrl = linkUrl,
                FrameWehnSelected = value2,
                FrameWhenNotSelected = value,
                Image = val
            };
        }
        public static void DrawTitleLinks(Color menuColor, float upBump)
        {
            List<TitleLinkButton> titleLinks = fargoTitleLinks;
            Vector2 anchorPosition = new Vector2(18f, (float)(Main.screenHeight - 85 - 22) - upBump);
            for (int i = 0; i < titleLinks.Count; i++)
            {
                titleLinks[i].Draw(Main.spriteBatch, anchorPosition);
                anchorPosition.X += 30f;
            }
        }

    }
}
