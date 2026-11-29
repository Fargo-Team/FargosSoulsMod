using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class MiniSaucer : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.MiniSaucer.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 25;
            Projectile.height = 25;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        ref float PlayerHitTimer => ref Projectile.localAI[0];
        ref float PlayerHitCooldown => ref Projectile.ai[0];
        ref float FunnyHoverMovement => ref Projectile.ai[1];
        public int HitTarget = -1;
        ref float AttackTimer => ref Projectile.localAI[2];
        private bool hoverleft;
        private bool reposition;
        private Vector2 hoverrng;
        public static Item? FakeItem = null; // fake item exclusively used so that the accessory consumes ammo using vanilla method

        public void ConsumeAmmo(int ammoid)
        {
            if (FakeItem == null || FakeItem.useAmmo != ammoid)
            {
                FakeItem = new Item
                {
                    useAmmo = Main.LocalPlayer.FindAmmo([AmmoID.Arrow, AmmoID.Bullet, AmmoID.Rocket, AmmoID.CandyCorn, AmmoID.Stake]).ammo
                };
            }
            if (Main.rand.NextBool(3)) //66% chance to not consume
                Main.player[Projectile.owner].PickAmmo(FakeItem, out int _, out float _, out int _, out float _, out int _);
        }

        public static int RocketTypeAi(int ammoitem)
        {
            return ammoitem switch
            {
                ItemID.RocketI => 1,
                ItemID.RocketII => 2,
                ItemID.RocketIII => 3,
                ItemID.RocketIV => 4,
                ItemID.MiniNukeI => 5,
                ItemID.MiniNukeII => 6,
                ItemID.ClusterRocketI => 7,
                ItemID.ClusterRocketII => 8,
                ItemID.DryRocket => 9,
                ItemID.WetRocket => 10,
                ItemID.LavaRocket => 11,
                ItemID.HoneyRocket => 12,
                _ => 1,
            };
        }

        public static class AttackCooldown
        {
            public static int Bullets => 12;
            public static int Arrows => 40;
            public static int Rockets => 120;
        }

        public static class AttackMode
        {
            public const int Default = 0;
            public const int Bullets = 1;
            public const int Arrows = 2;
            public const int Rockets = 3;
        }

        public static string ShotSourceString => "MiniSaucerShot";
        public static float ScalingArmorPenetration => 0.33f;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            NPC? target = null;
            Item ammo = player.FindAmmo([AmmoID.Arrow, AmmoID.Bullet, AmmoID.Rocket, AmmoID.CandyCorn, AmmoID.Stake]);
            int damage = (int)player.GetTotalDamage(DamageClass.Ranged).ApplyTo(UfoMinionEffect.BaseDamage(player) + ammo.damage);
            float shotspeed = ammo.shootSpeed + 14;

            int switcher = (ammo.ammo == AmmoID.Bullet || ammo.ammo == AmmoID.CandyCorn) ? AttackMode.Bullets : (ammo.ammo == AmmoID.Arrow || ammo.ammo == AmmoID.Stake) ? AttackMode.Arrows : ammo.ammo == AmmoID.Rocket ? AttackMode.Rockets : AttackMode.Default;
            if (player.Alive() && player.FargoSouls().MiniSaucer)
                Projectile.timeLeft = 2;

            if (HitTarget.IsWithinBounds(Main.maxNPCs) && Main.npc[HitTarget] is NPC npc && npc.CanBeChasedBy())
                target = npc;


            if (target != null && PlayerHitTimer > 0 && switcher != AttackMode.Default)
            {
                PlayerHitTimer--;
                AttackTimer++;
                switch (switcher) //attacks
                {
                    case AttackMode.Bullets:
                        HoveringMovement(target.Top, target.Center);
                        if (AttackTimer >= AttackCooldown.Bullets)
                        {
                            AttackTimer = 0;
                            if (Projectile.owner == Main.myPlayer)
                            {
                                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(ShotSourceString), Projectile.Center + Projectile.velocity, Vector2.UnitX.RotatedBy(Projectile.rotation + MathHelper.PiOver2) * shotspeed, ammo.shoot, damage, ammo.knockBack / 2, player.whoAmI);
                                ConsumeAmmo(ammo.ammo);
                            }
                            SoundEngine.PlaySound(SoundID.Item11 with { Volume = 0.5f }, Projectile.Center);
                        }
                        break;

                    case AttackMode.Arrows:
                        if (reposition)
                        {
                            float reporng = 64;
                            hoverrng = new Vector2(Main.rand.NextFloat(-reporng, reporng), Main.rand.NextFloat(-reporng, reporng));
                            reposition = false;
                        }
                        Vector2 pos = target.Top + new Vector2(0, -160);
                        Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, pos + hoverrng, Projectile.velocity, 1.5f, 1.5f);
                        Projectile.rotation = Projectile.rotation.AngleLerp(Projectile.DirectionTo(target.Center).ToRotation() - MathHelper.PiOver2, 0.2f);

                        if (Projectile.DistanceSQ(pos + hoverrng) < 64f.Squared())
                        {
                            if (AttackTimer >= AttackCooldown.Arrows / 2 && AttackTimer % (AttackCooldown.Arrows / 10) == 0)
                            {
                                if (Projectile.owner == Main.myPlayer)
                                {
                                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(ShotSourceString), Projectile.Center + Projectile.velocity, Vector2.UnitX.RotatedBy(Projectile.rotation + MathHelper.PiOver2) * shotspeed, ammo.shoot, damage, ammo.knockBack / 2, player.whoAmI);
                                    ConsumeAmmo(ammo.ammo);
                                }
                                SoundEngine.PlaySound(SoundID.Item5 with { Volume = 0.5f }, Projectile.Center);
                            }
                        }
                        if (AttackTimer >= AttackCooldown.Arrows)
                        {
                            AttackTimer = 0;
                            reposition = true;
                        }
                        break;

                    case AttackMode.Rockets:
                        if (reposition)
                        {
                            if (hoverleft) hoverleft = false;
                            else hoverleft = true;
                            reposition = false;
                        }
                        float rotation;
                        Vector2 corner = hoverleft ? target.TopLeft : target.TopRight;
                        Vector2 dest = new(corner.X + target.width * 3 * (hoverleft ? 1 : -1), corner.Y - target.height * 1.5f);
                        if (Projectile.Center.DistanceSQ(dest) > 4f.Squared())
                        {
                            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, dest, Projectile.velocity, 1f, 1.5f);
                            rotation = dest.X > Projectile.Center.X ? 0.5f : -0.5f;
                        }
                        else //snap to position
                        {
                            Projectile.velocity = Vector2.Zero;
                            Projectile.Center = dest;
                            rotation = 0;
                        }
                        Projectile.rotation = Projectile.rotation.AngleLerp(rotation, 0.2f);

                        if (AttackTimer >= AttackCooldown.Rockets / 2 && AttackTimer % (AttackCooldown.Rockets / 10) == 0)
                        {
                            if (Projectile.owner == Main.myPlayer)
                            {
                                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity, Vector2.UnitX.RotatedBy(Projectile.rotation).RotatedByRandom(MathHelper.TwoPi) * shotspeed, ModContent.ProjectileType<SaucerRocket>(), damage, ammo.knockBack / 2, player.whoAmI, target.whoAmI, 20f, RocketTypeAi(ammo.type));
                                ConsumeAmmo(ammo.ammo);
                            }
                            SoundEngine.PlaySound(SoundID.Item39, Projectile.Center);
                        }
                        if (AttackTimer >= AttackCooldown.Rockets)
                        {
                            AttackTimer = 0;
                            reposition = true;
                        }
                        break;

                    default:
                        Main.NewText("you shouldnt be seeing this text, show schmoovi");
                        break;
                }
            }
            else //idle
            {
                HitTarget = -1;
                AttackTimer = 0;
                HoveringMovement(player.Top, player.Center);
            }

            float dist = Projectile.DistanceSQ(player.Center);
            if ((switcher == AttackMode.Default && dist > 2000f.Squared()) || (switcher != AttackMode.Default && dist > 3500f.Squared()))
            {
                AttackTimer = 0;
                Projectile.Center = player.Center;
            }
            if (PlayerHitCooldown > 0)
                PlayerHitCooldown--;
            float lightFade = (255f - Projectile.alpha) / 255f;
            Color color = Color.Cyan;
            Lighting.AddLight(Projectile.Center + Projectile.velocity, lightFade * color.R / 255f, lightFade * color.G / 255f, lightFade * color.B / 255f);
        }
        public void HoveringMovement(Vector2 pos, Vector2 rotateat)
        { //only used by idle and bullet behavior
            if (FunnyHoverMovement >= 64) hoverleft = false;
            if (FunnyHoverMovement <= -64) hoverleft = true;
            if (hoverleft) FunnyHoverMovement += 2;
            else FunnyHoverMovement -= 2;

            float resistance = Projectile.velocity.Length() * 1 / 50f;
            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, pos + new Vector2(FunnyHoverMovement, -128 + Math.Abs(FunnyHoverMovement / 2)), Projectile.velocity, 1 - resistance, 1 + resistance);
            Projectile.rotation = Projectile.rotation.AngleLerp(Projectile.DirectionTo(rotateat).ToRotation() - MathHelper.PiOver2, 0.2f);
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
    public class MiniSaucerGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool SharedIFrames;
        public bool SourceWasSaucer;
        public int Frames = 10;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source?.Context == MiniSaucer.ShotSourceString
                || (source is EntitySource_Parent e && e.Entity is Projectile p
                    && (p.type == ModContent.ProjectileType<SaucerRocket>() || p.GetGlobalProjectile(this).SourceWasSaucer)))
            {
                SourceWasSaucer = true;
                if (!projectile.usesLocalNPCImmunity
                    && (projectile.penetrate > 1 || projectile.penetrate <= -1 || ImmunitySystem.ExemptTypes[projectile.type]))
                {
                    SharedIFrames = true;
                    projectile.usesIDStaticNPCImmunity = false;
                    if (projectile.idStaticNPCHitCooldown != -1)
                    {
                        Frames = projectile.idStaticNPCHitCooldown;
                        projectile.idStaticNPCHitCooldown = -1;
                    }
                    projectile.usesLocalNPCImmunity = true;
                    projectile.localNPCHitCooldown = Frames;
                }
            }
        }
        public override bool? CanHitNPC(Projectile projectile, NPC target)
        {
            if (SharedIFrames && ImmunitySystem.PerIDStaticNPCImmunity[projectile.type, target.whoAmI] > Main.GameUpdateCount)
                return false;
            return base.CanHitNPC(projectile, target);
        }
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (SourceWasSaucer)
            {
                modifiers.ScalingArmorPenetration += MiniSaucer.ScalingArmorPenetration;
            }
        }
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (SharedIFrames)
                ImmunitySystem.PerIDStaticNPCImmunity[projectile.type, target.whoAmI] = Main.GameUpdateCount + (uint)Frames;
        }
        public override GlobalProjectile Clone(Projectile? from, Projectile to)
        {
            var saucerGlobal = (MiniSaucerGlobalProjectile)base.Clone(from, to);
            saucerGlobal.SharedIFrames = SharedIFrames;
            saucerGlobal.SourceWasSaucer = SourceWasSaucer;
            saucerGlobal.Frames = Frames;
            return saucerGlobal;
        }
    }

    // This system makes it so projectiles fired from
    // Mini Saucer don't conflict with ones that aren't,
    // while maintaining ID static IFrame functionality.
    [ReinitializeDuringResizeArrays]
    public class ImmunitySystem : ModSystem
    {
        public static uint[,] PerIDStaticNPCImmunity = new uint[ProjectileLoader.ProjectileCount, Main.maxNPCs];
        public static bool[] ExemptTypes = SoulsProjectileSets.ProjectileFactory.CreateBoolSet(false, ProjectileID.ExplosiveBullet);
    }
}