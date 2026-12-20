using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Patreon.Potato;
using FargowiltasSouls.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class EyeOfCthulhuEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.EyeofCthulhu;
        public override float Priority => PriorityID("EyeOfCthulhu");

        public override bool IsDowned() => NPC.downedBoss1;

        public override bool UnlockCondition() => true;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.HermesBoots, ItemID.CloudinaBottle]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<IronEnchant>(), ModContent.ItemType<LeadEnchant>(), ModContent.ItemType<NinjaEnchant>(), ModContent.ItemType<BorealWoodEnchant>(), ItemID.BandofRegeneration]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            if (SoulConfig.Instance.PatreonRazor)
                AddAccessoriesToCategory("Melee", [ModContent.ItemType<RazorContainer>()]);
            AddAccessoriesToCategory("Magic", [ItemID.BandofStarpower]);
        }
    }
}
