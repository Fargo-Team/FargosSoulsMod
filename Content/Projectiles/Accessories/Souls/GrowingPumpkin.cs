using System.Collections.Generic;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class GrowingPumpkin : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = 1;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.hide = true;
        }
        public override bool? CanDamage() => Projectile.frame == 4; //only hit enemies when fully grown
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            Projectile.ai[0]++;

            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            bool force = Projectile.ai[2] != 0;
            bool flying = Projectile.ai[2] == 2;

            //falls to the ground
            if (!flying)
            {
                Projectile.velocity.Y = Projectile.velocity.Y + 0.2f;
                if (Projectile.velocity.Y > 16f)
                    Projectile.velocity.Y = 16f;
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.localAI[0] += 1;
                if (Projectile.localAI[0] >= 60)
                    Projectile.localAI[0] = 0;
                if (Projectile.localAI[0] > 30)
                    Projectile.position.Y -= 0.1f;
                else Projectile.position.Y += 0.1f;

                if (Main.rand.NextBool(Projectile.frame < 4 ? 20 : 10))
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Bottom + Vector2.UnitX * Projectile.width * Main.rand.NextFloatDirection() / (Projectile.frame < 4 ? 4 : 2), DustID.Dirt, Scale: Projectile.scale * 0.4f);
                    d.velocity = new(Main.rand.NextFloatDirection() * 0.3f);
                    d.fadeIn = 0.6f;
                }
            }

            Projectile.damage = PumpkinEffect.BaseDamage(player);

            if (Projectile.frame < 4)
            {
                Projectile.frameCounter++;
                if (Projectile.frameCounter >= 60)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame == 4)
                    {
                        Projectile.ai[1] = 1;
                        for (int i = 0; i < 16; i++)
                        {
                            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.OrangeTorch, Scale: Projectile.scale * 1.5f);
                            d.velocity *= 2.5f;
                            d.customData = (int)0;
                        }
                    }
                }
            }
            else
            {
                Projectile.Animate(12, 4, 4);
                Lighting.AddLight(Projectile.Center, TorchID.Orange);
                foreach (var hitPlayer in Main.ActivePlayers)
                {
                    if (hitPlayer.Alive() && hitPlayer.Hitbox.Intersects(Projectile.Hitbox))
                    {
                        if (Main.myPlayer == hitPlayer.whoAmI)
                        {
                            int heal = force ? 36 : 18;
                            FargoGlobalItem.OnRetrievePickup(hitPlayer);
                            hitPlayer.FargoSouls().HealPlayer(heal);
                        }
                        SoundEngine.PlaySound(SoundID.Item2, hitPlayer.Center);
                        Projectile.Kill();
                    }
                }

                if (Projectile.ai[0] > 60 * 20) //make Projectile shrink and disappear after this many seconds instead of lasting forever
                    Projectile.ai[1] -= 0.05f;

                if (Projectile.ai[1] <= 0)
                    Projectile.Kill();
            }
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

        public override void OnKill(int timeLeft)
        {
            //dont do fire explosion on death if it dies from scale thing or isnt full grown
            if (Projectile.ai[1] <= 0 || Projectile.frame < 4)
                return;

            //leave some fire behind
            Projectile[] fires = FargoSoulsUtil.XWay(5, Projectile.GetSource_FromThis(), Projectile.Center, ModContent.ProjectileType<PumpkinFlame>(), 3, Projectile.damage, 0);
            SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);

            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.OrangeTorch, Scale: Projectile.scale * 1.5f);
                d.velocity *= 2.5f;
                d.customData = (int)0; //this gives torch dust tile collision

                Dust p = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Pumpkin, Scale: Projectile.scale * 1.5f);
                p.velocity *= 2.5f;
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = Projectile.ai[2] == 2 ? FargoAssets.GetTexture2D("Content/Projectiles/Accessories/Souls", Name + "Force").Value : TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle rectangle = new(0, frameY, t.Width, sizeY);

            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float scale = Projectile.ai[1] == 0 ? Projectile.scale : Projectile.ai[1];
            float offset = (scale - 1) * 16;
            Vector2 pos = Projectile.Center + Vector2.UnitY * (Projectile.gfxOffY + 2 - offset);
            Main.EntitySpriteDraw(t, pos - Main.screenPosition, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, scale, spriteEffects, 0);
            return false;
        }
    }
}