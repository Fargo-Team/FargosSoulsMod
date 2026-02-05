using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Audio;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class CursedSkullShot : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowFlame;
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Shadowflames);
            
            Projectile.aiStyle = -1;
            base.SetDefaults();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item8, new Vector2?(Projectile.Center), null);
            for (int num168 = 0; num168 < 40; num168++)
            {
                int num169 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.GiantCursedSkullBolt, 0f, 0f, 100, default(Color), 1f);
                Main.dust[num169].velocity *= 3f;
                Main.dust[num169].velocity += Projectile.velocity * 0.75f;
                Main.dust[num169].scale *= 1.2f;
                Main.dust[num169].noGravity = true;
            }
            base.OnSpawn(source);
        }
        public override void AI()
        {
            for (int num170 = 0; num170 < 3; num170++)
            {
                int num171 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.GiantCursedSkullBolt, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default(Color), 1f);
                Main.dust[num171].velocity *= 0.6f;
                Main.dust[num171].scale *= 1.4f;
                Main.dust[num171].noGravity = true;
            }
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            if (owner == null || !owner.active || owner.type != NPCID.GiantCursedSkull)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    NPC n = NPC.NewNPCDirect(Projectile.GetSource_Death(), Projectile.Center, NPCID.DungeonSpirit);
                    n.velocity = Projectile.velocity;
                }
                Projectile.Kill();
                return;
            }
            Projectile.ai[1]++;
            if (Projectile.ai[1] > 60)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(owner.Center + owner.velocity*10) * 3, 0.08f);
                if (Projectile.Hitbox.Intersects(owner.Hitbox))
                {
                    owner.ai[2] = 0;
                    owner.ai[0] = 200;
                    owner.velocity.Y = -5;
                    owner.noTileCollide = true;
                    owner.collideY = false;
                    Projectile.Kill();
                }
            }
            
        }
    }
}
