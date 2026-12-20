using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class BrainOfCthulhuEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.BrainofCthulhu;
        public override float Priority => PriorityID("BrainOfCthulhu");

        public override bool IsDowned() => WorldSavingSystem.DownedBrain;

        public override bool UnlockCondition() => NPC.downedBoss1;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.SpectreBoots, [ItemID.WhiteHorseshoeBalloon, ModContent.ItemType<PurpleHorseshoeBalloon>()], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield]]);
            AddAccessoriesToCategory("Combat", [[ModContent.ItemType<CopperEnchant>(), ModContent.ItemType<CactusEnchant>(), ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<SnowEnchant>()],[ModContent.ItemType<ShadewoodEnchant>(), ModContent.ItemType<EbonwoodEnchant>()], ModContent.ItemType<FossilEnchant>(), ModContent.ItemType<SilverEnchant>()]);
            // tungsten is generic and not melee here becauase of good AoE
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
        }
    }
}
