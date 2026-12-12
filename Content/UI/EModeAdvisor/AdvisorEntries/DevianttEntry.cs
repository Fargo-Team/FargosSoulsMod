using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DevianttEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.DeviBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<DeviBoss>();
        public override float Priority => PriorityID("Deviantt");

        public override bool IsDowned() => WorldSavingSystem.DownedDevi;

        public override bool UnlockCondition() => NPC.downedBoss3;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [ItemID.LightningBoots, [ItemID.HorseshoeBundle, ModContent.ItemType<BeeEnchant>()], [ModContent.ItemType<JungleEnchant>(), ItemID.EoCShield, ModContent.ItemType<DeerSinew>(), ModContent.ItemType<MeteorEnchant>()], ModContent.ItemType<QueenStinger>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<NecroEnchant>(), ModContent.ItemType<NymphsPerfume>(), ModContent.ItemType<TinEnchant>(), ModContent.ItemType<FossilEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
            AddAccessoriesToCategory("Summon", [ItemID.PygmyNecklace, [ItemID.ApprenticeScarf, ItemID.SquireShield]]);
        }
    }
}
