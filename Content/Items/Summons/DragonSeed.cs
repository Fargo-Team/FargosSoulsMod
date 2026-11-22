
using FargowiltasSouls.Content.Bosses.DragonSnatcher;
using FargowiltasSouls.Content.Bosses.Tyrantlion;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class DragonSeed : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Summons.DragonSeed.KEY;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Roar;
            Item.consumable = true;
            Item.value = Item.buyPrice(gold: 3);
        }

        public override bool CanUseItem(Player player)
        {
            if (!player.ZoneJungle || player.ZoneOverworldHeight || NPC.FindFirstNPC(ModContent.NPCType<DragonSnatcher>()) is int d && d >= 0)
                return false;

            return true;
        }

        public override bool? UseItem(Player player)
        {
            FargoSoulsUtil.SpawnBossNetcoded(player, ModContent.NPCType<DragonSnatcher>());
            return true;
        }
    }
}