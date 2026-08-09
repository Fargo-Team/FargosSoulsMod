using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EaterOfWorlds
{
    public class EbonstoneSpike : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/EaterOfWorlds", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.alpha = 0;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            Projectile.hide = true;
        }

        public override void AI()
        {
            float x = 1 - Projectile.timeLeft / 150f;
            Projectile.rotation = Utils.AngleLerp(Projectile.ai[0], Projectile.ai[0] + MathHelper.ToRadians(10 * (Projectile.ai[2])), 1 - MathF.Pow(1 - x, 3));
            //Projectile.ai[0] += MathHelper.ToRadians(MathHelper. * Projectile.ai[2]) ;
            if (Projectile.localAI[2] < 1)
            {
                Projectile.localAI[2] += 0.1f;
            }
            
        }
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                for (int i = 0; i < 100 * Projectile.ai[1]; i++)
                {
                    Dust.NewDustDirect(Projectile.Center + new Vector2(Main.rand.NextFloat(0, 190) * Projectile.ai[1] * Projectile.localAI[2], 0).RotatedBy(Projectile.rotation), 1, 1, DustID.Corruption);
                }
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.localAI[0] = Main.rand.Next(0, 6);
            base.OnSpawn(source);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<RottingBuff>(), 60 * 3);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Collision.CheckAABBvLineCollision2(targetHitbox.Location.ToVector2(), targetHitbox.Size(), Projectile.Center, Projectile.Center + new Vector2(190 * Projectile.ai[1] * Projectile.localAI[2], 0).RotatedBy(Projectile.rotation));
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = Terraria.GameContent.TextureAssets.Projectile[Projectile.type];
            Rectangle source = new Rectangle(0, t.Height() / 6 * (int)Projectile.localAI[0], t.Width(), t.Height() / 6);
            Vector2 colorPoint = Projectile.Center + new Vector2(80 * Projectile.ai[1] * Projectile.localAI[2], 0).RotatedBy(Projectile.rotation);
            lightColor = Lighting.GetColor(colorPoint.ToTileCoordinates());
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, source, lightColor, Projectile.rotation, new Vector2(0, source.Height / 2), new Vector2(Projectile.localAI[2], 1) * Projectile.ai[1], SpriteEffects.None);
            return false;
        }
    }
}