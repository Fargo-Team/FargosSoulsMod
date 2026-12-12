
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviHeartStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 12;
        public override void SetDefaults()
        {
            Projectile.width = Size;
            Projectile.height = Size;
            //Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.scale = 0f;
        }
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float ItemTime => ref Projectile.ai[1];
        public ref float SubTimer => ref Projectile.ai[2];

        public int SpawnTime = 0;
        public int AnimationTime = 0;
        public float ExtraRotation;
        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        public override bool PreAI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return false;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([ModContent.NPCType<DeviBoss>()]) || !npc.HasPlayerTarget)
            {
                Projectile.Kill();
                return false;
            }

            if (Projectile.scale < 1f)
                Projectile.scale += 0.05f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 10;

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {

                Projectile.velocity = playerRotatedPoint.DirectionTo(p.Center);
                Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
                bool p2 = (npc.ModNPC as DeviBoss)?.Phase > 1;
                int casts = p2 ? 4 : 3;
                void HeartCast(int side)
                {
                    AnimationTime = 14;
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartCast, Projectile.Center);

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 spawnVel = Projectile.DirectionTo(p.Center) * 24f;
                        int boost = 0;
                        if (ModeHandler.EternityMode)
                            boost += 1;
                        if (ModeHandler.MasochistMode)
                            boost += 1;

                        int hearts = 5 + boost;
                        Projectile.NewProjectile(npc.GetSource_FromThis(), Projectile.Center, spawnVel, ModContent.ProjectileType<BlowKissHeart>(), Projectile.damage, 0f, Main.myPlayer, side, hearts, npc.target);
                    }
                }
                if (++SpawnTime < 5)
                {

                }
                else
                {
                    if (ItemTime < 25)
                    {
                        if (SubTimer < casts)
                        {
                            for (int i = 0; i < 3; i++)
                            {
                                ParticleSpawnSettings settings = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = Main.rand.NextVector2Circular(4, 4) + npc.velocity, DrawColor = Color.Red, Scale = Vector2.One / 2, Lifetime = 15, Rotation = 0 };
                                SparkleParticleEmitter.SpawnSmallSparkleWithBloom(settings, rotationSpeed: 0, bloomColor: Color.White);
                            }
                        }
                        else
                        {
                            Projectile.scale = ItemTime / 25f;
                            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);
                        }
                    }
                    if (--ItemTime < 0)
                    {
                        npc.netUpdate = true;
                        ItemTime = p2 ? 120 : ModeHandler.MasochistMode ? 65 : 75;
                        if (++SubTimer > casts)
                        {
                            Projectile.Kill();
                            return false;
                        }
                        else
                        {
                            int side = SubTimer % 2 == 0 ? 1 : -1;
                            HeartCast(side);
                        }
                    }

                    if (p2 && ItemTime == 90)
                    {
                        int side = SubTimer % 2 == 0 ? 1 : -1;
                        side *= -1;
                        HeartCast(side);
                    }
                }
            }
            else
            {
                Projectile.Kill();
                return false;
            }



            bool flip = false;

            if (AnimationTime > 0)
            {
                AnimationTime--;
                ExtraRotation += MathHelper.PiOver2 * 0.22f * MathF.Pow(AnimationTime / 14f, 2f);
            }
            else
            {
                ExtraRotation *= 0.93f;
            }
            Projectile.velocity = Projectile.velocity.RotatedBy(ExtraRotation * -Projectile.direction);
            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;

            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = 72f * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            npc.direction = Projectile.direction;

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var spef = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            var color = Projectile.GetAlpha(lightColor);
            float rotation = Projectile.rotation;
            var staffRot = rotation + (Projectile.spriteDirection < 0 ? -1 : 1) * MathHelper.PiOver4;

            var center = Projectile.GetDrawPosition();

            var staffTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.Asset.Value;
            var staffGlowTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand_glow.Asset.Value;

            int staffWidth = staffTex.Width / 4;
            int staffHeight = staffTex.Height / 6;
            var staffFrame = new Rectangle(0, 0, staffWidth, staffHeight);

            var staffCenter = center - Projectile.rotation.ToRotationVector2() * 76 * Projectile.scale;
            Vector2 staffOrigin = Projectile.spriteDirection == -1 ? Vector2.UnitY * 0 : Vector2.UnitY * staffFrame.Height;

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            return false;
        }
    }
}
