using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class GuttedHeartCDBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Souls", Name);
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
                Vector2 pos = player.Center + Main.rand.NextVector2Circular(16 * 18, 16 * 18);
                Point tilePos = FargoSoulsUtil.FindGround(pos.ToTileCoordinates());
                if (WorldGen.SolidTile(tilePos) || WorldGen.SolidTile(new Point(tilePos.X, tilePos.Y - 1)))
                {
                    pos = tilePos.ToWorldCoordinates();
                    if (pos.Distance(player.Center) < 16 * 30)
                    {
                        player.buffTime[buffIndex] -= 1;
                    }
                }
            }
        }
    }
}