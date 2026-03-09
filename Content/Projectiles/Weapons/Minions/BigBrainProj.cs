using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class BigBrainProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        public const int MaxMinionSlots = 16;
        public int MotherIdentity => Main.projectile.First(p => p.active && p.type == Type && p.owner == Projectile.owner).identity;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            Main.projPet[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 112;
            Projectile.height = 104;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minion = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 0;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            int index = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, MotherIdentity, Type);
            if (index == -1)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                Projectile mB = Main.projectile[index];
                Projectile.position = mB.position;
                Projectile.width = mB.width;
                Projectile.height = mB.height;
                Projectile.scale = mB.scale;
                Projectile.friendly = false;
            }
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead) modPlayer.BigBrainMinion = false;
            if (modPlayer.BigBrainMinion) Projectile.timeLeft = 2;

            Projectile.friendly = true;
            if (MotherIdentity != Projectile.identity)
            {
                int index = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, MotherIdentity, Type);
                if (index == -1)
                {
                    Projectile.Kill();
                    return;
                }
                else
                {
                    Projectile mB = Main.projectile[index];
                    Projectile.position = mB.position;
                    Projectile.width = mB.width;
                    Projectile.height = mB.height;
                    Projectile.scale = mB.scale;
                    Projectile.friendly = false;
                    return;
                }
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }

            float count = 0;
            foreach (Projectile brain in Main.ActiveProjectiles)
            {
                if (brain.type == Type && brain.owner == Projectile.owner)
                    count++;
            }

            float slotsModifier = MaxMinionSlots / 7f * Math.Min(count / MaxMinionSlots, 1f);

            NPC targetnpc = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1000, center: player.MountedCenter));
            bool targetting = targetnpc != null; //targetting code, prioritize targetted npcs, then look for closest if none is found

            float spinModifier = 0.1f + 0.3f * slotsModifier;
            if (!targetting)
                spinModifier /= 2;
            Projectile.ai[0] += spinModifier;
            Projectile.alpha = (int)(Math.Cos(Projectile.ai[0] / 0.4f * MathHelper.TwoPi / 180) * 60) + 60;

            float oldScale = Projectile.scale;
            Projectile.scale = 0.75f + 0.5f * slotsModifier;
            Projectile.position = Projectile.Center;
            Projectile.width = (int)(Projectile.width * Projectile.scale / oldScale);
            Projectile.height = (int)(Projectile.height * Projectile.scale / oldScale);
            Projectile.Center = Projectile.position;

            if (targetting)
            {
                float frequency = 60f / count;
                if (++Projectile.localAI[0] > frequency)
                {
                    Projectile.localAI[0] = 0;

                    if (Projectile.owner == Main.myPlayer)
                    {
                        const float speed = 18f;
                        int damage = Projectile.damage;
                        int type = ModContent.ProjectileType<BigBrainIllusion>();

                        //Vector2 spawnpos = targetnpc.Center + Main.rand.NextVector2CircularEdge(150, 150);
                        //Projectile.NewProjectile(spawnpos, speed * Vector2.Normalize(targetnpc.Center - spawnpos), type, damage, Projectile.knockBack, Projectile.owner, Projectile.scale);

                        Vector2 spawnFromMe = player.Center + (Projectile.Center - player.Center).RotatedBy(MathHelper.TwoPi / 4 * Main.rand.Next(4));
                        Vector2 vel = speed * Vector2.Normalize(targetnpc.Center + targetnpc.velocity * 15 - spawnFromMe);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnFromMe, vel, type, damage, Projectile.knockBack, Projectile.owner, Projectile.scale);
                    }
                }
            }

            Projectile.Center = player.Center + new Vector2(0, (200 + Projectile.alpha) * Projectile.scale).RotatedBy(Projectile.ai[1] + Projectile.ai[0] / MathHelper.TwoPi);
        }

        public override bool MinionContactDamage() => MotherIdentity == Projectile.identity;
        public override bool? CanDamage() => MotherIdentity == Projectile.identity;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Projectile.scale;
        }

        /*public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 6;
        }*/

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i <= 3; i++) //simulate collision of 4 Projectiles orbiting because i didnt want to make orbiting illusions seperate Projectiles, also makes collision with scale changes better
            {
                Player player = Main.player[Projectile.owner];
                Vector2 newCenter = player.Center + new Vector2(0, (200 + Projectile.alpha) * Projectile.scale).RotatedBy(i * MathHelper.PiOver2 + Projectile.ai[1] + Projectile.ai[0] / MathHelper.TwoPi);
                int width = (int)(Projectile.scale * Projectile.width);
                int height = (int)(Projectile.scale * Projectile.height);
                Rectangle newprojhitbox = new((int)newCenter.X - width / 2, (int)newCenter.Y - height / 2, width, height);
                if (newprojhitbox.Intersects(targetHitbox))
                    return true;
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (MotherIdentity != Projectile.identity)
                return false;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            for (int i = 1; i <= 3; i++)
            {
                Player player = Main.player[Projectile.owner];
                Vector2 newCenter = player.Center + new Vector2(0, (200 + Projectile.alpha) * Projectile.scale).RotatedBy(i * MathHelper.PiOver2 + Projectile.ai[1] + Projectile.ai[0] / MathHelper.TwoPi);
                Color newcolor = lightColor * Projectile.Opacity * Projectile.Opacity * Projectile.Opacity * (Main.mouseTextColor / 255f);

                FargoSoulsUtil.GenericProjectileDraw(Projectile, newcolor, drawPos: newCenter);
            }
            return false;
        }
    }
}