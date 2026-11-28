
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviDeathrayStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 170;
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
        public float LockAngle;
        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        float len = 0;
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
                Projectile.scale += 0.025f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            float offsetLength = 0;

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                if (ItemTime < 0)
                {
                    Projectile.direction = Projectile.spriteDirection = npc.localAI[1].ToRotationVector2().X.NonZeroSign();
                    if (Projectile.velocity == Vector2.Zero)
                        Projectile.velocity = -Vector2.UnitY;
                   

                    float ler = 60;
                    if (ItemTime > -ler)
                    {
                        LockAngle = npc.localAI[1];
                        len = MathHelper.SmoothStep(60, 0, 1f + ItemTime / ler);
                        float offsetLerper = MathHelper.SmoothStep(0, 1, 1f + ItemTime / ler);

                        float dif = FargoSoulsUtil.RotationDifference(-Vector2.UnitY, (LockAngle - MathHelper.PiOver2).ToRotationVector2() * Projectile.direction);
                        Projectile.velocity = (-Vector2.UnitY).RotatedBy(dif * offsetLerper);
                    }
                        
                    else
                    {
                        LockAngle = -Vector2.UnitY.ToRotation();
                        len = MathHelper.Lerp(len, 60, 0.05f);
                        Projectile.velocity = Projectile.velocity.RotateTowards(-Vector2.UnitY.ToRotation(), 1f);
                        
                    }
                        

                    offsetLength = len;
                }
                else
                {
                    LockAngle = npc.localAI[1];
                    Projectile.direction = Projectile.spriteDirection = npc.localAI[1].ToRotationVector2().X.NonZeroSign();
                    float offsetLerper = ItemTime / 40f;

                    int maxTime = 60 * 5 - 100;
                    if (ItemTime > maxTime)
                    {
                        offsetLerper = 1f - (ItemTime - maxTime) / 10f;
                        Projectile.scale = offsetLerper;
                        if (offsetLerper <= 0f)
                        {
                            Projectile.Kill();
                        }
                    }

                    offsetLerper = MathHelper.SmoothStep(0, 1, offsetLerper);
                    offsetLength = MathHelper.Lerp(len, 20f, offsetLerper);
                    Projectile.velocity = (LockAngle - MathHelper.PiOver2).ToRotationVector2() * Projectile.direction;
                }
                    
            }
            else
            {
                Projectile.Kill();
                return false;
            }

            float increment = 1;
            ItemTime += increment;

            bool flip = false;
            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 10;


            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;

            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = offsetLength * Projectile.scale;
            if (ItemTime < 0)
            {
                Projectile.Center = playerRotatedPoint - Vector2.UnitY * offset;
                Projectile.Center += Main.rand.NextVector2Circular(2, 2);
            }
            else
                Projectile.Center = playerRotatedPoint + LockAngle.ToRotationVector2() * offset;


            npc.direction = Projectile.direction;

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.Animate(6);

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
            int staffHeight = staffTex.Height / Main.projFrames[Type];
            var staffFrame = new Rectangle(staffWidth * 2, Projectile.frame * staffHeight, staffWidth, staffHeight);
            Vector2 staffOrigin = new(staffWidth / 2 - 22, staffHeight / 2 + 10 * Projectile.spriteDirection);

            var staffCenter = center;
            Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 4f * Projectile.scale;
                Color glowColor = Color.LightPink;
                float opacity = 1f * Projectile.scale;
                glowColor *= opacity;
                float scale = Projectile.scale;
                Main.EntitySpriteDraw(staffTex, staffCenter + afterimageOffset, staffFrame, glowColor, staffRot, staffOrigin, scale, spef, 0);
                
            }
            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            return false;
        }
    }
}
