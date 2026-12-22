using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class CopperLightning : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ThunderSpearShot);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ThunderSpearShot];
        }

        public bool Terra;
        public int spawnedDamage;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.penetrate = -1;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 180;
        }
        public override void AI()
        {
            if (Projectile.numUpdates == -1)
            {
                if (Projectile.frameCounter++ >= 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.8f);

            if (spawnedDamage == 0)
            {
                spawnedDamage = (int)Projectile.ai[1];
                Projectile.ai[1] = Main.rand.Next(100);
            }

            if (Main.rand.NextBool(2))
            {
                int type = Terra ? Main.rand.NextFromList(DustID.WitherLightning, DustID.Firework_Yellow, DustID.Firework_Pink, DustID.Lead) : DustID.Electric;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, type, Alpha: 150, Scale: 0.8f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.velocity -= Projectile.velocity / 5;
            }
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.damage > spawnedDamage / 5)
                Projectile.damage = (int)Math.Min(Projectile.damage - 1, Projectile.damage * 0.8);

            if (!Terra)
                target.AddBuff(BuffID.Electrified, 120);

            for (int i = 0; i < (Terra ? 12 : 4); i++)
            {
                int type = Terra ? Main.rand.NextFromList(DustID.WitherLightning, DustID.Firework_Yellow, DustID.Firework_Pink) : DustID.Electric;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, type, Alpha: 150, Scale: Main.rand.NextFloat(0.75f, 1.25f));
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.fadeIn = 1;
                d.velocity += Main.rand.NextVector2Circular(10, 10);
            }


            if (Projectile.owner == Main.myPlayer)
            {
                // Arc count finished
                if (Projectile.ai[2] <= 0)
                {
                    Projectile.Kill();
                    return;
                }

                float closestDist = 1000f;
                NPC closestNPC = null;

                bool Conditions(NPC npc) => npc.active && npc.CanBeChasedBy() && npc.whoAmI != target.whoAmI && npc.Distance(target.Center) < closestDist
                        && Collision.CanHitLine(npc.Center, 0, 0, target.Center, 0, 0)
                        && Projectile.perIDStaticNPCImmunity[Projectile.type][npc.whoAmI] < Main.GameUpdateCount;

                // Prioritize bosses
                for (int j = 0; j < Main.maxNPCs; j++)
                {
                    NPC npc = Main.npc[j];

                    if (Conditions(npc) && npc.boss)
                    {
                        closestNPC = npc;
                        closestDist = npc.Distance(target.Center);
                    }
                }
                // Didn't find a boss
                // Find a non-boss instead
                if (closestNPC == null)
                {
                    for (int j = 0; j < Main.maxNPCs; j++)
                    {
                        NPC npc = Main.npc[j];

                        if (Conditions(npc))
                        {
                            closestNPC = npc;
                            closestDist = npc.Distance(target.Center);
                        }
                    }
                }

                if (closestNPC != null)
                {
                    Projectile.velocity = Projectile.SafeDirectionTo(closestNPC.Center) * (Terra ? 40f : 20f);
                    Projectile.ai[2] -= 1;
                    SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with { MaxInstances = 5 }, Projectile.Center);
                }
            }

            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int sizeY = texture.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = ProjectileID.Sets.TrailCacheLength[Type];
            for (int i = 1; i < length; i++)
            {
                int oldFrameY = Math.Abs(Projectile.frame + (Projectile.frameCounter - i) % Main.projFrames[Type]) * sizeY;
                Rectangle oldRect = new(0, oldFrameY, texture.Width, sizeY);

                Color oldColor = Color.White * Projectile.Opacity * 0.75f;
                oldColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float oldRot = Projectile.oldRot[i];
                Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition, oldRect, Projectile.GetAlpha(oldColor), oldRot, oldRect.Size() / 2, Projectile.scale, spriteEffects, 0);
            }

            int frameY = Projectile.frame * sizeY;
            Rectangle rect = new(0, frameY, texture.Width, sizeY);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, rect.Size() / 2, Projectile.scale, spriteEffects, 0);

            return false;
        }
    }
}