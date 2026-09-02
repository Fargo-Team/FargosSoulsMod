using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class SoulMinion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 12;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.netImportant = true;
            Projectile.width = Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool MinionContactDamage() => IsAttacking;

        ref float AttackTimer => ref Projectile.ai[0];
        ref float CurrentTarget => ref Projectile.ai[1];
        ref float HorizontalFrame => ref Projectile.ai[2];
        public bool IsAttacking;
        public float LockDir;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.Alive()) player.FargoSouls().SoulMinion = false;
            if (player.FargoSouls().SoulMinion) Projectile.timeLeft = 2;
            if (Projectile.Distance(player.Center) > 2000)
                Projectile.Center = player.Center;

            Projectile.alpha -= 50;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;

            //anti clump
            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI))
            {
                if (p.Center.Distance(Projectile.Center) < Projectile.width)
                {
                    if (Projectile.position.X < p.position.X)
                        Projectile.velocity.X -= 0.05f;
                    else Projectile.velocity.X += 0.05f;
                    if (Projectile.position.Y < p.position.Y)
                        Projectile.velocity.Y -= 0.05f;
                    else Projectile.velocity.Y += 0.05f;
                }
            }

            //we do not want target to change mid attack, so only updated when attacktimer <= 0
            NPC possibleTarget = FargoSoulsUtil.NPCExists(GetTarget());
            if (AttackTimer <= 0 && possibleTarget != null && possibleTarget.Alive() && possibleTarget.CanBeChasedBy(Projectile))
            {
                CurrentTarget = possibleTarget.whoAmI;
            }

            NPC target = Main.npc[(int)CurrentTarget];
            if (target != null && target.Alive() && target.CanBeChasedBy(Projectile) && target.Distance(player.Center) < 2000) //attacking
            {
                //can only retarget mid attack if the minion target changes
                NPC selectTarget = Projectile.OwnerMinionAttackTargetNPC;
                if (selectTarget != null && selectTarget.whoAmI != target.whoAmI && selectTarget.CanBeChasedBy(Projectile) && selectTarget.Distance(player.Center) < 2000)
                {
                    target = selectTarget;
                    CurrentTarget = selectTarget.whoAmI;
                }

                if (AttackTimer == -1f)
                    AttackTimer = Main.rand.Next(25, 36);

                if (AttackTimer > 0f)
                    AttackTimer -= 1f;

                if (AttackTimer == 0f)
                {
                    Movement(target.Center + Projectile.DirectionTo(target.Center) * 16, 12f);
                    if (Math.Abs(Projectile.velocity.X) > 0.2f)
                        Projectile.spriteDirection = -Projectile.direction;
                    LockDir = Projectile.spriteDirection;
                    Projectile.ResetLocalNPCHitImmunity();
                }
                else
                {
                    //subtle arcing
                    Projectile.velocity = Projectile.velocity.RotatedBy(0.03f * LockDir);
                    if (Projectile.velocity.Length() > 9f)
                        Projectile.velocity *= 0.95f;
                    if (Projectile.velocity.Length() < 5f)
                        Projectile.velocity *= 1.05f;
                }

                HorizontalFrame = 1;
                IsAttacking = true;
                if (Projectile.frame > 7)
                    Projectile.frame -= 7;
                Projectile.rotation = Projectile.velocity.ToRotation();

                Projectile.Animate(5, frames: 7);

                if (Projectile.velocity.Length() > 2f)
                {
                    //doesnt mesh well with the sprite and looks weird drawing behind npcs
                    /*var metaball = ModContent.GetInstance<CoffinMetaball>();
                    Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 5, Projectile.width / 5);
                    pos += Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width / 2;
                    metaball.CreateParticle(pos, Main.rand.NextVector2Circular(0.8f, 0.8f) + 1f * Projectile.velocity * 0.35f, Projectile.width * 0.8f, extraInfo1: -0.04f);*/

                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 5, Projectile.width / 5), ModContent.DustType<SoulDust>());
                    d.velocity /= 3;
                    d.noGravity = true;
                }
            }
            else //idle
            {
                Vector2 pos = player.MountedCenter - new Vector2(0, 64);
                if (Projectile.Distance(pos) > 60)
                    Movement(pos, 10f);
                HorizontalFrame = 0;
                Projectile.direction = Projectile.oldDirection;
                LockDir = Projectile.direction;
                IsAttacking = false;
                if (AttackTimer > 0)
                    AttackTimer = 0;
                Projectile.Animate(5);
                Projectile.rotation = 0;

                if (Main.rand.NextBool(10))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<SoulDust>());
                    d.noGravity = true;
                }
            }
        }

        public int GetTarget()
        {
            //to prevent it losing sight of enemies it just attacked, can get a target through walls but only with a reduced range
            int npc = -1;
            int npcWithLineOfSight = -1;
            int npcWithoutSight = -1;

            Projectile.Minion_FindTargetInRange(800, ref npcWithLineOfSight, true);
            Projectile.Minion_FindTargetInRange(100, ref npcWithoutSight, false);

            if (npcWithLineOfSight == npcWithoutSight)
                npc = npcWithLineOfSight;
            else if (npcWithLineOfSight == -1 && npcWithoutSight != -1)
                npc = npcWithoutSight;
            else if (npcWithLineOfSight != -1 && npcWithoutSight == -1)
                npc = npcWithLineOfSight;
            else if (Main.npc[npcWithLineOfSight] != null && Main.npc[npcWithoutSight] != null)
            {
                if (Main.npc[npcWithoutSight].Distance(Projectile.Center) < Main.npc[npcWithLineOfSight].Distance(Projectile.Center))
                    npc = npcWithoutSight;
                else npc = npcWithLineOfSight;
            }

            return npc;
        }

        public void Movement(Vector2 pos, float maxSpeed)
        {
            float accel = 0.4f;
            float decel = 0.7f;
            float resistance = Projectile.velocity.Length() * accel / maxSpeed;
            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, pos, Projectile.velocity, accel - resistance, decel + resistance);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            AttackTimer = -1f;
            Projectile.netUpdate = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Rectangle frame = t.Frame(2, Main.projFrames[Type], (int)HorizontalFrame, Projectile.frame);
            float rot = Projectile.rotation;
            if (LockDir > 0)
            {
                rot += MathHelper.Pi;
                rot = MathHelper.WrapAngle(rot);
            }
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), rot, frame.Size() / 2, Projectile.scale, dir);
            return false;
        }
    }
}
