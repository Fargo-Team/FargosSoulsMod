using Fargowiltas.Content.Items.Explosives;
using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class DevianttStarterBag : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Misc.DevianttStarterBag.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 0;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 36;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 1;
        }
        public override bool CanRightClick() => true;

        // todo: move to ModifyItemLoot? seems like a better solution here
        public override void RightClick(Player player)
        {
            if (WorldGen.SavedOreTiers.Silver == TileID.Silver)
            {
                player.QuickSpawnItem(null, ItemID.SilverPickaxe);
                player.QuickSpawnItem(null, ItemID.SilverAxe);
                player.QuickSpawnItem(null, ItemID.SilverHammer);
            }
            else
            {
                player.QuickSpawnItem(null, ItemID.TungstenPickaxe);
                player.QuickSpawnItem(null, ItemID.TungstenAxe);
                player.QuickSpawnItem(null, ItemID.TungstenHammer);
            }

            player.QuickSpawnItem(null, ItemID.WaterCandle);

            player.QuickSpawnItem(null, ItemID.Torch, 200);
            player.QuickSpawnItem(null, ItemID.LesserHealingPotion, 15);
            player.QuickSpawnItem(null, ItemID.RecallPotion, 15);
            if (Main.netMode != NetmodeID.SinglePlayer)
                player.QuickSpawnItem(null, ItemID.WormholePotion, 15);

            player.QuickSpawnItem(null, ModContent.ItemType<EternityAdvisor>());
            player.QuickSpawnItem(null, ModContent.ItemType<EnchantedTree>());

            void GiveItem(Mod mod, string itemName, int amount = 1)
            {
                if (mod.TryFind(itemName, out ModItem modItem))
                    player.QuickSpawnItem(null, modItem.Type, amount);
            }

            player.QuickSpawnItem(null, ModContent.ItemType<EurusSock>());
            player.QuickSpawnItem(null, ModContent.ItemType<PuffInABottle>());
            player.QuickSpawnItem(null, ItemID.BugNet);
            player.QuickSpawnItem(null, ItemID.Squirrel);

            if (Main.zenithWorld || Main.remixWorld)
            {
                player.QuickSpawnItem(null, ItemID.ObsidianSkinPotion, 5);
            }

            bool isTerry = player.name.ToLower().Contains("terry") && player.name.ToLower().Contains("muse");
            bool isLumina = player.Patreon().Lumina;
            bool isGiftGuy = player.Patreon().giftguy;

            if (isTerry)
            {
                player.QuickSpawnItem(null, ModContent.ItemType<HalfInstavator>());
                player.QuickSpawnItem(null, ModContent.ItemType<RegalStatue>());
                player.QuickSpawnItem(null, ItemID.PiggyBank);
                player.QuickSpawnItem(null, ItemID.PlatinumCoin, 20);
                player.QuickSpawnItem(null, ItemID.GrapplingHook);
                player.QuickSpawnItem(null, ItemID.LifeCrystal, 4);
                player.QuickSpawnItem(null, ItemID.ManaCrystal, 2);
                player.QuickSpawnItem(null, ModContent.ItemType<SandsofTime>());
            }

            if (isLumina)
            {
                player.QuickSpawnItem(null, ItemID.CatEars);
                player.QuickSpawnItem(null, ItemID.ArkhalisShirt);
                player.QuickSpawnItem(null, ItemID.Yoraiz0rPants);
                player.QuickSpawnItem(null, ItemID.PanicNecklace);
                player.QuickSpawnItem(null, ItemID.WingsNebula);
                player.QuickSpawnItem(null, ItemID.TerrasparkBoots);
                player.QuickSpawnItem(null, ItemID.RainbowCursor);
                player.QuickSpawnItem(null, ItemID.PurpleDye);
                player.QuickSpawnItem(null, ItemID.BrightPurpleDye);
                player.QuickSpawnItem(null, ItemID.NebulaDye);
            }

            if (isGiftGuy)
            {
                player.QuickSpawnItem(null, ItemID.GoldCoin, 10);
                player.QuickSpawnItem(null, ItemID.MagicLantern);
                player.QuickSpawnItem(null, ItemID.DirtiestBlock);
                player.QuickSpawnItem(null, ItemID.MoneyTrough);
                if (player.difficulty != PlayerDifficultyID.Creative)
                {
                    player.QuickSpawnItem(null, ItemID.GrapplingHook);
                    player.QuickSpawnItem(null, ItemID.CreativeWings);
                }
            }

            //only give once per world
            if (!WorldSavingSystem.ReceivedTerraStorage)
            {
                if (Fargowiltas.Fargowiltas.MagicStorageMod is Mod mStorage)
                {
                    GiveItem(mStorage, "StorageHeart");
                    if (isTerry)
                    {
                        GiveItem(mStorage, "CraftingAccess");
                        GiveItem(mStorage, "StorageUnit", 16);
                    }

                    WorldSavingSystem.ReceivedTerraStorage = true;
                    NetMessage.SendData(MessageID.WorldData); //sync world in mp
                }
                else if (FargowiltasSouls.MagicStorageExtra is Mod mExtra)
                {
                    GiveItem(mExtra, "StorageHeart");
                    if (isTerry)
                    {
                        GiveItem(mExtra, "CraftingAccess");
                        GiveItem(mExtra, "StorageUnit", 16);
                    }

                    WorldSavingSystem.ReceivedTerraStorage = true;
                    NetMessage.SendData(MessageID.WorldData); //sync world in mp
                }
            }
        }
    }
}
