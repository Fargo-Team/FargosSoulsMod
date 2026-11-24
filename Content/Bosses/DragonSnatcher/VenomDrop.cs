using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class VenomDrop : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;

        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.VenomDrop.KEY;
        public override void SetDefaults()
        {
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.width = Projectile.height = 8;
            Projectile.timeLeft = 300;
            
            
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.ai[2] = Projectile.damage;
                if (oldVelocity.Y < Projectile.velocity.Y)
                {
                    Projectile.ai[0] = 3;
                    Projectile.position.Y = Projectile.position.ToTileCoordinates().ToWorldCoordinates().Y-8;
                }
                else if (oldVelocity.Y > Projectile.velocity.Y)
                {
                    Projectile.ai[0] = 2;
                    
                    
                    Projectile.position.Y = Projectile.position.ToTileCoordinates().ToWorldCoordinates().Y;
                }
                else if (oldVelocity.X < Projectile.velocity.X)
                {
                    Projectile.ai[0] = -1;
                    Projectile.position.X = Projectile.position.ToTileCoordinates().ToWorldCoordinates().X-8;
                }
                else if (oldVelocity.X > Projectile.velocity.X)
                {
                    Projectile.ai[0] = 1;
                    Projectile.position.X = Projectile.position.ToTileCoordinates().ToWorldCoordinates().X;
                }
                Projectile.damage = 0;
                if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.ShimmerWeak2 with { Volume = 0.2f, Pitch = 1}, Projectile.Center);
                Projectile.velocity = Vector2.Zero;
            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            int frame = Projectile.ai[0] == 0 ? 0 : Projectile.ai[0] == 2 ? 1 : Projectile.ai[0] == 3 ? 3 : 2;
            Rectangle source = new(0, t.Height() / 4 * frame, t.Width(), t.Height() / 4);
            SpriteEffects effects = Projectile.ai[0] == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new Vector2(source.Width / 2, source.Height - 4);

            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effects);
            if (Projectile.ai[0] == 0 || true)
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, source, (lightColor with { A = 100 } * (1 - i / 4f) * 0.6f) * Projectile.Opacity, Projectile.oldRot[i], origin, Projectile.scale, effects);
                }

            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override void AI()
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.Hitbox.Intersects(Projectile.Hitbox))
                {
                    player.AddBuff(BuffID.Venom, 2);
                }
            }
            if (Projectile.ai[0] == 0 && Projectile.velocity.Y < 10)
            {
                Projectile.velocity.Y += 0.1f;
                Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            }else if (Projectile.ai[0] == 1 || Projectile.ai[0] == -1)
            {
                Projectile.damage = 0;
                
                Projectile.rotation = MathHelper.PiOver2 * -Projectile.ai[0];
                if (!WorldGen.SolidTile(Main.tile[Projectile.Center.ToTileCoordinates() + new Point((int)Projectile.ai[0], 0)]))
                {
                    Projectile.ai[0] = 0;
                    Projectile.damage = (int)Projectile.ai[2];
                }
                Projectile.velocity.Y = 0.2f;
            }else if (Projectile.ai[0] == 2)
            {
                Projectile.rotation = 0;
                
                Projectile.velocity.Y += 0.1f;
            }else if (Projectile.ai[0] == 3)
            {
                Projectile.rotation = MathHelper.Pi;
                Projectile.velocity = new(0);
                Projectile.ai[1]++;
                if (!WorldGen.SolidTile(Main.tile[Projectile.Center.ToTileCoordinates() + new Point(0, -1)]))
                {
                    Projectile.ai[0] = 0;
                    Projectile.ai[1] = 0;
                    Projectile.damage = (int)Projectile.ai[2];
                }
                if (Projectile.ai[1] >= 60)
                {
                    Projectile.ai[0] = 0;
                    Projectile.ai[1] = 0;
                    Projectile.damage = (int)Projectile.ai[2];
                }
            }
            if (Projectile.timeLeft < 20)
            {
                Projectile.Opacity -= 1 / 20f;
            }
            base.AI();
        }
    }
}
