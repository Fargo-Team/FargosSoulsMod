using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class FusedBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", Name);
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Fused = true;

            if (FargoSoulsUtil.HostCheck && player.ownedProjectileCounts[ModContent.ProjectileType<FusedBomb>()] < 1 && !player.FargoSouls().FusedSpawnedBomb)
            {
                Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center - 200f * Vector2.UnitY, Vector2.Zero, ModContent.ProjectileType<FusedBomb>(), 0, 0f, Main.myPlayer, player.whoAmI, -1);
                player.FargoSouls().FusedSpawnedBomb = true;
            }
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().Fused = true;
        }

        public override bool ReApply(NPC npc, int time, int buffIndex)
        {
            return true;
        }
    }
}