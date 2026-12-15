using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomScytheSplit : ModProjectile
    {

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60 * 6;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.ai[1] >= 0 ? 1f : 0.4f;

            if (--Projectile.ai[0] <= 0 || !Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.abomBoss, ModContent.NPCType<AbomBoss>()))
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            int sparkMax = Projectile.ai[1] >= 0 ? 20 : 10;
            float speed = Projectile.ai[1] >= 0 ? 15 : 6;
            Color purpl = new(102f / 255f, 84f / 255f, 150f / 255f);
            for (int i = 0; i < sparkMax; i++)
            {
                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = Main.rand.NextVector2CircularEdge(speed, speed) * Main.rand.NextFloat(0.4f, 0.7f),
                    DrawColor = purpl,
                    Scale = new(Main.rand.NextFloat(1f, 1.5f)),
                    Lifetime = 17
                }, Color.White);
            }

            if (Projectile.ai[1] >= 0)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    int p = Player.FindClosest(Projectile.Center, 0, 0);
                    if (p != -1)
                    {
                        Vector2 vel = Projectile.ai[1] == 0 ? Vector2.Normalize(Projectile.velocity) : Projectile.SafeDirectionTo(Main.player[p].Center);
                        vel *= 30f;
                        int max = Projectile.ai[1] == 0 ? 6 : ModeHandler.MasochistMode ? 10 : 8;
                        for (int i = 0; i < max; i++)
                        {
                            Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, vel.RotatedBy(MathHelper.TwoPi / max * i), ModContent.ProjectileType<AbomSickle3>(), Projectile.damage, Projectile.knockBack, Projectile.owner, p);
                        }
                    }
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            int max = ProjectileID.Sets.TrailCacheLength[Projectile.type];
            if (Projectile.velocity == Vector2.Zero)
                max /= 2;
            for (int i = 0; i < max; i++)
            {
                Color color27 = color26;
                color27 *= (float)(max - i) / max;
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}