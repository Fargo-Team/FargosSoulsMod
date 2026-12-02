using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Daybreak.Common.Mathematics;
using Fargowiltas.Common.Configs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Minions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public abstract class OrganMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            Main.projPet[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        internal int targetIndex = -1;

        public override bool PreAI()
        {
            if (!Main.player[Projectile.owner].HasBuff<OrganPileBuff>())
            {
                Projectile.Kill();
            }
            Projectile.timeLeft++;
            targetIndex = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1500, true, center: Main.player[Projectile.owner].Center);

            return base.PreAI();
        }

        public override void PostAI()
        {
            if (Projectile.frameCounter++ >= 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                {
                    Projectile.frame = 0;
                }
            }

            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI && p.owner == Projectile.owner))
            {
                if (p.Center.Distance(Projectile.Center) < Projectile.width)
                {
                    if (Projectile.position.X < p.position.X)
                        Projectile.velocity.X -= 0.3f;
                    else Projectile.velocity.X += 0.3f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
    }

    public class OrganPileHeart : OrganMinion
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.OrganPileHeart.KEY;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Vector2 targetPos = targetIndex != -1 ? Main.npc[targetIndex].Center : owner.Center - (owner.direction * 40 * (Projectile.minionPos + 1) * Vector2.UnitX);
            // far away? just fly
            float distToOwner = Projectile.Distance(owner.Center);
            if (distToOwner >= 2400)
            {
                Projectile.ai[1] = 0;
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                return;
            }
            else if (Projectile.Distance(owner.Center) >= 1000 || (targetIndex == -1 && Projectile.Distance(owner.Center) >= 360))
            {
                Projectile.ai[1] = 0;
                Projectile.ai[0] = 1;
            }
            else if (targetIndex != -1 && Projectile.Center.Y - 50 > targetPos.Y && Projectile.ai[2] == 1) //ai2 means it just jumped
            {
                float dist = (targetPos.Y - Projectile.Center.Y) * -1;
                Projectile.velocity.Y = Math.Max(dist * -0.04f, -14);
            }
            Projectile.ai[2] = 0;

            if (Projectile.ai[0] == 1)
            {
                Projectile.velocity = 12f * Projectile.SafeDirectionTo(owner.Center);
                Projectile.velocity.RotatedBy(Projectile.Center.AngleTo(owner.Center));
                Projectile.rotation += Projectile.velocity.X * 0.05f;
                Projectile.tileCollide = false;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkSlime, Alpha: 120, Scale: 1f).noGravity = true;

                if (Projectile.Distance(owner.Center) <= 150 || Projectile.ai[1] > 0)
                {
                    if (Projectile.ai[1] > 3)
                        Projectile.velocity *= 0.5f;
                    if (Projectile.ai[1]++ >= 10)
                        Projectile.ai[0] = 0;
                }
                else Projectile.ai[1] = 0;

                return;
            }
            else Projectile.tileCollide = true;

            Projectile.velocity.X = 0.03f * (targetPos.X - Projectile.Center.X);
            float speedCap = 5f;
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -speedCap, speedCap);
            Projectile.velocity.Y += 0.2f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;

            int chargeTime = 60;
            int attackDelay = 12;
            if (targetIndex != -1 && Projectile.ai[1]++ >= chargeTime)
            {
                if (Projectile.ai[1] % attackDelay == 0)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PinkSlime, Scale: 0.7f);
                    }
                    if (Main.myPlayer == Projectile.owner)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<OrganHeartShockwave>(), Projectile.damage, 2f, Projectile.owner, Projectile.identity);
                    }
                }

                if (Projectile.ai[1] >= chargeTime + (3 * attackDelay))
                    Projectile.ai[1] = 0;


            }
            if (targetIndex == -1 || Projectile.Distance(targetPos) >= 150)
            {
                if (Projectile.ai[1] > chargeTime)
                    Projectile.ai[1] = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.frame = 0;
            if (Projectile.ai[1] >= 60)
            {
                Projectile.frame = 1 + (int)(MathF.Floor((Projectile.ai[1] - 60) / 6f) % 3);
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.Y == 0 && Projectile.ai[0] == 0)
            {
                Projectile.ai[2] = 1;
                Projectile.velocity.Y -= MathF.Max(MathF.Abs(Projectile.velocity.X) * 0.85f, 3f);

                for (int i = 0; i < 5; i++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PinkSlime, Scale: 0.5f);
                }
            }
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            Vector2 targetPos = targetIndex != -1 ? Main.npc[targetIndex].Center : Main.player[Projectile.owner].Center;
            fallThrough = targetPos.Y > Projectile.position.Y + Projectile.height;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
    }

    public class OrganPileBrain : OrganMinion
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.OrganPileBrain.KEY;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = false;
        }

        public static float HoverDistance => 300;
        public static float ChargeDelay => 90f;
        public static float TimeToCharge => 60f;
        public static float DistanceBuffer => 150f;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            NPC target = targetIndex == -1 ? null : Main.npc[targetIndex];
            Vector2 idlePos = target != null ? target.Center + HoverDistance * target.AngleTo(Projectile.Center).ToRotationVector2() 
                : owner.Center - owner.direction * 40 * (Projectile.minionPos + 1) * Vector2.UnitX - 40 * Vector2.UnitY;
            Vector2 targetDir = target != null ? target.Center : owner.Center;

            if (Projectile.Distance(owner.Center) >= 2400)
            {
                Projectile.ai[1] = 0;
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, idlePos, Projectile.velocity, 0.2f, 0.2f);
            float len = Projectile.velocity.Length();
            if (len < 0.1f)
            {
                Projectile.velocity = Vector2.Zero;
            }
            else
            {
                Projectile.spriteDirection = (int)Projectile.HorizontalDirectionTo(targetDir);
            }

            if (target != null)
            {
                float dist = Projectile.Distance(target.Center);
                if (dist <= HoverDistance + DistanceBuffer)
                {
                    Projectile.ai[1]++;
                }
                if (Projectile.ai[1] >= ChargeDelay + TimeToCharge)
                {
                    Vector2 rotVector = Projectile.Center.AngleTo(target.Center).ToRotationVector2();
                    SoundEngine.PlaySound(SoundID.Item91, Projectile.Center);
                    if (Main.myPlayer == Projectile.owner)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, 15f * rotVector, ModContent.ProjectileType<OrganBrainBolt>(), (int)(2f * Projectile.damage), 1f, Projectile.owner);
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        new ElectricSpark(Projectile.Center, Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(3, 7),
                            Color.Cyan, Main.rand.NextFloat(0.7f, 1f), Main.rand.Next(90, 120), true, Color.Cyan).Spawn();
                    }

                    Projectile.velocity = -7f * rotVector;
                    Projectile.ai[1] = 0;
                }
                else if (Projectile.ai[1] >= ChargeDelay)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        new ElectricSpark(Projectile.Center, Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(1, 2.5f),
                            Color.Cyan, Main.rand.NextFloat(0.2f, 0.5f), Main.rand.Next(60, 90), true, Color.Cyan).Spawn();
                    }

                    if (Projectile.ai[1] == ChargeDelay)
                        SoundEngine.PlaySound(SoundID.Item132, Projectile.Center);
                }
            }
            else if (Projectile.ai[1] >= ChargeDelay)
                Projectile.ai[1] = ChargeDelay - 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> tex2D = TextureAssets.Projectile[Type];
            bool charging = Projectile.ai[1] > ChargeDelay;
            int frameX = charging ? 1 : 0;
            Rectangle frame = tex2D.Frame(2, Main.projFrames[Type], frameX, Projectile.frame);
            if (frameX == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.Cyan with { A = 0 }, tex2D.Value, Projectile.Center + 2 * Vector2.UnitX.RotatedBy(MathHelper.PiOver2 * i), frame: frame);
                }
            }
            Color drawColor = charging ? Color.White with { A = 50 } : lightColor;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, drawColor, tex2D.Value, frame: frame);
            return false;
        }
    }

    public class OrganPileStomach : OrganMinion
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.OrganPileStomach.KEY;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public static float ChargeDelay => 150f;
        public static float TimeToCharge => 20f;

        Vector2 scale = Vector2.One;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            NPC target = targetIndex == -1 ? null : Main.npc[targetIndex];
            Vector2 targetPos = owner.Center - owner.direction * 40 * (Projectile.minionPos + 1) * Vector2.UnitX;

            // teleport if too far away
            if (Projectile.Distance(owner.Center) >= 2400)
            {
                Projectile.ai[2] = 0;
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                return;
            }
            else if (Projectile.Distance(owner.Center) >= 1000 || (Projectile.Center.Y - 160 > targetPos.Y))
            {
                Projectile.ai[2] = 0;
                Projectile.ai[0] = 1;
            }

            if (Projectile.ai[0] == 1)
            {
                Projectile.velocity = 15f * Projectile.SafeDirectionTo(owner.Center);
                Projectile.velocity.RotatedBy(Projectile.Center.AngleTo(owner.Center));
                Projectile.rotation += Projectile.velocity.X * 0.05f;
                Projectile.tileCollide = false;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Alpha: 120, Scale: 1.3f).noGravity = true;

                if (Projectile.Distance(owner.Center) <= 150 || Projectile.ai[2] > 0)
                {
                    if (Projectile.ai[2] > 3)
                        Projectile.velocity *= 0.5f;
                    if (Projectile.ai[2]++ >= 10)
                        Projectile.ai[0] = 0;
                }
                else Projectile.ai[2] = 0;

                return;
            }
            else Projectile.tileCollide = true;

            Projectile.velocity.Y += 0.3f;
            float speedCap = 0.02f * MathF.Abs(targetPos.X - Projectile.Center.X);
            Projectile.velocity.X += 0.2f * Projectile.HorizontalDirectionTo(targetPos);
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -speedCap, speedCap);
            Projectile.rotation += 0.05f * Projectile.velocity.X;

            if (target != null)
            {
                if (Projectile.ai[1]++ >= ChargeDelay + TimeToCharge)
                {
                    if (Main.myPlayer == Projectile.owner)
                    {
                        Vector2 shootPos = target.Center + target.velocity;
                        Vector2 startPos = Projectile.Center;
                        float terminalVelocity = 7f;
                        float yVelocity = -terminalVelocity;
                        if (shootPos.Y < startPos.Y)
                        {
                            yVelocity += (shootPos.Y - startPos.Y) / 48f;
                        }

                        float gravity = 0.3f;
                        float xDiff = shootPos.X - startPos.X;
                        float yDiff = shootPos.Y - startPos.Y;
                        float sqrt = yVelocity * yVelocity + 2 * gravity * yDiff;
                        if (sqrt < 0)
                        {
                            sqrt = 1;
                        }
                        float time = (-yVelocity + MathF.Sqrt(sqrt)) / -gravity;
                        float x = xDiff / time;
                        for (int i = -1; i <= 1; i++)
                        {
                            int rand = 1;
                            float factor = 0.5f;
                            float randX = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                            float randY = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                            Vector2 velocity = new(-x + randX, yVelocity + randY);
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), startPos, velocity, ModContent.ProjectileType<OrganStomachBile>(), Projectile.damage, 0f, Projectile.owner, Projectile.Center.Y);
                        }
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        Gore.NewGore(Projectile.Center, 2 * (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2(), Main.rand.NextFromList([GoreID.OgreSpit1, GoreID.OgreSpit2, GoreID.OgreSpit3]));
                    }
                    SoundEngine.PlaySound(SoundID.NPCDeath13, Projectile.Center);
                    scale = Vector2.One;
                    Projectile.ai[1] = 0;
                }
                else if (Projectile.ai[1] >= ChargeDelay)
                {
                    float scalar = 0.3f * ((Projectile.ai[1] - ChargeDelay) / TimeToCharge);
                    scale = new Vector2(1f + scalar, 1f - scalar);
                }
            }
            else
            {
                scale = Vector2.One;
                if (Projectile.ai[1] >= ChargeDelay)
                    Projectile.ai[1] = ChargeDelay - 1;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> tex2D = TextureAssets.Projectile[Type];
            int frameX = Projectile.ai[1] >= 0.75f * ChargeDelay ? 1 : 0;
            Rectangle frame = tex2D.Frame(2, Main.projFrames[Type], frameX, Projectile.frame);


            Vector2 origin = frame.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(tex2D.Value, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, Projectile.GetAlpha(lightColor),
                    Projectile.rotation, origin, scale, spriteEffects, 0);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.Y == 0 && Projectile.ai[0] == 0)
            {
                Projectile.velocity.Y -= MathF.Max(MathF.Abs(Projectile.velocity.X) * 0.85f, 4f);

                for (int i = 0; i < 3; i++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood);
                }
            }
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = Main.player[Projectile.owner].Center.Y > Projectile.position.Y + Projectile.height;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
    }

    public class OrganHeartShockwave : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.GlowRingHollow.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        public static int Duration => 20;
        public static int BaseRadius => 32;
        public override void SetDefaults()
        {
            Projectile.width = BaseRadius;
            Projectile.height = BaseRadius;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Duration;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            AIType = ProjectileID.Bullet;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
            Projectile.FargoSouls().CanSplit = false;

            Projectile.scale = 0.1f;

        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.NPCHit13 with { Pitch = -0.3f, Volume = 0.5f }, Projectile.Center);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Projectile.Distance(FargoSoulsUtil.ClosestPointInHitbox(targetHitbox, Projectile.Center)) < projHitbox.Width / 2;

        public static Color tungstenColor => new(276, 10, 178);
        public override Color? GetAlpha(Color lightColor)
        {
            return tungstenColor * Projectile.Opacity * (Main.mouseTextColor / 255f) * 0.9f;
        }
        public override void AI()
        {
            Projectile heart = Main.projectile.FirstOrDefault(p => p.active && p.identity == Projectile.ai[0]);
            if (heart == null)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = heart.Center;

            Projectile.position = Projectile.Center;
            float lerper = 1f - (float)Projectile.timeLeft / Duration;
            Projectile.scale = MathHelper.Lerp(0.1f, 6f, MathF.Pow(lerper, 0.5f));
            Projectile.width = Projectile.height = (int)(BaseRadius * Projectile.scale);
            Projectile.Center = Projectile.position;

            Projectile.Opacity = 0.4f + (float)Projectile.timeLeft / (float)Duration;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.numHits + 1 > 0)
                modifiers.FinalDamage *= 1f / (Projectile.numHits + 1f);
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.TungstenShockwaveShader.Parameters> TungstenShockwaveShader;
        public override bool PreDraw(ref Color lightColor)
        {
            Color darkColor = Color.Black;
            Color mediumColor = tungstenColor;
            Color lightColor2 = Color.Lerp(mediumColor, Color.White, 0.6f);

            Vector2 auraPos = Projectile.Center;
            float radius = Projectile.width / 2;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.HoneycombNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity * ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            TungstenShockwaveShader ??= ShaderEffect.Projectiles.TungstenShockwaveShader.CreateAutoloadPass();
            TungstenShockwaveShader.Parameters.colorMult = 7.35f;
            TungstenShockwaveShader.Parameters.time = Main.GlobalTimeWrappedHourly;
            TungstenShockwaveShader.Parameters.radius = radius;
            TungstenShockwaveShader.Parameters.anchorPoint = auraPos;
            TungstenShockwaveShader.Parameters.screenPosition = Main.screenPosition;
            TungstenShockwaveShader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            TungstenShockwaveShader.Parameters.maxOpacity = maxOpacity;
            TungstenShockwaveShader.Parameters.darkColor = darkColor.ToVector4();
            TungstenShockwaveShader.Parameters.midColor = mediumColor.ToVector4();
            TungstenShockwaveShader.Parameters.lightColor = lightColor2.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, TungstenShockwaveShader.Shader, Main.GameViewMatrix.TransformationMatrix);

            TungstenShockwaveShader.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }

    public class OrganBrainBolt : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ThunderSpearShot);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.MinionShot[Type] = true;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ThunderSpearShot];
        }

        public int spawnedDamage;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.penetrate = 6;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (Projectile.IsFinalExtraUpdate())
            {
                if (Projectile.frameCounter++ >= 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                }
            }

            if (!Projectile.tileCollide && !Collision.SolidTiles(Projectile.position, Projectile.width, Projectile.height))
                Projectile.tileCollide = true;

            Projectile.rotation = Projectile.velocity.ToRotation();

            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.8f);
            if (Main.rand.NextBool(2))
            {
                int type = DustID.Electric;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, type, Alpha: 150, Scale: 0.8f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.velocity -= Projectile.velocity / 5;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 120);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 1; i < length; i++)
            {
                int oldFrameY = Projectile.frame; // Math.Abs(Projectile.frame + (Projectile.frameCounter - i) % Main.projFrames[Type]) * sizeY;
                Rectangle oldRect = new(0, oldFrameY, texture.Width, sizeY);

                Color oldColor = Color.White * Projectile.Opacity * 0.75f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition, oldRect, Projectile.GetAlpha(oldColor), oldRot, oldRect.Size() / 2, Projectile.scale, spriteEffects, 0);
            }

            int frameY = Projectile.frame * sizeY;
            Rectangle rect = new(0, frameY, texture.Width, sizeY);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, rect.Size() / 2, Projectile.scale, spriteEffects, 0);

            return false;
        }
    }

    public class OrganStomachBile : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.OrganPileBile.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;

            Projectile.extraUpdates = 1;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.3f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.IsFinalExtraUpdate())
            {
                if (Projectile.frameCounter++ > 4)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = 0;
                }
            }

            // enable collision once past its starting y-pos
            if (Projectile.Center.Y >= Projectile.ai[0])
                Projectile.tileCollide = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int sizeY = texture.Height() / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 1; i < length; i++)
            {
                int oldFrameY = Math.Abs(Projectile.frame + (Projectile.frameCounter - i) % Main.projFrames[Type]) * sizeY;
                Rectangle oldRect = new(0, oldFrameY, texture.Width(), sizeY);

                Color oldColor = Color.White * Projectile.Opacity * 0.75f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture.Value, oldPos - Main.screenPosition, oldRect, Projectile.GetAlpha(oldColor), oldRot, oldRect.Size() / 2, Projectile.scale, spriteEffects, 0);
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 5; i++)
            {
                Gore.NewGore(target.Center, Vector2.Zero, Main.rand.NextFromList([GoreID.OgreSpit1, GoreID.OgreSpit2, GoreID.OgreSpit3]));
            }
            SoundEngine.PlaySound(SoundID.NPCDeath9, Projectile.Center);

            target.AddBuff(BuffID.Poisoned, 180);
            base.OnHitNPC(target, hit, damageDone);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return base.OnTileCollide(oldVelocity);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Gore.NewGore(Projectile.Center, 2 * Projectile.velocity.SafeNormalize(Vector2.Zero), Main.rand.NextFromList([GoreID.OgreSpit1, GoreID.OgreSpit2, GoreID.OgreSpit3]));
            }
            SoundEngine.PlaySound(SoundID.NPCDeath9, Projectile.Center);
            base.OnKill(timeLeft);
        }
    }
}
