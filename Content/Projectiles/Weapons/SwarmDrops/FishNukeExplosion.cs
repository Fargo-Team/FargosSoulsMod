
using FargowiltasSouls.Common.Graphics.Camera;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class FishNukeExplosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public int vfxinterpolant;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 400;
            Projectile.height = 400;
            Projectile.aiStyle = -1;
            Projectile.friendly = false; // explosion damage is temporarily disabled until I figure out what to do with this -Habble
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.scale = 2f;
            Projectile.Opacity = 1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override void AI()
        {
            if (!Projectile.hostile && Projectile.Distance(Main.LocalPlayer.Center) < 2000)
                CameraSystem.StartScreenshake(Projectile.Center, 1, 3);

            Projectile.rotation = Projectile.ai[2];
            vfxinterpolant++;
            if (Projectile.timeLeft <= 20)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 20f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D flare2 = FargoTexture.AdditiveTextures.Smoke.Asset.Value;
            Texture2D flare = FargoTexture.AdditiveTextures.Scorch.Asset.Value;

            float smokesize = MathHelper.SmoothStep(0, 1f, vfxinterpolant * 0.07f) * Projectile.scale;

            if (Projectile.hostile)
            {
                Main.spriteBatch.Draw(flare2, Projectile.Center - Main.screenPosition, null, Color.Gray with { A = 0 } * Projectile.Opacity, Projectile.rotation, flare2.Size() * 0.5f, smokesize, 0, 0f);
                Main.spriteBatch.Draw(flare, Projectile.Center - Main.screenPosition, null, Color.Yellow with { A = 0 } * Projectile.Opacity * 0.75f, Projectile.rotation, flare.Size() * 0.5f, smokesize, 0, 0f);
                Main.spriteBatch.Draw(flare, Projectile.Center - Main.screenPosition, null, Color.Teal with { A = 0 } * Projectile.Opacity, Projectile.rotation, flare.Size() * 0.5f, smokesize * 0.5f, 0, 0f);
            }
            else
            {
                Main.spriteBatch.Draw(flare2, Projectile.Center - Main.screenPosition, null, Color.Gray with { A = 0 } * Projectile.Opacity, Projectile.rotation, flare2.Size() * 0.5f, smokesize, 0, 0f);
                Main.spriteBatch.Draw(flare, Projectile.Center - Main.screenPosition, null, Color.Blue with { A = 0 } * Projectile.Opacity * 0.75f, Projectile.rotation, flare.Size() * 0.5f, smokesize, 0, 0f);
                Main.spriteBatch.Draw(flare, Projectile.Center - Main.screenPosition, null, Color.Teal with { A = 0 } * Projectile.Opacity, Projectile.rotation, flare.Size() * 0.5f, smokesize * 0.5f, 0, 0f);
                Main.spriteBatch.Draw(flare2, Projectile.Center - Main.screenPosition, null, Color.Teal with { A = 0 } * Projectile.Opacity, Projectile.rotation, flare.Size() * 0.5f, smokesize * 0.5f, 0, 0f);
            }
            return false;
        }
    }
}