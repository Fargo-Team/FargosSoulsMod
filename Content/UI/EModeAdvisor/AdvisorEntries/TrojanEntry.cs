using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Patreon.Potato;
using FargowiltasSouls.Content.SquirrelWorkshop.Items;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class TrojanEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.TrojanSquirrel.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<TrojanSquirrel>();
        public override float Priority => PriorityID("TrojanSquirrel");

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TrojanSquirrel];

        public override bool UnlockCondition() => true;

        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [ModContent.ItemType<EurusSock>(), ModContent.ItemType<PuffInABottle>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<BorealWoodEnchant>(), ModContent.ItemType<PalmWoodEnchant>(), ModContent.ItemType<WoodlandCharm>()]);
            if (SoulConfig.Instance.PatreonRazor)
                AddAccessoriesToCategory("Melee", [ModContent.ItemType<RazorContainer>()]);
        }
    }
}
