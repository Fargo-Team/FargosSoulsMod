using System;
using System.Collections.Generic;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Spirit
{
    public class SpiritSword : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.HallowSword.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;

            Projectile.hide = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = Main.rand.NextBool() ? 1 : -1;
                Projectile.rotation = Main.rand.NextFloat(0, (float)Math.PI * 2);
            }

            if (Projectile.ai[0] == 0)
            {
                Projectile.tileCollide = false;
                Projectile.velocity -= new Vector2(Projectile.ai[1], 0).RotatedBy(Projectile.velocity.ToRotation());
                Projectile.rotation += Projectile.velocity.Length() * .1f * Projectile.localAI[0];

                if (Projectile.velocity.Length() < 1)
                {
                    int p = Player.FindClosest(Projectile.Center, 0, 0);
                    if (p != -1)
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(Main.player[p].Center) * 30;
                        Projectile.ai[0] = 1f;
                        Projectile.netUpdate = true;

                        SoundEngine.PlaySound(SoundID.DD2_GoblinBomberThrow, Projectile.Center);
                    }
                    Projectile.ai[1] = Main.rand.Next(2); //now used for deciding platform collision
                }
            }
            else
            {
                if (!Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                    Projectile.tileCollide = true;

                if (Projectile.velocity != Vector2.Zero)
                    Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI * .75f;
            }

            if (Projectile.timeLeft < 30)
            {
                Projectile.Opacity -= 1f/30f;
            }
        }

        public override void OnKill(int timeLeft)
        {

        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.localAI[0] = 2;
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.velocity = Vector2.Zero;

                SoundEngine.PlaySound(SoundID.DD2_WitherBeastDeath with { Volume = 0.4f, Pitch = 0.5f, MaxInstances = 2, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, Projectile.Center);
                for (int i = 0; i < 10; ++i)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SparkForLightDisc, newColor: Color.White, Scale: 1.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 1.5f;
                    Main.dust[d].scale *= 0.9f;
                }
            }
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 2;
            height = 2;
            fallThrough = Projectile.ai[1] == 0;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 600);
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.localAI[0] == 0)
                return false;

            Texture2D value = Projectile.localAI[0] == 1 ? FargoTexture.Content.Projectiles.Weapons.Minions.HallowSwordWizard.Asset.Value : TextureAssets.Projectile[Type].Value;
            Texture2D glowValue = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/Projectiles/Weapons/Minions/" + "HallowSword" + (Projectile.localAI[0] == 1 ? "Wizard" : "") + "_glow").Value; int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            float rot = Projectile.rotation + MathHelper.PiOver4;
            SpriteEffects dir = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            /*if (Projectile.localAI[0] != 2)
            {
                Main.spriteBatch.UseBlendState(BlendState.Additive);
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                    Color glowColor = Color.Goldenrod;

                    Main.EntitySpriteDraw(value, Projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, glowColor, rot, origin2, Projectile.scale, effects);
                }
                Main.spriteBatch.ResetToDefault();
            }*/

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color oldColor = Color.White * Projectile.Opacity * 0.75f * 0.5f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);
                float oldRot = Projectile.oldRot[i] + MathHelper.PiOver4;
                Main.EntitySpriteDraw(value, value4, null, oldColor, oldRot, value.Size() / 2, Projectile.scale, dir, 0);
            }

            Main.EntitySpriteDraw(value, Projectile.GetDrawPosition(), null, Projectile.GetAlpha(lightColor), rot, value.Size() / 2, Projectile.scale, dir, 0);
            Main.EntitySpriteDraw(glowValue, Projectile.GetDrawPosition(), null, Projectile.GetAlpha(Color.White * Projectile.Opacity * Projectile.Opacity), rot, value.Size() / 2, Projectile.scale, dir, 0);

            return false;
        }
    }
}