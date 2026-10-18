using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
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
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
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

            Projectile.timeLeft = 360;
            Projectile.hide = true;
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
        int frame;
        public ref float TargetID => ref Projectile.ai[2];
        public override void AI()
        {
            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 1 / 15f;


            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.hide = false;
                frame = Main.rand.Next(3);
            }

            if (Projectile.ai[0] == 0)
            {
                Projectile.velocity -= new Vector2(Projectile.ai[1], 0).RotatedBy(Projectile.velocity.ToRotation());

                int p = (int)TargetID;
                if (p.IsWithinBounds(Main.maxPlayers))
                {
                    if (Projectile.velocity.Length() < 1)
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(Main.player[p].Center);
                        Projectile.ai[0] = 1f;
                        Projectile.ai[1] = p; //now used for tracking player
                        Projectile.netUpdate = true;
                    }

                    Vector2 dist = Main.player[(int)TargetID].Center - Projectile.Center;
                    Projectile.direction = Projectile.spriteDirection = dist.X < 0 ? -1 : 1;
                    Projectile.rotation = dist.ToRotation();
                }
                else
                {
                    Projectile.Kill();
                }
            }
            else //weak homing
            {
                if (++Projectile.localAI[0] < 52)
                    Projectile.velocity *= 1.07f;

                if (Projectile.localAI[0] < 65)
                {
                    float rotation = Projectile.velocity.ToRotation();
                    Vector2 vel = Main.player[(int)Projectile.ai[1]].Center - Projectile.Center;
                    float targetAngle = vel.ToRotation();
                    Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, 0.055f));
                }

                Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X < 0 ? -1 : 1;
                Projectile.rotation = Projectile.velocity.ToRotation();
            }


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
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            for (int i = 0; i < 25; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, recolor ? DustID.RedTorch : DustID.DungeonSpirit);
                d.noGravity = true;
                d.velocity += Projectile.velocity / 2f;
                d.velocity.Y -= 2f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<BoneFractureBuff>(), 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;

            Texture2D texture = recolor ? ModContent.Request<Texture2D>(Texture + "_Recolor").Value : TextureAssets.Projectile[Type].Value;
            var drawPos = Projectile.GetDrawPosition();

            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle rectangle = new(46 * (int)frame, frameY, 46, sizeY);
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Main.EntitySpriteDraw(texture, drawPos, rectangle, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}