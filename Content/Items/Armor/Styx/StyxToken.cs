 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Styx
{
    public class StyxToken : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Armor.Styx.StyxMeterToken.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.netImportant = true;
            Projectile.FargoSouls().TimeFreezeImmune = true;
            //Projectile.FargoSouls()
        }

        public int index;
        public int count;
        public float interpolant = 1;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            player.TryGetModPlayer<StyxPlayer>(out StyxPlayer sp);
            if (player.active && !player.dead && !player.ghost && sp.StyxSet)
            {
                Projectile.alpha = 0;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            bool goingToPlayer = Projectile.ai[1] == 1 || Projectile.ai[2] == 1;
            bool fullChargeExpend = Projectile.ai[2] == 1;
            bool prematureExpend = Projectile.ai[1] == 1;

            Projectile.timeLeft++;

            List<Projectile> scythe = [.. Main.projectile.Where(p => p.TypeAlive(ModContent.ProjectileType<StyxToken>()))];
            if (!goingToPlayer)
            {
                index = scythe.IndexOf(Projectile) + 1;
                if (count < scythe.Count || count > scythe.Count)
                {
                    count = scythe.Count;
                    interpolant = 0.33f;
                }
            }
            interpolant = Math.Clamp(interpolant + 0.009f, 0, 1);


            int tokenCount = (int)((double)sp.StyxMeter / StyxCrown.maxMeter * StyxCrown.maxTokens);
            if (index > tokenCount && !goingToPlayer)
                Projectile.Kill();

            float rot = (index - 1) * MathF.Tau / count;
            if (sp.StyxMeter >= StyxCrown.maxMeter && !goingToPlayer)
                Projectile.localAI[0] = MathHelper.WrapAngle(Projectile.localAI[0] - 0.02f);
            else if (!goingToPlayer)
                Projectile.localAI[0] = 0;
            rot += Projectile.localAI[0];
            Projectile.rotation = Projectile.localAI[0] * 10;
            Vector2 target = player.Center + Vector2.UnitX.RotatedBy(rot - MathHelper.PiOver2) * 80;

            if (fullChargeExpend)
            {
                target = player.Center;
                interpolant = 0.4f;
            }
            if (prematureExpend)
            {
                if (++Projectile.localAI[2] >= (index * 5) + 15)
                {
                    interpolant = 0.2f;
                    target = player.Center + (player.velocity * 4); // plus player velocity so you can't outrun it
                }
            }

            Projectile.Center = Vector2.Lerp(Projectile.Center, target, interpolant);

            if (goingToPlayer)
            {
                if (Projectile.Distance(player.Center) <= 15)
                {
                    if (fullChargeExpend)
                    {
                        Projectile.Kill();
                        return;
                    }

                    byte color = (byte)(Main.rgbToHsl(Color.OrangeRed).X * 255f);
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.ChlorophyteLeafCrystalShot, new ParticleOrchestraSettings
                    {
                        PositionInWorld = player.Center,
                        MovementVector = player.velocity,

                        UniqueInfoPiece = color
                    });

                    int healAmount = StyxCrown.HealPerToken;
                    player.HealEffect(healAmount);
                    player.statLife += healAmount;
                    Projectile.Kill();
                }
            }

            if (player.ownedProjectileCounts[Type] >= StyxCrown.maxTokens)
            {
                if (++Projectile.frameCounter >= 4)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = Main.projFrames[Type] - 1;
                }
            }
            else
            {
                if (++Projectile.frameCounter >= 4)
                {
                    Projectile.frameCounter = 0;
                    if (--Projectile.frame <= 0)
                        Projectile.frame = 0;
                }
            }

            //Projectile.rotation -= 0.62f;
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin = rectangle.Size() / 2f;

            float scale = Projectile.scale;

            Color color = (Color.White * 0.75f) * Projectile.Opacity;

            Main.EntitySpriteDraw(texture2D13, Projectile.Center.Floor() - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, color, Projectile.rotation, origin, scale, SpriteEffects.FlipHorizontally, 0);

            return false;
        }
    }
}
