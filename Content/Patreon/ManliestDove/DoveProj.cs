using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.ManliestDove
{
    public class DoveProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            Main.projPet[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Parrot);
            AIType = ProjectileID.Parrot;
            Projectile.height = 22;
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            player.parrot = false; // Relic from AIType
            return true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();
            if (player.dead)
            {
                modPlayer.DovePet = false;
            }
            if (modPlayer.DovePet)
            {
                Projectile.timeLeft = 2;
            }
        }
    }
}