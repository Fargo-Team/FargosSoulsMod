using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class HostileHealingHeart : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;//FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Cavern", "FakeHeart");

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.CanDistortWater[Type] = false;
        }

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.timeLeft = 600;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.extraUpdates = 2;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            int dusttype = DustID.VampireHeal;
            Color color = Color.Red;

            if (--Projectile.ai[1] < 0)
            {
                NPC n = FargoSoulsUtil.NPCExists(Projectile.ai[0]);
                if (n.Alive() && !n.friendly)
                {
                    for (int i = 0; i < 3; i++) //make up for real spectre bolt having 3 extraUpdates
                    {
                        Vector2 change = Projectile.SafeDirectionTo(n.Center) * 2f;
                        Projectile.velocity = (Projectile.velocity * 29f + change) / 30f;
                    }

                    if (Projectile.Distance(n.Center) < 16) //die and feed it
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            int heal = (int)MathHelper.Max(Projectile.damage, 1);
                            n.life += heal;
                            n.HealEffect(heal);
                            if (n.life > n.lifeMax)
                                n.life = n.lifeMax;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact with { MaxInstances = 5 }, Projectile.Center);

                            for (int i = 0; i < 3; i++)
                            {
                                Particle p = new HeartParticle(n.Center + n.velocity, Main.rand.NextVector2Circular(10, 10), color, 2f, 30, true, color);
                                p.Rotation += MathHelper.PiOver2;
                                p.Spawn();
                            }

                            Projectile.Kill();
                        }
                    }
                }
                else
                {
                    Projectile.Kill();
                }
            }

            for (int i = 0; i < 3; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dusttype, Alpha: 100, Scale: 1.1f);
                d.noGravity = true;
                d.velocity *= 0f;
                d.position -= Projectile.velocity / 3 * i;
            }

            for (int i = 0; i < 3; i++) //make up for real spectre bolt having 3 extraUpdates
            {
                Projectile.position += Projectile.velocity;
            }

            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, lightColor.G, lightColor.B, lightColor.A) * Projectile.Opacity;
        }
    }
}