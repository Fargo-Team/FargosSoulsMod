using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class BeeDamageBuff : ModBuff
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

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Swarming = true;

            ++looptimer;
            if (looptimer >= 90 && !hasPlayedLoop)
            {
                hasPlayedLoop = true;
                SoundEngine.PlaySound(FargosSoundRegistry.BeeBuzz with { Volume = 1f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, player.Center, delegate (ActiveSound s)
                {
                    s.Position = player.Center;
                    s.Volume = 0.6f;
                    if (Main.gameMenu || !player.active || !player.HasBuff(ModContent.BuffType<BeeDamageBuff>()))
                    {
                        hasPlayedLoop = false;
                        return false;
                    }

                    return true;
                });

            }

            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;

            player.lifeRegen -= 52;

            if (Main.rand.NextBool(3))
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center + Main.rand.NextVector2Circular(player.width / 2, player.height / 2) * 0.9f, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<BeeVisual>(), 0, 0, Main.myPlayer, 18);
        }
    }
}