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
    public class MeltingSnow : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.timeLeft = 240;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }

        public override void AI()
        {
            /*Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(1, 1), DustID.SnowBlock, Scale: Projectile.scale);
            d.velocity *= 0.1f;
            d.noGravity = true;
            if (Projectile.scale < 1)
                d.alpha = 100;*/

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

            if (Projectile.numHits > 0)
            {
                Projectile.velocity.Y += 0.2f;
                Projectile.velocity.X *= 0.97f;
            }
            else
            {
                if (Projectile.ai[0] > 20 && Projectile.velocity.Y < 16)
                    Projectile.velocity.Y += 0.2f;

                if (Projectile.velocity.Y > 16)
                    Projectile.velocity.Y = 16;
            }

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

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.numHits < 1)
            {
                Projectile.velocity *= 0.5f;

                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Snow, Main.rand.NextVector2CircularEdge(1, 1) + (Projectile.velocity / 10), 0, Scale: Projectile.scale);
                    d.noGravity = true;
                }

                Projectile.scale /= 2;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.X != Projectile.velocity.X || oldVelocity.Y < 0) //if hitting wall from side or bottom
            {
                Projectile.velocity.X = -oldVelocity.X / 3;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y / 2;
                else
                {
                    if (-oldVelocity.Y > 0)
                        Projectile.velocity.Y = -oldVelocity.Y / 2;
                    else Projectile.velocity.Y = 1;
                }
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] != 1)
            {
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<MeltedSnowPile>(), 0, 0, Main.myPlayer);

                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/SnowballSplat") with { Variants = [1, 2, 3], Pitch = 0.5f }, Projectile.Center);

                for (int i = 0; i < 3; i++)                         //paticle lmao
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GolfPaticle, Main.rand.NextVector2CircularEdge(1, 1) - (Vector2.UnitY * Main.rand.NextFloat(1, 3)), 0, Scale: 1);
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else d.scale *= 0.6f;
                }
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = (Projectile.numHits <= 0 || Projectile.ai[0] > 20) ? false : fallThrough;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center + (4 * Vector2.UnitX).RotatedBy(Projectile.rotation));
            return false;
        }
    }

    public class MeltedSnowPile : TrojanSnowPile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanSnowPile";

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.scale *= Main.rand.NextFloat(0.9f, 1.1f);
        }

        public override void AI()
        {
            base.AI();

            if (Main.player[Projectile.owner] != null)
            {
                if (Main.player[Projectile.owner].ZoneSnow) //melt slower
                {
                    if (Projectile.ai[0] < 50) Projectile.ai[0] -= 0.25f;
                    else Projectile.ai[1] -= 0.25f;
                }

                if (Main.player[Projectile.owner].ZoneUnderworldHeight) //melt way faster
                {
                    if (Projectile.ai[0] < 50) Projectile.ai[0] += 2f;
                    else Projectile.ai[1] += 2f;
                }
            }

            if (Projectile.ai[0] < 50) //melt slower in general
                Projectile.ai[0] -= 0.5f;

            //push eachother out
            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI))
            {
                if (p.Center.Distance(Projectile.Center) < 10)
                {
                    if (Projectile.position.X < p.position.X)
                        Projectile.velocity.X -= 1f;
                    else Projectile.velocity.X += 1f;
                }
            }
            Projectile.velocity.X *= 0.5f;

            foreach (NPC n in Main.npc.Where(n => n.active && n.Hostile() && (!n.boss || (n.type != NPCID.EaterofWorldsHead && n.type != NPCID.EaterofWorldsBody && n.type != NPCID.EaterofWorldsTail))))
            {
                if (FargoSoulsUtil.Distance(Projectile.Hitbox, n.Hitbox, false) == 0 && n.FargoSouls().SnowChilledTimer < 59)
                {
                    n.FargoSouls().SnowChilled = true;
                    n.FargoSouls().SnowChilledTimer = 60;
                }
            }

            if (Main.rand.NextBool(8))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Snow, Alpha: 100, Scale: Projectile.scale / 3);
                d.noGravity = true;
                d.velocity = new(Main.rand.NextFloat(-0.1f, 0.1f), -Main.rand.NextFloat(0.2f, 1f));
                d.fadeIn = Projectile.scale / 1.5f;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
    }
}
