using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class HiveDamageBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", "SwarmingBuff");
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            Player player = Main.LocalPlayer;
            npc.FargoSouls().HiveDamage = true;

            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;

            if (player.strongBees == true && Main.rand.NextBool(3))
                npc.lifeRegen -= 72;
            else
                npc.lifeRegen -= 52;

            if (Main.rand.NextBool(3))
                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + Main.rand.NextVector2Circular(npc.width / 2, npc.height / 2) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 18);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Swarming = true;

            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;

            if (player.strongBees == true && Main.rand.NextBool(3))
                player.lifeRegen -= 72;
            else
                player.lifeRegen -= 52;

            if (Main.rand.NextBool(3))
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center + Main.rand.NextVector2Circular(player.width / 2, player.height / 2) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 18);

        }
    }
}