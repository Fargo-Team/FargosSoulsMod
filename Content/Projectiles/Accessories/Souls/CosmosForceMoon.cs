using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class CosmosForceMoon : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.CosmoForceMoon.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 410;
            Projectile.height = 410;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.DamageType = DamageClass.Generic;

            Projectile.extraUpdates = 0;

            Projectile.penetrate = 1;

            Projectile.scale = 0f;
            Projectile.Opacity = 0f;

            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = false;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        ref float State => ref Projectile.ai[1];
        ref float FragmentType => ref Projectile.ai[2];
        public override bool? CanHitNPC(NPC target)
        {
            if (State == 0)
                return false;
            return base.CanHitNPC(target);
        }
        public override void AI()
        {
            Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.1f);
            Projectile.scale = MathHelper.Lerp(Projectile.scale, 1f, 0.1f);
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.frame = (int)FragmentType;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;

                SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);

                //Projectile.rotation = Main.rand.NextFloat(MathF.Tau);
            }
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive())
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.Distance(player.Center) > 1200)
            {
                Projectile.Kill();
                return;
            }

            if (State == 0)
            {
                if (Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                    Projectile.tileCollide = false;

                if (player.HeldItem != null && player.HeldItem.damage > 0 && (player.controlUseItem || Main.mouseRight)) //it's being held
                {
                    int distance = 160;
                    float spinFrames = 90;
                    var moons = Main.projectile.Where(p => p.TypeAlive(Type) && p.owner == player.whoAmI && p.ai[1] == 0).ToList();
                    float offset = moons.IndexOf(Projectile) * MathF.Tau / moons.Count;
                    float rotation = MathF.Tau * (Main.GameUpdateCount % spinFrames) / spinFrames;

                    Projectile.Center = player.Center + Vector2.UnitX.RotatedBy(offset + rotation) * distance;
                }
                else // player stops holding it
                {
                    State = 1;
                    if (Main.myPlayer == player.whoAmI)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.ThrowShort, Projectile.Center);
                        Projectile.velocity = Projectile.DirectionTo(Main.MouseWorld) * 2;
                        Projectile.netUpdate = true;
                        NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, Projectile.whoAmI);
                    }


                }
            }
            else
            {
                Projectile.rotation += 0.3f;
                Projectile.extraUpdates = 1;
                Projectile.Opacity = 1;
                Projectile.scale = 1f;
                Projectile.tileCollide = true;
                Projectile.velocity *= 1.06f;
                Projectile.velocity = Projectile.velocity.ClampLength(0, 20f);
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = (int)(Projectile.width / Math.Sqrt(2));
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            Rectangle trailHitbox = projHitbox;
            trailHitbox.X = (int)Projectile.oldPosition.X;
            trailHitbox.Y = (int)Projectile.oldPosition.Y;
            if (trailHitbox.Intersects(targetHitbox))
                return true;

            float dummy = 0f;
            Vector2 end = Projectile.Center;
            Vector2 tip = Projectile.oldPosition + Projectile.Size / 2;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, Projectile.width / 2, ref dummy))
                return true;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

            if (Main.LocalPlayer.active)
                CameraSystem.StartScreenshake(Projectile.Center, 4, 8);

            if (Projectile.owner == Main.myPlayer)
            {
                int solar = ModContent.ItemType<SolarBooster>();
                int vortex = ModContent.ItemType<VortexBooster>();
                int nebula = ModContent.ItemType<NebulaBooster>();
                int stardust = ModContent.ItemType<StardustBooster>();

                List<int> possibleBoosters = [solar, vortex, nebula, stardust];

                int itemType = possibleBoosters[(int)FragmentType];
                int n = Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, itemType, noGrabDelay: true);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, n, 1f);
            }

            List<Color> colors = [Color.Yellow, Color.LightCyan, Color.Magenta, Color.Cyan];
            FargoSoulsUtil.DustRing(Projectile.Center, 15, DustID.PortalBoltTrail, 20, color: colors[(int)FragmentType] with { A = 50 }, scale: 2.5f);
            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(Projectile.Center, 0, 0, Main.rand.NextFromList(DustID.DarkCelestial, DustID.Heavenforge, DustID.StarRoyale, DustID.Astra), Scale: 1.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = 15 * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 30 * i);
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            //Color glow = new Color(Main.DiscoR + 210, Main.DiscoG + 210, Main.DiscoB + 210) * Projectile.Opacity;
            //Color glow2 = new Color(Main.DiscoR + 50, Main.DiscoG + 50, Main.DiscoB + 50) * Projectile.Opacity;
            Color glow = FragmentType switch
            {
                1 => Color.LightCyan,
                2 => Color.Magenta,
                3 => Color.Cyan,
                _ => Color.Yellow
            };

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = glow * 0.35f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            Main.spriteBatch.Draw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            Main.spriteBatch.Draw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), glow * 0.35f, Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.ResetToDefault();
            return false;
        }
    }
}