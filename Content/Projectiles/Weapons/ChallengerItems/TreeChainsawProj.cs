using System;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{
    public class TreeChainsawProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.width = 66;
            Projectile.height = 66;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
        }
        public int SwingDirection = 1;
        public float Extension = 0;
        int OrigAnimMax = 30;
        public bool canDamage = true;
        public ref float StuckNPC => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float StuckTimer => ref Projectile.ai[2];
        public override bool PreAI()
        {

            Player player = Main.player[Projectile.owner];
            player.heldProj = Projectile.whoAmI;
            if (Projectile.localAI[0] == 0)
            {
                StuckNPC = -1;
                OrigAnimMax = player.itemAnimationMax;
                Projectile.localAI[0] = 1;
            }

            float HoldoutRangeMax = (float)Projectile.Size.Length() * 0.38f;
            float HoldoutRangeMin = (float)Projectile.Size.Length() * 0.2f;

            if (StuckNPC != -1)
            {
                var npc = Main.npc[(int)StuckNPC];
                if (npc.active && !npc.dontTakeDamage && Projectile.Colliding(Projectile.Hitbox, npc.Hitbox))
                {
                    var dir = player.MountedCenter.DirectionTo(npc.Center);
                    Extension = MathHelper.Lerp(Extension, 1f, 0.1f);
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, dir, MathHelper.Lerp(0.05f, 1f, LumUtils.Saturate(StuckTimer / 45f)));

                    StuckTimer++;

                    Projectile.timeLeft = 60;
                    if (player.whoAmI == Main.myPlayer && StuckTimer >= 45 && !Main.mouseLeft)
                    {
                        Projectile.Kill();
                        return false;
                    }

                    if (StuckTimer % 20 == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item23, player.Center);
                    }
                }
                else
                {
                    Projectile.Kill();
                    return false;
                }
            }
            else
            {

                canDamage = true;
                int duration = (int)(OrigAnimMax / 1.5f);
                int WaitTime = OrigAnimMax / 5;


                if (Timer == 0)
                    SwingDirection = 1;
                float Swing = 13; //higher value = less swing
                //Projectile.localNPCHitCooldown = OrigAnimMax;   //only hit once per swing
                                                                //projectile.ai[1] is time from spawn
                                                                //Extension is between 0 and 1
                if (Projectile.timeLeft > OrigAnimMax)
                {
                    Projectile.timeLeft = OrigAnimMax;
                }
                if (Timer <= duration / 2)
                {
                    Extension = Timer / (duration / 2);
                    Projectile.velocity = Projectile.velocity.RotatedBy(SwingDirection * Projectile.spriteDirection * -Math.PI / (Swing * OrigAnimMax));
                }
                else if (Timer <= duration / 2 + WaitTime)
                {
                    Extension = 1;
                    Projectile.velocity = Projectile.velocity.RotatedBy(SwingDirection * Projectile.spriteDirection * (1.5 * duration / WaitTime) * Math.PI / (Swing * OrigAnimMax)); //i know how wacky this looks
                }
                else
                {
                    canDamage = false; //no hit on backswing
                    Extension = (duration + WaitTime - Timer) / (duration / 2);
                    Projectile.velocity = Projectile.velocity.RotatedBy(SwingDirection * Projectile.spriteDirection * -Math.PI / (Swing * OrigAnimMax));
                }

                if (Timer == duration / 2)
                {
                    float pitch = -0.5f;
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = pitch }, player.Center);
                }
            }


            Timer++;
            Projectile.velocity = Vector2.Normalize(Projectile.velocity); //store direction
            Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, Extension);
            //}

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction;
            player.ChangeDir(Projectile.direction);
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.itemTime = 2;
            player.itemAnimation = 2;
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation += MathHelper.ToRadians(0f) + (float)Math.PI;
            }
            else
            {
                Projectile.rotation += MathHelper.ToRadians(0f);
            }

            if (++Projectile.frameCounter > 4)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }

            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (StuckNPC == -1)
            {
                StuckNPC = target.whoAmI;
                Projectile.netUpdate = true;
            }

            if (target.whoAmI == StuckNPC)
            {
                for (int i = 0; i < 3; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width / 2, Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.PiOver4) * 16,
                        ModContent.ProjectileType<TreeChainsawSplinter>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                }
            }
            
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //normally chainsaw hitboxes are only at the tip, this one has to be nicer for its mechanic
            float length = Math.Max(Projectile.width, Projectile.velocity.Length() * 2);
            float dummy = 0f;
            Vector2 offset = length / 2 * Projectile.scale * Projectile.rotation.ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var rotation = Projectile.rotation;
            var drawPos = Projectile.Center;
            var texture = TextureAssets.Projectile[Projectile.type].Value;

            int sizeY = texture.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle rectangle = new(0, frameY, texture.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor),
                    rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}