using FargowiltasSouls.Content.Bosses.AbomBoss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.FrostMoon
{
    public class QueenIceSpike : ModProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 150;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.width = Projectile.height = 20;
            Main.projFrames[Type] = 5;
            Projectile.ai[0] = 100;
            Projectile.ai[1] = 10;
            Projectile.hide = true;
            
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float worthless = 0;
            return Collision.CheckAABBvLineCollision(targetHitbox.Location.ToVector2(), targetHitbox.Size(), projHitbox.Center.ToVector2(), Projectile.Center + new Vector2(160 * Projectile.scale, 0).RotatedBy(Projectile.rotation), 10, ref worthless);
        }
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeerclopsIceSpike;
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                Dust.NewDustDirect(Projectile.Center + Projectile.rotation.ToRotationVector2() * Main.rand.NextFloat(0, 100), 0, 0, DustID.Cloud);
            }
            base.OnKill(timeLeft);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Frostburn, 180);
            target.FargoSouls().AddBuffNoStack(BuffID.Frozen, 30);
            base.OnHitPlayer(target, info);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = Main.rand.Next(1, 6);
            }
            Rectangle source = new(0, t.Height() / 5 * ((int)Projectile.localAI[0] - 1), t.Width(), t.Height()/5 );
            float x = 0;
            if (Projectile.ai[0] > 0)
                 x = 1- Projectile.ai[0] / 100f;
            Vector2 off = Main.rand.NextVector2Circular(4, 4) * x;
            Vector2 origin = new Vector2(8, source.Height / 2);
            float scalex = Projectile.localAI[1] > 1 ? 1 : Projectile.localAI[1];
            Vector2 scale = new Vector2(scalex, 1);
            FargoSoulsUtil.DrawGlow(t, Projectile.Center + off, Projectile.rotation, scalex, Color.Aqua * (1 - Projectile.localAI[1]/3),1, source: source, origin: origin);
            //Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition + off, source, Color.Aqua with { A = 20} * 0.5f, Projectile.rotation, new Vector2(8 * 1.3f, source.Height / 2), new Vector2(Projectile.localAI[1], 1)*1.05f, SpriteEffects.None);
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition + off, source, Lighting.GetColor(Projectile.Center.ToTileCoordinates()), Projectile.rotation, new Vector2(8, source.Height / 2), scale, SpriteEffects.None);
            return false;
        }

        public override void AI()
        {
            Projectile.damage = 1;
            if (Projectile.velocity.Length() > 0)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.DeerclopsIceAttack with { MaxInstances = 3, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest}, Projectile.Center);
            }
            if (Projectile.ai[0] > 0) Projectile.ai[0]--;
            if (Projectile.localAI[1] < 3) Projectile.localAI[1] += 0.1f;
            if (Projectile.ai[0] == 1 && Projectile.ai[1] > 0 && FargoSoulsUtil.HostCheck)
            {
                if (Projectile.ai[2] == 1 && Projectile.ai[1] % 1 == 0)
                {
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(100, 0).RotatedBy(Projectile.rotation), (Projectile.rotation + MathHelper.ToRadians(-20)).ToRotationVector2(), Type, Projectile.damage, Projectile.knockBack, -1, 10, Projectile.ai[1] - 1, Projectile.ai[2]);
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(100, 0).RotatedBy(Projectile.rotation), (Projectile.rotation + MathHelper.ToRadians(20)).ToRotationVector2(), Type, Projectile.damage, Projectile.knockBack, -1, 10, Projectile.ai[1] - 1, Projectile.ai[2]);
                } else
                Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(100, 0).RotatedBy(Projectile.rotation), Projectile.rotation.ToRotationVector2(), Type, Projectile.damage, Projectile.knockBack, -1, 10, Projectile.ai[1] - 1, Projectile.ai[2]);
            }
        }
    }
}