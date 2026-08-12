using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class CreeperMinion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead) modPlayer.BrainMinion = false;
            if (modPlayer.BrainMinion) Projectile.timeLeft = 2;

            int Brain = -1;
            for (int i = 0; i < Main.projectile.Length; i++)
            {
                if (Main.projectile[i].type == ModContent.ProjectileType<BrainMinion>() && Main.projectile[i].active && Main.projectile[i].owner == Projectile.owner)
                {
                    Brain = i;
                }
            }
            if (Brain == -1)
                Projectile.Kill();
            else
            {
                int creeperCount = 1;
                foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI && p.owner == Projectile.owner))
                {
                    creeperCount++;
                    if (p.Center.Distance(Projectile.Center) < Projectile.width && Projectile.ai[0] == 1)
                    {
                        if (Projectile.position.X < p.position.X)
                            Projectile.velocity.X -= 0.2f;
                        else Projectile.velocity.X += 0.2f;
                        if (Projectile.position.Y < p.position.Y)
                            Projectile.velocity.Y -= 0.2f;
                        else Projectile.velocity.Y += 0.2f;
                    }
                    if (p.minionPos > Projectile.minionPos)
                        p.localAI[2]++;
                }

                Vector2 brainCenter = Main.projectile[Brain].Center + Vector2.UnitY * ((float)Math.Sin(Main.projectile[Brain].localAI[0]) * 30);
                if (Projectile.Distance(brainCenter) > 2000f)
                    Projectile.Center = brainCenter;

                //line of sight from player center, checks projectile center if that fails
                NPC possibleTarget = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1000, true, center: player.MountedCenter));
                if (possibleTarget == null)
                    possibleTarget = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1000, true));

                if ((Projectile.ai[0] == 0 || Projectile.ai[2] == 0) && possibleTarget != null)
                    Projectile.ai[2] = possibleTarget.whoAmI;

                NPC target = Main.npc[(int)Projectile.ai[2]];
                bool targetting = target != null && target.Alive() && target.CanBeChasedBy(Projectile) && target.Distance(player.MountedCenter) < 1000;
                if (!targetting)
                    Projectile.ai[2] = 0;

                if (!targetting || Projectile.ai[0] == 0)
                {
                    float rotation = Main.projectile[Brain].localAI[0] + MathHelper.Lerp(0, MathHelper.TwoPi, Projectile.localAI[2] / creeperCount);
                    Vector2 offset = new Vector2(50, 0f).RotatedBy(rotation);

                    Vector2 dif = (Main.projectile[Brain].position - Main.projectile[Brain].oldPosition);
                    Vector2 desiredPos = brainCenter + offset;

                    float maxSpeed = 16f;
                    float accel = 0.5f;
                    float decel = 0.5f;
                    float resistance = Projectile.velocity.Length() * accel / maxSpeed;
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, desiredPos, Projectile.velocity, accel - resistance, decel + resistance);

                    if (Projectile.Distance(desiredPos - dif * 10) < 40f)
                    {
                        if (targetting && ++Projectile.ai[1] >= 20)
                        {
                            Projectile.ai[0] = 1;
                            Projectile.ai[1] = 0;
                            Projectile.velocity -= new Vector2(10, 0).RotatedBy(Projectile.AngleTo(brainCenter));
                        }
                    }

                }
                if (targetting && Projectile.ai[0] == 1)
                {
                    //can only retarget mid attack if the minion target changes
                    NPC selectTarget = Projectile.OwnerMinionAttackTargetNPC;
                    if (selectTarget != null && selectTarget.whoAmI != target.whoAmI && selectTarget.CanBeChasedBy(Projectile) && selectTarget.Distance(player.Center) < 2000)
                    {
                        target = selectTarget;
                        Projectile.ai[2] = selectTarget.whoAmI;
                    }

                    float movespeed = Math.Max(Projectile.Distance(target.Center) / 40f, 14f);

                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * movespeed, 0.05f);
                }

                Projectile.localAI[2] = 0; //reset for other counters to work
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] = 0;
            Projectile.ai[2] = 0;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}