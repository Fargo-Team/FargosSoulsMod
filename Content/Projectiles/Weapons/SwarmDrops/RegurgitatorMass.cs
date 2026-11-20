 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Verlet;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RegurgitatorMass : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.RegurgitatorHungry.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
            ProjectileID.Sets.TrailingMode[Type] = 2;

            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 960;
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
        public List<VerletSegment> VerletChain;
        public const int ChainLength = 12;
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
            Projectile regurg = FargoSoulsUtil.ProjectileExists(Projectile.ai[1], ModContent.ProjectileType<RegurgitatorHeld>());
            Vector2 regurgpos = regurg == null ? owner.Center : regurg.Center + regurg.velocity + new Vector2(-20, regurg.direction * 22).RotatedBy(regurg.rotation);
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

                    if (Timer < 30 && Projectile.numHits < 1 && target.Alive())
                    {
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.AngleTo(target.Center), 0.04f);
                        Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
                    }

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

                    if (VerletChain == null || VerletChain.Count < ChainLength)
                    {
                        VerletChain = new List<VerletSegment>(ChainLength);
                        for (int i = 0; i < ChainLength; i++)
                        {
                            VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);
                            VerletChain.Add(segment);
                        }

                        VerletChain[0].Locked = true;
                        VerletChain[VerletChain.Count - 1].Locked = true;
                    }
                    VerletChain[0].oldPosition = VerletChain[0].Position;
                    VerletChain[0].Position = regurgpos;
                    VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
                    VerletChain[VerletChain.Count - 1].Position = Projectile.Center + Projectile.velocity;
                    VerletChain = VerletSegment.VerletSimulation(VerletChain, 5, 1);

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

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (HungryAI != 4 && HungryAI != 5)
            {
                Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
                Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

                Shader.Apply();

                Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
                Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.HarshNoise.Asset.Value;
                Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

                FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 14);
            }


            if (HungryAI == 5 && VerletChain != null)
            {
                Texture2D chain = FargoTexture.Content.Projectiles.Weapons.BossWeapons.FleshHandHungryChain.Asset.Value;
                for (int i = 0; i <= VerletChain.Count - 1; i++)
                {
                    Vector2 position = VerletChain[i].Position;
                    float rotation = i == VerletChain.Count - 1 ? VerletChain[i].Position.AngleFrom(VerletChain[i - 1].Position) : VerletChain[i].Position.AngleTo(VerletChain[i + 1].Position);
                    Color light = Lighting.GetColor(position.ToTileCoordinates());
                    Vector2 scale = new(Projectile.scale);
                    Vector2 offset = Vector2.Zero;

                    if (i != VerletChain.Count - 1)
                    {
                        float height = chain.Height * (Projectile.scale);
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i + 1].Position) - height;
                        if (i == 0)
                            offset = (emptyspace + height) / height * 16 * Vector2.UnitX.RotatedBy(rotation);
                        scale.Y *= ((emptyspace + height) / height) + .05f;
                    }
                    else
                    {
                        float height = chain.Height * Projectile.scale;
                        float emptyspace = VerletChain[i].Position.Distance(VerletChain[i - 1].Position) - height;
                        offset = (emptyspace + height) / height * -16 * Vector2.UnitX.RotatedBy(rotation);
                        scale.Y *= ((emptyspace + height) / height) + .05f;
                    }

                    Main.EntitySpriteDraw(chain, position + offset - Main.screenPosition, null, light, rotation + MathHelper.PiOver2, chain.Size() / 2, scale, SpriteEffects.None);
                }
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}