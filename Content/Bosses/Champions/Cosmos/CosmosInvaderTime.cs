using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Terraria;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosInvaderTime : CosmosInvader
    {
        public override string Texture => "Terraria/Images/Projectile_539";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0f;

            if (WorldSavingSystem.MasochistModeReal)
                Projectile.FargoSouls().GrazeCheck = Projectile => false;
        }

        bool hurts;

        public override bool? CanDamage() => hurts;

        public override bool PreAI()
        {
            Projectile.scale = MathHelper.Lerp(Projectile.scale, 1f, 0.05f);
            return base.PreAI();
        }

        public override void AI()
        {
            const int startup = 60;
            float multiplier = WorldSavingSystem.MasochistModeReal ? 1.15f : 1f;
            if (Projectile.localAI[0]++ == 0)
                Projectile.timeLeft = (int)(Projectile.timeLeft / multiplier);

            if (Projectile.localAI[0] == 10)
                Projectile.velocity = Vector2.Zero;

            if (Projectile.localAI[0] > 10 && Projectile.localAI[0] - 10 < startup)
                Projectile.velocity += multiplier * Projectile.ai[1].ToRotationVector2() * Projectile.ai[2] / startup;

            hurts = Projectile.localAI[0] > 10;

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
        }
    }
}