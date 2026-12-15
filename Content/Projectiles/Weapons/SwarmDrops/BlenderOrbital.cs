 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class BlenderOrbital : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.BlenderOrbital.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.hide = true;
            Projectile.noEnchantmentVisuals = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }

        public override void AI()
        {
            int byIdentity = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, (int)Projectile.localAI[0], ModContent.ProjectileType<BlenderYoyoProj>());
            if (byIdentity == -1)
            {
                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.Kill();
                    return;
                }
            }
            else
            {
                Projectile proj = Main.projectile[byIdentity];
                float distNum = (proj?.ModProjectile as BlenderYoyoProj).secondaryYoyo ? 40 : 75;

                //rotation mumbo jumbo
                float distanceFromPlayer = distNum + (distNum * (1 - (float)Math.Cos(Projectile.localAI[1])) / 2); // + Projectile.ai[0] * 32;

                Vector2 offset = new Vector2(distanceFromPlayer, 0f).RotatedBy(Projectile.ai[1]);
                Vector2 oldCenter = Projectile.Center - offset;
                Vector2 desiredPos = proj.Center + offset;
                Projectile.position += Vector2.Lerp(oldCenter, proj.Center, (proj?.ModProjectile as BlenderYoyoProj).secondaryYoyo ? 0.2f : 0.05f) - oldCenter;
                Projectile.position += (Main.player[Projectile.owner].position - Main.player[Projectile.owner].oldPosition) / 2;
                Projectile.Center = Vector2.Lerp(Projectile.Center, desiredPos, 0.1f);
                float rotation = MathHelper.Pi / 20 / Projectile.MaxUpdates * 0.75f;
                Projectile.ai[1] += rotation;
                if (Projectile.ai[1] > MathHelper.Pi)
                {
                    Projectile.ai[1] -= MathHelper.TwoPi;
                    Projectile.netUpdate = true;
                }

                Projectile.localAI[1] += MathHelper.TwoPi / 120 / Projectile.MaxUpdates; // * (0.5f + 1.5f * Projectile.ai[0] / 5);
                if (Projectile.localAI[1] > MathHelper.Pi)
                    Projectile.localAI[1] -= MathHelper.TwoPi;

                Projectile.damage = (int)(proj.damage * 0.5);
                Projectile.knockBack = proj.knockBack;
            }

            if (Projectile.numUpdates == -1)
            {
                if (Main.rand.NextBool(12))
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustID.JungleSpore, Alpha: 100, Scale: 0.7f * Projectile.scale);
                    d.noGravity = true;
                }
            }

            Projectile.timeLeft++;
            Projectile.rotation += 0.25f / Projectile.MaxUpdates;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item22 with { Pitch = 1f, MaxInstances = 2 }, Projectile.Center);
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.LightGreen * Projectile.Opacity * 0.5f;
                color27.A = 100;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                int max0 = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max0 < 0)
                    continue;
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1);
                center += Projectile.Size / 2;
                float scale = Projectile.scale - (0.05f * (i - 1));
                Main.EntitySpriteDraw(texture2D13, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, Projectile.rotation, origin2, scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}