using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MechanicalBosses;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class MechElectricOrbFriendly : MechElectricOrb
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/MechanicalBosses", "MechElectricOrb");

        bool hasIframes = true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 75;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.rotation + (Math.Abs(Projectile.velocity.X) + Math.Abs(Projectile.velocity.Y)) * 0.01f * Projectile.direction;
            Projectile.soundDelay = 0;
            if (Projectile.velocity.Length() < 22) //fix stars not being aligned properly by making sure their total velocity is the same???
            {
                Projectile.velocity.Normalize();
                Projectile.velocity *= 22;
            }
            Projectile.velocity *= 1.02f;
        }

        public override bool PreKill(int timeleft)
        {
            return base.PreKill(timeleft);
        }
    }
}
