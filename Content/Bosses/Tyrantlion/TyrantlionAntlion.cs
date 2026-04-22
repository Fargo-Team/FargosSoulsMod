using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class TyrantlionAntlion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Tyrantlion", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 60;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float PlayerID => ref Projectile.ai[1];
        public override void AI()
        {
            Projectile.velocity.Y += 0.4f;

            Player player = FargoSoulsUtil.PlayerExists(PlayerID);

            Projectile.velocity.X += Math.Sign(Projectile.HorizontalDirectionTo(player.Center)) * 0.2f;
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -6, 6);

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (++Projectile.frameCounter > 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
            Timer++;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Timer > 10)
            {
                return true;
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}