using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class RetiDeathray : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.MinecartMechLaser);
        public ref float Timer => ref Projectile.ai[0];
        public ref float Parent => ref Projectile.ai[1];
        public ref float Target => ref Projectile.ai[2];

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
            Projectile.DamageType = DamageClass.Melee;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.FargoSouls().CanSplit = false;
        }

        public override void AI()
        {
            float duration = 20f;

            Projectile.alpha = (int)MathHelper.Lerp(0f, 255f, Timer / duration);
            NPC targetAnchor = Main.npc[(int)Target];
            Projectile projAnchor = Main.projectile[(int)Parent];

            if (Timer == 0)
            {
                Projectile.Center = targetAnchor.Center;
                Projectile.Damage();
            }

            if (Timer >= duration)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = projAnchor.Center + (Vector2.UnitX * 20f).RotateTowards(projAnchor.Center.SafeDirectionTo(targetAnchor.Center).ToRotation(), 10);
            Projectile.velocity = (targetAnchor.Center - Projectile.Center).RotateTowards(Projectile.Center.SafeDirectionTo(targetAnchor.Center).ToRotation(), 10);
            Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Timer++;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Timer == 0) // no draw on first frame
                return false;

            // Laser
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
            Vector2 scale = new(2f, Projectile.velocity.Length() / t.Height);
            scale.Y *= 1.1f;
            scale.X *= Utils.Remap(1f - Projectile.Opacity, 0f, 0.2f, 0f, 1f) * Utils.Remap(1f - Projectile.Opacity, 0.2f, 1f, 1f, 0f) * 1.1f;
            Rectangle rect = t.Frame(2);
            Main.EntitySpriteDraw(t, pos, t.Frame(2), new Color(255, 189, 163, 127), Projectile.rotation, rect.Bottom(), scale, 0);
            Main.EntitySpriteDraw(t, pos, t.Frame(2, 1, 1), new Color(255, 21, 21, 127), Projectile.rotation, rect.Bottom(), scale, 0);

            // Orb to hide the laser tip
            Texture2D b = FargoTexture.AdditiveTextures.BloomFlare.Asset.Value;
            Vector2 bPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
            float bRot = Main.GlobalTimeWrappedHourly * 2f;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.EntitySpriteDraw(b, bPos, null, new Color(255, 0, 0), bRot, b.Size() / 2f, new Vector2(scale.X) * 0.02f, SpriteEffects.None);
            Main.EntitySpriteDraw(b, bPos, null, Color.White, -bRot, b.Size() / 2f, new Vector2(scale.X) * 0.012f, SpriteEffects.None);

            Main.spriteBatch.ResetToDefault();

            return false;
        }
    }
}