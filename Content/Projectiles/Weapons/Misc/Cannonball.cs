using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FargowiltasSouls.Assets.Particles;
 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.BackupIO;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class Cannonball : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.NormalCannonball.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 200;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.friendly = true;
            base.SetDefaults();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 3;
            height = 3;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void OnKill(int timeLeft)
        {
            
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 0 && Projectile.penetrate == 1)
            {
                Projectile.ai[0] = 1;
                Projectile.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                Projectile.Resize(80, 80);
                Projectile.timeLeft = 3;
                Projectile.hide = true;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.netUpdate = true;
                Projectile.penetrate = -1;

                for (int i = 0; i < 15; i++)
                {
                    ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = new Vector2(0, 5).RotatedByRandom(MathHelper.ToRadians(360)) * Main.rand.NextFloat(0.5f, 1), DrawColor = new(70, 70, 70), Lifetime = 30, Scale = new(1f) };
                    SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.02f);
                }
            }
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write7BitEncodedInt(Projectile.width);
            writer.Write7BitEncodedInt(Projectile.timeLeft);
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.width = reader.Read7BitEncodedInt();
            Projectile.timeLeft = reader.Read7BitEncodedInt();
            base.ReceiveExtraAI(reader);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.ai[0] = 1;
                Projectile.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                Projectile.Resize(80, 80);
                Projectile.timeLeft = 20;
                Projectile.hide = true;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.netUpdate = true;
                Projectile.position += oldVelocity * 0.5f;
                Projectile.penetrate = -1;
                if (Projectile.oldVelocity.X < 0) Projectile.velocity.X = -0.01f; //for knockback
                for (int i = 0; i < 5; i++)
                {
                    ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = -oldVelocity.RotatedByRandom(MathHelper.ToRadians(20)) * Main.rand.NextFloat(0.5f, 1), DrawColor = new(50, 50, 50), Lifetime = 30, Scale = new(1f) };
                    SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.2f);
                }
                return false;
            }
            return true;
        }
        public override void AI()
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.rotation += MathHelper.ToRadians(10);
            }
            if (Projectile.timeLeft == 199) SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Projectile.timeLeft < 180 && Projectile.velocity.Y < 16 && Projectile.ai[0] == 0) {
                
                Projectile.velocity.Y += 0.3f;
                
            }
            if (Projectile.ai[0] == 1 && Projectile.timeLeft < 10)
            {
                if (Projectile.timeLeft == 16)
                {
                    Projectile.damage = 0;
                }
                Projectile.Opacity -= 0.1f;
            }


            base.AI();
        }
    }
}
