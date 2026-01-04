using System;
using System.IO;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RegurgitatorMass : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/SwarmWeapons", "RegurgitatorHungry");
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 900;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public Vector2 mousePos;
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(mousePos);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            mousePos = reader.ReadVector2();
        }

        public override void OnSpawn(IEntitySource source)
        {
            switch (HungryAI)
            {
                case 0:
                case 1:
                    if (HungryAI == 0)
                        Projectile.damage /= 2;
                    Projectile.penetrate = 3;
                    Projectile.localNPCHitCooldown = 10;
                    Projectile.scale = HungryAI == 1 ? 1.2f : 0.8f;
                    SoundEngine.PlaySound(SoundID.NPCDeath11 with { Pitch = 0.1f }, Projectile.Center);
                    break;

                case 2:
                case 3:
                    SoundEngine.PlaySound(SoundID.NPCHit9 with { Pitch = 0.1f }, Projectile.Center);
                    Projectile.penetrate = 1;
                    break;

                case 4:
                    SoundEngine.PlaySound(SoundID.NPCDeath12 with { Pitch = 0.6f }, Projectile.Center);
                    break;

                case 5:
                    Projectile.scale = 1.5f;
                    SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = -0.3f }, Projectile.Center);
                    break;
            }
        }

        ref float HungryAI => ref Projectile.ai[0];
        ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.whoAmI == Main.myPlayer)
                mousePos = Main.MouseWorld;
            Projectile regurg = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], ModContent.ProjectileType<RegurgitatorHeld>());
            Vector2 regurgpos = regurg == null ? owner.Center : regurg.Center + new Vector2(12, regurg.direction * 22).RotatedBy(regurg.rotation);
            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1200, true));
            Timer++;

            switch (HungryAI)
            {
                case 0: //shot forwards
                case 1: //also shot forwards, slower and homes later
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
                    ElectricTrail();

                    if (HungryAI == 1 && Projectile.numHits == 0 && Projectile.velocity.Length() > 10)
                        Projectile.velocity *= 0.98f;

                    int slow = HungryAI == 1 ? 15 : 0;
                    if (Timer > 15 + slow && Projectile.numHits == 0)
                        Home(target, 20 - slow + Timer);
                    if (Timer > 30 + slow)
                        Timer = 30 + slow;
                break;

                case 2: //vel starts upwards
                case 3: //vel starts downwards
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
                    ElectricTrail();
                    if (Timer > 20)
                    {
                        Home(target, 30);
                    }
                    break;

                case 4: //mandated meme ai. likes to spin.
                    Projectile.rotation += 0.5f;
                    Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
                    Projectile.velocity *= 1.02f;

                    if (Main.rand.NextBool(5))
                        new ElectricSpark(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(5, 5), Color.DarkRed, Main.rand.NextFloat(1f, 1.4f), 40, true, Color.DarkRed).Spawn();
                    break;

                case 5: //appendaged to the regrug
                    Projectile.rotation = Projectile.DirectionTo(regurgpos).ToRotation() - MathHelper.PiOver2;
                    Projectile.spriteDirection = Math.Sign(Projectile.position.X - regurgpos.X);

                    if (Timer > 15 && Timer < 30)
                        Projectile.velocity *= 0.95f;
                    else if (Timer == 30) 
                    { 
                        Projectile.velocity *= 0.3f;
                        Projectile.ResetLocalNPCHitImmunity();
                    }
                    else if (Timer > 33)
                    {
                        Projectile.velocity *= 0.98f;
                        Projectile.velocity = Projectile.velocity.MoveTowards(Projectile.DirectionTo(regurgpos).SafeNormalize(Vector2.Zero) * 40, 5);

                        if (Projectile.owner == Main.myPlayer && Projectile.Hitbox.Distance(regurgpos) < 50)
                            Projectile.Kill();
                    }
                break;
            }

            Lighting.AddLight(Projectile.Center, 1 * Projectile.scale, 0, 0);

            if (Main.rand.NextBool(30))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 1.7f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale = 1.2f;
            }
        }

        public void ElectricTrail()
        {
            if (Main.rand.NextBool(5))
            {
                Vector2 dir = Vector2.Normalize(-Projectile.velocity.RotatedByRandom(MathHelper.Pi / 5));
                float spd = Math.Max(4, Projectile.velocity.Length() / 2);
                new ElectricSpark(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), dir * spd, Color.DarkRed, Main.rand.NextFloat(0.75f, 1.25f), 40, true, Color.DarkRed).Spawn();
            }
        }

        public void Home(NPC target, float speed)
        {
            float desiredFlySpeedInPixelsPerFrame = speed;
            const float amountOfFramesToLerpBy = 15; // minimum of 1, please keep in full numbers even though it's a float!
            if (target.Alive())
            {
                Vector2 desiredVelocity = Projectile.SafeDirectionTo(target.Center) * desiredFlySpeedInPixelsPerFrame;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (HungryAI < 2 && Projectile.numHits == 0)
            {
                Projectile.velocity *= 1.5f;
                for (int i = 0; i < 20; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 2.5f);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.velocity *= 2f;
                    }
                    else
                    {
                        d.fadeIn = 1;
                        d.scale = 2f;
                    }
                    d.velocity += Projectile.velocity / 2;
                }
            }

            if (HungryAI == 5 && hit.Damage > 2)
            {
                for (int i = 0; i <= 8; i++)
                {
                    new ElectricSpark(target.Center, Projectile.velocity / 2 + Main.rand.NextVector2Circular(10, 10), Color.DarkRed, 1f, 45, true, Color.DarkRed).Spawn();
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (HungryAI == 2 || HungryAI == 3)
            {
                for (int i = 0; i < 20; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 100, Scale: 2.5f);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.velocity *= 2f;
                    }
                    else
                    {
                        d.fadeIn = 1;
                        d.scale = 2f;
                    }
                    d.velocity += Projectile.velocity / 2;
                }
            }
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.8f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }
        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Lerp(Color.DarkRed, Color.Black, 0.2f), Color.Transparent, completionRatio) * 0.7f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            if (HungryAI != 4 && HungryAI != 5)
            {
                ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
                FargoAssets.HarshNoise.Value.SetTexture1();
                PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 14);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];

            if (HungryAI == 5)
            {
                Texture2D chain = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/BossWeapons", "FleshHandHungryChain").Value;
                #region fucked up vanilla chain "physics" used by chain guillotines
                float x5 = Projectile.Center.X;
                float y5 = Projectile.Center.Y;
                float x6 = Projectile.velocity.X;
                float y6 = Projectile.velocity.Y;
                float num119 = (float)Math.Sqrt(x6 * x6 + y6 * y6);
                num119 = 4f / num119;
                if (Projectile.ai[0] == 0f)
                {
                    x5 -= Projectile.velocity.X * num119;
                    y5 -= Projectile.velocity.Y * num119;
                }
                else
                {
                    x5 += Projectile.velocity.X * num119;
                    y5 += Projectile.velocity.Y * num119;
                }

                Vector2 origin5 = new(x5, y5);
                x6 = owner.MountedCenter.X - origin5.X;
                y6 = owner.MountedCenter.Y - origin5.Y;
                float rotation20 = (float)Math.Atan2(y6, x6) - 1.57f;
                if (Projectile.alpha == 0)
                {
                    int num120 = -1;
                    if (Projectile.position.X + (Projectile.width / 2) < owner.MountedCenter.X)
                        num120 = 1;

                    if (owner.direction == 1)
                        owner.itemRotation = (float)Math.Atan2(y6 * num120, x6 * num120);
                    else owner.itemRotation = (float)Math.Atan2(y6 * num120, x6 * num120);
                }

                bool flag24 = true;
                while (flag24)
                {
                    float num121 = 0.85f;
                    float num122 = origin5.Distance(owner.MountedCenter);
                    float num123 = num122;
                    if ((double)num122 < chain.Height * 1.5)
                    {
                        flag24 = false;
                        continue;
                    }

                    if (float.IsNaN(num122))
                    {
                        flag24 = false;
                        continue;
                    }

                    num122 = chain.Height * num121 / num122;
                    x6 *= num122;
                    y6 *= num122;
                    origin5.X += x6;
                    origin5.Y += y6;
                    x6 = owner.MountedCenter.X - origin5.X;
                    y6 = owner.MountedCenter.Y - origin5.Y;
                    if (num123 > (chain.Height * 2))
                    {
                        for (int n = 0; n < 2; n++)
                        {
                            float num124 = 0.75f;
                            float num125 = ((n != 0) ? Math.Abs(owner.velocity.Y) : Math.Abs(owner.velocity.X));
                            if (num125 > 10f)
                                num125 = 10f;

                            num125 /= 10f;
                            num124 *= num125;
                            num125 = num123 / 80f;
                            if (num125 > 1f)
                                num125 = 1f;

                            num124 *= num125;
                            if (num124 < 0f)
                                num124 = 0f;

                            if (float.IsNaN(num124))
                                continue;

                            if (n == 0)
                            {
                                if (owner.velocity.X < 0f && Projectile.Center.X < owner.MountedCenter.X)
                                    y6 *= 1f - num124;

                                if (owner.velocity.X > 0f && Projectile.Center.X > owner.MountedCenter.X)
                                    y6 *= 1f - num124;
                            }
                            else
                            {
                                if (owner.velocity.Y < 0f && Projectile.Center.Y < owner.MountedCenter.Y)
                                    x6 *= 1f - num124;

                                if (owner.velocity.Y > 0f && Projectile.Center.Y > owner.MountedCenter.Y)
                                    x6 *= 1f - num124;
                            }
                        }
                    }

                    Color color29 = Lighting.GetColor(origin5.ToTileCoordinates());
                    Main.EntitySpriteDraw(chain, new Vector2(origin5.X - Main.screenPosition.X, origin5.Y - Main.screenPosition.Y), new Rectangle(0, 0, chain.Width, chain.Height), color29, rotation20, new Vector2(chain.Width * 0.5f, chain.Height * 0.5f), num121, SpriteEffects.None);
                }
                #endregion
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}