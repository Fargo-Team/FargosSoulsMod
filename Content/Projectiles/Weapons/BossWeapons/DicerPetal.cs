 
using System;
using System.Collections.Generic;
using System.IO;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class DicerPetal : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.DicerPetal1.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
            Projectile.hide = true;
        }
        public ref float Order => ref Projectile.ai[0];
        public ref float Level => ref Projectile.ai[1];
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
        }

        public override void AI()
        {
            Projectile dicer = FargoSoulsUtil.ProjectileExists(Projectile.ai[2], ModContent.ProjectileType<DicerYoyo>());
            if (dicer != null && dicer.Alive() && dicer.owner == Projectile.owner)
            {
                float distanceFromPlayer = (12 + Math.Abs(Projectile.localAI[0])) * Level;
                int rotdir = Level % 4 == 0 ? -1 : 1;
                float rotation = (dicer.rotation / (Level * 1)) + MathHelper.Lerp(0, MathHelper.TwoPi, Order / (Level * 3));
                rotation += MathHelper.Lerp(0, MathHelper.Pi, Level / 8);
                rotation *= rotdir;
                Vector2 offset = new Vector2(distanceFromPlayer, 0f).RotatedBy(rotation);
                Vector2 oldCenter = Projectile.Center - offset;
                Vector2 desiredPos = dicer.Center + offset;
                Projectile.position += Vector2.Lerp(oldCenter, dicer.Center, 0.5f) - oldCenter;
                Projectile.Center = Vector2.Lerp(Projectile.Center, desiredPos, 0.1f);
                rotation -= Projectile.localAI[0] / 12f;
                Projectile.rotation = Projectile.rotation.AngleTowards(rotation + (rotdir == 1 ? MathHelper.Pi : 0), 0.5f);

                Projectile.localAI[0] += 0.1f;
                if (Projectile.localAI[0] >= 4f)
                    Projectile.localAI[0] = -4f;

                if (Projectile.timeLeft == ContentSamples.ProjectilesByType[Type].timeLeft)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        Dust d = Dust.NewDustPerfect(dicer.Center, DustID.Plantera_Pink, Scale: Main.rand.NextFloat(1.2f, 1.6f));
                        d.velocity += Main.rand.NextFloat(2, 4) * Vector2.UnitX.RotatedBy(rotation).RotatedByRandom(MathHelper.Pi / 10);
                        if (Main.rand.NextBool(3))
                            d.scale *= 0.7f;
                        else d.noGravity = true;
                    }

                    Projectile.localAI[0] = Main.rand.NextFloat(-4, 4);

                    if (Level / 2 == 1)
                        Projectile.Resize(15, 15);

                    if (Level / 2 >= 2)
                        Projectile.Resize(10, 10);

                    Projectile.netUpdate = true;
                }
                Projectile.timeLeft = 2;

                if (dicer.ai[2] == -Level) //being told by dicer to dissapate
                {
                    //kill visuals, not in OnKill so they dont play when yoyo is retracted
                    SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);

                    for (int i = 0; i < Projectile.width / 5; i++)
                    {
                        Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Plantera_Pink, Scale: Main.rand.NextFloat(0.8f, 1.2f));
                        d.velocity *= 1.2f;
                        if (Main.rand.NextBool(3))
                            d.scale *= 0.7f;
                        else d.noGravity = true;
                    }
                    Projectile.Kill();
                }
            }
            else Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 vel = Projectile.position - Projectile.oldPos[0] + Main.rand.NextVector2Circular(2, 2);
            ParticleSpawnSettings p = new() { SpawnPosition = Vector2.Lerp(target.Center, Projectile.Center, 0.5f) + vel, Velocity = vel, DrawColor = WorldGen.paintColor(12), Lifetime = 45, Scale = new Vector2(0.33f, 1f) * 0.8f, AdjustToLightColor = true };
            SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);

            Vector2 dvel = Projectile.position - Projectile.oldPos[0] + Main.rand.NextVector2Circular(2, 2);
            Dust d = Dust.NewDustPerfect(Vector2.Lerp(target.Center, Projectile.Center, 0.5f) + dvel, DustID.Plantera_Pink);
            d.velocity = dvel;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index); //dont obscure hostile projectiles, ideally would draw above string but it doesnt
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/BossWeapons/{Name + (Level / 2).ToString()}").Value;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, t);
            return false;
        }
    }
}
