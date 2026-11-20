using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class RemoteProbe : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_139";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.timeLeft *= 5;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        bool followMouse;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.active && !player.dead && player.FargoSouls().Probes)
                Projectile.timeLeft = 2;

            Projectile.ai[0] -= (float)Math.PI / 60f;
            Projectile.Center = player.MountedCenter + new Vector2(-60, 0).RotatedBy(Projectile.ai[0]);
            Projectile.gfxOffY = player.gfxOffY;

            float rng = Main.rand.Next(50, 71);
            if (++Projectile.localAI[1] > rng)
            {
                Projectile.localAI[1] = player.FargoSouls().DubiousCircuitry ? -15f : 0f;
                followMouse = true;

                int n = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1000f, true);
                if (n != -1 && n != Main.maxNPCs)
                {
                    followMouse = false;

                    Projectile.rotation = Projectile.SafeDirectionTo(Main.npc[n].Center).ToRotation();
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(12f, 0f).RotatedBy(Projectile.rotation),
                        ModContent.ProjectileType<ProbeLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Projectile.rotation += MathHelper.Pi;
                    Projectile.ai[1] = Main.npc[n].Center.X;
                    Projectile.ai[2] = Main.npc[n].Center.Y;
                }
                Projectile.netUpdate = true;
            }
            if (followMouse)
            {
                if (Projectile.owner == Main.myPlayer)
                    Projectile.rotation = (Main.MouseWorld - Projectile.Center).ToRotation() + (float)Math.PI;
            }
            else Projectile.rotation = Projectile.AngleTo(new(Projectile.ai[1], Projectile.ai[2])) + MathHelper.Pi;

            Projectile.spriteDirection = Projectile.direction = Projectile.HorizontalDirectionTo(Projectile.Center + Projectile.rotation.ToRotationVector2()).NonZeroSign();
        }

        public override bool? CanHitNPC(NPC target) => false;
        public override bool? CanCutTiles() => false;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Projectile.type].Value;
            //imagine that the glowmask is here and its not automatically resprited i hate you texturebuffer
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), null, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size() / 2, Projectile.scale, dir);
            return false;
        }
    }
}