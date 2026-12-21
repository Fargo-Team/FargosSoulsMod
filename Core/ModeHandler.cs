using Fargowiltas;
using FargowiltasSouls.Content.NPCs;
using FargowiltasSouls.Core.Systems;
using MonoMod.Cil;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using static Terraria.GameContent.UI.States.UIWorldCreation;

namespace FargowiltasSouls.Core
{
    public class ModeHandler : ModSystem
    {
        public static readonly SoundStyle DifficultyDeactivation = AssetReferences.Assets.Sounds.DifficultyDeactivate.Asset;
        public static readonly SoundStyle EternityActivation = AssetReferences.Assets.Sounds.DifficultyEmode.Asset;

        public static readonly SoundStyle MasochistActivation = AssetReferences.Assets.Sounds.DifficultyMaso.Asset;

        public static readonly Color EternityColor = new(0, 255, 255);

        public static readonly Color MasochistColor = new(51, 255, 190);

        public static bool EternityVanillaBehaviour { get; set; }

        public static bool EternityMode { get; set; }

        public static bool MasochistMode { get; set; }

        public static bool HasHandledEternityIntro { get; set; }

        // 34 pixels of the button height + 6 pixels padding
        private const float extra_size = 40;

        private static UIWorldCreation? creationUi;

        private static GroupOptionButton<ModeType>? eternityButton;
        private static GroupOptionButton<ModeType>? masochistButton;

        public override void Load()
        {
            IL_UIWorldCreation.BuildPage += BuildPage_Lengthen;
            IL_UIWorldCreation.MakeInfoMenu += MakeInfoMenu_DoubleDifficultyRegionSize;

            On_UIWorldCreation.AddWorldDifficultyOptions += AddWorldDifficultyOptions_ReorgButtons;
            On_UIWorldCreation.SetDefaultOptions += SetDefaultOptions_EternityDefault;

            On_UIWorldCreation.ClickDifficultyOption += ClickDifficultyOption_ClearModDifficulties;

            On_AWorldListItem.GetDifficulty += On_AWorldListItem_GetDifficulty;

            On_UIWorldCreationPreview.DrawSelf += DrawSelf_SetDifficulty;
            IL_UIWorldCreationPreview.DrawSelf += DrawSelf_EternityPreview;
        }

        private static void DrawSelf_SetDifficulty(On_UIWorldCreationPreview.orig_DrawSelf orig, UIWorldCreationPreview self, SpriteBatch sb)
        {
            if (!EternityMode && !MasochistMode)
            {
                orig(self, sb);
                return;
            }

            // Arbitrary value to force the fallback case.
            var prior = self._difficulty;
            self._difficulty = byte.MaxValue;
            try
            {
                orig(self, sb);
            }
            finally
            {
                self._difficulty = prior;
            }
        }

