using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.OOA
{
    public class JavelinSpin : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_662";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.scale = 1.2f;
            Projectile.penetrate = -1;
        }

        public ref float owner => ref Projectile.ai[0];

        public override void AI()
        {
            NPC npc = FargoSoulsUtil.NPCExists(owner, [NPCID.DD2JavelinstT1, NPCID.DD2JavelinstT2, NPCID.DD2JavelinstT3]);
            if (npc == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.ai[1]++;
            float distance = 3f * 16;

            if (Projectile.ai[1] > 80) // reflect
            {
                Main.projectile.Where(x => EModeGlobalProjectile.CanBeAbsorbed(x)).ToList().ForEach(x =>
                {
                    if (Vector2.Distance(x.Center, npc.Center) <= distance)
                    {
                        ParticleSpawnSettings settings = new()
                        {
                            SpawnPosition = x.Center,
                            Velocity = Vector2.UnitX,
                            DrawColor = Color.White,
                            Scale = Vector2.One,
                            Lifetime = 10,
                            Rotation = 0
                        };
                        SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                        SoundEngine.PlaySound(SoundID.Item52 with { Pitch = -0.3f }, Projectile.Center);
                        SoundEngine.PlaySound(SoundID.Item13 with { Volume = 0.7f }, Projectile.Center);

                        if (FargoSoulsUtil.HostCheck && Projectile.ai[2] == 0)
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                float vel = 9 + Main.rand.NextFloat(-0.5f, 0.5f);
                                float rot = Main.rand.NextFloat(-0.2f, 0.2f);
                                Projectile.NewProjectile(Projectile.InheritSource(Projectile), x.Center, (new Vector2(-x.direction, -1) * (vel * Vector2.One)).RotatedBy(rot), ModContent.ProjectileType<JavelinSpark>(), Projectile.damage, 1f);
                            }
                            Projectile.ai[2] = 30;
                            npc.netUpdate = true;
                        }

                        // kill
                        x.active = false;
                    }
                });
            }

            if (Projectile.ai[1] >= 90 && Projectile.ai[1] % 5 == 0)
                SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack with { Pitch = -0.5f, Volume = 0.5f }, Projectile.Center);
            else if (Projectile.ai[1] >= 30 && Projectile.ai[1] % 10 == 0)
                SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack with { Pitch = -0.25f, Volume = 0.5f }, Projectile.Center);

            if (Projectile.ai[2] > 0)
                Projectile.ai[2]--;

            Vector2 offset = new Vector2(npc.spriteDirection * 15, 3);
            Projectile.Center = npc.Center + offset;
            if (Projectile.ai[1] > 30)
            {

                Projectile.rotation += MathHelper.Lerp(0f, 1.03f, Projectile.ai[1] - 60);
                if (Projectile.ai[1] >= 90)
                {
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = Projectile.Center,
                        Velocity = 5 * Vector2.UnitX.RotatedBy(Main.rand.NextFloat(0, MathHelper.TwoPi)),
                        DrawColor = Color.Brown,
                        Scale = new(0.3f),
                        Lifetime = 7
                    });
                }
            }
            else
            {
                Projectile.rotation = -MathHelper.PiOver4;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(BuffID.Bleeding, 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[ProjectileID.DD2JavelinHostile].Value;
            Rectangle frame = t.Frame();
            int drawCount = 35;
            if (Projectile.ai[1] > 90)
            {
                for (int i = 0; i < drawCount; i++)
                {
                    Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, frame, lightColor * 0.2f, Projectile.rotation + (MathHelper.TwoPi * i / drawCount), frame.Size() / 2, Projectile.scale, SpriteEffects.None);
                }
                FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor * 0.2f);
            }
            else
            {
                FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            }
            return false;
        }
    }

    public class JavelinSpark : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public override void SetDefaults()
        {
            Projectile.hostile = true;
            Projectile.width = 10;
            Projectile.height = 10;

        }

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.velocity.Y += 0.35f;
            Projectile.rotation = Projectile.velocity.ToRotation();

            SparkParticleEmitter.SpawnSpark(new()
            {
                SpawnPosition = Projectile.Center,
                Velocity = Projectile.velocity,
                DrawColor = Color.Lerp(Color.Orange, Color.Red, 0.5f),
                Scale = new(0.3f),
                Lifetime = 4
            });
            Dust.NewDust(Projectile.Center, 1, 1, DustID.Torch, Scale: 0.2f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(BuffID.OnFire, 120);
        }
    }
}
