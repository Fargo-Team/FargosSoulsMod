using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class QueenSlimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("QueenSlime");

        public override int NPCType => NPCID.QueenSlimeBoss;

        public override bool IsDowned() => NPC.downedQueenSlime;

        public override bool UnlockCondition() => Main.hardMode;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.HarpyWings, ItemID.FrozenWings, ItemID.FairyWings, ItemID.DemonWings], ModContent.ItemType<ZephyrBoots>(), ModContent.ItemType<SupremeDeathbringerFairy>(), ModContent.ItemType<CobaltEnchant>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<PalladiumEnchant>(), ModContent.ItemType<FrostEnchant>(), ModContent.ItemType<BionomicCluster>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>(), ItemID.WarriorEmblem]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ItemID.RangerEmblem]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>(), ItemID.SorcererEmblem]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace, ItemID.SummonerEmblem]);
        }
    }
}
