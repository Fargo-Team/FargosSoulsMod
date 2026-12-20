using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class QueenBeeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.QueenBee;
        public override float Priority => PriorityID("QueenBee");

        public override bool IsDowned() => NPC.downedQueenBee;

        public override bool UnlockCondition() => NPC.downedBoss2;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.LightningBoots, [ItemID.HorseshoeBundle, ItemID.CreativeWings], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield, ModContent.ItemType<MeteorEnchant>()]]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<FossilEnchant>(), ModContent.ItemType<ShadowEnchant>(), ModContent.ItemType<CrimsonEnchant>(), ModContent.ItemType<LeadEnchant>(), ItemID.Bezoar]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
            AddAccessoriesToCategory("Summon", [[ItemID.ApprenticeScarf, ItemID.SquireShield]]);
        }
    }
}
