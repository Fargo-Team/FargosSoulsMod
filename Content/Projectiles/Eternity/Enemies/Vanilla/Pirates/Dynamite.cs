using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion;
using JetBrains.Annotations;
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
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class Dynamite : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Dynamite;
        
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 80;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 500;
            Projectile.aiStyle = -1;
            Projectile.scale = 1f;
            //Projectile.tileCollide = false;
            //Projectile.hide = true;
            Projectile.penetrate = -1;
            Projectile.shouldFallThrough = false;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), Projectile.damage, 1);
            base.OnKill(timeLeft);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.timeLeft > 400)
            {
                return false;
            }
            

            return true;
        }
        public override void AI()
        {
            NPC owner = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.Parrot);
            int dropTime = 400;
            dropTime -= (int)Projectile.ai[1] * 25;
            if (owner != null && Projectile.timeLeft > dropTime)
            {
                Projectile.Center = owner.Center + new Vector2(0, 20).RotatedBy(owner.rotation);
                Projectile.rotation = MathHelper.ToRadians((Projectile.ai[1] - 5) * 10) + owner.rotation;
                Projectile.velocity = owner.velocity;
            }
            else
            {
                if (Projectile.velocity.Y < 10) Projectile.velocity.Y += 0.2f;
                Projectile.velocity.X *= 0.95f;
                Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.X);

            }
            Dust.NewDustDirect(Projectile.Center + new Vector2(0, -14).RotatedBy(Projectile.rotation), 1, 1, DustID.Torch, 0, 0);

            base.AI();
        }

    }
}
