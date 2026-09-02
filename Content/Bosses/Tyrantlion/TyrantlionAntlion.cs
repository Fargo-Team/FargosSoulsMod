using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Tyrantlion
{

    public class TyrantlionAntlion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Tyrantlion", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 9;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.timeLeft = 60 * 60;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float PlayerID => ref Projectile.ai[1];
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
            if (SpriteVariant == 0)
                SpriteVariant = 1;
            Projectile.velocity.Y += 0.4f;

            if (Projectile.velocity.Y > -3 && Projectile.frame == 0)
            {
                SpriteVariant = 2;
            }

            Player player = FargoSoulsUtil.PlayerExists(PlayerID);

            if (player != null && player.Alive())
                Projectile.velocity.X += Math.Sign(Projectile.HorizontalDirectionTo(player.Center)) * 0.2f;
            Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X, -6, 6);

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (++Projectile.frameCounter > 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type] - (SpriteVariant - 1 == 0 ? 2 : 1))
                {
                    if (SpriteVariant - 1 == 1)
                    {
                        Projectile.frame = Main.projFrames[Type] - 1;
                    }
                    if (SpriteVariant - 1 == 0)
                        Projectile.frame = 0;
                }
            }
            if (Timer > 5)
                Projectile.tileCollide = true;
            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Timer++;
            }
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
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = new(65 * ((int)SpriteVariant - 1), (texture.Height / Main.projFrames[Type]) * Projectile.frame, texture.Width / 2, texture.Height / Main.projFrames[Type]);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, rect.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}