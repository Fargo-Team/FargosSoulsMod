using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class GoldCannonball : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.GoldCannonball.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.friendly = true;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];

            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, lightColor * Projectile.Opacity * (1 - (float)i / Projectile.oldPos.Length)*0.3f, Projectile.oldRot[i], t.Size() / 2, Projectile.scale, SpriteEffects.None);
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 3;
            height = 3;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.ai[0] = 2;
                Projectile.timeLeft = 15;
                Projectile.netUpdate = true;
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Enchanted_Gold, Scale: 1.6f);
                    d.noGravity = true;
                    d.velocity -= Projectile.velocity.SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(2f, 8f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float rot = i * MathHelper.PiOver4;

                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = rot.ToRotationVector2(),
                        DrawColor = Color.Gold,
                        Scale = new Vector2(0.8f, 2.5f),
                        Lifetime = 10,
                    });
                }

            }
            target.AddBuff(BuffID.Midas, 60 * 10);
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
                Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                Projectile.timeLeft = 15;
                Projectile.netUpdate = true;
                Projectile.position += oldVelocity * 0.5f;

                for (int i = 0; i < 4; i++)
                {
                    float rot = i * MathHelper.PiOver4;
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = rot.ToRotationVector2(),
                        DrawColor = Color.Gold,
                        Scale = new Vector2(0.8f, 2.5f),
                        Lifetime = 10,
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Enchanted_Gold, Scale: 1.6f);
                    d.noGravity = true;
                    d.velocity -= Projectile.velocity.SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(2f, 8f);
                }
                Projectile.ResetLocalNPCHitImmunity();
                return false;
            }
            return true;
        }
        public override void AI()
        {
            Projectile.CritChance = 100;
            if (Projectile.ai[0] == 0)
            {
                Projectile.rotation += MathHelper.ToRadians(10);
            }
            if (Projectile.timeLeft == ContentSamples.ProjectilesByType[Type].timeLeft - 1)
            {
                SoundEngine.PlaySound(SoundID.Item88 with { Pitch = 0.5f, Volume = 0.8f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.CoinPickup with { Pitch = -1f }, Projectile.Center);
            }
            if (Projectile.timeLeft < 180 && Projectile.velocity.Y < 16 && Projectile.ai[0] == 0)
            {
                Projectile.velocity.Y += 0.3f;
            }
            if (Projectile.ai[0] > 0)
            {
                if (Projectile.timeLeft == 12)
                {
                    Projectile.damage = 0;
                    if (Projectile.ai[0] == 2)
                        Projectile.velocity = new Vector2(Projectile.velocity.X < 0 ? 5 : -5, -7);
                }
                if (Projectile.timeLeft < 12 && Projectile.ai[0] == 2)
                {
                    Projectile.velocity.Y += 0.6f;
                    Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.X);
                }
                if (Projectile.timeLeft == 14)
                {
                    Projectile.velocity = new Vector2(Projectile.velocity.X < 0 ? -0.01f : 0, 0);
                    Projectile.penetrate = -1;
                    Projectile.hide = true;
                    SoundEngine.PlaySound(SoundID.Item52 with { Pitch = 0.5f }, Projectile.Center);
                    Projectile.Resize(100, 100);
                    for (int i = 0; i < Projectile.oldPos.Length; i++)
                    {
                        Projectile.oldPos[i] = Vector2.Zero;
                    }
                }

                if (Projectile.timeLeft < 15)
                    Projectile.Opacity -= 1/15f;
            }


            base.AI();
        }
    }
}
