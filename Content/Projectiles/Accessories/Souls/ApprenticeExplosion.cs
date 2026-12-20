using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ApprenticeExplosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ApprenticeExplosion.KEY;
        public ref float DarkArtist => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 104;
            Projectile.height = 104;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.projFrames[Type] * 6;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            AIType = ProjectileID.Bullet;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }
        public override void AI()
        {
            Projectile.Animate(6);
            DarkArtist = Projectile.ai[0];

            if (DarkArtist > 0 && Projectile.scale == 1) 
                Projectile.scale = 1.2f;

            Projectile.velocity = Vector2.Zero;

            if (Main.player[Projectile.owner].FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<SpiritForce>()) || DarkArtist > 0)
                Projectile.FargoSouls().Homing = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();


            //Will Shred
            FargoSoulsGlobalNPC modNPC = target.FargoSouls();
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<WillForce>()))
            {
                target.AddBuff(ModContent.BuffType<ApprenticeWillBuff>(), 120);
            }
            //Earth Debuff
            if (modPlayer.ApprenticeForceList.Contains(ModContent.ItemType<EarthForce>()))
            {
                target.AddBuff(ModContent.BuffType<ApprenticeEarthBuff>(), 120);
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            if (DarkArtist > 0)
                t = FargoTexture.Content.Projectiles.Accessories.Souls.DarkArtistExplosion.Asset.Value;
            
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: t);
            return false;
        }
    }
}