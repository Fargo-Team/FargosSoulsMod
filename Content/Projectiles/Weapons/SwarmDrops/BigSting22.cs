using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class BigSting22 : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/NPCs/EternityModeNPCs/BossMinions/RoyalSubject";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 66;
            Projectile.height = 66;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.spriteDirection = -Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.spriteDirection > 0)
                Projectile.rotation += MathHelper.Pi;

            if (++Projectile.frameCounter > 3)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= 3)
                Projectile.frame = 0;

            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0]);
            if (npc != null && npc.CanBeChasedBy())
            {
                if (Projectile.Distance(npc.Center) < Math.Max(npc.width, npc.height) / 2)
                {
                    Projectile.ai[0] = -1;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.velocity = Projectile.velocity.Length() * Projectile.SafeDirectionTo(npc.Center);
                }

                Projectile.ai[1] = 1;
            }
            else if (Projectile.ai[1] == 0 && ++Projectile.localAI[0] == 22)
            {
                Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1220);
                Projectile.ai[1] = 1;
                Projectile.netUpdate = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath16 with { Pitch = -0.6f }, Projectile.Center);
            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bee, 2 * Projectile.spriteDirection, -2f);
                if (Main.rand.NextBool())
                {
                    d.noGravity = true;
                    d.scale = 1.5f;
                }
                else d.scale = 0.8f;
            }
        }
    }
}