        private static void DrawSelf_EternityPreview(ILContext il)
        {
            var c = new ILCursor(il);

            var sbIndex = -1;       // arg
            var positionIndex = -1; // loc
            var colorIndex = -1;    // loc

            c.GotoNext(
                MoveType.After,
                i => i.MatchLdloca(out positionIndex)
            );

            c.GotoNext(
                MoveType.After,
                i => i.MatchCall<Color>($"get_{nameof(Color.White)}"),
                i => i.MatchStloc(out colorIndex)
            );

            c.GotoNext(
                MoveType.After,
                i => i.MatchLdfld<UIWorldCreationPreview>(nameof(UIWorldCreationPreview._difficulty))
            );

            // Match after the switch but before the next br to run stuff in the fallback
            // case, the more correct way of doing this kinda edit would be editing the operand of the switch opcode.
            c.GotoNext(
                MoveType.After,
                i => i.MatchSwitch(out _)
            );

            c.FindNext(
                out _,
                i => i.MatchLdarg(out sbIndex)
            );

            c.EmitLdarg(sbIndex);
            c.EmitLdloc(positionIndex);
            c.EmitLdloca(colorIndex);

            c.EmitDelegate(
                static (SpriteBatch sb, Vector2 position, ref Color color) =>
                {
                    if (!EternityMode && !MasochistMode)
                    {
                        return;
                    }

                    var eternityBg = FargoTexture.UI.DifficultyModes.DifficultyPreview1Eternity.Asset.Value;
                    var masochistBG = FargoTexture.UI.DifficultyModes.DifficultyPreview1Masochist.Asset.Value;

                    if (EternityMode && !MasochistMode)
                        sb.Draw(eternityBg, position, Color.White);
                    else if (EternityMode && MasochistMode)
                        sb.Draw(masochistBG, position, Color.White);
                    color = Color.DarkGray;
                }
            );

            c.GotoNext(
                MoveType.After,
                i => i.MatchLdfld<UIWorldCreationPreview>(nameof(UIWorldCreationPreview._difficulty))
            );

            c.GotoNext(
                MoveType.After,
                i => i.MatchSwitch(out _)
            );

            c.EmitLdarg(sbIndex);
            c.EmitLdloc(positionIndex);
            c.EmitLdloca(colorIndex);

            c.EmitDelegate(
                static (SpriteBatch sb, Vector2 position, ref Color color) =>
                {
                    if (!EternityMode && !MasochistMode)
                    {
                        return;
                    }

                    var eternityFG = FargoTexture.UI.DifficultyModes.DifficultyPreview2Eternity.Asset.Value;
                    var masochistFG = FargoTexture.UI.DifficultyModes.DifficultyPreview2Masochist.Asset.Value;

                    if (EternityMode && !MasochistMode)
                        sb.Draw(eternityFG, position, Color.White);
                    else if (EternityMode && MasochistMode)
                        sb.Draw(masochistFG, position, Color.White);
                }
            );
        }

        private static void ClickDifficultyOption_ClearModDifficulties(On_UIWorldCreation.orig_ClickDifficultyOption orig, UIWorldCreation self, UIMouseEvent evt, UIElement listeningElement)
        {
            orig(self, evt, listeningElement);

            eternityButton?.SetCurrentOption(ModeType.None);
            masochistButton?.SetCurrentOption(ModeType.None);

            EternityMode = false;
            MasochistMode = false;
        }

