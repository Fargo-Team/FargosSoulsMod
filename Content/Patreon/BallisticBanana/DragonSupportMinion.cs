using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.BallisticBanana
{
    public class DragonSupportMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            Main.projPet[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 60;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        ref float ShotTimer => ref Projectile.ai[0];
        ref float DiverseMinionLevel => ref Projectile.ai[1];
        public Projectile? closestMinion;

        public List<int> DiverseMinionItemIDs = [];
        public override bool? CanDamage() => false;
        public static int ShotCooldown(Projectile p)
        {
            int cd = (int)(120 / (p.ai[1] / 2));
            if (cd > 120) cd = 120;
            return cd;
        }
        public override void OnSpawn(IEntitySource source)
        {
            ShotTimer = 30;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            PatreonPlayer patronPlayer = player.GetModPlayer<PatreonPlayer>();

            if (!player.dead && patronPlayer.DragonSupport)
                Projectile.timeLeft = 2;
            else patronPlayer.DragonSupport = false;

            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            closestMinion = null; //this needs to reset every frame
            DiverseMinionItemIDs.Clear(); //this definitely needs to reset every frame
            int npc = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 3200);
            if (npc != -1) FindMinions(Main.npc[npc].Center);
            DiverseMinionLevel = Math.Min(DiverseMinionItemIDs.Count, 10) + 1;

            if (Projectile.Distance(player.Center) > 2000)
                Projectile.Center = player.Center;

            if (closestMinion != null && npc != -1)
            {
                if (Projectile.Distance(closestMinion.Center) > 320)
                    Movement(closestMinion.Center);
                else Movement(closestMinion.Center - Projectile.SafeDirectionTo(closestMinion.Center) * 200);
                Projectile.direction = (int)Projectile.HorizontalDirectionTo(closestMinion.Center);

                float offset = (Math.Abs(Projectile.frame - 4) - 2) * 5;
                Vector2 mouth = new(Projectile.Center.X + 16 * Projectile.direction + (offset/2), Projectile.Center.Y + offset);

                if (ShotTimer-- <= ShotCooldown(Projectile) / 4)
                {
                    if (ShotTimer % 2 == 0)
                        new FlameParticle(mouth, Main.rand.NextVector2CircularEdge(3, 3), Color.OrangeRed, 0.5f, 15, rotateToVelocity: true, useBloom: true, bloomColor: Color.Red).Spawn();

                    //new SparkParticle(mouth, Main.rand.NextVector2CircularEdge(3, 3), Color.OrangeRed, 0.5f, 15, true, Color.Red).Spawn();
                    Lighting.AddLight(mouth, TorchID.Orange);
                }
                if (ShotTimer <= 0)
                {
                    ShotTimer = ShotCooldown(Projectile);
                    Vector2 dir = mouth.SafeDirectionTo(closestMinion.Center);
                    Projectile.velocity -= dir * 3;
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), mouth, dir * 15, ModContent.ProjectileType<DragonSupportFireball>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.Center);
                }
            }
            else
            {
                ShotTimer = ShotCooldown(Projectile);
                Vector2 pos = new(player.Center.X + (-40 * player.direction), player.Center.Y - 20);
                if (Projectile.Distance(pos) > 16)
                {
                    Movement(pos);
                    if (Math.Abs(Projectile.velocity.X) > 3)
                        Projectile.direction = Math.Sign(Projectile.velocity.X);
                }
                else
                {
                    Projectile.velocity *= 0.8f;
                    Projectile.direction = player.direction;
                }
            }
            Projectile.spriteDirection = Projectile.direction;
        }

        public void Movement(Vector2 loc)
        {
            float speed = MathHelper.Lerp(0.2f, 2f, MathHelper.Lerp(0, 1, Math.Min(Projectile.Distance(loc), 400) / 400));
            float accel = 0.7f * speed;
            float decel = 0.7f * speed;
            float resistance = Projectile.velocity.Length() * accel / (20f * speed);
            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, loc, Projectile.velocity, accel - resistance, decel + resistance);
            if (Projectile.velocity.Length() > 3)
                Projectile.frameCounter++;
        }

        public void FindMinions(Vector2 pos)
        {
            //finds target closest to the stored target npc rather than itself
            //so its more likely to shoot into a group of contact minions rather than a lone shooter minion
            float range = 16000;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if ((p.minionSlots > 0 || p.sentry) && p.type != Type && (p.friendly || FargoSoulsGlobalProjectile.VanillaMinionsThatArentFriendly.Contains(p.type)))
                {
                    if (!DiverseMinionItemIDs.Contains(p.FargoSouls().SourceItemType))
                        DiverseMinionItemIDs.Add(p.FargoSouls().SourceItemType);

                    //sentries count half as much range as normal minions to avoid getting stuck
                    float sentrymult = p.sentry ? 0.5f : 1f;
                    if (p.Distance(pos) < (range * sentrymult) && p.GetGlobalProjectile<DragonMinionGlobalProjectile>().DragonBuffTime <= 0)
                    {
                        //fuck you fuck you fuuuuuuuuck youuuuuu
                        if (p.aiStyle == ProjAIStyleID.DesertTigerBall)
                        {
                            //im glad these dont store their normal minion in any of their ai arrays :)
                            //TODO: fix bug where having abigail and tiger at the same time randomly causes diverse minion counter to fucking die
                            if (p.type == ProjectileID.StormTigerGem)
                            {
                                foreach (Projectile g in Main.projectile.Where(g => g.active && g.type >= ProjectileID.StormTigerTier1 && g.type <= ProjectileID.StormTigerTier3))
                                {
                                    range = g.Distance(pos);
                                    closestMinion = g;
                                    return;
                                }
                            }
                            else if (p.type == ProjectileID.AbigailCounter)
                            {
                                foreach (Projectile g in Main.projectile.Where(g => g.active && g.type == ProjectileID.AbigailMinion))
                                {
                                    range = g.Distance(pos);
                                    closestMinion = g;
                                    return;
                                }
                            }
                        }
                        else
                        {
                            range = p.Distance(pos);
                            closestMinion = p;
                        }
                    }
                }
            }

            //if every found minion had the buff, run logic again without requiring buff or adding to item id list
            if (closestMinion == null)
            {
                foreach (Projectile p in Main.ActiveProjectiles)
                {
                    if ((p.minionSlots > 0 || p.sentry) && p.type != Type && (p.friendly || FargoSoulsGlobalProjectile.VanillaMinionsThatArentFriendly.Contains(p.type)) && p.Distance(pos) < (range * (p.sentry ? 0.5f : 1f)))
                    {
                        if (p.aiStyle == ProjAIStyleID.DesertTigerBall) //yes this part has to run again
                        {
                            if (p.type == ProjectileID.StormTigerGem)
                            {
                                foreach (Projectile g in Main.projectile.Where(g => g.active && g.type >= ProjectileID.StormTigerTier1 && g.type <= ProjectileID.StormTigerTier3))
                                {
                                    range = g.Distance(pos);
                                    closestMinion = g;
                                    return;
                                }
                            }
                            if (p.type == ProjectileID.AbigailCounter)
                            {
                                foreach (Projectile g in Main.projectile.Where(g => g.active && g.type == ProjectileID.AbigailMinion))
                                {
                                    range = g.Distance(pos);
                                    closestMinion = g;
                                    return;
                                }
                            }
                        }
                        else
                        {
                            range = p.Distance(pos);
                            closestMinion = p;
                        }
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float offset = (Math.Abs(Projectile.frame - 4) - 2) * 5; //slight bobbing up and down synced to wing anim
            Vector2 drawpos = Projectile.Center + (Vector2.UnitY * offset);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: drawpos);
            return false;
        }
    }

    public class DragonMinionGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.IsMinionOrSentryRelated;

        public int DragonBuffTime;
        public bool SyncDragonBuff;
        public float MinionSlots;
        public override void PostAI(Projectile projectile)
        {
            if (DragonBuffTime > 0)
            {
                //sync buff time for multisegment minions, done manually so wont work with modded minions
                if (SyncDragonBuff)
                {
                    MinionSlots = 0;
                    if (projectile.type is ProjectileID.StardustDragon2 or ProjectileID.StardustDragon3)
                    {
                        foreach (Projectile p in Main.ActiveProjectiles)
                        {
                            if (p.owner == projectile.owner && p.type >= ProjectileID.StardustDragon1 && p.type <= ProjectileID.StardustDragon4)
                            {
                                p.GetGlobalProjectile(this).DragonBuffTime = DragonBuffTime;
                                if (p.type == ProjectileID.StardustDragon1)
                                {
                                    MinionSlots = p.GetGlobalProjectile(this).MinionSlots = (p.localAI[0] - 1) / 2f;
                                }
                            }
                        }
                    }
                    if (projectile.type >= ProjectileID.StormTigerTier1 && projectile.type <= ProjectileID.StormTigerTier3)
                    {
                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.owner == projectile.owner && p.type == ProjectileID.StormTigerGem))
                        {
                            p.GetGlobalProjectile(this).DragonBuffTime = DragonBuffTime;
                            MinionSlots++;
                        }
                    }
                    else if (projectile.type == ProjectileID.AbigailMinion)
                    {
                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.owner == projectile.owner && p.type == ProjectileID.AbigailCounter))
                        {
                            p.GetGlobalProjectile(this).DragonBuffTime = DragonBuffTime;
                            MinionSlots++;
                        }
                    }
                    // surprisingly works automatically on bbb. probably does not work on other modded segmented minions.
                    SyncDragonBuff = false;
                }

                //degradation time scales with minion count, to not fuck over optic staff likes and not be single minion op
                if (MinionSlots == 0) 
                    MinionSlots = projectile.minionSlots;
                float divisor = 1.5f; //decrease this to decrease buff time on segmented minions
                DragonBuffTime -= (int)(1/divisor + (MinionSlots/divisor));

                if (projectile.aiStyle != ProjAIStyleID.DesertTigerBall)
                {
                    Lighting.AddLight(projectile.Center, TorchID.Orange);
                    if (Main.rand.NextBool(10))
                    {
                        Vector2 pos = Main.rand.NextVector2FromRectangle(projectile.Hitbox);
                        new FlameParticle(pos, projectile.velocity / 10, Color.OrangeRed, 1, 30, useBloom: true, bloomColor: Color.Red).Spawn();
                    }
                }
            }
        }
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            FargoSoulsUtil.GetOrigin(projectile, source, out Projectile? sourceProj);
            if (sourceProj != null && sourceProj.IsMinionOrSentryRelated && sourceProj.GetGlobalProjectile(this).DragonBuffTime > 0)
            { 
                DragonBuffTime += 180;
            }
        }
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            // 20% chance for crit
            if (Main.rand.NextBool(5) && DragonBuffTime > 0)
            {
                modifiers.SetCrit();
                modifiers.SetCritOverride(true); //automatically ignores crit damage reduction of spider ench
            }
        }
    }
}