using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class BlenderYoyoProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/SwarmWeapons", Name);

        public override void SetStaticDefaults()
        {
            // Vanilla values range from 3f(Wood) to 16f(Chik), and defaults to -1f. Leaving as -1 will make the time infinite.
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            // Vanilla values range from 130f(Wood) to 400f(Terrarian), and defaults to 200f
            ProjectileID.Sets.YoyosMaximumRange[Type] = 750f;
            // Vanilla values range from 9f(Wood) to 17.5f(Terrarian), and defaults to 10f
            // Retraction breaks after ~26 speed (reached with melee speed boosts), so any speed beyond that should be done with extraupdates.
            ProjectileID.Sets.YoyosTopSpeed[Type] = 16.6f;

            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.extraUpdates = 2;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public int hitTimer;
        public bool secondaryYoyo; //from yoyo bag/glove
        public float secondaryRot;
        public override bool PreAI()
        {
            Projectile p = Main.projectile.FirstOrDefault(p => p.active && p.type == Type && p.owner == Projectile.owner, Projectile);
            if (p != Projectile && Projectile.whoAmI != p.whoAmI) //earlier index means it cant be from yoyo bag
            {
                secondaryYoyo = true;
                if (Projectile.width == 100)
                    Projectile.Resize(75, 75);

                if (Projectile.ai[0] >= 0 && Projectile.aiStyle != -1)
                {
                    Projectile.aiStyle = -1;
                    Vector2 desiredPos = p.Center + new Vector2(100, 0f).RotatedBy(secondaryRot);
                    Projectile.ai[0] = desiredPos.X;
                    Projectile.ai[1] = desiredPos.Y;

                    Vector2 dist = new Vector2(Projectile.ai[0], Projectile.ai[1]) - Projectile.Center;
                    dist.SafeNormalize(Vector2.UnitX);
                    float yoyoSpeed = (ProjectileID.Sets.YoyosTopSpeed[Type]) / ((1f + (1 / Main.player[Projectile.owner].GetTotalAttackSpeed(DamageClass.Melee)) * 3f) / 4f);
                    Projectile.Center = Vector2.Lerp(Projectile.Center, desiredPos, yoyoSpeed * 0.02f);
                    Projectile.velocity = Vector2.Zero;
                }
            }
            if (hitTimer > 10)
                Projectile.aiStyle = -1;

            return base.PreAI();
        }
        public override void AI()
        {
            if (Projectile.ai[2] == 0 && Projectile.owner == Main.myPlayer)
            {
                int maxYoyos = 5;
                for (int i = 0; i < maxYoyos; i++)
                {
                    float radians = 360f / maxYoyos * i * (float)(Math.PI / 180);
                    Projectile orb = FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                        ModContent.ProjectileType<BlenderOrbital>(), Projectile.damage, Projectile.knockBack, Projectile.owner, i, radians);
                    if (orb != null)
                    {
                        orb.localAI[0] = Projectile.identity;
                        orb.netUpdate = true;
                    }
                }

                Projectile.ai[2] = 1f;
            }

            if (hitTimer > 0)
                hitTimer--;

            if (Projectile.IsFinalExtraUpdate())
            {
                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustID.JungleSpore, Alpha: 100, Scale: .014f * Projectile.width);
                    d.noGravity = true;
                }

                Projectile.rotation -= 0.45f / 2f; //base rotation speed just looks strange on large yoyos is all
            }
            else Projectile.rotation -= 0.45f;

            if (!secondaryYoyo)
            {
                Vector2 yoyoPos = new(Projectile.ai[0], Projectile.ai[1]);
                if (Projectile.Distance(yoyoPos) < 3f && hitTimer <= 0 && Collision.CanHit(Projectile.Center, 0, 0, yoyoPos, 0, 0))
                {
                    //Projectile.Center = yoyoPos;
                    //Projectile.velocity *= 0;
                }
            }
            else if (Projectile.IsFinalExtraUpdate())
            {
                secondaryRot += MathHelper.TwoPi / 10 / Projectile.MaxUpdates;
                if (secondaryRot > MathHelper.Pi)
                    secondaryRot -= MathHelper.TwoPi;
            }

            if (Projectile.aiStyle != ProjAIStyleID.Yoyo)
            {
                if (!secondaryYoyo)
                {
                    Player owner = Main.player[Projectile.owner];
                    owner.itemRotation = owner.SafeDirectionTo(Projectile.Center).ToRotation();
                    if (owner.dead)
                    {
                        Projectile.Kill();
                        return;
                    }

                    owner.heldProj = Projectile.whoAmI;
                    owner.SetDummyItemTime(2);
                    if (Projectile.Center.X > owner.Center.X)
                    {
                        owner.ChangeDir(1);
                        Projectile.direction = 1;
                    }
                    else
                    {
                        owner.ChangeDir(-1);
                        Projectile.direction = -1;
                    }
                }
                Projectile.timeLeft = 6;
                Projectile.aiStyle = ProjAIStyleID.Yoyo; //retains hit behaviors but not yoyo movement
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] >= 0)
            {
                hitTimer = 5 * Projectile.MaxUpdates;

                if (Projectile.owner == Main.myPlayer)
                {
                    Player player = Main.player[Projectile.owner];
                    if (player.ownedProjectileCounts[ModContent.ProjectileType<BlenderCounterweight>()] < 5 && Projectile.numHits % 2 == 0)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, Main.rand.NextVector2Circular(10, 10), ModContent.ProjectileType<BlenderCounterweight>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
            }

            target.AddBuff(ModContent.BuffType<IvyVenomBuff>(), 180);
            SoundEngine.PlaySound(SoundID.Item22 with { Volume = 1.5f, Pitch = 1f, MaxInstances = 2 }, Projectile.Center);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 30;
            height = 30;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        #region custom string drawing
        public override bool PreDrawExtras()
        {
            //vanilla sets itemrotation in yoyo string draw for some fucking reason??? so has to be copied here
            Vector2 vector = Main.player[Projectile.owner].MountedCenter + new Vector2(0, Main.player[Projectile.owner].gfxOffY);
            float num = Projectile.Center.X - vector.X;
            float num2 = Projectile.Center.Y - vector.Y;
            int num4 = -1;
            if (Projectile.Center.X < Main.player[Projectile.owner].position.X + (float)(Main.player[Projectile.owner].width / 2))
                num4 = 1;

            num4 *= -1;
            Main.player[Projectile.owner].itemRotation = (float)Math.Atan2(num2 * (float)num4, num * (float)num4);

            Texture2D stringTexture = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", "BlenderString").Value;
            Vector2 position = Projectile.Center;
            Vector2 playerPos = Main.player[Projectile.owner].MountedCenter + Vector2.UnitY * 6;
            if (Main.player[Projectile.owner].HandPosition != null)
                playerPos = Main.player[Projectile.owner].HandPosition.Value;
            Rectangle? sourceRectangle = new Rectangle?();
            float scale = Projectile.width / 100f;
            Vector2 origin = new(stringTexture.Width * scale * 0.5f, stringTexture.Height * scale * 0.5f);
            float num1 = stringTexture.Width * scale;
            Vector2 vector2_4 = playerPos - position;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - MathHelper.PiOver2;
            bool draw = true;
            if (float.IsNaN(position.X) && float.IsNaN(position.Y))
                draw = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                draw = false;
            while (draw)
            {
                if ((double)vector2_4.Length() < (double)num1 + 1.0)
                {
                    draw = false;
                }
                else
                {
                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    position += vector2_1 * num1;
                    vector2_4 = playerPos - position;
                    Color color2 = Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16.0));
                    color2 = Projectile.GetAlpha(color2);
                    //todo: compatability with colored string accessories
                    Main.EntitySpriteDraw(stringTexture, position - Main.screenPosition, sourceRectangle, color2, rotation, origin, scale, SpriteEffects.None, 0);
                }
            }
            return false;
        }
        #endregion

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            if (secondaryYoyo)
                texture2D13 = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", Name + "_YoyoBag").Value;
            int num156 = texture2D13.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 0.5f)
            {
                Color color27 = Color.LightGreen * Projectile.Opacity * 0.5f;
                color27.A = 100;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                int max0 = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max0 < 0)
                    continue;
                float num165 = Projectile.oldRot[max0];
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1);
                center += Projectile.Size / 2;
                float scale = Projectile.scale - (0.05f * (i - 1));
                Main.EntitySpriteDraw(texture2D13, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.GetDrawPosition(), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}