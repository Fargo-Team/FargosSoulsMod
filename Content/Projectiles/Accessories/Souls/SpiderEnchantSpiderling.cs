using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class SpiderEnchantSpiderling : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.BabySpider);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.BabySpider];
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.BabySpider);
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.aiStyle = 0;
            Projectile.minion = false; //NOT TAG DAMAGE AFFECTED. VERY SCARY
            Projectile.usesIDStaticNPCImmunity = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 45;
            Projectile.timeLeft = 60 * 4;
            Projectile.scale = Main.rand.NextFloat(0.8f, 1.2f);
            Projectile.ArmorPenetration = 10;
        }

        public static int SpiderDamage(Player player)
        {
            bool wiz = player.ForceEffect<SpiderEffect>();
            int baseDamage = wiz ? 25 : 18;
            return (int)(baseDamage * player.ActualClassDamage(DamageClass.Summon));
        }

        public ref float RotationType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float Target => ref Projectile.ai[2];
        public int JumpTimer;
        public override bool? CanCutTiles() => false;
        public override bool? CanDamage() => Timer < 10 ? false : base.CanDamage();

        //this is a heavily modified version of vanilla baby spider movement
        public override void AI()
        {
            if (!Main.player[Projectile.owner].Alive())
            {
                Projectile.Kill();
                return;
            }

            Projectile.damage = SpiderDamage(Main.player[Projectile.owner]);

            if (Timer++ == 0)
            {
                for (int k = 0; k < 5; k++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Ambient_DarkBrown, Scale: 1.5f);
                    d.velocity += Projectile.velocity;
                    d.noGravity = true;
                }

                RotationType = Main.rand.Next(3);
            }

            //prioritzes the original target, but can retarget if too far away
            NPC target = Main.npc[(int)Target];
            float maxDist = 2000f;
            if (target == null || !target.CanBeChasedBy(Projectile) || target.Distance(Projectile.Center) > maxDist / 2)
            {
                int newTarget = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, maxDist, true);
                if (newTarget != -1)
                {
                    Target = newTarget;
                    target = Main.npc[newTarget];
                }
            }

            float topSpeed = Projectile.velocity.Y == 0f ? 12f : 8f;
            float runMult = Projectile.velocity.Y == 0f ? 0.2f : 0.12f;
            if (target == null || !target.Alive())
            {
                //run away if no targets
                Projectile.velocity.X += Projectile.direction * runMult;
            }
            else
            {
                //flinx ai jump height as opposed to weak baby spider jump. yes this is the vanilla flinx ai code.
                if (Projectile.velocity.Y == 0f && Projectile.Center.Y > target.Bottom.Y)
                {
                    if (JumpTimer++ >= 5)
                    {
                        float dist = (target.Center.Y - Projectile.Center.Y) * -1;
                        if (dist < 60f) Projectile.velocity.Y = -6f;
                        else if (dist < 80f) Projectile.velocity.Y = -7f;
                        else if (dist < 100f) Projectile.velocity.Y = -8f;
                        else if (dist < 120f) Projectile.velocity.Y = -9f;
                        else if (dist < 140f) Projectile.velocity.Y = -10f;
                        else if (dist < 160f) Projectile.velocity.Y = -11f;
                        else if (dist < 190f) Projectile.velocity.Y = -12f;
                        else if (dist < 210f) Projectile.velocity.Y = -13f;
                        else if (dist < 270f) Projectile.velocity.Y = -14f;
                        else if (dist < 310f) Projectile.velocity.Y = -15f;
                        else Projectile.velocity.Y = -16f;

                        JumpTimer = 0;
                        if (dist > 100f)
                            RotationType = Main.rand.Next(3);
                    }
                }

                //run
                Projectile.velocity.X += (float)Math.Sign(target.Center.X - Projectile.Center.X) * runMult;
            }

            float junk = 0f;
            if (Projectile.velocity.Y == 0f)
            Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height, ref junk, ref Projectile.gfxOffY);

            //animation
            if (Projectile.velocity.Y != 0f)
                Projectile.frame = 3;
            else
            {
                if (Math.Abs(Projectile.velocity.X) > 0.2f)
                    Projectile.frameCounter++;

                if (Projectile.frameCounter >= 9)
                    Projectile.frameCounter = 0;

                if (Projectile.frameCounter >= 6)
                    Projectile.frame = 2;
                else if (Projectile.frameCounter >= 3)
                    Projectile.frame = 1;
                else Projectile.frame = 0;
            }

            //cap speed
            if (Projectile.velocity.X > topSpeed)
                Projectile.velocity.X = topSpeed;
            if (Projectile.velocity.X < -topSpeed)
                Projectile.velocity.X = -topSpeed;

            //gravity
            Projectile.velocity.Y += 0.3f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;

            Projectile.direction = Projectile.velocity.X.NonZeroSign();
            Projectile.spriteDirection = -Projectile.direction;

            //to make their spawning look more chaotic, some spiders rotate differently
            //resets back to 0 once they touch the ground
            switch (RotationType)
            {
                case 0:
                    Projectile.rotation = 0;
                    break;
                case 1:
                    Projectile.rotation = Projectile.rotation.AngleLerp(Projectile.velocity.ToRotation() / 5 * Projectile.direction, 0.2f);
                    break;
                case 2:
                    Projectile.rotation += .1f;
                    break;
            }

            if (Projectile.timeLeft < 30) //fade out
                Projectile.alpha += 9;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.X == Projectile.velocity.X && oldVelocity.Y > 0) //touching floor specifically
                RotationType = 0;
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            NPC target = Main.npc[(int)Target];
            if (target != null && target.Alive())
                fallThrough &= target.Top.Y > Projectile.Bottom.Y;
            else fallThrough = Main.player[Projectile.owner].position.Y > Projectile.Bottom.Y;

            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit)
                target.AddBuff(BuffID.Venom, 30);

            for (int k = 0; k < 5; k++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Ambient_DarkBrown, Alpha: 100);
                d.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {

        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Main.rand.Next(100) < Main.player[Projectile.owner].GetTotalCritChance(DamageClass.Summon))
                modifiers.SetCrit();
            modifiers.CritDamage += 1f;
        }
    }
}
