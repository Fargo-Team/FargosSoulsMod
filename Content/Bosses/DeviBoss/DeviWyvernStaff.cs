
using Fargowiltas.Content.Projectiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SolarEclipse;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Drawing;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviWyvernStaff : ModProjectile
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
        public ref float Variant => ref Projectile.ai[1];
        public ref float ItemTime => ref Projectile.localAI[1];
        public ref float SubTimer => ref Projectile.ai[2];

        public float ExtraRotation;
        public Vector2 LockVector;
        public int Side = 0;
        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        static float SmootherStep(float edge0, float edge1, float x)
        {
            x = MathHelper.Clamp(x, 0, 1);

            return MathHelper.Lerp(edge0, edge1, x * x * x * (x * (6.0f * x - 15.0f) + 10.0f));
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

            ItemTime++;

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
               
                bool p2 = npc.As<DeviBoss>().Phase > 1;

                int casts = WorldSavingSystem.MasochistModeReal ? 9 : 7;

                int startTime = 30;

                int swingTime = WorldSavingSystem.MasochistModeReal ? 42 : 54;

                var maxRot = MathHelper.PiOver2 * 1.7f;

                if (ItemTime < startTime)
                {
                    if (ItemTime < 3)
                        LockVector = npc.DirectionTo(p.Center);
                    else
                        LockVector = LockVector.RotateTowards(npc.DirectionTo(p.Center).ToRotation(), 0.08f);
                    if (Side == 0)
                        Side = LockVector.X.NonZeroSign();
                    ExtraRotation = SmootherStep(0f, -Side * maxRot, ItemTime / startTime);
                }
                else if (ItemTime < startTime + swingTime * casts)
                {
                    LockVector = LockVector.RotateTowards(npc.DirectionTo(p.Center).ToRotation(), 0.12f);

                    float swingTimer = (ItemTime - startTime) % swingTime;
                    float progress = swingTimer / swingTime;

                    float progressFrac = 0.65f;
                    float lerper = LumUtils.InverseLerp(0.5f - progressFrac / 2, 0.5f + progressFrac / 2, progress, true);
                    float oldRot = ExtraRotation;
                    ExtraRotation = SmootherStep(-Side * maxRot, Side * maxRot, lerper);

                    if (lerper > 0.4f && lerper < 0.6f)
                    {
                        Vector2 angularVelocity = ((Projectile.velocity.ToRotation() + ExtraRotation).ToRotationVector2() - (Projectile.velocity.ToRotation() + oldRot).ToRotationVector2()) * 7f;
                        angularVelocity += Projectile.velocity * 3f;
                        FeatherParticle par = new(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(1f, 1f) + angularVelocity, Color.White, 1, 44);
                        par.Spawn();
                    }

                    if (lerper < 0.6f)
                    {
                        var part = new SmokeCloudParticle(Projectile.Center + Projectile.width * (Projectile.velocity.ToRotation() + ExtraRotation).ToRotationVector2() / 2.1f, npc.velocity + Main.rand.NextVector2Circular(2f, 2f), Color.WhiteSmoke, 25, 0.35f * Projectile.scale, 1f);
                        part.Spawn();
                    }

                    if ((int)swingTimer == (int)(swingTime / 2)) // proj
                    {
                        SoundEngine.PlaySound(SoundID.Item60, Projectile.Center);
                        if (FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), Projectile.Center, (Projectile.velocity.ToRotation()).ToRotationVector2(), ModContent.ProjectileType<DeviWyvernShockwave>(), Projectile.damage, 1, Main.myPlayer, ai2: npc.whoAmI);
                        }
                    }

                    if (swingTimer == swingTime - 1)
                    {
                        Side *= -1;
                        Projectile.netUpdate = true;
                    }
                }
                else
                {
                    float extraTime = ItemTime - startTime - swingTime * casts;
                    Projectile.scale -= extraTime / 20f;
                    if (Projectile.scale <= 0f)
                    {
                        Projectile.Kill();
                    }
                }
            }
            else
            {
                Projectile.Kill();
                return false;
            }



            bool flip = false;
            Projectile.velocity = LockVector;
            Projectile.direction = LockVector.X.NonZeroSign();
            Projectile.velocity = Projectile.velocity.RotatedBy(ExtraRotation);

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