        private static void AddWorldDifficultyOptions_ReorgButtons(
            On_UIWorldCreation.orig_AddWorldDifficultyOptions orig,
            UIWorldCreation self,
            UIElement container,
            float accumulatedHeight,
            UIElement.MouseEvent clickEvent,
            string tagGroup,
            float usableWidthPercent
        )
        {
            creationUi = self;

            orig(self, container, accumulatedHeight, clickEvent, tagGroup, usableWidthPercent);

            // GroupOptionButton<>._iconTexture is readonly, nothing we can't solve though.
            var iconTextureInfo = typeof(GroupOptionButton<ModeType>)
               .GetField(
                    nameof(GroupOptionButton<>._iconTexture),
                    BindingFlags.NonPublic | BindingFlags.Instance
               );

            var list = self._difficultyButtons.ToList();

            var journeyModeButton = list[0];
            list.Remove(journeyModeButton);
            list.Insert(list.Count, journeyModeButton);

            self._difficultyButtons = list.ToArray();

            var count = self._difficultyButtons.Length;

            for (var i = 0; i < count; i++)
            {
                var button = self._difficultyButtons[i];

                var ratio = (i % 3f) / 3f;

                button.Width.Set(-8f, 1f / 3f);
                button.Left.Set(12f * ratio, ratio);
                button.HAlign = 0f;
                button.Top.Set(accumulatedHeight + (MathF.Floor(i / 3f) * (34f + 6f)), 0f);
            }

            var eternityText = Mods.FargowiltasSouls.UI.EternityShort.GetText();
            var eternityDesc = Mods.FargowiltasSouls.UI.EternityDescriptionShort.GetText();
            var eternityIcon = FargoTexture.UI.DifficultyModes.EternityModeIcon.Asset;

            var eternityColor = EternityColor;

            eternityButton = new GroupOptionButton<ModeType>(ModeType.Eternity, eternityText, eternityDesc, eternityColor, null, 1f, 1f, 16f);
            {
                var ratio = (count % 3f) / 3f;

                iconTextureInfo?.SetValue(eternityButton, eternityIcon);
                eternityButton.Width.Set(-8f, 1f / 3f);
                eternityButton.Left.Set(12f * ratio, ratio);
                eternityButton.HAlign = 0f;
                eternityButton.Top.Set(accumulatedHeight + (MathF.Floor(count / 3f) * (34f + 6f)), 0f);
                eternityButton.OnMouseOver += (_, _) => self._descriptionText.SetText(eternityButton.Description);
                eternityButton.OnMouseOut += self.ClearOptionDescription;
                eternityButton.OnLeftClick += ClickDifficultyOption;
                eternityButton.SetSnapPoint(tagGroup, count);
            }
            container.Append(eternityButton);

            count++;

            var masoText = Mods.FargowiltasSouls.UI.MasochistShort.GetText();
            var masoDesc = Mods.FargowiltasSouls.UI.MasochistDescriptionShort.GetText();
            var masoIcon = FargoTexture.UI.DifficultyModes.MasochistModeIcon.Asset;

            var masoColor = MasochistColor;

            masochistButton = new GroupOptionButton<ModeType>(ModeType.Masochist, masoText, masoDesc, masoColor, null, 1f, 1f, 16f);
            {
                var ratio = (count % 3f) / 3f;

                iconTextureInfo?.SetValue(masochistButton, masoIcon);
                masochistButton.Width.Set(-8f, 1f / 3f);
                masochistButton.Left.Set(12f * ratio, ratio);
                masochistButton.HAlign = 0f;
                masochistButton.Top.Set(accumulatedHeight + (MathF.Floor(count / 3f) * (34f + 6f)), 0f);
                masochistButton.OnMouseOver += (_, _) => self._descriptionText.SetText(masochistButton.Description);
                masochistButton.OnMouseOut += self.ClearOptionDescription;
                masochistButton.OnLeftClick += ClickDifficultyOption;
                masochistButton.SetSnapPoint(tagGroup, count);
            }
            container.Append(masochistButton);
        }

        private static void SetDefaultOptions_EternityDefault(On_UIWorldCreation.orig_SetDefaultOptions orig, UIWorldCreation self)
        {
            orig(self);

            creationUi?._optionDifficulty = WorldDifficultyId.Expert;
            eternityButton?.SetCurrentOption(ModeType.Eternity);
            masochistButton?.SetCurrentOption(ModeType.None);

            EternityMode = true;
            MasochistMode = false;

            creationUi?.UpdatePreviewPlate();
            creationUi?.UpdateSliders();
        }

        private static void ClickDifficultyOption(UIMouseEvent evt, UIElement element)
        {
            if (element is not GroupOptionButton<ModeType> opt)
                return;
            
            switch (opt._myOption)
            {
                // Eternity
                case ModeType.Eternity:
                {
                    creationUi?._optionDifficulty = WorldDifficultyId.Expert;
                    eternityButton?.SetCurrentOption(ModeType.Eternity);
                    masochistButton?.SetCurrentOption(ModeType.None);

                    EternityMode = true;
                    MasochistMode = false;
                }
                break;

                // Masochist
                case ModeType.Masochist:
                {
                    creationUi?._optionDifficulty = WorldDifficultyId.Master;

                    eternityButton?.SetCurrentOption(ModeType.None); // Set to Eternity if Eternity Mode should still show as enabled, otherwise None
                    masochistButton?.SetCurrentOption(ModeType.Masochist);

                    EternityMode = true;
                    
                    MasochistMode = true;
                }
                break;

                case ModeType.None:
                default:
                break;
            }

            creationUi?.UpdatePreviewPlate();
            creationUi?.UpdateSliders();
        }

