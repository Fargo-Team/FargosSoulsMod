using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Content.Quests;
using FargowiltasSouls.Content.Quests.DeviQuestTasks;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Content.WorldGeneration;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static FargowiltasSouls.FargowiltasSouls;

namespace FargowiltasSouls
{
    internal class SoulsModCalls : ModSystem
    {
        private static List<ModCall> ModCalls = [];
        public override void Unload()
        {
            ModCalls = [];
        }
        internal static void RegisterModCall(ModCall modCall)
        {
            ModCalls.Add(modCall);
        }
        internal static object HandleModCall(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                Debug.Assert(false, "Could not find any arguments from this mod call");
                Instance.Logger.Error("Could not find any arguments from this mod call");
                return false;
            }
            if (args[0] is string command)
            {
                if (ModCalls.FirstOrDefault(call => call!.GetCallCommands().Contains(command), null) is ModCall call)
                {
                    object[] argsWithoutCommand = new object[args.Length - 1];
                    Type[] types = call.GetInputTypes();
                    if (types.Length != argsWithoutCommand.Length)
                    {
                        Debug.Assert(false, "Argument size do not match required argument length");
                        Instance.Logger.Error("Argument size do not match required argument length");
                        return false;
                    }
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (i == 0)
                            continue;
                        if (types[i - 1] != args[i].GetType())
                        {
                            Debug.Assert(false, $"This ({args[i]}) argument needs to be of type {types[i - 1].FullName}");
                            Instance.Logger.Error($"This ({args[i]}) argument needs to be of type {types[i - 1].FullName}");
                            return false;
                        }
                        argsWithoutCommand[i - 1] = args[i];
                    }
                    return call.SafeProcess(argsWithoutCommand);
                }
                else
                {
                     Debug.Assert(false, "Could not find any mod calls matching this command");
                    Instance.Logger.Error("Could not find any mod calls matching this command");
                    return false;
                }
            }
            else
            {
                Debug.Assert(false, $"The command argument needs to be of type {typeof(string).FullName}");
                Instance.Logger.Error($"The command argument needs to be of type {typeof(string).FullName}");
                return false;
            }
        }
    }
    internal abstract class ModCall : ModType
    {
        protected override void Register()
        {
            ModTypeLookup<ModCall>.Register(this);
            SoulsModCalls.RegisterModCall(this);
        }
        public abstract IEnumerable<string> GetCallCommands();

        public virtual Type[] GetInputTypes() => [];

        internal abstract object SafeProcess(params object[] argsWithoutCommand);
    }
    internal sealed class EternityCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "Emode";
            yield return "EMode";
            yield return "EternityMode";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return ModeHandler.EternityMode;
        }
    }
    internal sealed class EternityVanillaBossBehaviourCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "EternityVanillaBossBehaviour";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(bool)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            bool BehaviourWasOn = ModeHandler.EternityVanillaBehaviour;
            ModeHandler.EternityVanillaBehaviour = (bool)argsWithoutCommand[0];
            if (BehaviourWasOn != ModeHandler.EternityVanillaBehaviour && Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
            return BehaviourWasOn;
        }
    }
    internal sealed class MasoCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "Masomode";
            yield return "MasoMode";
            yield return "MasochistMode";
            yield return "ForgottenMode";
            yield return "Forgor";
            yield return "ForgorMode";
            yield return "MasomodeReal";
            yield return "MasoModeReal";
            yield return "MasochistModeReal";
            yield return "RealMode";
            yield return "GetReal";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return ModeHandler.MasochistMode;
        }
    }
    internal sealed class DownedMutantCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedMutant";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedMutant;
        }
    }
    internal sealed class DownedAbomCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedAbom";
            yield return "DownedAbominationn";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedAbom;
        }
    }
    internal sealed class DownedChampCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedChamp";
            yield return "DownedChampion";
            yield return "DownedChallenger";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(string)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            if (Enum.TryParse<WorldSavingSystem.Downed>((string)argsWithoutCommand[0], true, out var result))
            {
                return WorldSavingSystem.DownedBoss[(int)result];
            }
            return false;
        }
    }
    internal sealed class DownedEridanusCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedEri";
            yield return "DownedEridanus";
            yield return "DownedCosmos";
            yield return "DownedCosmosChamp";
            yield return "DownedCosmosChampion";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CosmosChampion];
        }
    }
    internal sealed class DownedDeviCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedDevi";
            yield return "DownedDeviantt";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedDevi;
        }
    }
    internal sealed class DownedFishEXCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedFishronEX";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedFishronEX;
        }
    }
    internal sealed class DownedMatthewCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DownedMatthew";
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedMatthew;
        }
    }
    internal sealed class PureHeartCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "PureHeart";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().PureHeart;
        }
    }
    internal sealed class MutantAntibodiesCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "MutantAntibodies";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().MutantAntibodies;
        }
    }
    internal sealed class SinisterIconCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SinisterIcon";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.HasEffect<SinisterIconEffect>();
        }
    }
    internal sealed class AbomAliveCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "AbomAlive";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.abomBoss, ModContent.NPCType<AbomBoss>());
        }
    }
    internal sealed class MutantAliveCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "MutantAlive";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>());
        }
    }
    internal sealed class DeviAliveCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DeviAlive";
            yield return "DeviBossAlive";
            yield return "DevianttAlive";
            yield return "DevianttBossAlive";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>());
        }
    }
    internal sealed class MutantPactCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "MutantPact";
            yield return "MutantsPact";
            yield return "MutantCreditCard";
            yield return "MutantsCreditCard";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().MutantsCreditCard;
        }
    }
    internal sealed class MutantDiscountCardCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "MutantDiscountCard";
            yield return "MutantsDiscountCard";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().MutantsDiscountCard;
        }
    }
    internal sealed class NekomiArmorCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "NekomiArmor";
            yield return "NekomiArmour";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.TryGetModPlayer(out NekomiPlayer np) && np.NekomiSet;
        }
    }
    internal sealed class EridanusArmorCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "EridanusArmor";
            yield return "EridanusArmour";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().EridanusSet;
        }
    }
    internal sealed class StyxArmorCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "StyxArmor";
            yield return "StyxArmour";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.TryGetModPlayer(out StyxPlayer sp) && sp.StyxSet;
        }
    }
    internal sealed class MutantArmorCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "MutantArmor";
            yield return "MutantArmour";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().MutantSetBonusItem != null;
        }
    }
    internal sealed class GiftsReceivedCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "GiftsReceived";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().ReceivedMasoGift;
        }
    }
    internal sealed class CanReceiveGiftCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "CanReceiveGift";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return WorldSavingSystem.DownedMatthew && !Main.LocalPlayer.FargoSouls().ReceivedMasoGift;
        }
    }
    internal sealed class GiveDevianttGiftsCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "GiveDevianttGifts";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            Main.LocalPlayer.FargoSouls().ReceivedMasoGift = true;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Item.NewItem(new EntitySource_WorldEvent(), Main.LocalPlayer.Center, ModContent.ItemType<DevianttStarterBag>());
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                int playerIndex = (int)argsWithoutCommand[0];
                var netMessage = Instance.GetPacket(); // Broadcast item request to server
                netMessage.Write((byte)PacketID.RequestDeviGift);
                netMessage.Write((byte)playerIndex);
                netMessage.Send();
            }
            //Main.npcChatText = Language.GetTextValue("Mods.Fargowiltas.NPCs.Deviantt.Chat.GiveGifts"); // mutant mod entry
            return true;
        }
    }
    internal sealed class SummonCritCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SummonCrit";
            yield return "SummonCritChance";
            yield return "GetSummonCrit";
            yield return "GetSummonCritChance";
            yield return "SummonerCrit";
            yield return "SummonerCritChance";
            yield return "GetSummonerCrit";
            yield return "GetSummonerCritChance";
            yield return "MinionCrit";
            yield return "MinionCritChance";
            yield return "GetMinionCrit";
            yield return "GetMinionCritChance";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            Debug.Assert(false, "Spider Enchantment no longer allows Summoner to crit, this mod call is obsolete");
            Mod.Logger.Error("Spider Enchantment no longer allows Summoner to crit, this mod call is obsolete");
            return 0;
        }
    }
    internal sealed class AttackSpeedCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "AttackSpeed";
            yield return "GetAttackSpeed";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().AttackSpeed;
        }
    }
    internal sealed class CachedAttackSpeedCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "CachedAttackSpeed";
            yield return "GetCachedAttackSpeed";
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            return Main.LocalPlayer.FargoSouls().CachedAttackSpeed;
        }
    }
    internal sealed class DeletionImmuneRankCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DeletionImmuneRank";
            yield return "SetDeletionImmuneRank";
            yield return "SetProjectileDeletionImmuneRank";
            yield return "ProjectileDeletionImmuneRank";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(Projectile), typeof(int)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            Projectile proj = (Projectile)argsWithoutCommand[0];
            proj.FargoSouls().DeletionImmuneRank = (int)argsWithoutCommand[1];
            return true;
        }
    }

    internal sealed class SetCoffinArenaCenterCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SetCoffinArenaCenter";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(Point)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            CoffinArena.SetArenaPosition((Point)argsWithoutCommand[0]);

            return true;
        }
    }

    internal sealed class SetCoffinArenaHeightCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SetCoffinArenaHeight";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(int)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            CoffinArena.Height = (int)argsWithoutCommand[0];

            return true;
        }
    }

    internal sealed class SetCoffinArenaWidthCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SetCoffinArenaWidth";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(int)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            CoffinArena.Width = (int)argsWithoutCommand[0];

            return true;
        }
    }

    internal sealed class SpawnCoffinArenaCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "SpawnCoffinArena";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(Point)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            CoffinArena.Place((Point)argsWithoutCommand[0]);

            return true;
        }
    }

    internal sealed class AddCraftingTreeTabCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "AddCraftingTreeTab";
        }
        public override Type[] GetInputTypes()
        {
            return [typeof(string), typeof(string)];
        }
        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            if (ModLoader.TryGetMod((string)argsWithoutCommand[0], out Mod mod))
            {
                if (mod.TryFind((string)argsWithoutCommand[1], out ModItem modItem))
                {
                    CraftingTreeSystem.AddTab(modItem.Type);
                    return true;
                }
                else
                {
                    Debug.Assert(false, $"Mod Call Error ({this}): Could not find the queried ModItem");
                    Mod.Logger.Error($"Mod Call Error ({this}): Could not find the queried ModItem");
                    return false;
                }
            }
            else
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Could not find the queried Mod");
                Mod.Logger.Error($"Mod Call Error ({this}): Could not find the queried Mod");
                return false;
            }
        }
    }

    // Devi Quests
    internal sealed class AddDeviQuestCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DeviQuest";
            yield return "AddQuest";
            yield return "AddDeviQuest";
            yield return "CreateQuest";
            yield return "CreateDeviQuest";
            yield return "MakeQuest";
            yield return "MakeDeviQuest";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(string), typeof(string), typeof(string), typeof(List<object>), typeof(List<object>), typeof(Func<bool>)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            if (questTracker.QuestsFinalized)
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Quests must be added before AddRecipes");
                Mod.Logger.Error($"Mod Call Error ({this}): Quests must be added before AddRecipes");
                return false;
            }

            string modName = (string)argsWithoutCommand[0];
            string localPath = (string)argsWithoutCommand[1];
            string questName = (string)argsWithoutCommand[2];
            Func<bool> func = (Func<bool>)argsWithoutCommand[5];

            List<object> rawTasks = (List<object>)argsWithoutCommand[3];
            List<object> rawRewards = (List<object>)argsWithoutCommand[4];

            // Try to cast each task
            var tasks = new List<DeviQuestBaseTask>();
            foreach (var taskObj in rawTasks)
            {
                if (taskObj is DeviQuestBaseTask task)
                    tasks.Add(task);
                else
                {
                    Debug.Assert(false, $"Mod Call Error ({this}): Invalid task list contains object of type '{taskObj?.GetType()}'");
                    Mod.Logger.Error($"Mod Call Error ({this}): Invalid task list contains object of type '{taskObj?.GetType()}'");
                    return false;
                }
            }

            // Try to cast each reward
            var rewards = new List<DeviQuestReward>();
            foreach (var rewardObj in rawRewards)
            {
                if (rewardObj is DeviQuestReward reward)
                    rewards.Add(reward);
                else
                {
                    Debug.Assert(false, $"Mod Call Error ({this}): Invalid reward list contains object of type '{rewardObj?.GetType()}'");
                    Mod.Logger.Error($"Mod Call Error ({this}): Invalid reward list contains object of type '{rewardObj?.GetType()}'");
                    return false;
                }
            }

            questTracker.AddQuest(modName, localPath, questName, tasks, rewards, func);

            return true;
        }
    }

    internal sealed class HuntTaskCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "HuntTask";
            yield return "CreateHuntTask";
            yield return "CreateDeviHuntTask";
            yield return "CreateDeviQuestHuntTask";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int), typeof(int)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            int enemyID = (int)argsWithoutCommand[0];
            int count = (int)argsWithoutCommand[1];
            if (enemyID < NPCID.None || enemyID >= NPCLoader.NPCCount)
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Invalid NPC ID argument");
                Mod.Logger.Error($"Mod Call Error ({this}): Invalid NPC ID argument");
                return false;
            }

            return new DeviQuestHuntTask(enemyID, count);
        }
    }

    internal sealed class CraftTaskCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "CraftTask";
            yield return "CreateCraftTask";
            yield return "CreateDeviCraftTask";
            yield return "CreateDeviQuestCraftTask";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
            => new DeviQuestCraftTask((int)argsWithoutCommand[0]);
    }

    internal sealed class CollectTaskCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "CollectTask";
            yield return "CreateCollectTask";
            yield return "CreateDeviCollectTask";
            yield return "CreateDeviQuestCollectTask";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int), typeof(int)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            int collectID = (int)argsWithoutCommand[0];
            int count = (int)argsWithoutCommand[1];
            if (collectID < ItemID.None || collectID >= ItemLoader.ItemCount)
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Invalid Item ID argument");
                Mod.Logger.Error($"Mod Call Error ({this}): Invalid Item ID argument");
                return false;
            }
            return new DeviQuestCollectTask(collectID, count);
        }
    }

    internal sealed class CustomTaskCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "CollectTask";
            yield return "CreateCollectTask";
            yield return "CreateDeviCollectTask";
            yield return "CreateDeviQuestCollectTask";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(Func<bool>), typeof(Func<string>)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
            => new DeviQuestCustomTask((Func<bool>)argsWithoutCommand[0], (Func<string>)argsWithoutCommand[1]);
    }

    internal sealed class CreateQuestRewardCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "DeviReward";
            yield return "CreateReward";
            yield return "CreateDeviReward";
            yield return "CreateDeviQuestReward";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int), typeof(int)];
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            int id = (int)argsWithoutCommand[0];
            int stack = (int)argsWithoutCommand[1];

            if (id < ItemID.None || id >= ItemLoader.ItemCount)
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Invalid Item ID argument");
                Mod.Logger.Error($"Mod Call Error ({this}): Invalid Item ID argument");
                return false;
            }

            return new DeviQuestReward(id, stack);
        }
    }

    internal sealed class RegisterPassiveItemCall : ModCall
    {
        public override IEnumerable<string> GetCallCommands()
        {
            yield return "AddPassiveItem";
            yield return "RegisterPassiveItem";
            yield return "AddPassiveInventoryItem";
            yield return "RegisterPassiveInventoryItem";
            yield return "AddInventoryItem";
            yield return "RegisterInventoryItem";
        }

        public override Type[] GetInputTypes()
        {
            return [typeof(int)]; // type
        }

        internal override object SafeProcess(params object[] argsWithoutCommand)
        {
            int id = (int)argsWithoutCommand[0];
            if (id < ItemID.None || id >= ItemLoader.ItemCount)
            {
                Debug.Assert(false, $"Mod Call Error ({this}): Invalid Item ID argument");
                Mod.Logger.Error($"Mod Call Error ({this}): Invalid Item ID argument");
                return false;
            }
            SoulsItemSets.HasPassiveInventoryEffects[id] = true;
            return true;
        }
    }
}
