using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class HiveDamageBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", "SwarmingBuff");
        public int looptimer;
        public bool hasPlayedLoop;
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

            ++looptimer;
            if (looptimer >= 90 && !hasPlayedLoop)
            {
                hasPlayedLoop = true;
                SoundEngine.PlaySound(FargosSoundRegistry.BeeBuzz with { Volume = 1f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, npc.Center, delegate (ActiveSound s)
                {
                    s.Position = npc.Center;
                    s.Volume = 0.6f;
                    if (Main.gameMenu || !npc.active || !npc.HasBuff(ModContent.BuffType<HiveDamageBuff>()))
                    {
                        hasPlayedLoop = false;
                        return false;
                    }

                    return true;
                });

            }

            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;

            if (player.strongBees == true && Main.rand.NextBool(3))
                npc.lifeRegen -= 72;
            else
                npc.lifeRegen -= 52;

            if (Main.rand.NextBool(3))
                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + Main.rand.NextVector2Circular(npc.width / 2, npc.height / 2) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 18);
        }
    }
}