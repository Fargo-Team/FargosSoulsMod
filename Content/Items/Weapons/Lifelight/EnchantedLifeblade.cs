using System;
using System.Collections.Generic;
using Daybreak.Common.Rendering;
using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Primitives;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Core.AssetReferences.Assets.Effects;
using static FargowiltasSouls.Core.AssetReferences.Assets.Textures;

namespace FargowiltasSouls.Content.Items.Weapons.Lifelight
{
    public class EnchantedLifeblade : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.EnchantedLifeblade.KEY;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.BonusAttackSpeedMultiplier[Item.type] = 0.25f;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 80;
            Item.height = 80;
            Item.damage = 250;
            Item.knockBack = 12f;
            Item.useStyle = ItemUseStyleID.HiddenAnimation;
            Item.useAnimation = Item.useTime = 25;
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.shoot = ModContent.ProjectileType<EnchantedLifebladeProjectile>();

            Item.shootSpeed = 1f;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<LifelightBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class EnchantedLifebladeProjectile : ModProjectile
    {
        public bool Swinging = false;
        public bool FirstSwing = true;
        public float SlashOpacity = 0f;
        public float OutFactor;
        public float ForwardFactor;
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.EnchantedLifeblade.KEY;
        public static Asset<Texture2D> glowMask;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;

            if (!Main.dedServ)
                glowMask = FargoTexture.Content.Items.Weapons.Lifelight.EnchantedLifeblade_glow.Asset;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.Melee;

            Projectile.ownerHitCheck = true;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float FreezeTime => ref Projectile.ai[1];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float HitsLeft => ref Projectile.localAI[2];
        public override bool? CanDamage() => Swinging ? base.CanDamage() : false;
        public override bool? CanHitNPC(NPC target)
        {
            if (HitsLeft <= 0)
                return false;
            return base.CanHitNPC(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitsLeft--;

            if (hit.Damage > 2)
            {
                SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.LifebladeHit.Asset.WithPitchVariance(0.6f).WithVolumeScale(0.45f), Projectile.Center);
                for (int i = 0; i <= 8; i++)
                {
                    ParticleSpawnSettings p = new() { SpawnPosition = target.Center, Velocity = Projectile.velocity / 2 + Main.rand.NextVector2Circular(8, 8), DrawColor = Color.DeepPink, Lifetime = 45, Scale = new Vector2(0.33f, 1f) * 0.5f };
                    SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);
                    SparkParticleEmitter.SpawnGravitySpark(p with { DrawColor = Color.White * 0.5f}, 0.33f);
                }
            }

            FreezeTime = 4;
        }
        float Rotation = 0f;
        const int SwingTime = 100;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            float progress = ItemTime / SwingTime;
            progress %= 1;

            const float swingDuration = 0.15f;
            const float pauseDuration = 0.35f;

            const float prepEnd = 1 - (2 * swingDuration + pauseDuration);
            const float firstSwingEnd = prepEnd + swingDuration;
            const float pauseEnd = firstSwingEnd + pauseDuration;

            Projectile.Animate(5);

            if (FreezeTime > 0)
                FreezeTime--;

            if (!Swinging) // reset hits
                HitsLeft = 4;

            float increment = player.GetAttackSpeed(DamageClass.Melee) + player.FargoSouls().CachedAttackSpeed - 1f;

            float forwardDist = player.Distance(Main.MouseWorld);
            float forwardMax = 500;
            forwardDist = Math.Min(forwardDist, forwardMax);
            float outMult = MathF.Pow(forwardDist / forwardMax, 0.5f);

            if (progress < prepEnd / 2 && FirstSwing)
                increment *= 5f;

            ItemTime += increment * (FreezeTime <= 0 ? 1f : 0.25f);

            float maxAngle = MathHelper.PiOver2 * 1.5f;

            if (progress < prepEnd)
            {

                float lerp = 0.2f;
                lerp *= increment;
                SwingRotation = MathHelper.Lerp(SwingRotation, -maxAngle, 0.2f);
                Swinging = false;

                float animProgress = progress / prepEnd;
                Projectile.ResetLocalNPCHitImmunity();

                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);

