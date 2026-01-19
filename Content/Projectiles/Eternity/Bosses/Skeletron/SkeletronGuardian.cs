using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Skeletron
{
    public class SkeletronGuardian : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/DeviBoss/DeviGuardian";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Baby Guardian");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            //CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.timeLeft = 360;
            Projectile.hide = true;

            Projectile.light = 0.5f;

            Projectile.Opacity = 0f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (SkeletronBone.SourceIsSkeletron(source))
            {
                Projectile.localAI[2] = 1;
                Projectile.netUpdate = true;
            }
            Projectile.frame = 1;
        }
        public ref float TargetID => ref Projectile.ai[2];
        public override void AI()
        {
            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 1 / 15f;

            Projectile.position = Projectile.Center;
            Projectile.scale = Projectile.Opacity;
            Projectile.width = (int)(42 * Projectile.scale);
            Projectile.height = (int)(42 * Projectile.scale);
            Projectile.Center = Projectile.position;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                //Projectile.rotation = Main.rand.NextFloat(0, 2 * (float)Math.PI);
                Projectile.hide = false;

                //SoundEngine.PlaySound(SoundID.Item21, Projectile.Center);

                for (int i = 0; i < 50; i++)
                {
                    Vector2 pos = new(Projectile.Center.X + Main.rand.Next(-20, 20), Projectile.Center.Y + Main.rand.Next(-20, 20));
                    int dust = Dust.NewDust(pos, Projectile.width, Projectile.height, DustID.Blood, 0, 0, 100, default, 2f);
                    Main.dust[dust].noGravity = true;
                }
            }

            if (Projectile.ai[0] == 0)
            {
                Projectile.velocity -= new Vector2(Projectile.ai[1], 0).RotatedBy(Projectile.velocity.ToRotation());

                if (Projectile.velocity.Length() < 1)
                {
                    int p = (int)TargetID;
                    if (p.IsWithinBounds(Main.maxPlayers))
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(Main.player[p].Center);
                        Projectile.ai[0] = 1f;
                        Projectile.ai[1] = p; //now used for tracking player
                        Projectile.netUpdate = true;

                        //SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                }
            }
            else //weak homing
            {
                if (++Projectile.localAI[0] < 45)
                    Projectile.velocity *= 1.08f;

                if (Projectile.localAI[0] < 65)
                {
                    float rotation = Projectile.velocity.ToRotation();
                    Vector2 vel = Main.player[(int)Projectile.ai[1]].Center - Projectile.Center;
                    float targetAngle = vel.ToRotation();
                    Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, 0.065f));
                }
            }

            Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X < 0 ? -1 : 1;
            Projectile.rotation = Projectile.velocity.ToRotation();


            if (Projectile.Opacity > 0.75f)
            {
                var metaball = ModContent.GetInstance<SkeletronMetaball>();
                Vector2 metaPos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 3f, Projectile.width / 3f);
                //metaPos += Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width / 3;
                metaball.CreateParticle(metaPos, Main.rand.NextVector2Circular(1f, 1f) + Projectile.velocity * 0.65f, Projectile.width * 1.2f);
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter > 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 1;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 50; i++)
            {
                Vector2 pos = new(Projectile.Center.X + Main.rand.Next(-20, 20), Projectile.Center.Y + Main.rand.Next(-20, 20));
                int dust = Dust.NewDust(pos, Projectile.width, Projectile.height, DustID.Blood, 0, 0, 100, default, 2f);
                Main.dust[dust].noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            //target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
            target.AddBuff(ModContent.BuffType<BoneFractureBuff>(), 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;

            Texture2D texture = recolor ? ModContent.Request<Texture2D>(Texture + "_Recolor").Value : TextureAssets.Projectile[Type].Value;
            var drawPos = Projectile.GetDrawPosition();

            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle rectangle = new(0, frameY, texture.Width, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Main.EntitySpriteDraw(texture, drawPos, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}