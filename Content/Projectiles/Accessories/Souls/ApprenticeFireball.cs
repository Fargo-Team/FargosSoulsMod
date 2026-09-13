using Fargowiltas.Content.NPCs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ApprenticeFireball : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", Name);

        public float darkartist = 0f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 18;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            AIType = ProjectileID.Bullet;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;


        }

        public override void OnSpawn(IEntitySource source)
        {
            FargoSoulsPlayer modPlayer = Main.player[Projectile.owner].FargoSouls();

            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<DeathForce>())) Projectile.penetrate = 2;
            Main.NewText(Projectile.penetrate);

            base.OnSpawn(source);
        }

        public override void AI()
        {

            if (++Projectile.frameCounter > 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }

            if (Projectile.frame >= Main.projFrames[Type])
            {
                Projectile.frame = 0;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            float basedamage = Projectile.ai[1];

            darkartist = Projectile.ai[2];

            

            //Nature Scaling
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<NatureForce>()))
            {
                if (Projectile.scale == 1f) Projectile.scale = 1.5f;
                if (Projectile.scale > 1f) Projectile.scale -= 1 / 60f;
                if (Projectile.scale < 1f) Projectile.scale = 0.999f; //LOL
                float modifier = (Projectile.scale - 1f) * 0.5f;
                Projectile.damage = (int)(basedamage + (basedamage * modifier));
            }
            else
            {
                Projectile.scale = 1f;
            }

            if (darkartist > 0) //dartist size change
            {
                Projectile.width = 58;
                Projectile.height = 22;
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

            Projectile.damage /= 2;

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

            SoundEngine.PlaySound(SoundID.DD2_GoblinBomb, Projectile.Center);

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
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ApprenticeExplosion>(), Projectile.damage, 0, Projectile.owner, ai0: darkartist);
            }

            //Cosmos/Life Pickup
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<CosmoForce>()) || modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<LifeForce>()))
            {
                int n = Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, ModContent.ItemType<ApprenticeBooster>(), noGrabDelay: true);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            Texture2D t;
            if (darkartist > 0)
            {
                t = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", "DarkArtistFireball")).Value;
            } else
            {
                t = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", "ApprenticeFireball")).Value;
            }
            bool right = Projectile.Center.X > player.Center.X;

            SpriteEffects effect = right ? SpriteEffects.None : SpriteEffects.FlipVertically;

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: t, effects: effect);


            /*
            Rectangle source = new Rectangle(0, t.Height / Main.projFrames[Type] * Projectile.frame, t.Width, t.Height / Main.projFrames[Type]);

            Vector2 origin = source.Size() / 2;

            Main.EntitySpriteDraw(
                t,
                Projectile.Center - Main.screenPosition,
                source,
                lightColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effect
            );
            */
            return false;
        }

    }
}
