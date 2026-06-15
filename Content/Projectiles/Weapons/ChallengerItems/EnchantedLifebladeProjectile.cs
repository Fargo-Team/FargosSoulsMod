using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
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

    public class EnchantedLifebladeProjectile : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/ChallengerItems", Name);
        public bool PlayedSound = false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 54; //sqrt(sprite width^2 / 2) since diagonal
            Projectile.height = 54;
            Projectile.aiStyle = 0;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.penetrate = -1;
        }
        private Vector2 Aim = Vector2.Zero;
        private Vector2 AimDir = Vector2.Zero;
        const int ProjSpriteWidth = 74;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(Aim);
            writer.WriteVector2(AimDir);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Aim = reader.ReadVector2();
            AimDir = reader.ReadVector2();
        }

        public override void AI()
        {
            const int SpinTime = 15 + 1;
            const int ChargeTime = 15;
            const int ChargeSpeed = 30;

            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            //for a duration, stays in place and spins around
            //after timer, dash towards mouse and then reset timer and spin again

            Player player = Main.player[Projectile.owner];
            Vector2 vector = Vector2.Normalize(Main.MouseWorld - player.Center);

            if (Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[1] < 5) //number of charges
                {
                    if (Projectile.ai[0] == 0)
                    {
                        Projectile.ai[0] = SpinTime;
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.ai[0] == SpinTime)
                    {
                        Aim = vector * Math.Min((Main.MouseWorld - player.Center).Length(), 450);
                        //AimDir = Vector2.Normalize(Aim - Position); move dependent on player variant
                        AimDir = Vector2.Normalize(player.Center + Aim - Projectile.Center); //move independently variant
                        if (AimDir.HasNaNs())
                            AimDir = Vector2.UnitX * player.direction;
                        AimDir = AimDir.RotatedByRandom(MathHelper.ToRadians(10));
                        SoundEngine.PlaySound(SoundID.DD2_SonicBoomBladeSlash with { MaxInstances = 4 }, player.Center);
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.ai[0] >= SpinTime)
                    {
                        Projectile.velocity = AimDir * ChargeSpeed; //move independently variant
                        Projectile.friendly = true;

                        new SparkParticle(Projectile.Center, -Projectile.velocity * 0.01f, Color.DeepPink, 1, 10, true, Color.Pink).Spawn();
                    }
                    if (Projectile.ai[0] == SpinTime + ChargeTime)
                    {
                        if (Projectile.ai[1] != 4)
                            Projectile.velocity = Vector2.Zero; //move independently
                        Projectile.ai[0] = 1;
                        Projectile.ai[1]++; //number of charges
                        Projectile.netUpdate = true;
                    }
                }
                else //if no longer holding, die
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(ProjSpriteWidth / 2, ProjSpriteWidth / 2), ProjSpriteWidth, ProjSpriteWidth, DustID.CrystalPulse2, Scale: 1.4f);
                        d.velocity = Main.rand.NextVector2CircularEdge(4, 4) + (Projectile.velocity / 10);
                        d.fadeIn = 0.5f;
                        d.noGravity = true;
                    }
                    Projectile.Kill();
                }
            }
            DrawOffsetX = -(ProjSpriteWidth - Projectile.width);


            //rotation
            if (Projectile.ai[0] < SpinTime)
            {
                Projectile.rotation += MathHelper.ToRadians(360 / 15) * Projectile.direction;
            }
            if (Projectile.ai[0] == SpinTime)
            {
                Projectile.rotation = AimDir.ToRotation() + MathHelper.PiOver4;
                Projectile.netUpdate = true;
            }

            player.ChangeDir(Aim.X < 0 ? -1 : 1);

            Tile tile = Framing.GetTileSafely(Projectile.Center);
            if (!(tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]))
                Lighting.AddLight(Projectile.Center, torchID: TorchID.Pink);

            Projectile.ai[0]++;

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Damage > 2)
            {
                for (int j = -1; j <= 1; j += 2)
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        new RectangleParticle(target.Center, Projectile.velocity / 2 + Main.rand.NextVector2Circular(8, 8), Color.DeepPink, 0.25f, 45, true).Spawn();
                    }
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 0.5f)
            {
                Color color27 = new Color(255, 51, 153) * Projectile.Opacity * 0.5f;
                color27.A = (byte)(color26.A / 2);
                float fade = (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                color27 *= fade * fade;
                int max0 = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max0 < 0)
                    continue;
                float num165 = Projectile.oldRot[max0];
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1);
                center += Projectile.Size / 2;
                Main.EntitySpriteDraw(texture2D13, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, Projectile.rotation, origin2, Projectile.scale, effects, 0);

            return false;
        }
    }
}