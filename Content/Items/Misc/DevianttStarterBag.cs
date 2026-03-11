using Fargowiltas.Content.Items.Explosives;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class DevianttStarterBag : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Misc", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 0;
            ItemID.Sets.OpenableBag[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 36;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 1;
        }

        public override void RightClick(Player player)
        {
            Item.NewItem(null, player.Center, ItemID.SilverPickaxe);
            Item.NewItem(null, player.Center, ItemID.SilverAxe);
            Item.NewItem(null, player.Center, ItemID.SilverHammer);
            Item.NewItem(null, player.Center, ItemID.WaterCandle);

            Item.NewItem(null, player.Center, ItemID.Torch, 200);
            Item.NewItem(null, player.Center, ItemID.LesserHealingPotion, 15);
            Item.NewItem(null, player.Center, ItemID.RecallPotion, 15);
            if (Main.netMode != NetmodeID.SinglePlayer)
                Item.NewItem(null, player.Center, ItemID.WormholePotion, 15);

            //Item.NewItem(null, player.Center, ModContent.ItemType<DevianttsSundial>());
            Item.NewItem(null, player.Center, ModContent.ItemType<EternityAdvisor>());
            Item.NewItem(null, player.Center, ModContent.ItemType<EnchantedTree>());

            void GiveItem(string modName, string itemName, int amount = 1)
            {
                if (ModContent.TryFind(modName, itemName, out ModItem modItem))
                    Item.NewItem(null, player.Center, modItem.Type, amount);
            }

            Item.NewItem(null, player.Center, ModContent.ItemType<EurusSock>());
            Item.NewItem(null, player.Center, ModContent.ItemType<PuffInABottle>());
            Item.NewItem(null, player.Center, ItemID.BugNet);
            Item.NewItem(null, player.Center, ItemID.Squirrel);

            if (Main.zenithWorld || Main.remixWorld)
            {
                Item.NewItem(null, player.Center, ItemID.ObsidianSkinPotion, 5);
            }

            bool isTerry = player.name.ToLower().Contains("terry");
            bool isLumina = player.Patreon().Lumina;

            if (isTerry)
            {
                Item.NewItem(null, player.Center, ModContent.ItemType<HalfInstavator>());
                Item.NewItem(null, player.Center, ModContent.ItemType<RegalStatue>());
                Item.NewItem(null, player.Center, ItemID.PlatinumCoin);
                Item.NewItem(null, player.Center, ItemID.GrapplingHook);
                Item.NewItem(null, player.Center, ItemID.LifeCrystal, 4);
                Item.NewItem(null, player.Center, ItemID.ManaCrystal, 2);
                Item.NewItem(null, player.Center, ModContent.ItemType<SandsofTime>());
            }

            if (isLumina)
            {
                Item.NewItem(null, player.Center, ItemID.CatEars);
                Item.NewItem(null, player.Center, ItemID.ArkhalisShirt);
                Item.NewItem(null, player.Center, ItemID.Yoraiz0rPants);
                Item.NewItem(null, player.Center, ItemID.PanicNecklace);
                Item.NewItem(null, player.Center, ItemID.WingsNebula);
                Item.NewItem(null, player.Center, ItemID.TerrasparkBoots);
                Item.NewItem(null, player.Center, ItemID.RainbowCursor);
                Item.NewItem(null, player.Center, ItemID.PurpleDye);
                Item.NewItem(null, player.Center, ItemID.BrightPurpleDye);
                Item.NewItem(null, player.Center, ItemID.NebulaDye);
            }

            //only give once per world
            if (!WorldSavingSystem.ReceivedTerraStorage)
            {
                if (ModLoader.TryGetMod("MagicStorage", out Mod _))
                {
                    GiveItem("MagicStorage", "StorageHeart");
                    if (isTerry)
                    {
                        GiveItem("MagicStorage", "CraftingAccess");
                        GiveItem("MagicStorage", "StorageUnit", 16);
                    }

                    WorldSavingSystem.ReceivedTerraStorage = true;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendData(MessageID.WorldData); //sync world in mp
                }
                else if (ModLoader.TryGetMod("MagicStorageExtra", out Mod _))
                {
                    GiveItem("MagicStorageExtra", "StorageHeart");
                    if (isTerry)
                    {
                        GiveItem("MagicStorageExtra", "CraftingAccess");
                        GiveItem("MagicStorageExtra", "StorageUnit", 16);
                    }

                    WorldSavingSystem.ReceivedTerraStorage = true;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendData(MessageID.WorldData); //sync world in mp
                }
            }
        }
    }
}
