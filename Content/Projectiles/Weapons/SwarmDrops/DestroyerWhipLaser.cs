using System;
using System.Collections.Generic;
using Luminance.Assets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class DestroyerWhipLaser : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.MinecartMechLaser);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public ref float Timer => ref Projectile.ai[0];
        public override void AI()
        {
            float duration = 20f;
            Timer++;
            Projectile.alpha = (int)MathHelper.Lerp(0f, 255f, Timer / duration);
            //Projectile minionAnchor = Main.projectile[(int)Projectile.ai[1]];
            NPC targetAnchor = Main.npc[(int)Projectile.ai[2]];

            if (Timer >= duration )//|| minionAnchor == null || !minionAnchor.Alive() || !minionAnchor.IsMinionOrSentryRelated
                //|| targetAnchor == null || !targetAnchor.Alive())
            {
                Projectile.Kill();
                return;
            }

            //dust to mask the laser ending
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.TheDestroyer, Scale: 1f);
            d.noGravity = true;
            d.velocity *= 0;
            d.scale *= Utils.Remap(1f - Projectile.Opacity, 0f, 0.2f, 0f, 1f) * Utils.Remap(1f - Projectile.Opacity, 0.2f, 1f, 1f, 0f);

            //if (Timer == 1)
            Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.SafeDirectionTo(targetAnchor.Center).ToRotation(), 10);
            Projectile.position -= Projectile.velocity;
            //Projectile.position += minionAnchor.position - minionAnchor.oldPosition;
            //Projectile.Center = minionAnchor.Center - Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255 - Projectile.alpha, 255 - Projectile.alpha, 255 - Projectile.alpha, 63 - Projectile.alpha / 4);
        public override bool PreDraw(ref Color lightColor)
        {
            if (Timer == 0) // no draw on first frame
                return false;

            //laser
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
            Vector2 scale = new(2f, Projectile.velocity.Length() / t.Height);
            scale.Y *= 1.05f;
            scale.X *= Utils.Remap(1f - Projectile.Opacity, 0f, 0.2f, 0f, 1f) * Utils.Remap(1f - Projectile.Opacity, 0.2f, 1f, 1f, 0f);
            Rectangle rect = t.Frame(2);
            Main.EntitySpriteDraw(t, pos, t.Frame(2), new Color(255, 189, 163, 127), Projectile.rotation, rect.Bottom(), scale, 0);
            Main.EntitySpriteDraw(t, pos, t.Frame(2, 1, 1), new Color(255, 21, 21, 127), Projectile.rotation, rect.Bottom(), scale, 0);

            //glow circle
            /*Texture2D c = TextureAssets.Extra[60].Value;
            Vector2 gscale = new(0.25f, 1);
            gscale *= Utils.Remap(1f - Projectile.Opacity, 0f, 0.2f, 0f, 1f) * Utils.Remap(1f - Projectile.Opacity, 0.2f, 1f, 1f, 0f);
            Main.EntitySpriteDraw(c, pos, null, new Color(255, 21, 21, 0), Projectile.rotation, c.Size() / 2, gscale, SpriteEffects.FlipVertically);*/

            return false;
        }
    }
}