using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.IO;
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
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public ref float HiveLocation => ref Projectile.ai[2];
        public int Variant;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Variant);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Variant = reader.ReadInt32();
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
            Player player = Main.player[Projectile.owner];

            Projectile.Animate(2);
            float distance = Vector2.Distance(Main.player[Projectile.owner].Center, Projectile.Center);
            if (distance > 4000)
            {
                Projectile.Kill();
            }

            if (!Main.projectile[(int)HiveLocation].active)
                Projectile.Kill();
        }

        public override void OnSpawn(IEntitySource source)
        {
            WeightedRandom<int> wr = new(Main.rand.Next());

            wr.Add(0, 22);
            wr.Add(1, 7);
            wr.Add(2, 1);

            Variant = wr.Get();
        }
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

            Rectangle sourceRectangle = new Rectangle(startX, startY, frameWidth, frameHeight);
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