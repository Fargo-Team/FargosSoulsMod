using FargowiltasSouls.Assets.Sounds;

using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class BigBounshroomTile : ModTile
    {
        private const int FrameXSize = 54;
        private const int FrameYSize = 54;
        private static int turningOnAnimationType;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.BigBounshroomTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NegatesFallDamage[Type] = true;
            TileID.Sets.MushroomBiome[Type] = 1;

            DustType = ModContent.DustType<BounshroomDust>();
            RegisterItemDrop(ModContent.ItemType<BigBounshroom>());
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(102, 52, 209), name);

            //shared placement
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;

            // style
            TileObjectData.newTile.StyleMultiplier = 1;
            TileObjectData.newTile.RandomStyleRange = 3;
            TileObjectData.newTile.StyleWrapLimit = 3;
            TileObjectData.newTile.StyleLineSkip = 4;

            //bottom
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 2);
            TileObjectData.newAlternate.DrawYOffset = 2;
            TileObjectData.newAlternate.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addAlternate(0);

            //top
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 0);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidBottom, TileObjectData.newTile.Width, 0);
            TileObjectData.addAlternate(3);

            //top platform
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(1, 0);
            TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.SolidBottom | AnchorType.Platform | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.DrawYOffset = -10;
            TileObjectData.addAlternate(3);

            //left
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 1);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.AnchorLeft = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.addAlternate(6);

            //right
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(2, 1);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.newAlternate.AnchorRight = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, TileObjectData.newTile.Height, 0);
            TileObjectData.addAlternate(9);

            TileObjectData.addTile(Type);

            AnimationFrameHeight = 54;
            turningOnAnimationType = Animation.RegisterTemporaryAnimation(frameRate: 8, frames: [1, 2, 3, 0]);
        }

        private static int TileModuloY(int inputx = 0, int inputy = 0)
        {
            int i = inputx;
            int j = inputy;
            Tile tile = Main.tile[i, j];
            var FrameY = tile.TileFrameY;
            var ModuloY = FrameY % FrameYSize; // we are doing the remainder, this represents the 3 tiles that make up the upsidedown frame
            var TModuloY = ModuloY / 18; //18 is the tile size, so now we can pick out the individual tiles (the tile index, 0,1,2)
            return (inputy - TModuloY);
        }

        private static int TileModuloX(int inputx = 0, int inputy = 0)
        {
            int i = inputx;
            int j = inputy;
            Tile tile = Main.tile[i, j];
            var FrameX = tile.TileFrameX;
            var ModuloX = FrameX % FrameXSize;
            var TModuloX = ModuloX / 18;
            return (inputx - TModuloX);
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Tile tile = Main.tile[i, j];
            var FrameY = tile.TileFrameY;
            var DividedY = FrameY / FrameYSize;

            if (!WorldGen.SolidTileAllowBottomSlope(i, TileModuloY(i, j) + 3) && DividedY == 0
                || !WorldGen.SolidTileAllowTopSlope(i, TileModuloY(i, j) - 1) && DividedY == 4
                || !WorldGen.SolidTileAllowLeftSlope(TileModuloX(i, j) - 1, j) && DividedY == 8
                || !WorldGen.SolidTileAllowRightSlope(TileModuloX(i, j) + 3, j) && DividedY == 12)
            {
                WorldGen.KillTile(i, j);
            }

            return true;
        }
        public override bool CanPlace(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            if (WorldGen.SolidTileAllowLeftSlope(i - 1, j)
                || WorldGen.SolidTileAllowRightSlope(i + 1, j)
                || WorldGen.SolidTileAllowTopSlope(i, j - 1)
                || WorldGen.SolidTileAllowBottomSlope(i, j + 1))
            {
                return true;
            }

            if (WorldGen.IsBelowANonHammeredPlatform(i, j)
                || WorldGen.IsBelowANonHammeredPlatform(i, j + 2))
            {
                return true;
            }

            if (WorldGen.TileType(i - 1, j) == TileID.PlanterBox
                || WorldGen.TileType(i + 1, j) == TileID.PlanterBox
                || WorldGen.TileType(i, j - 1) == TileID.PlanterBox
                || WorldGen.TileType(i, j + 1) == TileID.PlanterBox)
            {
                return true;
            }
            return false;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 2 : 3;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];

            r = 0.467f * 0.75f;
            g = 0.255f * 0.75f;
            b = 0.784f * 0.75f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            short tileFrameX = tile.TileFrameX;
            short tileFrameY = tile.TileFrameY;
            var DividedY = tileFrameY / FrameYSize;// divide frameY by 54
            // each tile is 54, we know which orientation is which depending on if when you divide it, 
            // it lands on 0, 1, or 2, or 3, which is our 4 orientations. this is because it divides it and truncates it
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

            if (!TileDrawing.IsVisible(tile))
            {
                return false;
            }
            var offsetY = 0;
            int frameYOffset = (Main.tileFrame[Type]) * AnimationFrameHeight;
            if (Animation.GetTemporaryFrame(TileModuloX(i, j), TileModuloY(i, j), out int frameData))
            {
                frameYOffset = frameData * AnimationFrameHeight;
            }

            switch (DividedY)
            {
                case 0: //bottom
                    if (WorldGen.SolidTile(TileModuloX(i, j), TileModuloY(i, j) + 3))
                    {
                        offsetY += 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);

                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

                    break;
                case 4:// top
                    if (WorldGen.IsBelowANonHammeredPlatform(TileModuloX(i, j), TileModuloY(i, j)))
                    {
                        offsetY -= 10;
                    }
                    else if (WorldGen.SolidTile(i, TileModuloY(i, j) - 1))
                    {
                        offsetY -= 2;
                    }
                    Tile Tileplanter = Main.tile[TileModuloX(i, j), TileModuloY(i, j) - 1];
                    if (Tileplanter.TileType == TileID.PlanterBox)
                    {
                        offsetY -= 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);

                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y + offsetY) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

                    break;
                case 8: //left
                    if (WorldGen.SolidTile(TileModuloX(i, j) - 1, TileModuloY(i, j)))
                    {
                        offsetY -= 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);

                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

                    break;
                case 12: // right
                    if (WorldGen.SolidTile(TileModuloX(i, j) + 3, TileModuloY(i, j)))
                    {
                        offsetY += 2;
                    }
                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture).Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Lighting.GetColor(i, j), 0f, default, 1f, SpriteEffects.None, 0f);

                    spriteBatch.Draw(
                        ModContent.Request<Texture2D>(Texture + "_Glow").Value,
                        new Vector2(i * 16 - (int)Main.screenPosition.X + offsetY, j * 16 - (int)Main.screenPosition.Y) + zero,
                        new Rectangle(tileFrameX, tileFrameY + frameYOffset, 16, 16),
                        Color.White * 0.25f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);

                    break;
            }
            return false;
        }
        public static int GetCD(Entity entity)
        {
            if (entity is Projectile p && Main.projPet[p.type])
                return p.FargoSouls().MushroomBounceCD;
            else if (entity is NPC npc)
                return npc.FargoSouls().MushroomBounceCD;
            else if (entity is Player player)
                return player.FargoSouls().MushroomBounceCD;

            return 0;
        }
        public static void SetCD(Entity entity, int cd)
        {
            if (entity is Projectile p && Main.projPet[p.type])
                p.FargoSouls().MushroomBounceCD = cd;
            else if (entity is NPC npc)
                npc.FargoSouls().MushroomBounceCD = cd;
            else if (entity is Player player)
                player.FargoSouls().MushroomBounceCD = cd;
        }
        public static int GetCap(Entity entity)
        {
            if (entity is Projectile p && !Main.projPet[p.type])
                return p.FargoSouls().MushroomBounceCap;
            return 0;
        }
        public static void IncrementCap(Entity entity, int increment)
        {
            if (entity is Projectile p && !Main.projPet[p.type])
                p.FargoSouls().MushroomBounceCap += increment;
        }

        public override bool SwitchTiles(int i, int j, Entity entity, Vector2 position, int width, int height, Vector2 oldPosition, int objType)
        {
            if (GetCD(entity) > 0 || (GetCap(entity)) >= 10 || (entity is Projectile falling && SoulsProjectileSets.FallingTileProjectile[falling.type])) // I'm falling
                return base.SwitchTiles(i, j, entity, position, width, height, oldPosition, objType);

            Tile tile = Main.tile[i, j];
            if (tile.IsActuated)
            {
                return false;
            }
            var tileCoordinates = new Rectangle(i * 16, j * 16, 16, 16);
            var oldPlayerHitbox = new Rectangle((int)oldPosition.X, (int)oldPosition.Y, width, height);
            var playerHitbox = new Rectangle((int)position.X, (int)position.Y, width, height);
            var nextHitbox = new Rectangle((int)(position.X + entity.velocity.X), (int)(position.Y + entity.velocity.Y), width, height);
            if (!tileCoordinates.Intersects(playerHitbox) && tileCoordinates.Intersects(nextHitbox))
            {
                bool left = oldPlayerHitbox.Right < tileCoordinates.Left;
                bool right = oldPlayerHitbox.Left > tileCoordinates.Right;
                bool above = oldPlayerHitbox.Bottom < tileCoordinates.Top;
                bool below = oldPlayerHitbox.Top > tileCoordinates.Bottom;
                bool allowed = (tile.TileFrameY / FrameYSize) switch // 0 1 2 3 floor roof left right
                {
                    0 => above,
                    4 => below,
                    8 => right,
                    12 => left,
                    _ => false // never happens
                };
                if (!allowed)
                    return false;

                bool side = left || right;
                bool top = above || below;
                float mult = 1.2f;
                if (entity is NPC npc)
                    mult *= npc.knockBackResist;
                if (mult <= 0)
                    return false;
                if (side && !top)
                {
                    if (entity is Projectile p)
                        p.GetGlobalProjectile<FargoSoulsGlobalProjectile>().BounceVelocityMult.X = -mult;

                    else
                        entity.velocity.X *= -mult;
                    SoundEngine.PlaySound(FargosSoundRegistry.BigBounshroom, entity.position);
                    Animation.NewTemporaryAnimation(turningOnAnimationType, Type, TileModuloX(i, j), TileModuloY(i, j));
                    SetCD(entity, 10);
                    IncrementCap(entity, 1);


                    if (oldPlayerHitbox.Right < tileCoordinates.Left)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position + Vector2.UnitX * entity.width, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (oldPlayerHitbox.Left > tileCoordinates.Right)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        if (entity is Projectile p2)
                            p2.netUpdate = true;
                        if (entity is NPC npc2)
                            npc2.netUpdate = true;
                        NetMessage.SendData(MessageID.PlayerControls, number: entity.whoAmI);
                    }
                    return true;
                }
                if (top && !side)
                {
                    if (entity is Player player)
                    {
                        if (oldPlayerHitbox.Bottom < tileCoordinates.Top && player.controlJump) // above 
                        {
                            if (player.controlJump)
                                mult = 1.2f;
                            player.RefreshExtraJumps();
                        }

                    }
                    if (entity is Projectile p)
                        p.GetGlobalProjectile<FargoSoulsGlobalProjectile>().BounceVelocityMult.Y = -mult;
                    else
                        entity.velocity.Y *= -mult;
                    SoundEngine.PlaySound(FargosSoundRegistry.BigBounshroom, entity.position);
                    Animation.NewTemporaryAnimation(turningOnAnimationType, Type, TileModuloX(i, j), TileModuloY(i, j));
                    SetCD(entity, 10);
                    IncrementCap(entity, 1);

                    if (oldPlayerHitbox.Bottom < tileCoordinates.Top)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position + Vector2.UnitY * entity.height, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (oldPlayerHitbox.Top > tileCoordinates.Bottom)
                    {
                        for (int t = 0; t < 4; t++)
                        {
                            Dust.NewDust(entity.position, 0, 0, ModContent.DustType<BounshroomDust>());
                        }
                    }
                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        if (entity is Projectile p2)
                            p2.netUpdate = true;
                        if (entity is NPC npc2)
                            npc2.netUpdate = true;
                        NetMessage.SendData(MessageID.PlayerControls, number: entity.whoAmI);
                    }
                    return true;
                }
            }
            return false;
        }
    }
}
