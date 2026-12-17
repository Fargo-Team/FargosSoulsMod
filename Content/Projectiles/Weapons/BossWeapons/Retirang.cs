using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Weapons.BossDrops.TwinRangs;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class Retirang : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.Retirang.KEY;
        bool init = false;
        ref float Timer => ref Projectile.ai[0];
        int AfterShotTimer = 0;
        Vector2 AfterShotVelocity = Vector2.Zero;
        public ref float RangIndex => ref Projectile.ai[1];
        ref float RangTime => ref Projectile.ai[2];
        readonly int ReturnTime = RetirangData.ReturnTime;
        Player Owner => Main.player[Projectile.owner];
        Vector2 OriginalVelocity;
        Vector2 GoalPos;
        float maxSpeed;
        bool drawAfterImg = true;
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
            Projectile.localNPCHitCooldown = RetirangData.ImmunityFrames;
            Projectile.timeLeft = RetirangData.Lifetime;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(AfterShotTimer);
            writer.WriteVector2(AfterShotVelocity);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            AfterShotTimer = reader.Read();
            AfterShotVelocity = reader.ReadVector2();
        }
        void Initialize()
        {
            OriginalVelocity = Projectile.velocity;
            maxSpeed = OriginalVelocity.Length();
            GoalPos = Owner.Center;
            if (Main.myPlayer == Projectile.owner)
            {
                var rangs = (from x in Main.projectile
                             where x.active && x.type == Type && x.owner == Projectile.owner && x.timeLeft > 60 && x.whoAmI != Projectile.whoAmI && x.ai[1] != -1
                             orderby x.ai[1]
                             select x).ToArray();

                List<int> freeIndices = Enumerable.Range(0, RetirangData.OrbitingRangCount).ToList();
                
                for (int i = 0; i < rangs.Length; i++)
                {
                    var proj = rangs[i];
                    freeIndices.Remove((int)proj.ai[1]);
                }
                if (freeIndices.Count == 0)
                {
                    int oldestIndex = rangs.ToList().IndexOf(rangs.OrderByDescending(p => p.ai[0]).First());
                    rangs[oldestIndex].ai[1] = RetirangData.OrbitingRangCount;
                    Projectile.ai[1] = oldestIndex;
                }
                else
                    Projectile.ai[1] = freeIndices.Min();

                if (rangs.Length > 0)
                {
                    RangTime = rangs[0].ai[2];
                    if (rangs[0].whoAmI < Projectile.whoAmI)
                        RangTime -= MathHelper.TwoPi / ((int)(SpazmarangData.UseTime / Owner.GetTotalAttackSpeed<MeleeDamageClass>()) * RetirangData.OrbitingRangCount); //guarantees it orbits at the right speed for holding down spazmarangs
                }
            }
        }
        public override void AI()
        {
            if (!init)
            {
                Initialize();
                init = true;
            }
            drawAfterImg = true;

            // Movement Logic
            int trueIndex = (int)(RangIndex * 2);
            float completion = Math.Clamp(Timer / ReturnTime, 0, 1);
            if (RangIndex == -1)
            {
                if (completion >= 1)
                    maxSpeed *= 0.25f;
                RangIndex--;
            }
            float dist;
            if (completion > 0.5f)
                if (RangIndex < 0 || RangIndex >= RetirangData.OrbitingRangCount || Projectile.timeLeft < 60)
                {
                    GoalPos = Owner.Center;
                    maxSpeed += RangIndex < 0 ? 0.5f : 0.1f;
                    dist = Projectile.Distance(GoalPos);
                    if (dist < 32)
                    {
                        Projectile.Kill();
                        return;
                    }
                }
                else
                    GoalPos = Owner.Center + new Vector2(80).RotatedBy((RangTime % MathHelper.TwoPi) + MathHelper.TwoPi / RetirangData.OrbitingRangCount * trueIndex);
            dist = Projectile.Distance(GoalPos);
            if (dist > 0)
                Projectile.velocity = Vector2.Lerp(OriginalVelocity, Projectile.DirectionTo(GoalPos) * maxSpeed, completion);
            if (completion > 0.75f && Projectile.velocity.Length() > dist)
            {
                Projectile.velocity.Normalize();
                Projectile.velocity *= dist;
            }
            Projectile.velocity -= AfterShotVelocity * (AfterShotTimer / 30f);

            if (completion >= 1)
                Projectile.noEnchantmentVisuals = true;

            //Shot Logic
            if (completion >= 1 && Projectile.Distance(GoalPos) < 64)
            {
                Projectile.frame = 1;
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1600, !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height), false));
                if (n.Alive())
                {
                    drawAfterImg = false;
                    Projectile.rotation = Projectile.SafeDirectionTo(n.Center).ToRotation() + (float)Math.PI;

                    if (Timer % RetirangData.LaserFirerate == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
                        if (Projectile.owner == Main.myPlayer)
                        {
                            var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Normalize(n.Center - Projectile.Center) * 20, ModContent.ProjectileType<PrimeLaser>(), (int)(Projectile.damage * RetirangData.LaserDamageMult), Projectile.knockBack, Projectile.owner);
                            p.DamageType = DamageClass.Melee;
                            p.tileCollide = false;
                        }

                        Projectile.velocity -= Vector2.Normalize(n.Center - Projectile.Center);

                        for (var i = 0; i < 3; i++)
                        {
                            ParticleSpawnSettings spawninfo = new()
                            {
                                SpawnPosition = Projectile.Center,
                                Velocity = (n.Center - Projectile.Center) * 0.02f + Main.rand.NextVector2Circular(5, 0),
                                DrawColor = Color.Red,
                                Scale = new(0.75f),
                                Lifetime = 25
                            };
                            SparkParticleEmitter.SpawnSpark(spawninfo);
                            SparkParticleEmitter.SpawnSpark(spawninfo with { DrawColor = Color.White, Scale = new(0.3f) });
                        }
                        AfterShotTimer = 30;
                        AfterShotVelocity = Projectile.SafeDirectionTo(n.Center) * 20;
                        Projectile.netUpdate = true;
                    }
                }
                else {
                    Projectile.frame = 0;
                    Projectile.rotation += 0.5f;
                }
            }
            else
            {
                Projectile.frame = 0;
                Projectile.rotation += RangIndex < 0 ? 0.5f : 0.2f;
            }


            Timer++;
            RangTime += MathHelper.TwoPi / ((int)(SpazmarangData.UseTime / Owner.GetTotalAttackSpeed<MeleeDamageClass>()) * RetirangData.OrbitingRangCount);
            if (AfterShotTimer > 0)
                AfterShotTimer--;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= MathF.Pow(1 - RetirangData.MultihitPenalty, Projectile.numHits);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 22;
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var tex = TextureAssets.Projectile[Projectile.type].Value;
            var frame = tex.Frame(1, 2, 0, Projectile.frame);
            var origin = frame.Size() * 0.5f;
            var color = Projectile.GetAlpha(lightColor);


            if (drawAfterImg)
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