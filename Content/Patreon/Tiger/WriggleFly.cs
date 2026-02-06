using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace FargowiltasSouls.Content.Patreon.Tiger
{
    
    public class WriggleFly : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureNPC(NPCID.Firefly);
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            Main.projFrames[Type] = Main.npcFrameCount[NPCID.Firefly];
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Bee);
            Projectile.DamageType = DamageClass.Summon;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }

        public int FrameCounter;
        public override void AI()
        {
            int frame;
            if (FrameCounter++ < 4)
                frame = 0;
            else
            {
                frame = 1;
                if (FrameCounter >= 7)
                    FrameCounter = 0;
            }

            Projectile.spriteDirection = -Projectile.direction;

            if (Projectile.localAI[2] > 0f)
            {
                if (Projectile.localAI[2] > 3f)
                    Lighting.AddLight(Projectile.Center, 0.109500006f * Projectile.scale, 0.15f * Projectile.scale, 0.0615f * Projectile.scale);
                Projectile.localAI[2]--;
            }
            else if (!Main.dayTime || Projectile.Center.Y / 16 > Main.worldSurface + 10)
                Projectile.localAI[2] = Main.rand.Next(10, 30);


            if (Projectile.localAI[2] <= 0f)
                frame += 2;
            Projectile.frame = frame;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireflyHit, Scale: 1.5f * Projectile.scale);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale = 0.8f * Projectile.scale;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.White, TextureAssets.Firefly.Value);
            return false;
        }
    }
}
