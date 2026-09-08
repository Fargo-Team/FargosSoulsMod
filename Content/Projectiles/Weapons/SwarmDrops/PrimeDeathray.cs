using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class PrimeDeathray : BaseDeathray
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Deathrays", "PhantasmalDeathray");
        public PrimeDeathray() : base(90) { }

        public float Spinup { get { return Projectile.localAI[0] / 2.25f; } }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.General;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().TimeFreezeImmune = true;

            Projectile.hide = true;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            int byIdentity = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, (int)Projectile.ai[1], ModContent.ProjectileType<DiffractorBlasterHeld>());
            if (byIdentity != -1)
            {
                Player player = Main.player[Projectile.owner];
                Projectile.damage = player.GetWeaponDamage(player.HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
                Projectile.knockBack = player.GetWeaponKnockback(player.HeldItem, player.HeldItem.knockBack);

                // player.oldDirection has to be used due to what i presume is update order bullshit
                float rotation = player.itemRotation + (player.oldDirection < 0 ? MathHelper.Pi : 0);
                Projectile.velocity = rotation.ToRotationVector2();
                Projectile.Center = player.MountedCenter + 65f * Projectile.velocity;

                Projectile.timeLeft++;
                float rotdir = Projectile.ai[0] > 0 ? 1 : -1;
                Vector2 vel = Projectile.velocity.RotatedBy(rotdir * MathHelper.Pi / 6);
                float windup = Math.Min(1f, Spinup);
                float rotspeed = windup * 1.5f * 6f;

                Projectile.velocity = vel.RotatedBy(Math.Sin(Projectile.localAI[0] * rotspeed + Math.Abs(Projectile.ai[0]) / 6 * MathHelper.TwoPi)
                    * rotdir * MathHelper.Pi / 14 * windup);
            }
            else if (Projectile.localAI[0] > 0.05f) //leeway for mp lag
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            float num801 = .2f;
            Projectile.localAI[0] += 0.01f;
            Projectile.scale = Math.Min(Projectile.localAI[0], num801);

            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 2000f, array3);
            //for (int i = 0; i < array3.Length; i++) array3[i] = Projectile.localAI[0] * Projectile.ai[1];
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);

            Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() - 1.57079637f;

            DelegateMethods.v3_1 = new Vector3(0.8f, 0f, 0);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Projectile.localAI[1], 10, DelegateMethods.CastLight);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Math.Min(1f, 0.1f + 0.9f * Spinup);
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage *= Math.Min(1f, 0.1f + 0.9f * Spinup);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.Lerp(Color.Transparent, new Color(255, 0, 0, 0) * 0.95f, Math.Min(1f, Spinup));
        }
    }
}
