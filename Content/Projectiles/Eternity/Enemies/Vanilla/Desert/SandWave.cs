
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Desert;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Desert
{
    public class SandWave : CoffinSlamShockwave
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.CoffinSlamShockwave.KEY;
        public override void PostAI()
        {
            ScaleX = 1;
            Projectile.scale = 1;

            Projectile.light = 0;

            if (Projectile.timeLeft <= 20) //fade out smoothly
                Projectile.position.Y += 8;

            if (Math.Abs(Projectile.velocity.X) > 10) //arbitrarily lowered speed cap
                Projectile.velocity.X /= 1.035f;

            Dust d = Dust.NewDustDirect(Projectile.position, (int)(Projectile.width / 1.5f), Projectile.height, DustID.Pearlsand, Alpha: 100, newColor: Color.Yellow);
            d.noGravity = true;
            d.velocity -= Projectile.velocity / 2;
            d.velocity.Y -= 4;
            if (Collision.SolidCollision(d.position, 0, 0))
                d.active = false;

            //launch grounded enemies upwards
            foreach (NPC n in Main.npc.Where(n => n.Alive() && n.Hostile() && !n.boss && (n.realLife == -1 || n.realLife == n.whoAmI) && n.type != NPCID.SandElemental))
            {
                if (Projectile.Hitbox.Intersects(n.Hitbox))
                {
                    if (n.type == ModContent.NPCType<CactusMimic>() && n.ai[0] == 0)
                        n.ai[0] = 2; //covers my son in sand he screams loud as fuuuuuuck

                    n.velocity.Y = (n.noGravity && n.aiStyle != NPCAIStyleID.SandShark) ? -4 : -12;
                    n.velocity.X = Projectile.direction * 2;

                    SoundEngine.PlaySound(SoundID.DD2_BookStaffCast with { MaxInstances = 3 }, n.Center);
                    if (!Main.dedServ)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Color lightColor = Lighting.GetColor(n.Bottom.ToTileCoordinates());
                            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
                            CloudParticle.Spawn(n.Bottom, new(2 * Main.rand.NextFloat(), Main.rand.NextFloat(0, -3)), new Color(218f / 255, 206f / 255, 110f / 255) * lightLevel, 30, Vector2.One / 2, 1);
                        }
                    }
                    
                }
            }

        }

        public override Color? GetAlpha(Color lightColor) => null;
    }
}
