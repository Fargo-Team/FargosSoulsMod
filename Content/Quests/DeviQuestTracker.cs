using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Content.Quests.DeviQuestTasks;
using System;
using System.Collections.Generic;
using Terraria.ID;
using static FargowiltasSouls.Content.Quests.DeviQuestFactory;
using static Terraria.ModLoader.ModContent;

namespace FargowiltasSouls.Content.Quests
{
    internal class DeviQuestTracker
    {
        public DeviQuestTracker()
        {
            FargowiltasSouls.questTracker = this;
            InitializeFargoQuests();
        }

        public List<DeviQuest> SortedQuests = [];
        internal bool QuestsFinalized = false;

        private void InitializeFargoQuests()
        {
            /*
             * QUICK REFERENCES
             * 
             * Each quest will need an entry in the DeviQuests localization folder
             * 
             * Task Types and their arguments:
             * 
             * Hunt:
             *   - arg0: NPCID of the enemy to kill
             *   - arg1: Amount of kills required
             * Collect: [arg0 : ]
             *   - arg0: ItemID of the item to obtain
             *   - arg1: Amount needed (Defaults to 1 if null)
             * Craft:
             *   - arg0: ItemID of the item to craft
             *   - arg1: null
             * Custom: [arg0 : bol]
             *   - arg0: Function which detemines completion
             *   - arg1: Localized description of task (Displayed in UI task panel)
             */
            if (!FargowiltasSouls.LoadWIP)
                return;
            SortedQuests = new List<DeviQuest>
        {
                NewQuest("Dandelion", TaskSingle("Hunt", NPCID.Dandelion, 1), RewardSingle(ItemID.HerbBag, 2)),
                NewQuest("Pinky", TaskSingle("Hunt", NPCID.Pinky, 1), RewardSingle(ItemID.HerbBag, 2)),
                //NewQuest("Flonx", TaskSingle("Hunt", NPCID.Tim, 3), RewardSingle(ItemID.Cactus, 50)),
                //NewQuest("SquirrelWorkshop", TaskSingle("Hunt", NPCID.Tim, 3), RewardSingle(ItemID.Cactus, 50)),
                //NewQuest("CursedUrns", TaskSingle("Hunt", NPCType<VagrantSoul>(), 3), RewardSingle(ItemID.OasisCrate, 3)), //needs a custom method, since vagrant souls don't die
                NewQuest("Nymph", TaskSingle("Collect", ItemType<NymphsPerfume>(), 1), RewardSingle(ItemID.GoldenCrate, 2)),
                NewQuest("Tim", TaskSingle("Collect", ItemType<TimsConcoction>(), 1), RewardSingle(ItemID.GoldenCrate, 2)),
                NewQuest("Mimic", TaskSingle("Hunt", NPCID.Mimic, 1), RewardSingle(ItemID.GoldenCrate, 2)),
                NewQuest("UndeadMiners", TaskSingle("Hunt", NPCID.UndeadMiner, 3), RewardSingle(ItemID.WoodenCrate, 5)),
                NewQuest("Escarghost", TaskSingle("Collect",ItemType<FrigidGrasp>(), 1), RewardSingle(ItemID.FrozenCrate, 3)),
                NewQuest("Tyrantlion", TaskSingle("Collect", ItemType<SandsofTime>(), 1), RewardSingle(ItemID.OasisCrate, 3)),
 
                NewQuest("Wyvern", TaskSingle("Collect", ItemType<WyvernFeather>(), 1), RewardSingle(ItemID.FloatingIslandFishingCrate, 3)),
                NewQuest("DoctorBones", TaskSingle("Collect", ItemType<CrystalSkull>(), 1), RewardSingle(ItemID.JungleFishingCrate, 3)),
                NewQuest("RainbowSlime", TaskSingle("Collect", ItemType<ConcentratedRainbowMatter>(), 1), RewardSingle(ItemID.HallowedFishingCrateHard, 3)),
                NewQuest("RuneWizard", TaskSingle("Collect", ItemType<RunicCandle>(), 1), RewardSingle(ItemID.HallowedFishingCrateHard, 3)),
                NewQuest("DungeonGuardian", TaskSingle("Collect", ItemType<SinisterIcon>(), 1), RewardSingle(ItemID.DungeonFishingCrate, 5)),
                NewQuest("Dreadnautilus", TaskSingle("Collect", ItemType<DreadShell>(), 1), RewardSingle(ItemID.OceanCrateHard, 5)),
                /*
                NewQuest("Tutorial1", TaskSingle("Hunt", NPCID.Tim, 3), RewardSingle(ItemID.Cactus, 50)),
                NewQuest("Tutorial2", TaskSingle("Hunt", NPCType<CursedCoffin>(), 1), RewardDouble(ItemType<SoulLantern>(), ItemID.SandBlock, 1, 30)),
                NewQuest("CustomTest", TaskSingle("Custom", () => WorldSavingSystem.DownedBetsy, () => "Murder Betsy!!!"), RewardSingle(ItemID.DefendersForge), () => NPC.downedBoss1),
                NewQuest("CraftTest", TaskSingle("Craft", ItemType<ZephyrBoots>()), RewardSingle(ItemID.GoldCoin, 10)),
                NewQuest("Tutorial3", TaskSingle("Collect", ItemID.DirtBlock, 50), RewardSingle(ItemType<DeviatingEnergy>(), 5)),
                NewQuest("CollectTest", TaskSingle("Collect", ItemType<DimensionSoul>()), RewardDouble(ItemID.FartInABalloon, ItemID.LuckyHorseshoe)),
                */
            };
        }

        internal void FinalizeQuests()
        {
            QuestsFinalized = true;
        }

        public void AddQuest(string modName, string localPath, string questName, List<DeviQuestBaseTask> tasks, List<DeviQuestReward> rewards, Func<bool> unlockCondition)
        {
            SortedQuests.Add(new DeviQuest(modName, localPath, questName, tasks, rewards, unlockCondition));
        }
    }
}
