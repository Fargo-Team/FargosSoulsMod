using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths
{
    public class EternalMonolith : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Monoliths", Name);

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<EternalMonolithTile>());
            Item.accessory = true;
            Item.vanity = true;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 0, 20);
        }
        public override void UpdateEquip(Player player)
        {
            EternalMonolithPlayer p = Main.LocalPlayer.GetModPlayer<EternalMonolithPlayer>();
            if (player.whoAmI == Main.myPlayer)
            {
                p.eternalMonolith = 30;
                if (!SkyManager.Instance["FargowiltasSouls:MutantBoss"].IsActive())
                    SkyManager.Instance.Activate("FargowiltasSouls:MutantBoss");
            }
        }
        public override void UpdateVanity(Player player)
        {
            EternalMonolithPlayer p = Main.LocalPlayer.GetModPlayer<EternalMonolithPlayer>();
            if (player.whoAmI == Main.myPlayer)
            {
                p.eternalMonolith = 30;
                if (!SkyManager.Instance["FargowiltasSouls:MutantBoss"].IsActive())
                    SkyManager.Instance.Activate("FargowiltasSouls:MutantBoss");
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EternalEnergy>(5)
                .AddIngredient(ItemID.LunarBar, 15)
                .AddTile(TileID.LunarCraftingStation)
                .Register();

        }
    }

    public class EternalMonolithPlayer : ModPlayer
    {
        public int eternalMonolith;

        public override void PostUpdateMiscEffects()
        {
            if (eternalMonolith > 0)
                eternalMonolith--;
        }

    }

    public class EternalMonolithTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Monoliths", Name);
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileWaterDeath[Type] = false;

            TileID.Sets.HasOutlines[Type] = true;

            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.Origin = new(0, 3);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.SolidWithTop, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Microsoft.Xna.Framework.Color(34, 221, 151), name);
            RegisterItemDrop(ModContent.ItemType<EternalMonolith>());

            DustType = DustID.Iron;
            AnimationFrameHeight = 72;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            Tile tile = Main.tile[i, j];
            EternalMonolithPlayer p = Main.LocalPlayer.GetModPlayer<EternalMonolithPlayer>();
            if (tile.TileFrameY >= AnimationFrameHeight)
            {
                if (closer)
                {
                    p.eternalMonolith = 30;
                    if (!SkyManager.Instance["FargowiltasSouls:MutantBoss"].IsActive())
                        SkyManager.Instance.Activate("FargowiltasSouls:MutantBoss");
                }
            }

        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<EternalMonolith>();
        }

        public override bool RightClick(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int topX = i - ((tile.TileFrameX % 36) / 18);
            int topY = j - ((tile.TileFrameY % AnimationFrameHeight) / 18);

            short frameAdjustment = (short)(tile.TileFrameY >= AnimationFrameHeight ? -AnimationFrameHeight : AnimationFrameHeight);

            for (int x = topX; x < topX + 2; x++)
            {
                for (int y = topY; y < topY + 4; y++)
                {
                    Main.tile[x, y].TileFrameY += frameAdjustment;
                }
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendTileSquare(-1, topX, topY, 2, 4);
            }
            SoundEngine.PlaySound(SoundID.Mech, new Microsoft.Xna.Framework.Vector2(i * 16, j * 16));
            return true;
        }
        public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameY < AnimationFrameHeight)
                frameYOffset = 0;
            else
                frameYOffset = Main.tileFrame[type] * AnimationFrameHeight;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 8)
            {
                frameCounter = 0;
                if (++frame >= 6)
                    frame = 1;
            }
        }
        public override void HitWire(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int topX = i - ((tile.TileFrameX % 36) / 18);
            int topY = j - ((tile.TileFrameY % AnimationFrameHeight) / 18);

            short frameAdjustment = (short)(tile.TileFrameY >= AnimationFrameHeight ? -AnimationFrameHeight : AnimationFrameHeight);

            for (int x = topX; x < topX + 2; x++)
            {
                for (int y = topY; y < topY + 4; y++)
                {

                    Main.tile[x, y].TileFrameY += frameAdjustment;
                    Wiring.SkipWire(x, y);
                }
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendTileSquare(-1, topX, topY, 2, 4);
            }
            SoundEngine.PlaySound(SoundID.Mech, new Microsoft.Xna.Framework.Vector2(i * 16, j * 16));
        }

        public override void PostDraw(int i, int j, SpriteBatch sb)
        {
            Tile tile = Main.tile[i, j];
            int frameOffset = Main.tileFrame[Type] * AnimationFrameHeight;
            if (tile.TileFrameY < AnimationFrameHeight)
                frameOffset = 0;
            Rectangle rectangle = new(tile.TileFrameX, tile.TileFrameY + frameOffset, 16, 16);
            Vector2 zero = new Vector2(Main.offScreenRange, Main.offScreenRange);

            if (Main.drawToScreen)
            {
                zero = Vector2.Zero;
            }
            sb.Draw(ModContent.Request<Texture2D>(Texture + "_glow").Value, new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + zero, new Rectangle?(rectangle), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
}
