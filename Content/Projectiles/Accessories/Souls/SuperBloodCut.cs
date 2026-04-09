using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class SuperBloodCut : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.timeLeft = 60;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity = Vector2.Zero;
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastDeath with { Pitch = 0.5f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = -0.5f }, Projectile.Center);
            }

            if (FargoSoulsUtil.HostCheck)
            {
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - (Vector2.UnitX.RotatedBy(Projectile.rotation) * 10), Vector2.Zero, ProjectileID.ZoologistStrikeRed, 0, 0);
                if (p.IsWithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[p].rotation = Projectile.rotation;
                    Main.projectile[p].scale *= 1.5f;
                    Main.projectile[p].timeLeft = 10;
                }
            }

            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadewood_Tree);
                Main.dust[d].scale = 1.5f;
                Main.dust[d].velocity = Main.rand.NextFloat(1f, 5f) * Vector2.UnitX.RotatedBy(Projectile.rotation).RotatedByRandom(MathHelper.PiOver2);
                Main.dust[d].velocity.Y -= 1f;
            }
        }

        public override void AI()
        {
            bool wiz = Projectile.ai[1] == 1;
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            if (npc == null || !npc.active)
                Projectile.Kill();

            Projectile.Center = npc.Center - Projectile.velocity * 2f;
            Projectile.gfxOffY = npc.gfxOffY;

            for (int i = 0; i < 2; i++)
            {
                int type = i == 1 ? wiz ? DustID.Ichor : DustID.Blood : ModContent.DustType<ShadewoodDust>();
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, type);
                Main.dust[d].scale = type == DustID.Ichor ? 1.5f : 2f;
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = Main.rand.NextFloat(10f, 18f) * Vector2.UnitX.RotatedBy(Projectile.rotation).RotatedByRandom(MathHelper.Pi / 12);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.5f }, Projectile.Center);
            if (FargoSoulsUtil.HostCheck)
            {
                int max = Projectile.ai[1] == 1 ? 9 : 4;
                for (int i = 0; i < max; i++)
                {
                    int type = (Projectile.ai[1] == 1 && i % 2 == 0) ? ProjectileID.GoldenShowerFriendly : ProjectileID.BloodArrow;
                    Vector2 vel = Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2 * -0.15f + MathHelper.PiOver2 * 0.6f * (i - max / 2) / max);
                    vel.Y -= 0.2f;
                    vel *= Main.rand.NextFloat(5, 8);
                    Vector2 center = Main.npc[(int)Projectile.ai[0]].Alive() ? Main.rand.NextVector2FromRectangle(Main.npc[(int)Projectile.ai[0]].Hitbox) : Projectile.Center;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), center, vel, type, Projectile.damage, 0f, Main.myPlayer);
                    if (p.IsWithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].penetrate = 4;
                        Main.projectile[p].usesIDStaticNPCImmunity = true;
                        Main.projectile[p].idStaticNPCHitCooldown = 120;
                        Main.projectile[p].extraUpdates = 2;
                        Main.projectile[p].DamageType = DamageClass.Melee;
                        Main.projectile[p].light = 0.1f;
                    }
                }
            }
        }

        public override bool? CanHitNPC(NPC target) => false;
    }
}