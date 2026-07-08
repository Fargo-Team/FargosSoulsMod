using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    public class NekomiToken : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Nekomi", "NekomiMeterToken");

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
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
        }

        public int index = 0;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            player.TryGetModPlayer<NekomiPlayer>(out NekomiPlayer np);
            if (player.active && !player.dead && !player.ghost && np.NekomiSet)
            {
                Projectile.alpha = 0;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = player.Center + new Vector2(0, player.gfxOffY);
            Projectile.Center.Floor();
            Projectile.timeLeft++;

            List<Projectile> heart = Main.projectile.Where(p => p.TypeAlive(ModContent.ProjectileType<NekomiToken>())).ToList();
            if (Projectile.ai[2] != 1)
                index = heart.IndexOf(Projectile) + 1;

            int realHeartCount = (int)((double)np.NekomiMeter / NekomiHood.maxMeter * NekomiHood.maxTokens);
            if (index > realHeartCount && Projectile.ai[2] != 1)
                Projectile.Kill();

            if (player.ownedProjectileCounts[Projectile.type] > 0)
            {
                if (player.whoAmI == Main.myPlayer)
                {
                    int threshold = Projectile.localAI[1] == 0 ? 300 : 5; //check more often when something seems off, check slower when everything seems normal
                    if (++Projectile.localAI[0] > threshold)
                    {
                        Projectile.localAI[0] = 0;
                        Projectile.localAI[1] = 0;
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            if (Main.projectile[i].active && Main.projectile[i].type == Projectile.type && Main.projectile[i].owner == Projectile.owner && Projectile.whoAmI != i)
                            {
                                if (Projectile.localAI[0] == Main.projectile[i].localAI[0])
                                    Projectile.localAI[0] += 5; //deliberately desync
                                if (Projectile.ai[0] == Main.projectile[i].ai[0])
                                {
                                    Projectile.ai[0]++;
                                    Projectile.localAI[1] = 1;
                                }
                            }
                        }
                        Projectile.netUpdate = true;
                    }

                    if (Projectile.ai[0] >= player.ownedProjectileCounts[Projectile.type])
                    {
                        Projectile.ai[0] = 0;
                        Projectile.localAI[1] = 1;
                    }
                }

                Vector2 target = -70f * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / player.ownedProjectileCounts[Projectile.type] * (index - NekomiHood.maxTokens));
                if (Projectile.ai[1] != 1)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, target, 0.2f);
            }
           
            //Main.NewText(Projectile.ai[1] + ":" + " " + Projectile.localAI[2]);
           // Main.NewText((index * 15) + 25);
            if (Projectile.ai[1] == 1)
            {
                int threshold = (index * 5) + 25;
                if (++Projectile.localAI[2] >= threshold)
                {
                    int healAmount = 2;
                    player.HealEffect(2);
                    player.statLife += healAmount;
                    Projectile.Kill();
                }
            }

            if (player.ownedProjectileCounts[Type] >= NekomiHood.maxTokens)
            {
                if (++Projectile.frameCounter >= 7)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = Main.projFrames[Type] - 1;
                }
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Projectile.GetAlpha(lightColor);

            float interpolant = Projectile.localAI[2] / ((index * 5) + 25);
            //Main.NewText(index);
            //Main.NewText(interpolant);
            //Vector2 scale = new(1);
            float scale = Projectile.scale;
            //scale.Y = MathHelper.Lerp(1, 0.3f, interpolant);

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity * 0.9f;
        }
    }
}