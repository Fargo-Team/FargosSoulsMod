using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{

    public class CrystallineCongregationProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        private int RotDirect = 1;

        public bool home = true;

        private bool homingonMouse;

        private bool chosenDirection;

        private Player player;

        private int RealDamage;

        public float OrbitOffset;
        private int rGem = 1;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = 0;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(home);
            writer.Write(homingonMouse);
            writer.Write(chosenDirection);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            home = reader.ReadBoolean();
            homingonMouse = reader.ReadBoolean();
            chosenDirection = reader.ReadBoolean();
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0)
            {
                Projectile.alpha = 255;
                Projectile.rotation = Main.rand.Next(100);
                RotDirect = Main.rand.NextBool(2) ? -1 : 1;
                player = Main.player[Projectile.owner];
                Projectile.ai[1] = 0;
                rGem = Main.rand.Next(1, 9);
            }
            Lighting.AddLight(Projectile.Center, torchID: TorchID.Pink);
            Projectile.alpha -= 17;
            Projectile.rotation += 0.2f * RotDirect;
            if (Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CrystalPulse2, Alpha: 100);
                d.velocity /= 2;
                d.noGravity = true;
            }
            Projectile.tileCollide = !player.channel; //dont collide until shot out

            float itemrotation = player.direction < 0 ? MathHelper.Pi : 0;
            if (Math.Abs(player.itemRotation) > MathHelper.PiOver2)
                itemrotation = itemrotation == 0 ? MathHelper.Pi : 0;
            Vector2 idlePos = player.Center + 100 * Vector2.UnitX.RotatedBy(player.itemRotation + itemrotation);

            OrbitOffset += RotDirect * MathHelper.Pi / 30;
            if (OrbitOffset > MathHelper.TwoPi)
                OrbitOffset = 0;
            idlePos += 20 * Vector2.UnitX.RotatedBy(OrbitOffset);

            Projectile.velocity = Projectile.velocity * 1.008f;
            //homing ai
            if (true) //placeholder
            {
                Vector2 vectorToIdlePosition;
                float speed;
                float inertia = 5f;
                if ((idlePos - Projectile.Center).Length() < 50)
                {
                    Projectile.friendly = false;
                    Projectile.tileCollide = false;
                }
                if (player.channel || player.whoAmI != Main.myPlayer || !((idlePos - Projectile.Center).Length() < 50)) //homing on player
                {
                    vectorToIdlePosition = idlePos - Projectile.Center;
                    speed = 24f;
                }
                else //shoot towards mouse
                {
                    Projectile.friendly = true;
                    Projectile.tileCollide = true;
                    Projectile.penetrate = 1;
                    Projectile.maxPenetrate = 1;
                    Projectile.ResetLocalNPCHitImmunity();
                    vectorToIdlePosition = Main.MouseWorld - Projectile.Center;
                    speed = 18f;
                    SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Volume = 0.4f, MaxInstances = 10 }, player.Center);
                    Projectile.timeLeft = 60;
                    homingonMouse = true;
                    home = false;
                    Projectile.netUpdate = true;
                }
                float num = vectorToIdlePosition.Length();
                if (num < 200f && homingonMouse)
                {
                    home = false;
                }
                if (num > 20f && home)
                {
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
                if (!home && homingonMouse && !chosenDirection)
                {
                    double rotationrad = MathHelper.ToRadians(Main.rand.Next(-10, 10));
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition = vectorToIdlePosition.RotatedBy(rotationrad) * speed;
                    Projectile.velocity = vectorToIdlePosition;
                    chosenDirection = true;
                }
            }
            Projectile.ai[0] += 1f;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CrystalPulse2);
                d.velocity -= Projectile.velocity / 7;
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;
        public override bool PreDraw(ref Color lightColor)
        {
            AtlasTexture texture2D13 = AtlasManager.GetTexture($"FargowiltasSouls.ShardGem{rGem}");
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.DeepPink * Projectile.Opacity * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Utilities.Draw(Main.spriteBatch, texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, new Vector2(Projectile.scale - (0.05f * (i - 1))), effects);
            }
            Main.spriteBatch.ResetToDefault();

            Utilities.Draw(Main.spriteBatch, texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects);
            return false;
        }
    }
}
