using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class EaterRocketJr : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.EaterRocketJr.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 1200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }

        ref float Timer => ref Projectile.ai[0];
        public override void AI()
        {
            if (Timer++ > 15)
            {
                if (Projectile.velocity.Y == 0f)
                    Projectile.velocity.X *= 0.95f;

                Projectile.velocity.Y += 0.2f;
            }
            Projectile.rotation += MathHelper.TwoPi / 8f * (Projectile.velocity.X / 40f);

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, Alpha: 100, newColor: Color.DarkMagenta, Scale: Main.rand.NextFloat());
                d.velocity *= 0.2f;
                d.noGravity = true;
            }

            if (Timer >= 36)
            {
                Vector2 fuse = Projectile.Center + Projectile.velocity + new Vector2(8, -8).RotatedBy(Projectile.rotation);
                if (Timer == 36)
                {
                    SoundEngine.PlaySound(SoundID.Item156 with { Volume = 0.4f, MaxInstances = 1 }, Projectile.Center);

                    for (int i = 0; i < 4; i++)
                    {
                        Dust f = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireworksRGB, newColor: Color.LawnGreen, Scale: 0.6f);
                        f.velocity *= 2;
                        f.position += Projectile.velocity;
                    }
                }
                if (Main.rand.NextBool())
                {
                    Dust f = Dust.NewDustPerfect(fuse, DustID.CursedTorch, Scale: 1.4f);
                    f.velocity *= 0.5f;
                    if (Main.rand.NextBool(4))
                        f.scale *= 0.7f;
                    else f.noGravity = true;
                    f.velocity.Y -= Main.rand.NextFloat(1, 3);
                }
            }

            if (Projectile.ai[1] == 1) //sticking to tile
            {
                Projectile.position = Projectile.oldPosition;
                Projectile.velocity = Vector2.Zero;

                if (Timer >= 35) //BEFORE priming
                    Projectile.Kill();
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            //stick to tiles if unprimed
            if (Timer < 36)
            {
                Projectile.ai[1] = 1;
                Projectile.oldPosition += Projectile.velocity;
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Timer > 36)
                target.AddBuff(ModContent.BuffType<RottingBuff>(), 90);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Timer >= 35)
                modifiers.SourceDamage *= 1.5f;
        }

        public override void OnKill(int timeLeft)
        {
            bool primed = Timer >= 36;
            Color color = Color.Lerp(Color.Lime, new(70, 70, 70), Main.rand.NextFloat(0.3f, 0.7f));
            ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = Vector2.One.RotatedByRandom(MathHelper.Pi) + Projectile.velocity / 5, DrawColor = color, Lifetime = Main.rand.Next(20, 50), Scale = new(Timer >= 36 ? 1.2f : 0.6f) };
            SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.02f, rotationOffset: Main.rand.NextFloat(MathF.Tau));
            SoundEngine.PlaySound(primed ? SoundID.Item45 : SoundID.Item118, Projectile.Center);

            for (int i = 0; i < 8; i++)
            {
                int type = Main.rand.NextFromList(DustID.CorruptGibs, DustID.CorruptionThorns, DustID.CorruptPlants);
                if (primed && Main.rand.NextBool())
                    type = DustID.CursedTorch;

                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, type, Scale: 1.4f);
                d.velocity *= Timer > 36 ? 3 : 1.5f;
                d.position += Projectile.velocity;
                if (Main.rand.NextBool(4))
                    d.scale *= 0.7f;
                else d.noGravity = true;

                if (primed && i % 2 == 0)
                {
                    Dust f = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireworksRGB, newColor: Color.LawnGreen, Scale: 0.6f);
                    f.velocity *= 3;
                    f.position += Projectile.velocity;
                }
            }

            if (primed)
            {
                Projectile.Resize(80, 80);
                Projectile.Damage();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float flareup = 0;
            if (Timer >= 36 && Timer < 48)
                flareup = MathHelper.Lerp(0, 1, Math.Abs(Timer - 48) / 12);

            Color c = Color.Lerp(Color.Transparent, Color.Lerp(Color.LawnGreen, Color.White, 0.3f), flareup);
            float scale = Projectile.scale + flareup / 3;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2, scale, spriteEffects, 0);
            if (flareup > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                shader.Apply(Projectile, new Terraria.DataStructures.DrawData?());
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, c, Projectile.rotation, texture.Size() / 2, scale, spriteEffects, 0);
                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }
}