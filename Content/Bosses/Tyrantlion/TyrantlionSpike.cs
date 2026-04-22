using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class TyrantlionSpike : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Tyrantlion", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        public static int BaseWidth => 50;
        public static int BaseHeight => 150;
        public override void SetDefaults()
        {
            Projectile.width = BaseWidth;
            Projectile.height = BaseHeight;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 2f;
            Projectile.timeLeft = 60 * 60 * 60;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Owner => ref Projectile.ai[2];

        public ref float SpriteVariant => ref Projectile.localAI[2];
        public override void AI()
        {
            int ownerid = (int)Owner;
            if (!ownerid.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            NPC owner = Main.npc[ownerid];
            if (!owner.TypeAlive<Tyrantlion>())
            {
                Projectile.Kill();
                return;
            }
            float spawnTime = 40;
            if (Timer <= spawnTime)
            {
                float progress = Timer / spawnTime;
                Projectile.scale = progress * 2;
                Projectile.position = Projectile.Center;
                Projectile.width = (int)(BaseWidth * Projectile.scale);
                Projectile.height = (int)(BaseHeight * Projectile.scale);
                Projectile.Center = Projectile.position;
                Vector2 pos = Tyrantlion.FindGround(Projectile.Bottom);
                for (int i = -BaseWidth / 2; i <= BaseWidth / 2 + 15; i += 16)
                {
                    pos.Y = Math.Max(pos.Y, Tyrantlion.FindGround(Projectile.Top + Vector2.UnitX * i).Y);
                }
                pos = Vector2.SmoothStep(pos + Vector2.UnitY * Projectile.height, pos, progress);
                Projectile.Bottom = pos;
                if (Timer < spawnTime)
                {
                    Projectile.position.X += Main.rand.NextFloat(-3, 3);
                }

                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 dustPos = Projectile.Bottom + i * Vector2.UnitX * Projectile.width / 2;
                    dustPos = Tyrantlion.FindGround(dustPos);
                    Vector2 vel = -Vector2.UnitY * 1.4f + Vector2.UnitX * i;
                    vel *= Main.rand.NextFloat(2f, 6f) * Projectile.scale;
                    vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.5f);
                    Particle p = new SmokeParticle(dustPos, vel, Color.Lerp(Color.Goldenrod, Color.LightYellow, 0.3f), 30, 0.7f, 0.02f, Main.rand.NextFloat(MathF.Tau / 4));
                    p.Spawn();
                }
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
            if (SpriteVariant == 0)
            {
                SpriteVariant = 1;
                Projectile.frame = Main.rand.Next(3);
                if (Main.rand.NextBool(500))
                    Projectile.frame = 3;
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}