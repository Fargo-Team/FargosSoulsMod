using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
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
    public class ApprenticeExplosion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", Name);
        public float darkartist = 0f;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        private int fpf = 4;
        public override void SetDefaults()
        {
            Projectile.width = 104;
            Projectile.height = 104;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.projFrames[Type] * fpf;
            Projectile.tileCollide = false;
            Projectile.light = 0.75f;
            Projectile.ignoreWater = true;
            AIType = ProjectileID.Bullet;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter > fpf)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }

            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            darkartist = Projectile.ai[0];

            if (darkartist > 0)
            {
                Projectile.scale = 1.2f;
            }

            if (Projectile.frame >= Main.projFrames[Type])
            {
                Projectile.Kill();
            }
            Projectile.velocity = Vector2.Zero;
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

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t;
            if (darkartist > 0)
            {
                t = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", "DarkArtistExplosion")).Value;
            }
            else
            {
                t = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", "ApprenticeExplosion")).Value;
            }

            Rectangle source = new Rectangle(0, t.Height / Main.projFrames[Type] * Projectile.frame, t.Width, t.Height / Main.projFrames[Type]);

            Vector2 origin = source.Size() / 2;

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: t);
            return false;
        }
    }
}