using Fargowiltas.Content.NPCs;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class MegaFlameburst : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_668";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Mega Flameburst");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            AIType = ProjectileID.Bullet;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            float basedamage = Projectile.ai[1];

            //Nature Scaling
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<NatureForce>()))
            {   
                if (Projectile.scale == 1f) Projectile.scale = 3f;
                if (Projectile.scale > 2f) Projectile.scale -= 1 / 30f;
                float modifier = Projectile.scale / 2f;
                Projectile.damage = (int)(basedamage * modifier); 
            }
            else
            {
                Projectile.scale = 2f;
            }


            // Spirit Homing
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<SpiritForce>())) {

                const int aislotHomingCooldown = 0;
                const int homingDelay = 5;
                const float desiredFlySpeedInPixelsPerFrame = 16;
                const float amountOfFramesToLerpBy = 20; // minimum of 1, please keep in full numbers even though it's a float!

                Projectile.ai[aislotHomingCooldown]++;
                if (Projectile.ai[aislotHomingCooldown] > homingDelay)
                {
                    Projectile.ai[aislotHomingCooldown] = homingDelay; //cap this value 

                    NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 480));
                    if (n.Alive())
                    {
                        Vector2 desiredVelocity = Projectile.SafeDirectionTo(n.Center) * desiredFlySpeedInPixelsPerFrame;
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                    }
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            
            //Will Shred
            FargoSoulsGlobalNPC modNPC = target.FargoSouls();
            if (modNPC.ApprenticeWillShred < 5 && modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<WillForce>()))
            {
                modNPC.ApprenticeWillShred++;
            }
            //Earth Debuff
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<EarthForce>()))
            {
                target.AddBuff(ModContent.BuffType<ApprenticeEarthBuff>(), 90);
            }

            base.OnHitNPC(target, hit, damageDone);
        }

        public override void OnKill(int timeleft)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, Projectile.Center);

            const int num226 = 12;
            for (int i = 0; i < num226; i++)
            {
                Vector2 vector6 = Vector2.UnitX.RotatedBy(Projectile.rotation) * 6f;
                vector6 = vector6.RotatedBy((i - (num226 / 2 - 1)) * 6.28318548f / num226, default) + Projectile.Center;
                Vector2 vector7 = vector6 - Projectile.Center;
                int num228 = Dust.NewDust(vector6 + vector7, 0, 0, DustID.FlameBurst, 0f, 0f, 0, default, 1.5f);
                Main.dust[num228].noGravity = true;
                Main.dust[num228].velocity = vector7;
            }

            //Terra Explosion
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<TerraForce>()))
            {
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ApprenticeExplosion>(), Projectile.damage / 2, 0, Projectile.owner);
            }
        }
    }
}
