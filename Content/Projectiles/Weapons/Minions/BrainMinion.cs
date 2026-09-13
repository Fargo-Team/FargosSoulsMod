using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class BrainMinion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 74;
            Projectile.height = 70;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead) modPlayer.BrainMinion = false;
            if (modPlayer.BrainMinion) Projectile.timeLeft = 2;

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }

            Projectile.localAI[0] += 0.02f; //drawpos hovering

            Projectile.localAI[1] += 0.05f * Projectile.direction;
            if (Projectile.localAI[1] >= MathHelper.Pi)
                Projectile.localAI[1] = -MathHelper.Pi;
            Projectile.Opacity = (Main.mouseTextColor / 127.5f) - 1f;

            Vector2 idlePos = player.MountedCenter - new Vector2(0, 90f);
            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, idlePos, Projectile.velocity, 0.5f, 0.5f);
            if (Projectile.Distance(idlePos) < 2f || Projectile.Distance(idlePos) > 2000f)
            {
                Projectile.Center = idlePos;
                Projectile.position -= Projectile.velocity;
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            //want creepers and other minions to draw above this
            behindProjectiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center + Vector2.UnitY * ((float)Math.Sin(Projectile.localAI[0]) * 30));
            return false;
        }
    }
}