using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Patreon.Potato;
using FargowiltasSouls.Core;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class KingSlimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.KingSlime;
        public override float Priority => PriorityID("KingSlime");

        public override bool IsDowned() => NPC.downedSlimeKing;

        public override bool UnlockCondition() => true;

        public override void SetupCategories()
        {

           AddAccessoriesToCategory("Movement", [ItemID.HermesBoots, ItemID.CloudinaBottle]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<BorealWoodEnchant>(), ModContent.ItemType<CactusEnchant>(), ModContent.ItemType<PumpkinEnchant>(), [ModContent.ItemType<EbonwoodEnchant>(), ModContent.ItemType<ShadewoodEnchant>()], ItemID.BandofRegeneration]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            if (SoulConfig.Instance.PatreonRazor)
                AddAccessoriesToCategory("Melee", [ModContent.ItemType<RazorContainer>()]);
            AddAccessoriesToCategory("Magic", [ItemID.BandofStarpower]);
        }
    }
}
