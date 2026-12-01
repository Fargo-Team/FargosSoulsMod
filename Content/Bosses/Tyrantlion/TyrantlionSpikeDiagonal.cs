 
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class TyrantlionSpikeDiagonal : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Tyrantlion.TyrantlionSpikeDiagonal.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public static int BaseWidth => 172;
        public static int BaseHeight => 126;
        public override void SetDefaults()
        {
            Projectile.width = BaseWidth;
            Projectile.height = BaseHeight;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 70;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Direction => ref Projectile.ai[2];

        public ref float SpriteVariant => ref Projectile.localAI[2];

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(SpriteVariant);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            SpriteVariant = reader.ReadSingle();
        }
        public override void AI()
        {
            float spawnTime = 10;
            if (Timer <= spawnTime)
            {
                float progress = Timer / spawnTime;
                Projectile.scale = progress;
                int h = Projectile.height;
                if (Direction < 0)
                    Projectile.position = Projectile.Right + Vector2.UnitY * Projectile.height / 2;
                else
                    Projectile.position = Projectile.Left + Vector2.UnitY * Projectile.height / 2;
                Projectile.width = (int)(BaseWidth * Projectile.scale);
                Projectile.height = (int)(BaseHeight * Projectile.scale);
                if (Direction < 0)
                    Projectile.Right = Projectile.position - Vector2.UnitY * Projectile.height / 2;
                else
                    Projectile.Left = Projectile.position - Vector2.UnitY * Projectile.height / 2;

                
                if (Timer == 0)
                {
                    Vector2 pos = new(Projectile.Center.X, Tyrantlion.FindGround(Projectile.Bottom + Direction * Vector2.UnitX * BaseWidth / 2).Y);
                    float yBase = pos.Y;
                    for (int i = 0; i <= BaseWidth / 2 + 15; i += 16)
                    {
                        float y = Tyrantlion.FindGround(Projectile.Top + Direction * Vector2.UnitX * i).Y;
                        if (y < yBase + 16 * 2)
                            pos.Y = Math.Max(pos.Y, y);
                    }
                    Projectile.Bottom = pos;
                }

                for (int j = 0; j < 2; j++)
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 dustPos = Projectile.Bottom + i * Vector2.UnitX * Projectile.width / 2;
                        dustPos = Tyrantlion.FindGround(dustPos);
                        Vector2 vel = -Vector2.UnitY * 1.4f + Vector2.UnitX * i;
                        vel *= Main.rand.NextFloat(2f, 6f) * Projectile.scale;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);

                        Dust.NewDust(dustPos - Vector2.UnitX * 4, 8, 2, DustID.Sand, 0, -1);

                        Tyrantlion.SmokeParticle(dustPos, vel, Tyrantlion.DustColor, 30, 0.7f, 0.7f);
                    }
                }

            }
            if (Projectile.timeLeft < 10)
            {
                Projectile.Opacity -= 0.1f;
                Projectile.damage = 0;
            }
            Timer++;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.direction = Projectile.spriteDirection = (int)Direction;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}