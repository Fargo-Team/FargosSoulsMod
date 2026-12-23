using System;
using System.Linq;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class Beel : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Misc.Beel.KEY;

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.AmethystHook);
            Item.shoot = ModContent.ProjectileType<BeelProjectile>();
            Item.shootSpeed = 13f;
            Item.width = 16;
            Item.height = 19;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 0, 5);
        }
    }

    public class BeelProjectile : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Beel.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.SingleGrappleHook[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.GemHookAmethyst);
        }

        public override float GrappleRange() => Main.player[Projectile.owner].strongBees ? 450 : 400;
        public override void GrapplePullSpeed(Player player, ref float speed) => speed = player.strongBees ? 13 : 11;
        public override void GrappleRetreatSpeed(Player player, ref float speed) => speed = player.strongBees ? 15 : 13;

        public ref float ShockTimer => ref Projectile.ai[2];
        public override void PostAI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.spriteDirection = Projectile.direction = (Projectile.Center.X - player.Center.X).NonZeroSign();

            if (Projectile.ai[0] == 2f)
            {
                if (ShockTimer >= 0 && Projectile.numUpdates == -1) //mahog should not charge this faster
                {
                    ShockTimer++;
                    if (ShockTimer % 2 == 0)
                    {
                        Vector2 offset = Main.rand.NextVector2CircularEdge(20, 20);
                        Dust d = Dust.NewDustPerfect(Projectile.Center + offset, DustID.PortalBoltTrail, -offset / 8f, newColor: Color.Orange);
                        d.noGravity = true;
                    }
                }
                if (ShockTimer >= 30)
                {
                    ShockTimer = -1;
                    int cap = 0;
                    foreach (NPC n in Main.npc.Where(n => n.Alive() && n.Hostile() && n.CanBeChasedBy() && n.Distance(Projectile.Center) < 360))
                    {
                        if (cap++ > 6)
                            break;
                        SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap, Projectile.Center);
                        if (Main.myPlayer == Projectile.owner)
                        {
                            int dmg = (int)(22 * player.ActualClassDamage(DamageClass.Generic));
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(n.Center) * 20, ModContent.ProjectileType<HoneyLightning>(), dmg, 20, Projectile.owner, n.whoAmI);
                        }
                    }

                    if (cap != 0)
                        SoundEngine.PlaySound(SoundID.NPCDeath57 with { Pitch = 0.4f, PitchVariance = 0.2f }, Projectile.Center);
                    else SoundEngine.PlaySound(SoundID.Item86, Projectile.Center);
                }

                if (Main.myPlayer == Projectile.owner && ShockTimer < 0)
                    player.AddBuff(BuffID.Honey, 241);
            }
        }

        public override bool PreDrawExtras()
        {
            Asset<Texture2D> chainTexture = FargoTexture.Content.Projectiles.BeelChain.Asset;
            Vector2 pos = Projectile.Center;
            Vector2 playerCenter = Main.player[Projectile.owner].MountedCenter;
            Vector2 directionToPlayer = playerCenter - Projectile.Center;
            float chainRotation = directionToPlayer.ToRotation() - MathHelper.PiOver2;
            float distanceToPlayer = directionToPlayer.Length();

            //this is normally a while check in vanilla code, changed to a loop bc i got tired of my game freezing after hooking for no reason???
            //nothing about this code was different from regular vanilla hooks??????????????????????????????????????????
            for (int i = 0; i < 300; i++)
            {
                if (distanceToPlayer > 20f && !float.IsNaN(distanceToPlayer))
                {
                    directionToPlayer /= distanceToPlayer;
                    directionToPlayer *= chainTexture.Height();

                    pos += directionToPlayer;
                    directionToPlayer = playerCenter - pos;
                    distanceToPlayer = directionToPlayer.Length();

                    Color drawColor = Lighting.GetColor(pos.ToTileCoordinates());
                    Main.EntitySpriteDraw(chainTexture.Value, pos - Main.screenPosition, chainTexture.Value.Bounds, drawColor, chainRotation, chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
                }
                else break;
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle r = new(0, frameY, t.Width, sizeY);
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), r, Projectile.GetAlpha(lightColor), Projectile.rotation, r.Size() / 2f, Projectile.scale, spriteEffects, 0);

            return false;
        }
    }

    public class HoneyLightning : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.HoneyLightning.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ThunderSpearShot];
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.penetrate = -1;
            Projectile.Opacity = 0.7f;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (Projectile.ai[1] != 2)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Lighting.AddLight(Projectile.Center, 0.8f, 0.125f, 0.125f);
                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Honey2);
                    d.fadeIn = 1;
                    d.noGravity = true;
                    d.velocity *= 2;
                    d.velocity -= Projectile.velocity / 5;
                }

                if (Projectile.numUpdates == -1)
                    Projectile.Animate(3);

                NPC target = Main.npc[(int)Projectile.ai[0]];
                if (Projectile.ai[1] != 1)
                {
                    if (target.Alive() && target.CanBeChasedBy(Projectile))
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(target.Center).ToRotation(), 1f);
                    else Projectile.Kill();
                }
            }
            else Projectile.rotation = Projectile.oldRot[1];

            if (Projectile.ai[1] == 1)
            {
                Projectile.ai[1] = 2;
                Projectile.spriteDirection = -1; //direction doesnt influence drawing so we use it to keep track of when it shouldnt draw afterimages
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = 20;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position = Projectile.oldPosition;
            Projectile.velocity = oldVelocity;
            Projectile.ai[1] = 1;
            return false;
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == Projectile.ai[0] ? base.CanHitNPC(target) : false;
        public override bool? CanDamage() => Projectile.ai[1] != 0 ? false : base.CanDamage();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[1] = 1;
            Projectile.damage = 0;

            SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with { MaxInstances = 4 }, Projectile.Center);

            for (int i = 0; i < 4; i++)
            {
                bool grav = !Main.rand.NextBool(3);
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, grav ? DustID.FireworksRGB : DustID.Honey2, Scale: 1.5f);
                d.velocity *= 2;
                if (grav)
                {
                    d.scale *= 0.7f;
                    d.color = Color.Orange;
                }
                else
                {
                    d.noGravity = true;
                    d.velocity *= 1.5f;
                }
            }

            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw

            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 1; i < length; i++)
            {
                int oldFrameY = Math.Abs(Projectile.frame + (Projectile.frameCounter - i) % Main.projFrames[Type]) * sizeY;
                Rectangle oldRect = new(0, oldFrameY, texture.Width, sizeY);

                Color oldColor = Color.White * Projectile.Opacity;
                oldColor *= ((float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type]) * 2;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];

                //using oldSpriteDirection as a tracker of when the trail has stopped and shouldnt draw
                //to give the effect of the trail naturally fading rather than disappearing instantly on hit
                if (Projectile.oldSpriteDirection[i] != -1)
                    Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition, oldRect, Projectile.GetAlpha(oldColor), oldRot, oldRect.Size() / 2, Projectile.scale, 0, 0);
            }

            if (Projectile.spriteDirection != -1)
            {
                int frameY = Projectile.frame * sizeY;
                Rectangle rect = new(0, frameY, texture.Width, sizeY);
                Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, rect.Size() / 2, Projectile.scale, 0, 0);
            }

            return false;
        }
    }

}
