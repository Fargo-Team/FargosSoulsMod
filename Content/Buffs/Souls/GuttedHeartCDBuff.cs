using FargowiltasSouls.Assets.Textures;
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
                Vector2 pos = player.Center;
                Point tilePos = FargoSoulsUtil.FindGround(pos.ToTileCoordinates());
                tilePos.Y += 1;
                if (WorldGen.SolidTile(tilePos) || WorldGen.SolidTile(new Point(tilePos.X, tilePos.Y - 1)))
                {
                    pos = tilePos.ToWorldCoordinates();
                    if (pos.Distance(player.Center) < 16 * 8)
                    {
                        Dust.QuickDust(tilePos.ToWorldCoordinates(), Color.Red);
                        player.buffTime[buffIndex] -= 1;
                    }
                }
            }
        }
    }
}