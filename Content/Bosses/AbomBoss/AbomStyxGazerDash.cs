using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomStyxGazerDash : AbomStyxGazer
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/FinalUpgrades", "StyxGazer");
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = maxTime;
        }
        public override bool PreAI()
        {
            if (Projectile.ai[2] != 0)
            {
                Projectile.timeLeft = maxTime = (int)Projectile.ai[2];
                Projectile.ai[2] = 0;
            }
            return base.PreAI();
        }
        public override void AI()
        {
            Projectile.hide = false; //to avoid edge case tick 1 wackiness

            //the important part
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0], ModContent.NPCType<AbomBoss>());
            if (npc != null)
            {
                if (npc.ai[0] == 0) Projectile.extraUpdates = 1;

                if (Projectile.localAI[0] == 0)
                    Projectile.localAI[1] = Projectile.ai[1] / maxTime; //do this first

                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1]);
                Projectile.ai[1] -= Projectile.localAI[1];
                Projectile.Center = npc.Center + new Vector2(60, 60).RotatedBy(Projectile.velocity.ToRotation() - MathHelper.PiOver4) * Projectile.scale;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
            }

            Projectile.Opacity = (float)Math.Min(1, (2 - Projectile.extraUpdates) * Math.Sin(Math.PI * (maxTime - Projectile.timeLeft) / maxTime));

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.ai[1]);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(Projectile.direction < 0 ? 135 : 45);
        }
    }
}