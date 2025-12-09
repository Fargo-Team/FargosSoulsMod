using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class SniperLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SniperBullet;
        
        public override void SetDefaults()
        {
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //friendly fire intended
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.width = Projectile.height = 0;
            Projectile.aiStyle = -1;
            Projectile.hide = true;
            Projectile.timeLeft = 30;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 50;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return target.whoAmI != Projectile.ai[0];
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 pos = new Vector2(Projectile.ai[1], Projectile.ai[2]);
            for (int i = 0; i < Projectile.Distance(pos); i++)
            {
                float size = Projectile.timeLeft / (Projectile.localAI[0]);
                Utils.DrawLine(Main.spriteBatch, Projectile.Center + Projectile.DirectionTo(pos) * i, Projectile.DirectionTo(pos)*(i+1), Color.Yellow, Color.Yellow, size * 4);
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item40, Projectile.Center);
            Vector2 spot = Projectile.Center;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity = Vector2.Zero;
            for (int i = 0; i < 1500; i++)
            {
                spot = Projectile.Center + Projectile.rotation.ToRotationVector2()*i;
                if (Collision.SolidCollision(spot, 1, 1))
                {
                    break;
                }
                bool fard = false;
                for (int n = 0; n < Main.maxNPCs; n++)
                {
                    NPC npc = Main.npc[n];
                    if (npc.active && !npc.dontTakeDamage && npc.Hitbox.Contains(spot.ToPoint()) && npc.whoAmI != Projectile.ai[0])
                    {
                        fard = true;
                        spot += npc.velocity;
                        break;
                    }
                }
                if (fard) break;
            }
            Projectile.ai[1] = spot.X;
            Projectile.ai[2] = spot.Y;
            Projectile.localAI[0] = Projectile.timeLeft;
            base.OnSpawn(source);
        }
        public override void AI()
        {
            
            base.AI();
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 6;
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Collision.CheckAABBvLineCollision2(targetHitbox.Location.ToVector2(), targetHitbox.Size(), Projectile.Center, new Vector2(Projectile.ai[1], Projectile.ai[2]));
        }
    }
}
