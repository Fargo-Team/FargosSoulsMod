using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class HallowSword : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.HallowSword.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = Projectile.height = 10;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10; //only a 10 frame window where it hits anyways
            Projectile.DamageType = DamageClass.Summon;
        }

        public ref float AttackTimer => ref Projectile.ai[0];
        public ref float ReflectingTimer => ref Projectile.ai[1];
        public ref float SlashDist => ref Projectile.ai[2];
        public float SlashPosRot = -1;
        public float vel;
        const int reflectTime = 40;
        public int storedTarget = -1;

        public float AfterimageRotStart;
        public float AfterimageRotEnd;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(SlashPosRot);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            SlashPosRot = reader.Read();
        }

        public override bool? CanDamage() => AttackTimer <= 100 && AttackTimer > 90 ? base.CanDamage() : false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.whoAmI == Main.myPlayer && (!player.Alive() || !player.HasEffect<AncientHallowMinion>()))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            Projectile.originalDamage = AncientHallowEnchant.BaseDamage(player);
            if (Projectile.Distance(player.Center) > 2000)
                Projectile.Center = player.Center;

            // for the wizard exclusive sprite
            if (player.ForceEffect<AncientHallowMinion>())
                Projectile.localAI[0] = 1;
            else
                Projectile.localAI[0] = 0;

            Vector2 visualOffset = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * TextureAssets.Projectile[Type].Value.Width * Projectile.scale / 2;
            Vector2 visualCenter = Projectile.Center + visualOffset;
            Lighting.AddLight(visualCenter, 0.5f, 0.5f, 0.5f);

            const int damageCap = 999;
            const int cooldown = 900; //15s
            if (ReflectingTimer <= 0 && player.GetCooldown<AncientHallowMinion>() <= 0)
            {
                foreach (Projectile p in Main.projectile.Where(p => p.active && p.hostile && p.Distance(player.MountedCenter) < 80 && p.damage <= damageCap &&
                ProjectileLoader.CanDamage(p) != false && ProjectileLoader.CanHitPlayer(p, player) && FargoSoulsUtil.CanDeleteProjectile(p)))
                {
                    ReflectingTimer = reflectTime;

                    Projectile.velocity = Vector2.Zero;
                    Projectile.Center = p.Center + (p.DirectionTo(player.MountedCenter) * 40);
                    Projectile.rotation = AfterimageRotStart = Projectile.Center.AngleTo(p.Center) + MathHelper.Pi;
                    Projectile.rotation -= MathHelper.Pi * 0.9f * (-Math.Sign(Projectile.Center.X - player.Center.X));
                    AfterimageRotEnd = (Projectile.rotation - AfterimageRotStart + MathHelper.Pi + MathHelper.TwoPi) % MathHelper.TwoPi - MathHelper.Pi;

                    p.Kill();
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/parrynmuse") with { Volume = 0.6f }, p.Center);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, 20 * Projectile.Center.AngleTo(p.Center).ToRotationVector2(), ModContent.ProjectileType<HallowReflectStar>(), Projectile.damage * 2, Projectile.knockBack * 2, player.whoAmI);

                    player.SetCooldown<AncientHallowMinion>(cooldown);
                    if (player.ForceEffect<AncientHallowMinion>()) //wiz effect gives iframes
                    {
                        int iframes = player.longInvince ? 45 : 30;
                        player.immune = true;
                        player.immuneTime = Math.Max(player.immuneTime, iframes);
                        player.hurtCooldowns[0] = Math.Max(player.hurtCooldowns[0], iframes);
                        player.hurtCooldowns[1] = Math.Max(player.hurtCooldowns[1], iframes);
                    }

                    for (int i = 0; i < 10; i++)
                    {
                        ParticleSpawnSettings settings = new()
                        {
                            SpawnPosition = visualCenter,
                            Velocity = Main.rand.NextFloat(0f, 5f) * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi),
                            DrawColor = Color.Silver,
                            Scale = Vector2.One * Main.rand.NextFloat(1f, 1.6f),
                            Lifetime = 18,
                            Rotation = 0
                        };
                        SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                    }
                    break;
                }
            }

            if (ReflectingTimer > 0)
            {
                AttackTimer = 0;
                SlashPosRot = -1;
                ReflectingTimer--;
                return;
            }

            //todo: add semi-line of sight checks like prisma has
            NPC target = storedTarget > -1 ? Main.npc[storedTarget] : FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1600, false));
            if (target != null && target.Alive()) //attacking
            {
                storedTarget = target.whoAmI;
                if (AttackTimer == 0 && SlashPosRot == -1)
                    SetSlashValues();

                AttackTimer++;
                Vector2 rot = SlashDist * Vector2.UnitX.RotatedBy(SlashPosRot);
                Vector2 pos = target.Center + rot;
                Vector2 goal = target.Center - rot;

                if (AttackTimer < 90) //readying
                {
                    
                    //Vector2 yFloat = Vector2.UnitY * (Math.Abs(AttackTimer - 90) / 2);
                    SlashDist += MathHelper.Lerp(3, 0, AttackTimer / 90f);
                    float spd = 0.1f;
                    Movement(pos, visualCenter, spd);
                    Projectile.rotation = Projectile.rotation.AngleLerp(Projectile.Center.AngleTo(target.Center) + MathHelper.PiOver2, spd);
                }
                else if (AttackTimer <= 100) //slashing
                {
                    if (AttackTimer == 90)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_GoblinBomberThrow, visualCenter);
                        SoundEngine.PlaySound(SoundID.DD2_WitherBeastDeath with { Pitch = 0.5f }, visualCenter);
                    }

                    for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
                    {
                        if (AttackTimer == 90)
                            Projectile.oldPos[i] = Vector2.Zero;
                    }

                    //move between 2 points over 10 frames
                    Vector2 a = Projectile.Center;
                    Projectile.Center = Vector2.SmoothStep(pos, goal, (AttackTimer - 90) / 10) - visualOffset;
                    vel = (Projectile.Center - a).Length();
                    Projectile.rotation = (-rot).ToRotation() + MathHelper.PiOver2;
                }
                else if (AttackTimer < 120) //aftermath period
                {
                    float progress = (AttackTimer - 100) / 20;
                    Projectile.velocity = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2() * vel * 1f * MathF.Sin(MathF.PI * progress) * MathF.Pow(1f - progress, 1f);
                }
                else //reset
                {
                    SetSlashValues();
                    storedTarget = -1;
                }
            }
            else //idle
            {
                storedTarget = -1;
                //todo: real idle behavior
                Movement(player.MountedCenter - Vector2.UnitY * 100, visualCenter);
                AttackTimer = 0;
                SlashPosRot = -1;
                Projectile.rotation = Projectile.rotation.AngleLerp(0, 0.1f);
            }
        }

        public void SetSlashValues()
        {
            AttackTimer = 0;
            SlashDist = 120;
            if (Main.player[Projectile.owner] == Main.LocalPlayer)
                SlashPosRot = (SlashPosRot + MathHelper.Pi).ToRotationVector2().RotatedByRandom(MathHelper.Pi / 3f).ToRotation();
            Projectile.netUpdate = true;
        }

        public void Movement(Vector2 loc, Vector2 pos, float spd = 0.1f)
        {
            Vector2 vel = loc - pos;
            if (Vector2.Distance(loc, pos) < 1f)
                Projectile.velocity *= 0.25f;
            if (vel != Vector2.Zero)
            {
                if (vel.Length() < 1f)
                    Projectile.velocity = vel; //snap to position
                else Projectile.velocity = vel * spd;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int width = TextureAssets.Projectile[Type].Value.Width;
            float length = Math.Max(width, Projectile.velocity.Length() * 2);
            float dummy = 0f;
            Vector2 offset = length * Projectile.scale * (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2();
            Vector2 end = Projectile.Center;
            Vector2 tip = Projectile.Center + offset;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 16; i++)
            {
                Dust d = Dust.NewDustPerfect(Vector2.Lerp(target.Center, Projectile.Center, 0.5f), DustID.SparkForLightDisc, newColor: Color.White, Scale: 1.5f);
                d.alpha = 100;
                d.velocity += Vector2.UnitX.RotatedBy(Projectile.rotation - MathHelper.PiOver2) * 5;
            }

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
            {
                PositionInWorld = target.Center
            });
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool force = Projectile.localAI[0] == 1;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Texture2D value = force ? FargoTexture.Content.Projectiles.Weapons.Minions.HallowSwordWizard.Asset.Value : TextureAssets.Projectile[Type].Value;
            Texture2D glowValue = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/Minions/" + "HallowSword" + (force ? "Wizard" : "") + "_glow").Value;
            Vector2 offset = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * value.Width * Projectile.scale / 2;
            pos += offset;
            Vector2 origin = value.Size() / 2f;
            float scale = Projectile.scale;
            float rot = Projectile.rotation - MathHelper.PiOver2;

            //deflect afterimages
            const float slashTime = 5;
            float fade = (float)(ReflectingTimer + slashTime - reflectTime) / slashTime;
            Color fadeColor = Color.Lerp(Color.Transparent, Color.Silver with { A = 0 }, fade);
            if (ReflectingTimer >= reflectTime - slashTime)
            {
                const int SlashImages = 100; //lol
                for (int i = 0; i < SlashImages; i++)
                {
                    float frac = 1 - (float)i / SlashImages;
                    float angle = AfterimageRotStart + AfterimageRotEnd * frac;
                    Vector2 imagePos = Projectile.Center - Main.screenPosition + (angle - MathHelper.PiOver2).ToRotationVector2() * value.Width * Projectile.scale / 2;
                    float imageRot = angle - MathHelper.PiOver2;
                    Color imageColor = Color.Lerp(Color.Transparent, fadeColor, frac);
                    Main.EntitySpriteDraw(glowValue, imagePos, null, imageColor, imageRot, origin, scale, SpriteEffects.None, 0);
                }
            }

            //normal slash afterimages
            if (AttackTimer < 120 && AttackTimer >= 90)
            {
                int length = ProjectileID.Sets.TrailCacheLength[Type];
                for (int i = 0; i < length; i++)
                {
                    Color oldColor = Color.Silver * ((float)(length - i) / length);
                    Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2 + offset;
                    float oldRot = Projectile.oldRot[i] - MathHelper.PiOver2;
                    Main.spriteBatch.Draw(value, oldPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), value.Bounds, oldColor, oldRot, value.Size() / 2, scale, SpriteEffects.None, 0);
                }
            }

            Main.EntitySpriteDraw(value, pos, null, lightColor, rot, origin, scale, SpriteEffects.None, 0);

            float glowmult = (Main.player[Projectile.owner].GetCooldown<AncientHallowMinion>() == 0 || ReflectingTimer > 0) ? 1 : 0;
            Color glow = Projectile.GetAlpha(Color.White) * glowmult;
            Main.EntitySpriteDraw(glowValue, pos, null, glow, rot, origin, scale, SpriteEffects.None, 0);

            return false;
        }
    }
}