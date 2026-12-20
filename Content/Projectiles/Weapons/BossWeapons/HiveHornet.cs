using System.IO;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class HiveHornet : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.HiveHornet.KEY;
        public int HiveLocation;
        public int Variant;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Variant);
            writer.Write(HiveLocation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Variant = reader.ReadInt32();
            HiveLocation = reader.ReadInt32();
        }
        public override void SetDefaults()
        {
            Projectile.width = 39;
            Projectile.height = 31;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            int hiveIdentity = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, HiveLocation, ModContent.ProjectileType<HiveSentry>());
            if (Main.projectile.IndexInRange(hiveIdentity))
            {
                Projectile hive = Main.projectile[hiveIdentity];
                if (!hive.active)
                {
                    hive.Kill();
                    Projectile.Kill();
                }
                float distance = Vector2.Distance(Main.player[Projectile.owner].Center, Projectile.Center);
                if (distance > 4000)
                {
                    hive.Kill();
                    Projectile.Kill();
                }

                Projectile.spriteDirection = Projectile.direction = -Projectile.DirectionTo(hive.Center).X.NonZeroSign();
            }
            Projectile.Animate(2);
        }
        public override void OnSpawn(IEntitySource source)
        {
            Vector2 offset = new(-4, 55);
            if (!Collision.CanHit(Projectile.Center, 0, 0, Projectile.Center + offset + Vector2.UnitY * ContentSamples.ProjectilesByType[ModContent.ProjectileType<HiveSentry>()].height, 0, 0))
                offset = Vector2.Zero;
            if (Main.myPlayer == Projectile.owner)
                HiveLocation = Projectile.NewProjectile(source, Projectile.Center + offset, Vector2.Zero, ModContent.ProjectileType<HiveSentry>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai2: Projectile.identity);

            WeightedRandom<int> wr = new(Main.rand.Next());

            wr.Add(0, 12);
            wr.Add(1, 1);
            wr.Add(2, 7);

            Variant = wr.Get();
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            int frameHeight = texture.Height / Main.projFrames[Type];
            int frameWidth = texture.Width / 3;
            int startY = frameHeight * Projectile.frame;
            int startX = frameWidth * Variant;

            Rectangle sourceRectangle = new(startX, startY, frameWidth, frameHeight);
            Vector2 origin = sourceRectangle.Size() / 2f;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                new Rectangle(startX, startY, frameWidth, frameHeight), 
                lightColor, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position += Projectile.velocity;
            Projectile.velocity = Vector2.Zero;
            return false;
        }
    }
}