using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantMark1 : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantMark_1.KEY;
        private static Asset<Texture2D> MutantSphere_Glow;
        private int LoopType;
        public enum AnimationLoops
        {
            FirstCircle = 0,
            Circle = 1,
            SmallCircle = 2,
            Star = 3,
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            if (!Main.dedServ)
            {
                MutantSphere_Glow = FargoTexture.Content.Bosses.MutantBoss.MutantMark_1_Glow.Asset;
            }
        }
        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.timeLeft = 120;
            Projectile.aiStyle = -1;
            Projectile.scale = 0.7f;
            Projectile.alpha = 0;
            Projectile.penetrate = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.hurtCooldowns[1] == 0;
        }
        public float Rotation = 0.09f;
        public float Scale = -0.1f;
        public ref float shouldSoundPlay => ref Projectile.ai[0];
        public override void AI()
        {
            if (Projectile.timeLeft > 100)
            {
                LoopType = (int)AnimationLoops.FirstCircle;
                if (Projectile.localAI[0] == 0)
                {
                    Projectile.localAI[0] = 1;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Normalize(Projectile.velocity), ModContent.ProjectileType<MutantDeathraySmall>(), Projectile.damage, 0f, Projectile.owner, ai2: Projectile.identity);
                        if (MutantBoss.shouldSoundPlay % 3 == 0)
                            SoundEngine.PlaySound(FargosSoundRegistry.MutantVoidRayCharge, Projectile.Center);
                    }
                }
            }
            if (Projectile.timeLeft < 100 && Projectile.timeLeft > 80)
            {
                Projectile.scale = 0.7f;
                LoopType = (int)AnimationLoops.Circle;
            }
            if (Projectile.timeLeft < 80 && Projectile.timeLeft > 69)
            {
                Projectile.scale += 0.03f;
            }
            if (Projectile.timeLeft < 69 && Projectile.timeLeft > 67)
            {
                Projectile.scale = 0.7f;
                LoopType = (int)AnimationLoops.SmallCircle;
            }
            if (Projectile.timeLeft < 67)
            {
                LoopType = (int)AnimationLoops.Star;
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = 208;
                Projectile.Center = Projectile.position;

                if (FargoSoulsUtil.HostCheck && Projectile.timeLeft < 64 && Projectile.timeLeft >= 63)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Normalize(Projectile.velocity), ModContent.ProjectileType<MutantDeathray1>(), Projectile.damage, 0f, Projectile.owner);
                    MutantBoss.shouldSoundPlay2 += 1;
                    Projectile.velocity = Projectile.velocity * 0.05f;
                }
                if (Rotation >= 0)
                    Rotation -= 0.001f;
                Projectile.rotation += MathHelper.Lerp(0, Rotation, Projectile.timeLeft * 0.05f);
                if (Projectile.timeLeft < 10)
                {
                    if (Scale < 0)
                        Scale += 0.01f;
                    Projectile.scale += Scale;
                }

            }

            switch (LoopType)
            {
                case (int)AnimationLoops.FirstCircle:
                    {
                        Projectile.frame = 0;
                    }
                    break;
                case (int)AnimationLoops.Circle:
                    {
                        if (++Projectile.frameCounter >= 6)
                        {
                            Projectile.frameCounter = 0;
                            if (++Projectile.frame > 2)
                                Projectile.frame = 1;
                        }
                    }
                    break;

                case (int)AnimationLoops.SmallCircle:
                    {
                        Projectile.frame = 3;
                    }
                    break;
                case (int)AnimationLoops.Star:
                    {
                        if (++Projectile.frameCounter >= 6)
                        {
                            Projectile.frameCounter = 0;
                            if (++Projectile.frame > 5)
                                Projectile.frame = 4;
                        }
                    }
                    break;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }

        public override void OnKill(int timeleft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath6, Projectile.Center);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = MutantSphere_Glow.Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = 56 * Projectile.frame;
            Rectangle rectangle = new(0, frameY, glow.Width, num156);
            Vector2 gloworigin = rectangle.Size() / 2f;
            Color glowcolor = Color.Lerp(new Color(255, 255, 255, 0), Color.Transparent, 0.85f);
            Main.EntitySpriteDraw(glow, Projectile.position + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), glowcolor,
                    Projectile.rotation, gloworigin, Projectile.scale, SpriteEffects.None, 0);

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++) //reused betsy fireball scaling trail thing
            {

                Color color27 = glowcolor;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                Main.EntitySpriteDraw(glow, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27,
                    Projectile.rotation, gloworigin, scale, SpriteEffects.None, 0);
            }

            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            Texture2D markSprite = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = 56 * Projectile.frame;
            Rectangle rectangle = new(0, frameY, markSprite.Width, num156);
            Vector2 origin = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(markSprite, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
        }
    }
}