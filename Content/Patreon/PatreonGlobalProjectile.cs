using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon
{
    public class PatreonGlobalProjectile : GlobalProjectile
    {
        public override bool PreAI(Projectile projectile)
        {
            

            return base.PreAI(projectile);
        }

        public override void AI(Projectile projectile)
        {
            if (projectile.type == ProjectileID.FinalFractal)
            {
                Player player = Main.player[projectile.owner];
                    if (player.active && player.name.ToLower() == "runkeymonkeyy")
                    {
                    projectile.ai[1] = ItemID.BladeofGrass;
                }
                
            }

        }

        public override void PostAI(Projectile projectile)
        {

        }


        
    }
}
