using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class HiveVisual : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_181";
        public ref float Duration => ref Projectile.ai[0];
        public override void SetDefaults()
        {
            Projectile.width = 180;
            Projectile.height = 180;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;

            Projectile.hide = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override bool? CanDamage() => false;
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                overPlayers.Add(index);
        }
        public override void AI()
        {
            if ((Projectile.wet || Projectile.lavaWet) && !Projectile.honeyWet) //die in liquids
            {
                Projectile.Kill();
            }

            float distance = Vector2.Distance(Main.player[Projectile.owner].Center, Projectile.Center);
            if (distance > 4000)
            {
                Projectile.Kill();
            }
        }
        private static Core.WrapperShaderData<ShaderEffect.HiveFieldShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}