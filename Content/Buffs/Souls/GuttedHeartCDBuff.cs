
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class GuttedHeartCDBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.GuttedHeartCDBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.whoAmI != Main.myPlayer)
                return;

            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.noDodge)
                return;

            if (!modPlayer.SoulofTheMaster)
            {
                var worldPos = player.Center;
                var tilePos = worldPos.ToTileCoordinates();

                if (tilePos.X > 0 && tilePos.Y > 0 && tilePos.X < Main.maxTilesX - 1 && tilePos.Y < Main.maxTilesY - 1)
                {
                    var cornerTiles = (Span<Tile>)stackalloc Tile[4];
                    cornerTiles[0] = Main.tile[tilePos.X - 2, tilePos.Y - 2];
                    cornerTiles[1] = Main.tile[tilePos.X + 2, tilePos.Y - 2];
                    cornerTiles[2] = Main.tile[tilePos.X - 2, tilePos.Y + 2];
                    cornerTiles[3] = Main.tile[tilePos.X + 2, tilePos.Y + 2];
                    for (int i = 0; i < cornerTiles.Length; i++)
                    {
                        if (WorldGen.SolidTile(cornerTiles[i]))
                        {
                            player.buffTime[buffIndex] -= 1;
                        }
                    }
                }
            }
        }
    }
}