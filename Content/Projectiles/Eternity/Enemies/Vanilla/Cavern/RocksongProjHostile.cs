using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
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

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class RocksongProjHostile : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", "RocksongProj");

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.tileCollide = false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }
        public ref float Timer => ref Projectile.localAI[1];
        public ref float PlayerID => ref Projectile.ai[0];
        public ref float PrimeTime => ref Projectile.ai[1];
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(SoundID.Item69 with { Pitch = 0.5f, Volume = 0.5f }, Projectile.Center);

                if (Projectile.ai[2] != 0)
                {
                    for (int i = 0; i < 16; i++)
                    {
                        int d = Dust.NewDust(Projectile.Bottom - Vector2.UnitX * Projectile.width / 2, Projectile.width, 4, DustID.Stone);
                        Main.dust[d].noGravity = true;
                        Main.dust[d].velocity = -Vector2.UnitY * Main.rand.NextFloat(1, 5) + Vector2.UnitX * Main.rand.NextFloat(-1, 1) * 1.4f;
                    }
                }
            }

            int primeTime = (int)PrimeTime;

            ref float timer = ref Timer;

            timer++;
            if (timer < primeTime)
            {
                Projectile.velocity *= 0.92f;
            }
            else if (timer == primeTime)
            {
                int p = (int)PlayerID;
                if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p].Alive() && Main.player[p] is Player player)
                {
                    Projectile.velocity = Projectile.DirectionTo(player.Center) * 1.5f;
                    Projectile.netUpdate = true;
                    NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, Projectile.whoAmI);
                }
                Projectile.tileCollide = true;
            }
            else
            {
                int max = 14;
                if (Projectile.velocity.LengthSquared() < max * max)
                    Projectile.velocity *= 1.2f;
                else
                    Projectile.velocity = Projectile.velocity.ClampLength(0, max);
            }

            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X >= 0 ? 1 : -1;
            Projectile.rotation += 0.3f * Projectile.direction;

            if (Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WhiteTorch);
                Main.dust[d].noGravity = true;
            }

        }
        int counter = 0;
        public override bool CanHitPlayer(Player target)
        {
            if (counter > 6 || Timer < PrimeTime)
                return false;
            return base.CanHitPlayer(target);
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (counter > 6 || Timer < PrimeTime)
                return false;
            return base.CanHitNPC(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            counter++;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);

            const int ExplosionDiameter = 60;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(ExplosionDiameter * Projectile.scale);
            Projectile.Center = Projectile.position;

            Projectile.Damage();

            int dusts = 24;
            for (int i = 0; i < dusts; i++)
            {
                Vector2 vel = Vector2.UnitX.RotatedBy(MathF.Tau * i / dusts) * 7.4f * Projectile.scale;
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Stone, vel);
                d.noGravity = true;
            }

            for (int i = 0; i < 12; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WhiteTorch);
                Main.dust[d].noGravity = true;
            }
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.SlateGray, Color.Transparent, completionRatio) * 0.7f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.SlateGray * 0.8f, 2f);
            return false;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}
