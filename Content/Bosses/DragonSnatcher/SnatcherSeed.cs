using Daybreak.Common.Mathematics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class SnatcherSeed : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.SnatcherSeed.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 200;
            Projectile.aiStyle = -1;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Rectangle source = new(0, t.Height() / 2 * Projectile.frame, t.Width(), t.Height() / 2);

            Vector2 position = Projectile.Center - Main.screenPosition - new Vector2(0, Projectile.gfxOffY);

            if (Projectile.ai[0] == 1)
                position += Main.rand.NextVector2Circular(1, 1);

            Main.EntitySpriteDraw(t.Value, position, source, lightColor * Projectile.Opacity, Projectile.rotation, new Vector2(source.Width/2, source.Height), Projectile.scale, SpriteEffects.None);
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.ai[0] = 1;
                Projectile.timeLeft = 80;
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                    Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                }
                Projectile.velocity = Vector2.Zero;
                
            }
            return false;
        }
        public override void AI()
        {
            if (Projectile.ai[0] == 0) Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.ai[0] == 1)
            {
                Projectile.frame = 1;
                //Projectile.Opacity -= 1 / 80f;
                if (Projectile.timeLeft == 1 && FargoSoulsUtil.HostCheck)
                {
                    //spawn at the center of the tile the projectile is at or next to
                    Point spawnpos = (Projectile.Center +(Projectile.rotation - MathHelper.PiOver2).ToRotationVector2()*10).ToTileCoordinates();
                    if (!WorldGen.SolidOrSlopedTile(Main.tile[spawnpos]))
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            Point testpos = (spawnpos.ToWorldCoordinates() + new Vector2(16, 0).RotatedBy(MathHelper.PiOver4 * i)).ToTileCoordinates();
                            if (WorldGen.SolidOrSlopedTile(Main.tile[testpos]))
                            {
                                spawnpos = testpos;
                                break;
                            }
                        }
                    }
                    
                    NPC.NewNPCDirect(Projectile.GetSource_FromAI(), spawnpos.ToWorldCoordinates() + new Vector2(8,8), ModContent.NPCType<BabySnatcher>());
                }
            }
            

            base.AI();
        }
    }
}