        private static void MakeInfoMenu_DoubleDifficultyRegionSize(ILContext il)
        {
            var c = new ILCursor(il);

            c.GotoNext(
                MoveType.After,
                i => i.MatchCall<UIWorldCreation>(nameof(UIWorldCreation.AddWorldDifficultyOptions)),
                i => i.MatchLdloc(out _),
                i => i.MatchLdcR4(48f)
            );

            c.EmitLdcR4(extra_size);
            c.EmitAdd();
        }

        private static void BuildPage_Lengthen(ILContext il)
        {
            var c = new ILCursor(il);

            c.GotoNext(
                MoveType.After,
                i => i.MatchLdcR4(434f),
                i => i.MatchLdloc(out _),
                i => i.MatchConvR4(),
                i => i.MatchAdd()
            );

            c.EmitLdcR4(extra_size);
            c.EmitAdd();

            c.GotoNext(
                MoveType.After,
                i => i.MatchLdcI4(280),
                i => i.MatchLdloc(out _),
                i => i.MatchAdd(),
                i => i.MatchConvR4()
            );

            c.EmitLdcR4(extra_size);
            c.EmitAdd();
        }

        private void On_AWorldListItem_GetDifficulty(On_AWorldListItem.orig_GetDifficulty orig, AWorldListItem self, out string expertText, out Color gameModeColor)
        {
            orig(self, out expertText, out gameModeColor);

            if (gameModeColor == Main.creativeModeColor)
                return;

            if (self.Data.TryGetHeaderData<ModeHandler>(out TagCompound tag))
            {
                if (tag.ContainsKey("MasochistWorld") && tag.GetBool("MasochistWorld"))
                {
                    gameModeColor = MasochistColor;
                    expertText = Mods.FargowiltasSouls.UI.MasochistShort.GetTextValue();
                    return;
                }
                if (tag.ContainsKey("EternityWorld") && tag.GetBool("EternityWorld"))
                {
                    gameModeColor = EternityColor;
                    expertText = Mods.FargowiltasSouls.UI.EternityShort.GetTextValue();
                }
            }
        }

        public override void ClearWorld()
        {
            EternityVanillaBehaviour = true;
            HasHandledEternityIntro = false;
            //EternityMode = false;
            //MasochistMode = false;
        }

        public override void SaveWorldHeader(TagCompound tag)
        {
            tag["EternityWorld"] = EternityMode;
            tag["MasochistWorld"] = MasochistMode;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["eternity"] = EternityMode;
            tag["masochist"] = MasochistMode;
            tag["hasHandledEternityIntro"] = HasHandledEternityIntro;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            //ShouldBeEternityMode = tag.ContainsKey("shouldBeEternityMode");
            EternityMode = tag.ContainsKey("eternity")
                        && tag.GetBool("eternity");

            EternityVanillaBehaviour = true;

            MasochistMode = (tag.ContainsKey("masochist") && tag.GetBool("masochist"))
                         || (tag.ContainsKey("getReal") && tag.GetBool("getReal")); // old tag

            HasHandledEternityIntro = tag.ContainsKey("hasHandledEternityIntro") && tag.GetBool("hasHandledEternityIntro");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(new BitsByte
            {
                [0] = EternityMode,
                [1] = MasochistMode,
                [2] = EternityVanillaBehaviour,
                [3] = HasHandledEternityIntro
            });
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            EternityMode = flags[0];
            MasochistMode = flags[1];
            EternityVanillaBehaviour = flags[2];
            HasHandledEternityIntro = flags[3];
        }

        public override void PostUpdateWorld() => HandleModeUpdates();
        public override void PostUpdateNPCs()
        {
            if (FargoUtils.AnyBossAlive() || !(EternityMode || MasochistMode))
                return;

            if (!HasHandledEternityIntro)
                HandleEternityIntro();

            if (WorldSavingSystem.deviUnconscious && !NPC.AnyNPCs(ModContent.NPCType<UnconsciousDeviantt>()) && FargoSoulsUtil.HostCheck)
                NPC.NewNPC(NPC.GetSource_NaturalSpawn(), Main.spawnTileX * 16, (Main.spawnTileY - 1) * 16, ModContent.NPCType<UnconsciousDeviantt>());
        }
        public enum ModeType
        {   
            None,
            Eternity,
            Masochist
        }
        
