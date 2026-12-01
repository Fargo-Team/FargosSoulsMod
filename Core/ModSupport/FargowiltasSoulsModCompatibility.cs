using Daybreak.Common.Rendering;
using Fargowiltas.Content.Items.Summons.Abom;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Bosses.Champions.Earth;
using FargowiltasSouls.Content.Bosses.Champions.Life;
using FargowiltasSouls.Content.Bosses.Champions.Nature;
using FargowiltasSouls.Content.Bosses.Champions.Shadow;
using FargowiltasSouls.Content.Bosses.Champions.Spirit;
using FargowiltasSouls.Content.Bosses.Champions.Terra;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using FargowiltasSouls.Content.Bosses.Champions.Will;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Bosses.DragonSnatcher;
using FargowiltasSouls.Content.Bosses.DragonSnatcher.Drops;
using FargowiltasSouls.Content.Bosses.Escarghost;
using FargowiltasSouls.Content.Bosses.Lifelight;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Bosses.Tyrantlion;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Pets;
using FargowiltasSouls.Content.Items.Placables.Furniture.Trophies;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Items.Weapons.Escarghost;
using FargowiltasSouls.Content.Items.Weapons.Lifelight;
using FargowiltasSouls.Content.Items.Weapons.Tyrantlion;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritReforged.Content.Underground.Tiles;
using SteelSeries.GameSense.DeviceZone;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Bosses.Tyrantlion.Tyrantlion;
using static FargowiltasSouls.Core.AssetReferences.Assets.Textures.Content.Bosses.Tyrantlion;

