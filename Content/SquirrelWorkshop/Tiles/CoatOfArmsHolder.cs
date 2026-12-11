using FargowiltasSouls.Content.Items.Summons;
using Microsoft.Build.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class CoatOfArmsHolder : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.CoatOfArmsHolder.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CoatOfArmsHolderTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SquirrelCoatofArms>()
                .AddIngredient<CoatOfArmsHolderEmpty>()
                .Register();
        }
    }

    public class CoatOfArmsHolderTile : ModTile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.CoatOfArmsHolderTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = false;
            Main.tileLavaDeath[Type] = false;
            Main.tileWaterDeath[Type] = false;
            Main.tileSpelunker[Type] = true;

            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Origin = new(1, 1);

            TileObjectData.addTile(Type);

            DustType = -1;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(191, 142, 111), name);
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<SquirrelCoatofArms>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

        public override bool RightClick(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            //account for possibly clicking on any part of the multi-tile, negate it to have coords of top left corner
            i -= tile.TileFrameX / 18;
            j -= tile.TileFrameY / 18;
            //add offset to get middle bottom tile
            i += 1;
            j += 1;

            WorldGen.KillTile(i, j, noItem: true);
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                ModPacket packet = Mod.GetPacket();

                packet.Write((byte)FargowiltasSouls.PacketID.SyncMultiTileTransform);
                packet.Write(i);
                packet.Write(j);
                packet.Send();
            }
            return true;
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<SquirrelCoatofArms>());
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            //account for possibly clicking on any part of the multi-tile, negate it to have coords of top left corner
            i -= tile.TileFrameX / 18;
            j -= tile.TileFrameY / 18;
            //add offset to get middle bottom tile
            i += 1;
            j += 1;

            WorldGen.PlaceTile(i, j, ModContent.TileType<CoatOfArmsHolderEmptyTile>(), true);
        }
    }

    public class CoatOfArmsHolderEmpty : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.CoatOfArmsHolderEmpty.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CoatOfArmsHolderEmptyTile>());
        }
    }

    public class CoatOfArmsHolderEmptyTile : ModTile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.CoatOfArmsHolderEmptyTile.KEY;

        public override string HighlightTexture => FargoTexture.Content.SquirrelWorkshop.Tiles.CoatOfArmsHolderTile_Highlight.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Origin = new(1, 1);

            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;

            RegisterItemDrop(ModContent.ItemType<CoatOfArmsHolderEmpty>());

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(191, 142, 111), name);
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            if (Main.LocalPlayer.HeldItem.type == ModContent.ItemType<SquirrelCoatofArms>())
                return true;
            return false;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (Main.LocalPlayer.HeldItem.type == ModContent.ItemType<SquirrelCoatofArms>())
            {
                player.noThrow = 2;
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = ModContent.ItemType<SquirrelCoatofArms>();
            }
        }

        public override bool RightClick(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int topY = j - tile.TileFrameY / 18 % 2;
            int topX = i - tile.TileFrameX / 18 % 4;

            if (Main.LocalPlayer.HeldItem.type == ModContent.ItemType<SquirrelCoatofArms>())
            {
                for (int x = topX; x < topX + 4; x++)
                {
                    for (int y = topY; y < topY + 2; y++)
                    {
                        Main.tile[x, y].TileType = (ushort)ModContent.TileType<CoatOfArmsHolderTile>();
                    }
                }

                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    NetMessage.SendTileSquare(-1, topX + 1, topY + 1, 4, TileChangeType.None);
                }
                Main.LocalPlayer.HeldItem.stack--;
                if (Main.mouseItem != null && !Main.mouseItem.IsAir && Main.mouseItem.type == ModContent.ItemType<SquirrelCoatofArms>())
                    Main.mouseItem.stack--;
            }
            return true;
        }
    }
}
