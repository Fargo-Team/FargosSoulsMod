using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class MarkedforDeathBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", Name);
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().DeathMarked = true;

            if (player.whoAmI == Main.myPlayer && !player.FargoSouls().DeathMarkedSkullPresent)
            {
                Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Top - 50f * Vector2.UnitY, Vector2.Zero, ModContent.ProjectileType<DeathSkull>(), 0, 0f, player.whoAmI);
                player.FargoSouls().DeathMarkedSkullPresent = true;
            }
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().DeathMarked = true;
            if (!npc.FargoSouls().DeathMarkedSkullPresent)
            {
                Projectile.NewProjectile(npc.GetSource_Buff(buffIndex), npc.Top - 50f * Vector2.UnitY, Vector2.Zero, ModContent.ProjectileType<DeathSkull>(), 0, 0f, -1, npc.whoAmI);
                npc.FargoSouls().DeathMarkedSkullPresent = true;
            }
        }
    }
}
