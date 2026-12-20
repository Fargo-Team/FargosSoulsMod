using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class BanishedBaronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.BanishedBaron.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("BanishedBaron");

        public override int NPCType => ModContent.NPCType<BanishedBaron>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron];

        public override bool UnlockCondition() => Main.hardMode;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.HarpyWings, ItemID.FrozenWings, ItemID.FairyWings, ItemID.DemonWings], ModContent.ItemType<ZephyrBoots>(), ModContent.ItemType<SupremeDeathbringerFairy>(), [ModContent.ItemType<CrystalAssassinEnchant>(), ItemID.EoCShield]]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<PalladiumEnchant>(), ModContent.ItemType<TitaniumEnchant>(), ModContent.ItemType<BionomicCluster>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>(), ItemID.WarriorEmblem]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ItemID.RangerEmblem]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>(), ItemID.SorcererEmblem]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace, ItemID.SummonerEmblem]);
        }
    }
}
