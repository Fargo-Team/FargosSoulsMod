using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Consumables;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class SkeletronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.SkeletronHead;
        public override float Priority => PriorityID("Skeletron");

        public override bool IsDowned() => NPC.downedBoss3;

        public override bool UnlockCondition() => NPC.downedBoss2;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.LightningBoots, [ItemID.HorseshoeBundle, ModContent.ItemType<BeeEnchant>()], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield, ModContent.ItemType<DeerSinew>(), ModContent.ItemType<MeteorEnchant>()], ModContent.ItemType<QueenStinger>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<AncientShadowEnchant>(), ModContent.ItemType<ShadowEnchant>(), ModContent.ItemType<Deerclawps>(), ModContent.ItemType<FossilEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
            AddAccessoriesToCategory("Summon", [ItemID.PygmyNecklace, [ItemID.ApprenticeScarf, ItemID.SquireShield]]);
        }
    }
}
