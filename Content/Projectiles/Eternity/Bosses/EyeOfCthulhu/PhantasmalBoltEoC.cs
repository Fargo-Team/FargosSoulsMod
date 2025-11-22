using Fargowiltas.Common.Configs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Bosses.VanillaEternity.EyeofCthulhu;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EyeOfCthulhu
{
    public class PhantasmalBoltEoC : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_462";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantasmal Bolt");
            Main.projFrames[Projectile.type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            //AIType = ProjectileID.PhantasmalBolt;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.hostile = true;
            Projectile.extraUpdates = 3;

            Projectile.timeLeft = 1200;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            int index = Dust.NewDust(Projectile.Center, 0, 0, DustType, 0.0f, 0.0f, 100, new Color(), 1f);
            Main.dust[index].noLight = true;
            Main.dust[index].noGravity = true;
            Main.dust[index].velocity = Projectile.velocity;
            Main.dust[index].position -= Vector2.One * 4f;
            Main.dust[index].scale = 0.8f;
            if (++Projectile.frameCounter >= 6 * 4) //projectile extra updates + 1
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.timeLeft % Projectile.MaxUpdates == 0) //only run once per tick
            {
                Projectile.alpha -= 2;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                if (++Projectile.localAI[1] > 20)
                {
                    if (Projectile.localAI[1] < 120) //accelerate
                    {
                        Projectile.velocity *= 1.025f;
                    }

                    if (Projectile.localAI[1] < 120
                        && FargoSoulsUtil.BossIsAlive(ref EModeGlobalNPC.eyeBoss, NPCID.EyeofCthulhu)
                        && Main.npc[EModeGlobalNPC.eyeBoss].HasValidTarget) //home
                    {
                        float rotation = Projectile.velocity.ToRotation();
                        Vector2 vel = Main.player[Main.npc[EModeGlobalNPC.eyeBoss].target].Center - Projectile.Center;
                        float targetAngle = vel.ToRotation();
                        Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, 0.012f));
                    }
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 180);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 128) * (1f - Projectile.alpha / 255f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors ? TextureAssets.Projectile[Projectile.type].Value : ModContent.Request<Texture2D>((GetType().Namespace + "." + Name + "_Vanilla").Replace('.', '/')).Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}