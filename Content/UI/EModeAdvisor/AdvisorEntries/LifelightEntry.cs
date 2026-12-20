using FargowiltasSouls.Content.Bosses.Lifelight;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class LifelightEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.Lifelight.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Lifelight");
        public override int NPCType => ModContent.NPCType<Lifelight>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.Lifelight];
        public override bool UnlockCondition() => NPC.downedMechBossAny;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.BatWings, ItemID.BeeWings, ItemID.ButterflyWings, ItemID.FlameWings, ItemID.Jetpack], [ModContent.ItemType<ChlorophyteEnchant>(), ModContent.ItemType<CrystalAssassinEnchant>(), ModContent.ItemType<MonkEnchant>()], ModContent.ItemType<SupremeDeathbringerFairy>(), ModContent.ItemType<AeolusBoots>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<DubiousCircuitry>(), ModContent.ItemType<PureHeart>(), ModContent.ItemType<AncientHallowEnchant>(), ModContent.ItemType<TurtleEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace]);
        }
    }
}
