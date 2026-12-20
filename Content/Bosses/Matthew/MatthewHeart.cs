using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Matthew;

public class MatthewHeart : ModProjectile
{
    public ref float StartingY => ref Projectile.ai[0];

    public override string Texture => FargoTexture.Content.Bosses.Matthew.MatthewHeart.KEY;

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Type] = 7;
        ProjectileID.Sets.TrailingMode[Type] = 2;
        A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true; 
    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.timeLeft = 480;
        Projectile.aiStyle = -1;
        Projectile.scale = 0f;
        Projectile.hostile = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
    }

    public override void AI()
    {
        if (StartingY == 0)
            StartingY = Projectile.Center.Y;

        Projectile.velocity.Y += 0.36f;
        if (Projectile.velocity.Y > 0 && Projectile.Center.Y > StartingY)
            Projectile.tileCollide = true;

        Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        Projectile.scale = MathHelper.Clamp(Projectile.scale + (1f / 15f), 0f, 1f);
        Projectile.Resize((int)(16 * Projectile.scale), (int)(16 * Projectile.scale));

        if (Main.rand.NextBool(3))
        {
            Vector2 pos = Projectile.Center + (Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f);
            Dust d = Dust.NewDustPerfect(pos, DustID.TintableDustLighted, newColor: Color.LightPink, Scale: Projectile.scale * Main.rand.NextFloat(0.6f, 0.8f));
            if (Main.rand.NextBool(3))
                d = Dust.NewDustPerfect(pos, DustID.Smoke, newColor: Color.LightPink, Alpha: 100, Scale: Projectile.scale * Main.rand.NextFloat(0.8f, 1.2f));
            d.velocity -= Projectile.velocity * 0.3f;
            d.noGravity = true;
        }

        ParticleSpawnSettings smokeSettings = new()
        {
            SpawnPosition = Projectile.Center + (Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.5f),
            Lifetime = 45,
            Velocity = Projectile.velocity.RotatedByRandom(MathHelper.ToRadians(16f)) * Main.rand.NextFloat(-0.6f, -0.4f),
            DrawColor = Color.LightPink,
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
            Scale = Vector2.One * Main.rand.NextFloat(0.4f, 0.6f) * Projectile.scale,
            Opacity = 0.8f,
            DrawAdditively = false,
            AdjustToLightColor = true,
        };

        SmokeParticleEmitter.SpawnSmoke(smokeSettings, true, 0.06f, pixelated: true, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeProjectiles);

        Lighting.AddLight(Projectile.Center, Color.LightPink.ToVector3() * Projectile.scale * Projectile.Opacity * 0.85f);
    }

    public override bool CanHitPlayer(Player target)
    {
        return Projectile.timeLeft <= 465;
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo info)
    {
        if (ModeHandler.EternityMode)
        {
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            if (Projectile.GetSourceNPC() != null)
                target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
        }
    }

    public override void OnKill(int timeLeft)
    {
        int dustAmt = Main.rand.Next(12, 16);
        for (int i = 0; i < dustAmt; i++)
        {
            Vector2 dustVelocity = Main.rand.NextVector2Circular(5f, 5f);
            Dust.NewDustDirect(Projectile.Center, 1, 1, DustID.TintableDustLighted, dustVelocity.X, dustVelocity.Y, newColor: Color.Pink, Scale: Projectile.scale * Main.rand.NextFloat(1.2f, 1.6f));
        }

        int smokeAmt = Main.rand.Next(5, 9);
        for (int i = 0; i < smokeAmt; i++)
        {
            ParticleSpawnSettings smokeSettings = new()
            {
                SpawnPosition = Projectile.Center,
                Lifetime = Main.rand.Next(30, 45),
                Velocity = Main.rand.NextVector2Circular(5f, 5f),
                DrawColor = Color.LightPink,
                Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
                Scale = Vector2.One * Main.rand.NextFloat(1.2f, 1.6f),
                DrawAdditively = false,
                AdjustToLightColor = true,
            };

            SmokeParticleEmitter.SpawnSmoke(smokeSettings, true, 0.06f, pixelated: true, drawLayer: Common.Graphics.Layering.DrawLayer.BeforeProjectiles);
        }

        SoundEngine.PlaySound(SoundID.Item110.WithPitchOffset(0.2f), Projectile.Center);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Vector2 origin = texture.Size() * 0.5f;
        Vector2 drawPosition = Projectile.Center - Main.screenPosition;

        float colorInterpolant = Utils.GetLerpValue(480, 450, Projectile.timeLeft, true);
        if (colorInterpolant > 0.05f)
        {
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float afterimageInterpolant = 1f - (i / (float)Projectile.oldPos.Length);
                Vector2 afterimageDrawPosition = Projectile.oldPos[i] + Projectile.Size * 0.5f - Main.screenPosition;
                float afterimageScale = MathHelper.Lerp(Projectile.scale, Projectile.scale * 0.2f, 1f - afterimageInterpolant);
                Color afterimageColor = Projectile.GetAlpha(Color.HotPink) * 0.86f * afterimageInterpolant * colorInterpolant;
                Main.spriteBatch.Draw(texture, afterimageDrawPosition, null, afterimageColor with { A = 0 }, Projectile.oldRot[i], origin, afterimageScale * 0.8f, 0, 0f);
            }
        }

        Color heartColor = Color.Lerp(Color.White, Color.HotPink, colorInterpolant);
        Main.spriteBatch.Draw(texture, drawPosition, null, Projectile.GetAlpha(heartColor), Projectile.rotation, origin, Projectile.scale * 0.8f, 0, 0f);
        return false;
    }
}
