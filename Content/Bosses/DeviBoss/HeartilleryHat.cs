using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class HeartilleryHat : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.DeviBoss.HeartilleryHat.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 9;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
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
            Projectile.scale = 1f;
        }
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float SubTimer => ref Projectile.ai[2];

        public int Animation;
        public int OldAnimation;

        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target) => false;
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
            if (!(Main.player[npc.target] is Player p && p.Alive()))
            {
                Projectile.Kill();
                return false;
            }

            Projectile.frameCounter++;

            int moveTime = 60; // time to move to starting position
            int prepTime = 40; // time to prep dashing

            Vector2 GetHoverPos(float timer, out float cos, out float cycle)
            {
                Vector2 pos = p.Center;
                pos.Y -= 410;
                cycle = timer * MathHelper.Pi / 90f;
                cycle %= MathF.Tau;
                cos = MathF.Cos(cycle);
                pos.X += cos * 700f * -npc.direction;
                return pos;
            }

            if (Timer < 0) // recall to devi head
            {
                if (Animation == 0 || Projectile.frame >= Main.projFrames[Type] - 1 && Projectile.frameCounter >= 8)
                {
                    Animation = 0;
                }
                Vector2 targetPos = npc.Center - Vector2.UnitY * 30;
                
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, targetPos, Projectile.velocity, 2f, 2f);
                Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();

                if (Projectile.Distance(targetPos) <= Projectile.width + 10)
                {
                    npc.As<DeviBoss>().hatless = false;
                    Projectile.Kill();
                    return false;
                }
            }
            else if (Timer >= 0 && Timer < moveTime) // get in position
            {
                Animation = 0;
                Timer++;
                Vector2 targetPos = GetHoverPos(0, out float cos, out float cycle);
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, targetPos, Projectile.velocity, 2f, 2f);
                Projectile.direction = Projectile.spriteDirection = npc.direction;
            }
            else if (Timer < moveTime + prepTime) // prep dash
            {
                Animation = 1;
                Timer++;
                Vector2 targetPos = GetHoverPos(0, out float cos, out float cycle);
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, targetPos, Projectile.velocity, 2f, 2f);
                Projectile.direction = Projectile.spriteDirection = npc.direction;
            }
            else if (Timer > 0) // heartillery, back and forth
            {
                Animation = 2;
                Timer++;

                float subTimer = Timer - moveTime - prepTime;
                Vector2 targetPos = GetHoverPos(subTimer, out float cos, out float cycle);
                Projectile.spriteDirection = Projectile.direction = (cycle < MathHelper.Pi ? 1 : -1) * npc.direction;
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, targetPos, Projectile.velocity, 2f, 2f);

                int freq = WorldSavingSystem.MasochistModeReal ? 6 : 7;
                if (Math.Abs(cos) < 0.9f && Timer % freq == 0)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviIceOrb, Projectile.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 dir = Vector2.UnitX * MathF.Sign(Projectile.velocity.X);
                        dir += Vector2.UnitY * 0.4f;
                        Projectile.NewProjectile(npc.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Projectile.Hitbox) + Vector2.UnitY * 8, dir * Main.rand.NextFloat(2f, 3f), ModContent.ProjectileType<FakeHeartGravity>(), Projectile.damage, 1f, Projectile.owner);
                    }
                    
                }

                if (subTimer >= 90f * 6f - 30)
                {
                    Timer = -100;
                    Animation = 3;
                    Projectile.netUpdate = true;
                }
            }
            return false;
        }
        public Rectangle FindFrame(Texture2D texture)
        {
            int width = texture.Width / 8;
            int height = texture.Height / Main.projFrames[Type];
            var rect = new Rectangle(0, 0, width, height);

            int frameCount = Main.projFrames[Type];
            int fps = 10;
            bool loop = true;

            switch (Animation)
            {
                case 0: // floating
                    {
                        frameCount = 6;
                    }
                    break;
                case 1: // spin start
                    {
                        frameCount = 4;
                        loop = false;
                    }
                    break;
                case 2: // spin loop
                    {
                        frameCount = 5;
                    }
                    break;
                case 3: // spin end
                    {
                        loop = false;
                    }
                    break;

            }

            if (OldAnimation != Animation)
            {
                OldAnimation = Animation;
                Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }

            float fpf = 60f / fps; // frames (time unit) per frame (animation)
            if (Projectile.frameCounter >= fpf)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= frameCount)
                {
                    if (loop)
                        Projectile.frame = 0;
                    else
                        Projectile.frame = frameCount - 1;
                }
            }
            rect.X = Animation * width;
            rect.Y = Projectile.frame * height;
            return rect;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var tex = Projectile.GetTexture();
            var frame = FindFrame(tex);
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor, frame: frame, additiveTrail: true, alsoAdditiveMainSprite: false);

            return false;
        }
    }
}