                float outProgress = Math.Max((animProgress - 0.5f) / 0.5f, 0);
                OutFactor = MathF.Pow(outProgress, 0.5f);
            }
            else if (progress < firstSwingEnd)
            {
                float swingProgress = (progress - prepEnd) / swingDuration;
                if (swingProgress > 0.3f)
                {
                    if (!Swinging)
                    {
                        for (int i = 0; i < Projectile.oldPos.Length; i++)
                        {
                            Projectile.oldPos[i] = Projectile.position;
                        }
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.LifebladeSwing.Asset.WithPitchOffset(-0.75f + outMult).WithPitchVariance(0.2f), Projectile.Center);
                        SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.LifebladeRetract.Asset.WithPitchVariance(0.2f).WithVolumeScale(0.3f), Projectile.Center);
                        for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                        {
                            Projectile.oldPos[i] = Vector2.Zero;
                        }
                    }
                }
                OutFactor = 1f - swingProgress;
                SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);

                ForwardFactor = LumUtils.Convert01To010(swingProgress);
            }
            else if (progress < pauseEnd)
            {
                float animProgress = (progress - firstSwingEnd) / pauseDuration;
                SwingRotation = maxAngle;
                Swinging = false;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);

                float outProgress = Math.Max((animProgress - 0.5f) / 0.5f, 0);
                OutFactor = MathF.Pow(outProgress, 0.5f);
            }
            else
            {
                float swingProgress = (progress - pauseEnd) / swingDuration;
                if (swingProgress > 0.3f)
                {
                    if (!Swinging)
                    {
                        for (int i = 0; i < Projectile.oldPos.Length; i++)
                        {
                            Projectile.oldPos[i] = Projectile.position;
                        }
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.LifebladeSwing.Asset.WithPitchOffset(-0.75f + outMult).WithPitchVariance(0.2f), Projectile.Center);
                        SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.LifebladeRetract.Asset.WithPitchVariance(0.2f).WithVolumeScale(0.3f), Projectile.Center);
                        for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                        {
                            Projectile.oldPos[i] = Vector2.Zero;
                        }
                    }
                }
                SwingRotation = MathHelper.SmoothStep(maxAngle, -maxAngle * 0.8f, swingProgress);
                FirstSwing = false;

                OutFactor = 1f - swingProgress;

                ForwardFactor = LumUtils.Convert01To010(swingProgress);
            }

            bool manualStop = progress > firstSwingEnd && progress < pauseEnd || progress < prepEnd && !FirstSwing;
            if (player.channel && !player.WillSwapItemNextUse())
                manualStop = false;
            bool cancel = player.HeldItem == null || player.CannotUseItems();
            if (cancel || manualStop)
            {
                Projectile.Kill();
                return false;
            }
            Vector2 playerRotatedPoint = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Main.myPlayer == Projectile.owner && !Swinging)
            {
                Projectile.velocity = player.DirectionTo(Main.MouseWorld);
            }

            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;
            Projectile.rotation += SwingRotation * Projectile.direction;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            float offset = (70f + OutFactor * 100f * outMult) * Projectile.scale;

            Vector2 targetPos = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            targetPos += Projectile.velocity * ForwardFactor * (forwardDist - offset);

            float LerpAmount = 0.1f;
            if (Swinging) LerpAmount = MathHelper.Lerp(0.75f, 0.2f, SwingProgress);

            Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, LerpAmount);

            player.ChangeDir(Projectile.direction);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);

            Projectile.timeLeft = 2;
            //player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(player.itemAnimationMax);

            float swingProgress1 = (progress - prepEnd) / swingDuration;
            float swingProgress2 = (progress - pauseEnd) / swingDuration;
            if (Swinging && swingProgress1 < 0.75f)
            {
                SwingProgress += 0.05f;
                SwingVisual = MathHelper.Lerp(SwingVisual, 1f, 0.6f);
            }
            else
            {
                if (swingProgress2 < 0.75f && swingProgress2 > 0f)
                {
                    SwingProgress += 0.05f;
                    SwingVisual = MathHelper.Lerp(SwingVisual, 1f, 0.6f);
                }
                else
                    SwingVisual *= 0.9f;
                SwingProgress = 0.2f;
            }
            SwingTimer += SwingVisual;
            Timer++;
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float length = Math.Max(Projectile.width, Projectile.velocity.Length() * 2);
            float dummy = 0f;
            Vector2 offset = length * Projectile.rotation.ToRotationVector2();
            Vector2 end = Projectile.Center;
            Vector2 tip = Projectile.Center + offset;

            //doing a second check lerped between old and current pos to help it not skip over at higher scale
            Vector2 oldOffset = length * MathHelper.Lerp(Projectile.rotation, Projectile.oldRot[0], 0.5f).ToRotationVector2();
            Vector2 oldCenter = Vector2.Lerp(Projectile.position, Projectile.oldPosition, 0.5f) + Projectile.Size / 2f;
            Vector2 oldEnd = oldCenter;
            Vector2 oldTip = oldCenter + oldOffset;

            return (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy) 
                || Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), oldEnd, oldTip, 8f * Projectile.scale, ref dummy)) 
                ? true : base.Colliding(projHitbox, targetHitbox);
        }

        float SwingVisual = 0f;
        float SwingTimer = 0f;
        float Timer = 0f;
        float SwingProgress = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int height = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frame = height * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, frame, texture.Width, height);
            Vector2 origin = rectangle.Size() / 2f;

            Color color = Projectile.GetAlpha(lightColor);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float rotation = Projectile.rotation + MathHelper.PiOver2 / 2f;
            if (effects != SpriteEffects.None)
                rotation += MathHelper.PiOver2;

            Vector2 off = new Vector2((float)Math.Sin(Timer / 20f) * 7f, (float)Math.Sin(Timer / 21f) * 7f);

            if (SwingVisual > 0.1f)
            {
                Main.spriteBatch.End(out var sb);

                var eff = Shaders.Trails.LifebladeTrail.CreateAutoloadPass();
                eff.Parameters.NoiseTexture = Trails.PixieTrail.Asset.Value;
                eff.Parameters.Color2 = new Color(67, 32, 49, 155).ToVector4();
                eff.Parameters.Color1 = new Color(30, 19, 57, 55).ToVector4();
                eff.Parameters.ColorGlow = new Color(0, 0, 47, 0).ToVector4();
                eff.Parameters.Time = Timer / -20f;
                eff.Apply();

                var Target = ScreenspaceTargetPool.Shared.RentScaled(Main.graphics.GraphicsDevice, Main.ScreenSize, 0.5f);

                using (Target.Scope(clearColor: Color.Transparent))
                {
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, eff.Shader, Main.GameViewMatrix.ZoomMatrix);
                    var world = Matrix.Identity;
                    var view = Matrix.Identity;
                    var projection = Matrix.CreateOrthographicOffCenter(
                        0, Main.screenWidth / 2,
                        Main.screenHeight / 2, 0,
                        -500f, 500f);

                    List<Vector3> path = new();
                    for (int i = 0; i < Projectile.oldPos.Length; i++)
                    {
                        if (Projectile.oldPos[i] == Vector2.Zero) Projectile.oldPos[i] = Projectile.position;

                        path.Add(new Vector3(Projectile.oldPos[i] - Main.screenPosition + (Projectile.Size / 2f) + new Vector2(40, 0).RotatedBy(Projectile.oldRot[i]), 0));
                    }

                    var strip = TriangleStripBuilder.BuildStrip(path, width: 120f * SwingVisual, Color.HotPink.MultiplyRGBA(new(SwingVisual, SwingVisual, SwingVisual, SwingVisual)), smoothingSegments: 2, joinStyle: StripJoinStyle.Miter, textured: true);

                    SanePrimitiveRenderer.DrawMesh(
                        world, view, projection,
                        strip,
                        blendState: BlendState.AlphaBlend, effect: eff.Shader);
                }

                Main.spriteBatch.Restart(sb with { SamplerState = Main.DefaultSamplerState, TransformMatrix = FargoSoulsUtil.VanillaTransformationMatrix });

                Main.EntitySpriteDraw(Target.Target, Vector2.Zero + off, Target.Target.Bounds, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0);

                Main.spriteBatch.Restart(sb);

                var slashAsset = AdditiveTextures.VerticalSlash.Asset;
                var flareAsset = AdditiveTextures.LensFlash.Asset;

                float pr = ItemTime / SwingTime;
                pr %= 1;

                float visual = (SwingVisual - 0.5f) * 1.5f;

                if (SwingVisual > 0.25f)
                {
                    Main.EntitySpriteDraw(slashAsset.Value, Projectile.oldPos[1] + (Projectile.Size / 2) - Main.screenPosition + new Vector2(60, 0).RotatedBy(Projectile.rotation), slashAsset.Frame(), Color.HotPink.MultiplyRGBA(new(visual, visual, visual, 0f)), Projectile.oldRot[1], slashAsset.Size() / 2f, Projectile.scale * 1.5f, SpriteEffects.None, 0);
                    Main.EntitySpriteDraw(slashAsset.Value, Projectile.oldPos[1] + (Projectile.Size / 2) - Main.screenPosition + new Vector2(60, 0).RotatedBy(Projectile.rotation), slashAsset.Frame(), Color.HotPink.MultiplyRGBA(new(visual, visual, visual, 0f)), Projectile.oldRot[1], slashAsset.Size() / 2f, Projectile.scale * 1.5f, SpriteEffects.FlipVertically, 0);

                    Main.EntitySpriteDraw(flareAsset.Value, Projectile.Center - Main.screenPosition + new Vector2(60, 0).RotatedBy(Projectile.rotation), flareAsset.Frame(), Color.HotPink.MultiplyRGBA(new(visual, visual, visual, 0f)), 0f, flareAsset.Size() / 2f, Projectile.scale, SpriteEffects.FlipVertically, 0);
                }

                Target.Dispose();
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + off, new Microsoft.Xna.Framework.Rectangle?(rectangle), color, rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glowMask.Value, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY) + off, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, effects, 0);

            return false;
        }
    }
}