namespace FargowiltasSouls
{
    public partial class FargowiltasSouls
    {
        /// <summary>
        /// <b>Vanilla main bosses:</b><br />
        ///  1.0 = King Slime<br />
        ///  2.0 = Eye of Cthulhu<br />
        ///  3.0 = Eater of Worlds / Brain of Cthulhu<br />
        ///  4.0 = Queen Bee<br />
        ///  5.0 = Skeletron<br />
        ///  6.0 = Deerclops<br />
        ///  7.0 = Wall of Flesh<br />
        ///  8.0 = Queen Slime<br />
        ///  9.0 = The Twins<br />
        /// 10.0 = The Destroyer<br />
        /// 11.0 = Skeletron Prime<br />
        /// 12.0 = Plantera<br />
        /// 13.0 = Golem<br />
        /// 14.0 = Duke Fishron<br />
        /// 15.0 = Empress of Light<br />
        /// 16.0 = Betsy<br />
        /// 17.0 = Lunatic Cultist<br />
        /// 18.0 = Moon Lord
        /// </summary>
        /// 
        static float highAsFuck = 100000000; // one million
        public Dictionary<string, float> BossChecklistValues = new()
        {
            // pre hm
            {"TrojanSquirrel", 0.5f},
            {"Escarghost", 2.09f },
            {"Tyrantlion", 2.1f },
            {"CursedCoffin", 2.7f},
            {"DragonSnatcher", 3.1f},
            {"DeviBoss", 7f - 1e-4f},
            // hm
            {"BanishedBaron", 8.7f},
            {"Lifelight", 11.49f},
            // post ml
            {"TimberChampion", 19.1f},
            {"TerraChampion", 19.15f},
            {"EarthChampion", 19.2f},
            {"NatureChampion", 19.25f},
            {"LifeChampion", 19.3f},
            {"ShadowChampion", 19.35f},
            {"SpiritChampion", 19.4f},
            {"WillChampion", 19.45f},
            // endgame
            {"CosmosChampion", 21.2f},
            {"AbomBoss", 22.6f},
            {"MutantBoss", highAsFuck}
        };
        private void BossChecklistCompatibility()
        {
            if (ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
            {
                if (MoveDeerclopsChecklistEntry)
                {
                    #region Get Types
                    Type? BossChecklist = bossChecklist.GetType(); // BossChecklist Type can be obtained via simply Mod.GetType()
                    // As Mod.Code.GetType(string name) is not implemented however, we use Mod.Code.GetTypes() and find the other ones we need
                    Type[]? TypeList = bossChecklist.Code.GetTypes();
                    Type? BossTracker = TypeList.Where<Type?>(type => type?.Name == "BossTracker")?.First();
                    Type? EntryInfo = TypeList.Where<Type?>(type => type?.Name == "EntryInfo")?.First();
                    #endregion

                    #region Get Fields
                    // Get static instance field objects to utilize as initial object references
                    var BCInstance = BossChecklist?.GetField("instance", FargoSoulsUtil.UniversalBindingFlags)?.GetValue(null);
                    var trackerInstance = BossChecklist?.GetField("bossTracker", FargoSoulsUtil.UniversalBindingFlags)?.GetValue(null);
                    // Get the EntryInfo List<> field and object by using the Boss Tracker instance
                    FieldInfo? SortedEntries_Field = BossTracker?.GetField("SortedEntries", FargoSoulsUtil.UniversalBindingFlags);
                    var SortedEntries = SortedEntries_Field?.GetValue(trackerInstance);
                    // Get the field needed to readd the portrait texture after we replace the EntryInfo that contained it
                    FieldInfo? PortraitTexture_Field = EntryInfo?.GetField("portraitTexture", FargoSoulsUtil.UniversalBindingFlags);
                    #endregion

                    #region Get Methods
                    // As there's no way to normally use a List<> of a non-public type, hack into its List<T> and just get the methods that handle indexing
                    PropertyInfo? List_EntryInfo_Property = SortedEntries?.GetType().GetProperty("Item", FargoSoulsUtil.UniversalBindingFlags);
                    MethodInfo? List_EntryInfo_GetMethod = List_EntryInfo_Property?.GetGetMethod();
                    MethodInfo? List_EntryInfo_SetMethod = List_EntryInfo_Property?.GetSetMethod();

                    // This internal BossChecklist method returns the EntryInfo we need
                    MethodInfo? FindEntryFromKey_Method = BossTracker?.GetMethod("FindEntryFromKey", FargoSoulsUtil.UniversalBindingFlags);

                    // Very hackily resolve GetMethod ambiguity and obtain the method we require to make a replacement for Deerclops' EntryInfo
                    MethodInfo[]? MakeVanillaBoss_MethodList = EntryInfo?.GetMethods(FargoSoulsUtil.UniversalBindingFlags);
                    MethodInfo? MakeVanillaBoss_Method = MakeVanillaBoss_MethodList?.Where(m => m.Name == "MakeVanillaBoss" && m.GetParameters().Any(p => p.Name == "npcID"))?.First();
                    void MakeVanillaBoss(ref object? info, string texturePath)
                    {
                        var obj = MakeVanillaBoss_Method?.Invoke(null, [0, 4.5f, "NPCName.Deerclops", NPCID.Deerclops, () => NPC.downedDeerclops]); // Make a replacement EntryInfo
                        if (ModContent.HasAsset(texturePath))
                        {
                            PortraitTexture_Field?.SetValue(obj, ModContent.Request<Texture2D>(texturePath)); // Readd the entry's portrait texture
                        }
                        info = obj;
                    }
                    #endregion
                    // Finalize after getting everything necessary to replace Deerclops' entry
                    var DeerclopsEntry = FindEntryFromKey_Method?.Invoke(trackerInstance, ["Terraria Deerclops"]); // Get EntryInfo via FindEntryFromKey, where the key is "<ModSource> <NPCName>"
                    if (DeerclopsEntry == List_EntryInfo_GetMethod?.Invoke(SortedEntries, [6])) // Check whether the FindEntryFromKey retval matches List[] getval for the 7th entry (array 6) which contains the original Deerclops entry
                    {
                        MakeVanillaBoss(ref DeerclopsEntry, $"{bossChecklist.Name}/Resources/BossTextures/Boss{NPCID.Deerclops}"); // Tweak the matching entry's progression value
                        List_EntryInfo_SetMethod?.Invoke(SortedEntries, [6, DeerclopsEntry]); // Set the matching entry to the original List<>
                    }
                }

                static bool AllPlayersAreDead() => Main.player.All(plr => !plr.active || plr.dead);

                void Add(string type, string bossName, List<int> npcIDs, Func<bool> downed, Func<bool> available, List<int> collectibles, List<int> spawnItems, bool hasKilledAllMessage, string portrait = null, Action<SpriteBatch, Rectangle, Color> portraitCustom = null)
                {
                    bossChecklist.Call(
                        $"Log{type}",
                        this,
                        bossName,
                        BossChecklistValues[bossName],
                        downed,
                        npcIDs,
                        new Dictionary<string, object>()
                        {
                            { "spawnItems", spawnItems },
                            // { "collectibles", collectibles }, // it's fetched from npc loot? TODO: refactor method calls below
                            { "availability", available },
                            { "despawnMessage", hasKilledAllMessage ? new Func<NPC, LocalizedText>(npc =>
                                        AllPlayersAreDead() ? Language.GetText($"Mods.{Name}.NPCs.{bossName}.BossChecklistIntegration.KilledAllMessage") : Language.GetText($"Mods.{Name}.NPCs.{bossName}.BossChecklistIntegration.DespawnMessage")) :
                                    Language.GetText($"Mods.{Name}.NPCs.{bossName}.BossChecklistIntegration.DespawnMessage") },
                            {
                                "customPortrait",
                                portrait == null ? (portraitCustom == null ? null : portraitCustom) : new Action<SpriteBatch, Rectangle, Color>((spriteBatch, rect, color) =>
                                {
                                    Texture2D tex = Assets.Request<Texture2D>(portrait, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                                    Rectangle sourceRect = tex.Bounds;
                                    float scale = Math.Min(1f, (float)rect.Width / sourceRect.Width);
                                    spriteBatch.Draw(tex, rect.Center.ToVector2(), sourceRect, color, 0f, sourceRect.Size() / 2, scale, SpriteEffects.None, 0);
                                })
                            }
                        }
                    );
                }
                bool calamity = Fargowiltas.Fargowiltas.CalamityMod != null;
                Add("Boss",
                    "DeviBoss",
                    [ModContent.NPCType<DeviBoss>()],
                    () => WorldSavingSystem.DownedDevi,
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "DeviMusicBox", out ModItem box) ? box.Type : ItemID.MusicBox,
                        ModContent.ItemType<DeviatingEnergy>(),
                        ModContent.ItemType<DeviTrophy>(),
                        ModContent.ItemType<ChibiHat>(),
                        ModContent.ItemType<BrokenBlade>()
                    ],
                    [ModContent.ItemType<DevisCurse>()],
                    true
                );
                float abomValue = calamity ? 22.6f : 20f;
                Add("Boss",
                    "AbomBoss",
                    [ModContent.NPCType<AbomBoss>()],
                    () => WorldSavingSystem.DownedAbom,
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "AbominationnP1MusicBox", out ModItem box2) ? box2.Type : ItemID.MusicBox,
                        ModContent.ItemType<AbomEnergy>(),
                        ModContent.ItemType<AbomTrophy>(),
                        ModContent.ItemType<BabyScythe>(),
                        ModContent.ItemType<BrokenHilt>()
                    ],
                    [ModContent.ItemType<AbomsCurse>()],
                    true
                );
                float mutantValue = calamity ? 30 : 23;
                Add("Boss",
                    "MutantBoss",
                    [ModContent.NPCType<MutantBoss>()],
                    () => WorldSavingSystem.DownedMutant,
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "MutantMusicBox", out ModItem box3) ? box3.Type : ItemID.MusicBox,
                        ModContent.ItemType<EternalEnergy>(),
                        ModContent.ItemType<MutantTrophy>(),
                        ModContent.ItemType<SpawnSack>(),
                        ModContent.ItemType<BrokenSpearhead>()
                    ],
                    [ModContent.ItemType<MutantsCurse>()],
                    true
                );


                #region champions

                int championMusicBox = ModContent.TryFind("FargowiltasMusic", "ChampionMusicBox", out ModItem box4) ? box4.Type : ItemID.MusicBox;
                /*
                Add("MiniBoss",
                    "TimberChampion",
                    [ModContent.NPCType<TimberChampion>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TimberChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<TimberForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false
                );
                Add("MiniBoss",
                    "TerraChampion",
                    [ModContent.NPCType<TerraChampion>(), ModContent.NPCType<TerraChampionBody>(), ModContent.NPCType<TerraChampionTail>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TerraChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<TerraForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false,
                    "Content/Bosses/Champions/Terra/TerraChampion_Still"
                );
                Add("MiniBoss",
                    "EarthChampion",
                    [ModContent.NPCType<EarthChampion>(), ModContent.NPCType<EarthChampionHand>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.EarthChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<EarthForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false,
                    "Content/Bosses/Champions/Earth/EarthChampion_Still"
                );
                Add("MiniBoss",
                    "NatureChampion",
                    [ModContent.NPCType<NatureChampion>(), ModContent.NPCType<NatureChampionHead>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.NatureChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<NatureForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false,
                    "Content/Bosses/Champions/Nature/NatureChampion_Still"
                );
                Add("MiniBoss",
                    "LifeChampion",
                    [ModContent.NPCType<LifeChampion>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.LifeChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<LifeForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false,
                    "Content/Bosses/Champions/Life/LifeChampion_Still"
                );
                Add("MiniBoss",
                    "ShadowChampion",
                    [ModContent.NPCType<ShadowChampion>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.ShadowChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<DeathForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false
                );
                Add("MiniBoss",
                    "SpiritChampion",
                    [ModContent.NPCType<SpiritChampion>(), ModContent.NPCType<SpiritChampionHand>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.SpiritChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<SpiritForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false,
                    "Content/Bosses/Champions/Spirit/SpiritChampion_Still"
                );
                Add("MiniBoss",
                    "WillChampion",
                    [ModContent.NPCType<WillChampion>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.WillChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<WillForce>()).Append(championMusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    false
                );
                */
                Add("Boss",
                    "CosmosChampion",
                    [ModContent.NPCType<CosmosChampion>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CosmosChampion],
                    () => true,
                    new List<int>(BaseForce.EnchantsIn<CosmoForce>()).Append(ModContent.TryFind("FargowiltasMusic", "EridanusMusicBox", out ModItem box5) ? box5.Type : ItemID.MusicBox).ToList(),
                    [ModContent.ItemType<SigilOfChampions>()],
                    true
                );

                #endregion champions


                #region challengers

                Add("Boss",
                    "TrojanSquirrel",
                    [ModContent.NPCType<TrojanSquirrel>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel],
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "TrojanMusicBox", out ModItem box6) ? box6.Type : ItemID.MusicBox,
                        ModContent.ItemType<TrojanSquirrelTrophy>(),
                        ModContent.ItemType<TreeChainsaw>(),
                        ModContent.ItemType<AcornCannon>(),
                        ModContent.ItemType<SnowballStaff>(),
                        ModContent.ItemType<KamikazeSquirrelStaff>()
                    ],
                    [ModContent.ItemType<SquirrelCoatofArms>()],
                    false,
                    "Assets/Textures/Content/Bosses/TrojanSquirrel/TrojanSquirrel_Still"
                );
                Add("Boss",
                    "Lifelight",
                    [ModContent.NPCType<Lifelight>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.Lifelight],
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "LifelightMusicBox", out ModItem box7) ? box7.Type : ItemID.MusicBox,
                        ModContent.ItemType<LifelightTrophy>(),
                        ModContent.ItemType<EnchantedLifeblade>(),
                        ModContent.ItemType<Lightslinger>(),
                        ModContent.ItemType<CrystallineCongregation>(),
                        ModContent.ItemType<KamikazePixieStaff>(),
                        ModContent.ItemType<LifelightMasterPet>()
                    ],
                    [ModContent.ItemType<CrystallineEffigy>()],
                    false,
                    "Assets/Textures/Content/Bosses/Lifelight/Lifelight"
                );

                Add("Boss",
                    "BanishedBaron",
                    [ModContent.NPCType<BanishedBaron>()],
                    () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron],
                    () => true,
                    [
                        ModContent.TryFind("FargowiltasMusic", "BaronP1MusicBox", out ModItem box8) ? box8.Type : ItemID.MusicBox,
                        ModContent.ItemType<BaronTrophy>(),
                        ModContent.ItemType<TheBaronsTusk>(),
                        ModContent.ItemType<RoseTintedVisor>(),
                        ModContent.ItemType<NavalRustrifle>(),
                        ModContent.ItemType<DecrepitAirstrikeRemote>(),
                    ],
                    [ModContent.ItemType<MechLure>()],
                    false,
                    "Assets/Textures/Content/Bosses/BanishedBaron/BanishedBaron_Still"
                );

                Add("Boss",
                "CursedCoffin",
                //TODO: ADD LOOT
                [ModContent.NPCType<CursedCoffin>()],
                () => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin],
                () => true,
                [],
                [ModContent.ItemType<CursedArtifact>()],
                false,
                "Assets/Textures/Content/Bosses/CursedCoffin/CursedCoffinInactive"
                );


                #endregion challengers

                #region minibosses
                Add("MiniBoss",
                    "Escarghost",
                    [ModContent.NPCType<Escarghost>()],
                    () => WorldSavingSystem.DownedEscarghost,
                    () => true,
                    [
                        ModContent.ItemType<FreezingLungs>(),
                        ModContent.ItemType<OmmatophoreStaff>(),
                        ModContent.ItemType<OrganPile>(),
                    ],
                    [ModContent.ItemType<WeatherBalloon>()],
                    true,
                    null,
                    new Action<SpriteBatch, Microsoft.Xna.Framework.Rectangle, Microsoft.Xna.Framework.Color>((spriteBatch, rect, color) =>
                    {
                        Asset<Texture2D> Organs1 = FargoTexture.Content.Bosses.Escarghost.EscarghostOrgans1.Asset;
                        Asset<Texture2D> Organs2 = FargoTexture.Content.Bosses.Escarghost.EscarghostOrgans2.Asset;
                        Asset<Texture2D> Shell = FargoTexture.Content.Bosses.Escarghost.EscarghostShell.Asset;
                        Asset<Texture2D> bodyTexture = FargoTexture.Content.Bosses.Escarghost.Escarghost_Bosses.Asset;
                        Rectangle frame = new Rectangle(0, 0, 172, 108);
                        Vector2 drawPos = rect.Center.ToVector2();
                        Vector2 origin = frame.Size() / 2;

                        spriteBatch.Draw(bodyTexture.Value, drawPos, frame, color * 1f, 0, origin, 1, SpriteEffects.FlipHorizontally, 0f);

                        spriteBatch.Draw(Organs1.Value, drawPos, frame, color * 0.4f, 0, origin, 1, SpriteEffects.FlipHorizontally, 0f);

                        spriteBatch.Draw(Organs2.Value, drawPos, frame, color * 0.9f, 0, origin, 1, SpriteEffects.FlipHorizontally, 0f);

                        spriteBatch.Draw(Shell.Value, drawPos,  frame, color * 0.6f, 0, origin, 1, SpriteEffects.FlipHorizontally, 0f);
                    })
                );

                Add("MiniBoss",
                    "Tyrantlion",
                    [ModContent.NPCType<Tyrantlion>()],
                    () => WorldSavingSystem.DownedTyrantlion,
                    () => true,
                    [
                        ModContent.ItemType<SandsofTime>(),
                        ModContent.ItemType<MantisBlade>(),
                        ModContent.ItemType<DesertEagle>(),
                    ],
                    [ModContent.ItemType<ForbiddenScarab>()],
                    true,
                    null,
                    new Action<SpriteBatch, Rectangle, Color>((spriteBatch, rect, color) => {
                        DrawTyrantlion(spriteBatch, rect, color);
                    })
                );
                void DrawTyrantlion(SpriteBatch spriteBatch, Rectangle rect, Color color)
                {
                    //magic numbers go (i cannot be assed to make the drawcode work without a npc instance)
                    //didnt do a stitched together potrait because the parts are rotated weird and that gets weird
                    Asset<Texture2D> bodytexture = FargoTexture.Content.Bosses.Tyrantlion.Tyrantlion_Bosses.Asset;
                    Vector2 drawPos = rect.Center.ToVector2();
                    Rectangle frame = new Rectangle(0, 0, 90, 160);
                    spriteBatch.Draw(bodytexture.Value, drawPos, frame, color, 0, new Vector2(bodytexture.Width() / 2, bodytexture.Height() / 2 / 9), 1, SpriteEffects.None, 0f);

                    Rectangle HeadRect = new Rectangle(0, 160 * 1, 88, 160);
                    spriteBatch.Draw(Tyrantlion.TyrantlionHead.Value, drawPos + new Vector2(1, 0), HeadRect, color, 0, HeadRect.Size() / 2f, 1, SpriteEffects.None, default);

                    Asset<Texture2D> upperarm0 = Tyrantlion.TyrantlionUpperArm[0];
                    Asset<Texture2D> upperarm1 = Tyrantlion.TyrantlionUpperArm[1];
                    spriteBatch.Draw(upperarm0.Value, drawPos + new Vector2(-30,0), null, color, MathHelper.ToRadians(100), upperarm0.Size() / 2, 1, SpriteEffects.FlipHorizontally, 0);
                    spriteBatch.Draw(upperarm0.Value, drawPos + new Vector2(32, 0), null, color, MathHelper.ToRadians(-100), upperarm0.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(upperarm1.Value, drawPos + new Vector2(-44, -12), null, color, MathHelper.ToRadians(140), upperarm1.Size() / 2, 1, SpriteEffects.FlipHorizontally, 0);
                    spriteBatch.Draw(upperarm1.Value, drawPos + new Vector2(46, -12), null, color, MathHelper.ToRadians(-140), upperarm1.Size() / 2, 1, SpriteEffects.None, 0);

                    Asset<Texture2D> lowerarm0 = Tyrantlion.TyrantlionLowerArm[0];
                    Asset<Texture2D> lowerarm1 = Tyrantlion.TyrantlionLowerArm[1];
                    Asset<Texture2D> lowerarm2 = Tyrantlion.TyrantlionLowerArm[2];

                    spriteBatch.Draw(lowerarm0.Value, drawPos + new Vector2(-42, 28), null, color, MathHelper.ToRadians(95), lowerarm0.Size() / 2, 1, SpriteEffects.FlipHorizontally, 0);
                    spriteBatch.Draw(lowerarm0.Value, drawPos + new Vector2(44, 28), null, color, MathHelper.ToRadians(-95), lowerarm0.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(lowerarm1.Value, drawPos + new Vector2(-62, 14), null, color, MathHelper.ToRadians(145), lowerarm1.Size() / 2, 1, SpriteEffects.FlipHorizontally, 0);
                    spriteBatch.Draw(lowerarm1.Value, drawPos + new Vector2(64, 14), null, color, MathHelper.ToRadians(-145), lowerarm1.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(lowerarm2.Value, drawPos + new Vector2(-78, 20), null, color, MathHelper.ToRadians(25), lowerarm2.Size() / 2, 1, SpriteEffects.FlipHorizontally, 0);
                    spriteBatch.Draw(lowerarm2.Value, drawPos + new Vector2(80, 20), null, color, MathHelper.ToRadians(-25), lowerarm2.Size() / 2, 1, SpriteEffects.None, 0);
                }
                Add("MiniBoss",
                    "DragonSnatcher",
                    [ModContent.NPCType<DragonSnatcher>()],
                    () => WorldSavingSystem.downedDragonSnatcher,
                    () => true,
                    [
                        ModContent.ItemType<BurstingBulb>(),
                        ModContent.ItemType<JadeDragon>()
                    ],
                    [ModContent.ItemType<DragonSeed>()],
                    true,
                    null,
                    new Action<SpriteBatch, Rectangle, Color>((spriteBatch, rect, color) => {
                        DrawDragonSnatcher(spriteBatch, rect, color);
                    })
                );
                void DrawDragonSnatcher(SpriteBatch spriteBatch, Rectangle rect, Color color)
                {
                    //same bullshit as tyrantlion
                    Asset<Texture2D> snatcher = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_Bosses.Asset;
                    Asset<Texture2D> vine = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_Vine.Asset;
                    Asset<Texture2D> leafFront = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_LeafFront.Asset;
                    Asset<Texture2D> leafBack = FargoTexture.Content.Bosses.DragonSnatcher.DragonSnatcher_LeafBack.Asset;

                    Rectangle jaw0 = new(0, 0, 66, 28);
                    Rectangle jaw1 = new(0, 30, 66, 28);
                    Rectangle eye = new(68, 20, 34, 18);
                    Vector2 drawPos = rect.Center.ToVector2();

                    Rectangle leafSource = new(0, 0, leafBack.Width(), leafBack.Height() / 5);
                    Rectangle leafSource2 = new(0, 0, leafFront.Width(), leafFront.Height() / 5);
                    spriteBatch.Draw(leafBack.Value, drawPos + new Vector2(0, 80), leafSource, color, 0, leafSource.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(vine.Value, drawPos + new Vector2(0, 76), null, color, 0, vine.Size() / 2, 1, SpriteEffects.None, 0);
                    spriteBatch.Draw(vine.Value, drawPos + new Vector2(0, 34), null, color, 0, vine.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(snatcher.Value, drawPos + new Vector2(14, -12), jaw0, color, MathHelper.ToRadians(95), jaw0.Size() / 2, 1, SpriteEffects.None, 0);
                    spriteBatch.Draw(snatcher.Value, drawPos + new Vector2(-14, -12), jaw1, color, MathHelper.ToRadians(85), jaw1.Size() / 2, 1, SpriteEffects.None, 0);
                    spriteBatch.Draw(snatcher.Value, drawPos + new Vector2(0, 4), eye, color, MathHelper.ToRadians(90), eye.Size() / 2, 1, SpriteEffects.None, 0);

                    spriteBatch.Draw(leafFront.Value, drawPos + new Vector2(0, 82), leafSource2, color, 0, leafSource2.Size() / 2, 1, SpriteEffects.None, 0);
                }
                #endregion
            }
        }
    }
}
