using Fargowiltas;
using Fargowiltas.Content.Projectiles;
using FargowiltasSouls.Content.NPCs;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Core
{
    public class ModeHandler : ModSystem
    {
        public static readonly SoundStyle DifficultyDeactivation = new("FargowiltasSouls/Assets/Sounds/DifficultyDeactivate");
        public static readonly SoundStyle EternityActivation = new("FargowiltasSouls/Assets/Sounds/DifficultyEmode");

        public static readonly SoundStyle MasochistActivation = new("FargowiltasSouls/Assets/Sounds/DifficultyMaso");
        //private static bool shouldBeEternityMode;
        //public static bool QueueEternityMode;

        //public static bool QueueMasochistMode;


        public static bool EternityVanillaBehaviour { get; set; }

        //public static bool ShouldBeEternityMode { get => shouldBeEternityMode; set => shouldBeEternityMode = value; }

        public static bool EternityMode { get; set; }

        public static bool MasochistMode { get; set; }


        public override void ClearWorld()
        {
            EternityVanillaBehaviour = true;
            EternityMode = false;
            MasochistMode = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (EternityMode)
                tag["eternity"] = EternityMode;

            if (MasochistMode)
                tag["masochist"] = MasochistMode;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            //ShouldBeEternityMode = tag.ContainsKey("shouldBeEternityMode");
            EternityMode = tag.ContainsKey("eternity");
            EternityVanillaBehaviour = true;
            MasochistMode = tag.ContainsKey("masochist") || tag.ContainsKey("getReal"); // old tag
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
