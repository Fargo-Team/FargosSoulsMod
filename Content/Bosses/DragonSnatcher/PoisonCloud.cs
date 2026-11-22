using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class PoisonCloud : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ToxicCloud;
        public override void SetDefaults()
        {
            Projectile.width = 380;
            Projectile.height = 380;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 400;
            Projectile.Opacity = 0;
            //Projectile.scale = Main.rand.NextFloat(0.8f, 1.2f);
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        public override void AI()
        {
            Projectile.scale = Projectile.ai[1];
            
            if (Projectile.ai[0] == 0 && !Main.dedServ) { 
                for (int i = 0; i < 30; i++)
                {
                    Particle p2 = new SmokeCloudParticle(Projectile.Center, new Vector2(Main.rand.NextFloat(1,30),0).RotatedByRandom(MathHelper.TwoPi), new Color(152, 52, 235), 30, Main.rand.NextFloat(1f, 2f), 1);
                    p2.Spawn();
                }
            }
            Projectile.ai[0]++;
            if (Projectile.ai[0] < 30)
            {
                if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item34, Projectile.Center);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center, new Vector2(4, 0).RotatedBy(Projectile.ai[0]), ModContent.ProjectileType<PoisonFlamethrower>(), Projectile.damage, 1, -1, 1);
            }

            if (Projectile.timeLeft % 2 == 0 && !Main.dedServ)
            {
                Particle p = new SmokeCloudParticle(Projectile.Center + new Vector2(Projectile.width / 2, 0).RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(0, 1), new Vector2(Main.rand.NextFloat(0, 2), 0).RotatedByRandom(MathHelper.Pi), new Color(152, 52, 235), 80, Main.rand.NextFloat(0.5f, 0.8f), 1);
                p.Spawn();
            }
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.Distance(Projectile.Center) < Projectile.width / 2)
                {
                    player.AddBuff(BuffID.Venom, 2);
                }
            }

            Projectile.velocity *= 0.99f;
            Projectile.rotation += Projectile.ai[0];
            base.AI();
        }
    }
}
