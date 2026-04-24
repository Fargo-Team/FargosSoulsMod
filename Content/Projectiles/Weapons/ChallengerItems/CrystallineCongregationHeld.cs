using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{

    public class CrystallineCongregationHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", "CrystallineCongregation");

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public override bool? CanDamage() => false;

        ref float Timer => ref Projectile.ai[0];
        public bool Released;
        public float LockRotation;
        public int LockDirection;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player == null || !player.Alive())
            {
                Projectile.Kill();
                return;
            }
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);

            float oldrot = Projectile.rotation;
            if (Main.myPlayer == Projectile.owner && LockRotation == 0)
            {
                Projectile.direction = player.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
                player.ChangeDir(Projectile.direction);
                Projectile.velocity = pcenter.DirectionTo(Main.MouseWorld);
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld);
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
            }
            else if (LockRotation != 0)
            {
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, LockRotation - MathHelper.PiOver2);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, LockRotation - MathHelper.PiOver2);
            }

            //Dust.QuickDust(Projectile.Center + Projectile.velocity * 60, Color.Green);

            Lighting.AddLight(Projectile.Center + Projectile.velocity * 60, TorchID.Pink);

            if (!player.CannotUseItems())
            {
                if (player.channel) //holding
                {
                    int count = Main.projectile.Where(p => p.TypeAlive(ModContent.ProjectileType<CrystallineCongregationProj>()) && p.owner == player.whoAmI && p.As<CrystallineCongregationProj>().home).Count();
                    if (Timer++ >= player.itemAnimationMax && count < 30 && player.CheckMana(player.HeldItem, pay: true))
                    {
                        int spread = 35;
                        Vector2 pos = Main.MouseWorld + new Vector2(Main.rand.Next(-spread, spread), Main.rand.Next(-spread, spread));
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<CrystallineCongregationProj>(), Projectile.damage, Projectile.knockBack, player.whoAmI);
                        SoundEngine.PlaySound(SoundID.Item101, Projectile.Center);
                        Timer = 0;
                    }
                }
                else //releasing
                {
                    if (!Released)
                    {
                        Released = true;
                        LockRotation = Projectile.rotation;
                        LockDirection = player.direction;
                        Timer = (player.itemAnimationMax * 10) + 1;
                    }
                    Projectile.rotation = LockRotation;

                    if (Timer-- <= 1)
                        Projectile.Kill();
                }
            }
            else Projectile.Kill();
        }

        public override void PostAI()
        {
            Player player = Main.player[Projectile.owner];

            //i am too lazy to remove the vanilla held proj aistyle for the endlag
            //so just force the apt variables to be stationary
            if (LockRotation != 0)
            {
                Projectile.rotation = LockRotation;
                if (player != null && player.Alive())
                {
                    player.itemRotation = LockRotation + (player.direction < 1 ? MathHelper.Pi : 0);
                }
            }
        }
    }
}
