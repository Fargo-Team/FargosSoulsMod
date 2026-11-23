using Fargowiltas;
using Fargowiltas.Content.Projectiles;
using FargowiltasSouls.Content.NPCs;
using FargowiltasSouls.Core.Systems;
using System.IO;
using MonoMod.Cil;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace FargowiltasSouls.Core
{
    public class ModeHandler : ModSystem
    {
        public static readonly SoundStyle DifficultyDeactivation = AssetReferences.Assets.Sounds.DifficultyDeactivate.Asset;
        public static readonly SoundStyle EternityActivation = AssetReferences.Assets.Sounds.DifficultyEmode.Asset;

        public static readonly SoundStyle MasochistActivation = AssetReferences.Assets.Sounds.DifficultyMaso.Asset;
        //private static bool shouldBeEternityMode;
        //public static bool QueueEternityMode;

        //public static bool QueueMasochistMode;


        public static bool EternityVanillaBehaviour { get; set; }

        //public static bool ShouldBeEternityMode { get => shouldBeEternityMode; set => shouldBeEternityMode = value; }

        public static bool EternityMode { get; set; }

        public static bool MasochistMode { get; set; }

        private const float extra_size = 40;

        public override void Load()
        {
            IL_UIWorldCreation.BuildPage += BuildPage_Lengthen;
            IL_UIWorldCreation.MakeInfoMenu += MakeInfoMenu_DoubleDifficultyRegionSize;

            On_UIWorldCreation.AddWorldDifficultyOptions += AddWorldDifficultyOptions_ReorgButtons;
        }

        private void AddWorldDifficultyOptions_ReorgButtons(
            On_UIWorldCreation.orig_AddWorldDifficultyOptions orig,
            UIWorldCreation self,
            UIElement container,
            float accumulatedHeight,
            UIElement.MouseEvent clickEvent,
            string tagGroup,
            float usableWidthPercent
        )
        {
            orig(self, container, accumulatedHeight, clickEvent, tagGroup, usableWidthPercent);

            for (var i = 0; i < self._difficultyButtons.Length; i++)
            {
                var button = self._difficultyButtons[i];

                var ratio = (i % 3f) / 3f;

                button.Width.Set(-8f, 1f / 3f);
                button.Left.Set(12f * ratio, ratio);
                button.HAlign = 0f;
                button.Top.Set(accumulatedHeight + (i >= 3 ? (34f + 6f) : 0), 0f);
            }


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

        public override void ClearWorld()
        {
            EternityVanillaBehaviour = true;
            EternityMode = false;
            MasochistMode = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["eternity"] = EternityMode;
            tag["masochist"] = MasochistMode;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            //ShouldBeEternityMode = tag.ContainsKey("shouldBeEternityMode");
            EternityMode = tag.ContainsKey("eternity")
                        && tag.GetBool("eternity");

            EternityVanillaBehaviour = true;

            MasochistMode = (tag.ContainsKey("masochist") && tag.GetBool("masochist"))
                         || (tag.ContainsKey("getReal") && tag.GetBool("getReal")); // old tag
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(new BitsByte
            {
                [0] = EternityMode,
                [1] = MasochistMode,
                [2] = EternityVanillaBehaviour
            });
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            EternityMode = flags[0];
            MasochistMode = flags[1];
            EternityVanillaBehaviour = flags[2];
        }

        public override void PostUpdateWorld() => HandleModeUpdates();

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

            if (!EternityMode && MasochistMode)
            {
                EternityMode = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        internal static void HandleEternityIntro()
        {
            int deviType = ModContent.NPCType<UnconsciousDeviantt>();
            if (!WorldSavingSystem.SpawnedDevi && !NPC.AnyNPCs(deviType))
            {
                WorldSavingSystem.SpawnedDevi = true;

                Vector2 spawnPos = (Main.zenithWorld || Main.remixWorld) ? Main.LocalPlayer.Center : Main.LocalPlayer.Center - 1000 * Vector2.UnitY;
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(Main.LocalPlayer.GetSource_Misc(""), spawnPos, Vector2.Zero, ModContent.ProjectileType<SpawnProj>(), 0, 0, Main.myPlayer, deviType);

                FargoSoulsUtil.PrintLocalization("Announcement.HasAwoken", new Color(175, 75, 255), Language.GetTextValue("Mods.Fargowiltas.NPCs.Deviantt.DisplayName"));
            }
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
                        

                        HandleEternityIntro();

                        FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.EternityOn", new Color(175, 75, 255));

                        if (!Main.dedServ && playSound)
                            SoundEngine.PlaySound(EternityActivation with { Volume = 0.3f }, soundPosition);
                    }
                    break;

                case ModeType.Masochist:
                    {
                        if (!EternityMode)
                            EternityMode = true;

                        if (!MasochistMode)
                            MasochistMode = true;

                        HandleEternityIntro();

                        FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.MasochistOn{(Main.zenithWorld ? "Zenith" : "")}", new Color(51, 255, 191, 0));

                        if (Main.getGoodWorld)
                            FargoSoulsUtil.PrintLocalization($"Mods.FargowiltasSouls.Message.WorldUpdatingSystem.MasochistFTWWarning", new Color(51, 255, 191, 0));

                        if (!Main.dedServ && playSound)
                            SoundEngine.PlaySound(MasochistActivation with { Volume = 0.3f }, soundPosition);
                    }
                    break;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

    }
}
