using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class BurstingBulbCloud : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.AdditiveTextures.Smoke.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            
            return false;
        }
        
        public override void AI()
        {
            float size = 150;

            Particle p = new SmokeCloudParticle(Projectile.Center + Main.rand.NextVector2Circular(size, size), Main.rand.NextVector2Circular(2, 2), new Color(169, 7, 240), 60, 1, 1).Spawn();

            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.Hostile() && n.Distance(Projectile.Center) < size)
                {
                    n.AddBuff(BuffID.Venom, 30);
                }
            }

            base.AI();
        }
    }
}
