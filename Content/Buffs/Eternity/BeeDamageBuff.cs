using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using Mono.Cecil;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class BeeDamageBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", "SwarmingBuff");
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Swarming = true;

            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;

            player.lifeRegen -= 34;

            if (Main.rand.NextBool(3))
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center + Main.rand.NextVector2Circular(player.width / 2, player.height / 2) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 18);
        }
    }
}