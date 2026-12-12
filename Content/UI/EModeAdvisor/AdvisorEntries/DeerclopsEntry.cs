using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DeerclopsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.Deerclops;
        public override float Priority => PriorityID("Deerclops");

        public override bool IsDowned() => NPC.downedDeerclops;

        public override bool UnlockCondition() => NPC.downedBoss2;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.LightningBoots, [ItemID.HorseshoeBundle, ItemID.CreativeWings], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield, ModContent.ItemType<MeteorEnchant>()], ModContent.ItemType<AncientCobaltEnchant>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<MoltenEnchant>(), ModContent.ItemType<RottingHeart>(), ModContent.ItemType<GuttedHeart>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
            AddAccessoriesToCategory("Summon", [[ItemID.ApprenticeScarf, ItemID.SquireShield]]);
        }
    }
}
