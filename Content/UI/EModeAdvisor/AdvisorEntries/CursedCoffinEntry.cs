using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Patreon.Potato;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class CursedCoffinEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.CursedCoffin.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<CursedCoffin>();
        public override float Priority => PriorityID("CursedCoffin");

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin];

        public override bool UnlockCondition() => NPC.downedBoss1;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.SpectreBoots, [ItemID.WhiteHorseshoeBalloon, ModContent.ItemType<PurpleHorseshoeBalloon>()], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield]]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<GladiatorEnchant>(), ModContent.ItemType<CactusEnchant>(), ModContent.ItemType<FossilEnchant>(), ModContent.ItemType<SilverEnchant>(), [ModContent.ItemType<EbonwoodEnchant>(), ModContent.ItemType<ShadewoodEnchant>()]]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            if (SoulConfig.Instance.PatreonRazor)
                AddAccessoriesToCategory("Melee", [ModContent.ItemType<RazorContainer>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
        }
    }
}