        public static void HandleModeUpdates()
        {   
            // Pause mode updates while a boss is alive.
            if (FargoUtils.AnyBossAlive())
                return;

            // Disable all modes if world is not Expert or higher.
            if (!FargoSoulsUtil.WorldIsExpertOrHarder() && (EternityMode || MasochistMode))
            {
                HandleModeToggling(ModeType.None, true);
                FargoSoulsUtil.PrintLocalization($"Mods.{FargowiltasSouls.Instance.Name}.Message.WorldUpdatingSystem.EternityWrongDifficulty", new Color(175, 75, 255));
                return;
            }

            // Downgrade to Eternity if the world is Expert or lower and Masochist was enabled prior.
            if (!FargoSoulsUtil.WorldIsMaster() && MasochistMode)
            {
                HandleModeToggling(ModeType.Eternity, true);
                return;
            }

            if (FargoSoulsUtil.WorldIsMaster() && EternityMode && !MasochistMode)
            {
                HandleModeToggling(ModeType.Masochist, false);
            }

            if (Main.getGoodWorld && EternityMode && !MasochistMode)
                HandleModeToggling(ModeType.Masochist);

            if (!EternityMode && MasochistMode)
            {
                EternityMode = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        public static void HandleEternityIntro()
        {
            int deviType = ModContent.NPCType<UnconsciousDeviantt>();
            if (!WorldSavingSystem.SpawnedDevi && !NPC.AnyNPCs(deviType))
            {
                Vector2 worldSpawn = new Vector2(Main.spawnTileX, Main.spawnTileY) * 16;
                Vector2 spawnPos = (Main.zenithWorld || Main.remixWorld) ? worldSpawn : worldSpawn - 1000 * Vector2.UnitY;

                if (FargoSoulsUtil.HostCheck)
                {
                    NPC.NewNPC(Main.LocalPlayer.GetSource_Misc(""), (int)spawnPos.X, (int)spawnPos.Y, deviType);
                }

                FargoSoulsUtil.PrintLocalization("Announcement.HasAwoken", new Color(175, 75, 255), Language.GetTextValue("Mods.Fargowiltas.NPCs.Deviantt.DisplayName"));
                WorldSavingSystem.SpawnedDevi = true;
            }
            HasHandledEternityIntro = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public static void HandleModeToggling(ModeType type, bool playSound = false, Vector2? soundPosition = null)
        {   
            switch (type)
            {
                case ModeType.None:
                    {
                        if (EternityMode)
                            EternityMode = false;

                        if (MasochistMode)
                            MasochistMode = false;

                        if (!Main.dedServ && playSound)
                            SoundEngine.PlaySound(DifficultyDeactivation with { Volume = 0.5f }, soundPosition);
                    } 
                    break;

                case ModeType.Eternity:
                    {
                        if (!EternityMode)
                            EternityMode = true;

                        if (MasochistMode)
                            MasochistMode = false;
                        

                        if (!Main.dedServ)
                            HandleEternityIntro();

                        FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.EternityOn", new Color(175, 75, 255));

                        if (!Main.dedServ && playSound)
                            SoundEngine.PlaySound(EternityActivation with { Volume = 0.25f }, soundPosition);
                    }
                    break;

                case ModeType.Masochist:
                    {
                        if (!EternityMode)
                            EternityMode = true;

                        if (!MasochistMode)
                            MasochistMode = true;

                        if (!Main.dedServ)
                            HandleEternityIntro();

                        FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.MasochistOn{(Main.zenithWorld ? "Zenith" : "")}", new Color(51, 255, 191, 0));

                        if (Main.getGoodWorld)
                            FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.MasochistFTWWarning", new Color(51, 255, 191, 0));

                        if (!Main.dedServ && playSound)
                            SoundEngine.PlaySound(MasochistActivation with { Volume = 0.25f }, soundPosition);
                    }
                    break;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

    }
}
