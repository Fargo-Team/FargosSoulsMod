using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class Spazmarang : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.Spazmarang.KEY;
        bool init = false;
        ref float Timer => ref Projectile.ai[0];
        bool Ricochet
        {
            get => Projectile.ai[1] > 0; 
            set => Projectile.ai[1] = value ? 1 : 0;
        }
        ref float HitstopTimer => ref Projectile.ai[2];
        readonly int ReturnTime = TwinRangs.SpazmarangData.ReturnTime;
        Player Owner => Main.player[Projectile.owner];
        Vector2 OriginalVelocity;
        Vector2 GoalPos;
        float maxSpeed;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.light = 0.4f;
            Projectile.width = 72;
            Projectile.height = 72;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = TwinRangs.SpazmarangData.ImmunityFrames;
            Projectile.timeLeft = TwinRangs.SpazmarangData.Lifetime;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
        }
        void Initialize()
        {
            OriginalVelocity = Projectile.velocity;
            maxSpeed = OriginalVelocity.Length();
            GoalPos = Owner.Center;
        }
        public override void AI()
        {

            if (Ricochet)
            {
                Dust d = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), DustID.CursedTorch, Main.rand.NextVector2Circular(5, 5), Scale: Main.rand.NextFloat(1,2));
                d.noGravity = true;
                SparkParticleEmitter.SpawnSpark(new()
                {
                    SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox),
                    Velocity = new Vector2(2).RotatedBy(Main.rand.NextFloat(0, MathHelper.TwoPi)),
                    DrawColor = Color.Lime,
                    Scale = new(0.4f),
                    Lifetime = 20
                });
                return;
            }

            if (!init)
            {
                Initialize();
                init = true;
            }

            // Movement Logic
            float completion = Math.Clamp(Timer / ReturnTime, 0, 1);
            if (completion > 0.5f)
                GoalPos = Owner.Center;

            float dist = Projectile.Distance(GoalPos);
            if (completion >= 1)
            {
                maxSpeed += 0.1f;
                if (dist < 32)
                {
                    Projectile.Kill();
                    return;
                }
            }
            Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.SafeDirectionTo(GoalPos) * maxSpeed, completion);
            if (completion > 1 && Projectile.velocity.Length() > dist)
            {
                Projectile.velocity.Normalize();
                Projectile.velocity *= dist;
            }
            if ((int)Timer == (int)(ReturnTime / 2)) //Peak of arc resets iframes so that it can hit again on returning
                Projectile.ResetLocalNPCHitImmunity();
            Timer++;
            Projectile.rotation += 0.5f;

            //Ricochet
            if (completion >= 0.5f)
                foreach (var retinarang in Main.ActiveProjectiles)
                {
                    if (retinarang.type != TwinRangs.RetirangData.ID || retinarang.owner != Projectile.owner || !retinarang.Colliding(retinarang.Hitbox, Projectile.Hitbox))
                        continue;
                    (retinarang.ModProjectile as Retirang)!.RangIndex = -1;


                    var particlePos = Vector2.Lerp(Projectile.Center, retinarang.Center, 0.5f);
                    for (var i = 0; i < 3; i++)
                    {
                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = particlePos,
                            Velocity = Owner.DirectionFrom(particlePos).RotatedByRandom(1.5f) * Main.rand.NextFloat(4, 6),
                            DrawColor = Color.Red,
                            Scale = new(0.4f),
                            Lifetime = 12
                        });

                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = particlePos,
                            Velocity = Owner.DirectionTo(particlePos).RotatedByRandom(1.5f) * Main.rand.NextFloat(4, 6),
                            DrawColor = Color.Lime,
                            Scale = new(0.4f),
                            Lifetime = 12
                        });
                    }
                    for (var i = 0; i < 5; i++)
                    {

                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = particlePos,
                            Velocity = Owner.DirectionTo(particlePos).RotatedBy(Main.rand.NextFloat(0, MathHelper.TwoPi)) * Main.rand.NextFloat(4,8),
                            DrawColor = Main.rand.NextBool(3) ? Color.LightYellow : Color.DarkGray,
                            Scale = new(0.4f),
                            Lifetime = 7
                        });
                    }
                    SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Pitch = 1 }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.5f }, Projectile.Center);


                    NPC? n = SpazTargeting();
                    if (n!.Alive())
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(n.Center) * maxSpeed * TwinRangs.SpazmarangData.DashVelocityMult;
                        Ricochet = true;
                        Projectile.numHits = 0;
                        Projectile.ResetLocalNPCHitImmunity();
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathF.PI;
                        Projectile.frame = 1;
                    }
                    else
                    {
                        Projectile.velocity = Owner.DirectionTo(Projectile.Center) * maxSpeed * TwinRangs.SpazmarangData.DashVelocityMult;
                        Ricochet = true;
                        Projectile.numHits = 0;
                        Projectile.ResetLocalNPCHitImmunity();
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathF.PI;
                        Projectile.frame = 1;
                    }
                    break;

                }
        }
        NPC? SpazTargeting()
        {
            NPC? target = null;
            float range = 1600;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (!n.CanBeChasedBy())
                    continue;
                var location = Vector2.Clamp(Projectile.Center, n.TopLeft, n.BottomRight);
                var dis = n.Distance(location) - n.life;
                if (dis < range)
                {
                    range = dis;
                    target = n;
                }
            }
            return target;
        }
        public override bool ShouldUpdatePosition()
        {
            if (HitstopTimer <= 0)
                return true;
            HitstopTimer--;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Ricochet)
                return;
            target.AddBuff(BuffID.CursedInferno, TwinRangs.SpazmarangData.CusedInfernoDuration);
            HitstopTimer = TwinRangs.SpazmarangData.DashHitstopFrames * Projectile.MaxUpdates;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Ricochet)
                modifiers.SourceDamage *= TwinRangs.SpazmarangData.DashDamageMult;
            modifiers.SourceDamage *= MathF.Pow(1 - TwinRangs.SpazmarangData.MultihitPenalty, Projectile.numHits);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 22;
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {

            var tex = FargoTexture.Content.Projectiles.Weapons.BossWeapons.SpazmarangSaw.Asset.Value;
            if (Ricochet)
            {
                Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + Projectile.rotation.ToRotationVector2() * 26, null, Color.White, Projectile.rotation, tex.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0);
            }
            tex = TextureAssets.Projectile[Projectile.type].Value;
            var frame = tex.Frame(1, 2, 0, Projectile.frame);
            var origin = frame.Size() * 0.5f;
            var color = Projectile.GetAlpha(lightColor);
            
            for (int i = ProjectileID.Sets.TrailCacheLength[Projectile.type] - 1; i >= 0; i--)
            {
                Color trailColor = color * 0.4f;
                trailColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), frame, trailColor, Projectile.oldRot[i], origin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, color, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);


            return false;
        }
    }
}