using System.Linq;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class BorealSnowball : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", "MeltingSnow");

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.timeLeft = 240;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            Projectile.ai[0]++;

            if (Projectile.ai[0] % 2 == 0)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Snow, Scale: 0.8f * Projectile.scale);
                d.noGravity = true;
                d.velocity *= 0.1f;
                d.velocity -= Projectile.velocity / 10;
            }

            if (Projectile.ai[0] > 20 && Projectile.velocity.Y < 16)
                Projectile.velocity.Y += 0.2f;

            if (Projectile.velocity.Y > 16)
                Projectile.velocity.Y = 16;

            if (Projectile.lavaWet)
            {
                Projectile.ai[1] = 1;
                Projectile.Kill();
            }

            if (Projectile.wet)
                Projectile.timeLeft--;

            if (Projectile.timeLeft <= 2)
                Projectile.ai[1] = 1;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] != 1)
            {

                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/SnowballSplat") with { Variants = [1, 2, 3], Pitch = 0.5f, Volume = 0.5f }, Projectile.Center);

                for (int i = 0; i < 3; i++)                         //paticle lmao
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GolfPaticle, Main.rand.NextVector2CircularEdge(1, 1) - (Vector2.UnitY * Main.rand.NextFloat(1, 3)), 0, Scale: 1);
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else d.scale *= 0.6f;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center + (4 * Vector2.UnitX).RotatedBy(Projectile.rotation));
            return false;
        }
    }
}
