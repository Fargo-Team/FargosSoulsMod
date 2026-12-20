using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class PrismaRegaliaProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.PrismaRegaliaProj.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.AllowsContactDamageFromJellyfish[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.Spear;
            Projectile.width = 244;
            Projectile.height = 244;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            Vector2 HitboxSize = new(88 * Projectile.scale, 88 * Projectile.scale);
            Vector2 HitboxCenter = Projectile.Center + Projectile.velocity * (Projectile.Size.Length() / 2f - HitboxSize.Length() / 2f);
            hitbox = new Rectangle((int)(HitboxCenter.X - HitboxSize.X / 2f), (int)(HitboxCenter.Y - HitboxSize.Y / 2f), (int)HitboxSize.X, (int)HitboxSize.Y);
            if (Projectile.noEnchantmentVisuals)
                Projectile.EmitEnchantmentVisualsAt(HitboxCenter - (HitboxSize / 2f), hitbox.Width, hitbox.Height);
        }
        public float maxCharge = 60 * 2.5f;
        public override bool PreAI()
        {
            ref float chargable = ref Projectile.ai[0];
            ref float chargeLevel = ref Projectile.ai[2];
            ref float timer = ref Projectile.ai[1];

            Player player = Main.player[Projectile.owner];
            player.heldProj = Projectile.whoAmI;
            float HoldoutRangeMax = (float)Projectile.Size.Length() / 2; //since sprite is diagonal
            float HoldoutRangeMin = (float)-Projectile.Size.Length() / 6;

            if (chargable == 1 && player.channel && chargeLevel >= 0)
            {
                Projectile.velocity = player.SafeDirectionTo(Main.MouseWorld);
                Projectile.Center = player.MountedCenter + Projectile.velocity * HoldoutRangeMin;
                Projectile.friendly = false;
                if (chargeLevel < maxCharge)
                    chargeLevel++;

                if (player.whoAmI == Main.myPlayer)
                    CooldownBarManager.Activate("PrismaRegaliaCharge", FargoTexture.Content.Items.Weapons.BossDrops.PrismaRegalia.Asset.Value, Color.DeepPink,
                        () => Projectile.ai[2] / maxCharge, new(-2, -2), true, activeFunction: () => player.HeldItem != null && player.HeldItem.type == ModContent.ItemType<PrismaRegalia>());
                if (chargeLevel == (int)maxCharge - 1 && player.whoAmI == Main.myPlayer)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.ChargeSound, Projectile.Center + Projectile.velocity * Projectile.Size.Length() / 2);
                }
                Projectile.localAI[1] = chargeLevel; //store the charge amount
                                                     //int d = Dust.NewDust(player.MountedCenter + Projectile.velocity * Projectile.Size.Length() * 0.95f, 0, 0, DustID.CrystalPulse);
                                                     //Main.dust[d].noGravity = true;
                                                     //bool charged = chargeLevel >= maxCharge - 1;
                                                     //FargoSoulsUtil.AuraParticles(player, Projectile.Size.Length() * 0.95f, color: charged ? Color.HotPink : Color.DeepPink, particleType: charged ? 1 : 0);
            }
            else
            {
                Projectile.friendly = true;
                Projectile.noEnchantmentVisuals = false;
                if (chargeLevel > -1) //check once
                {
                    Projectile.damage = (int)(Projectile.damage * (1.15f + chargeLevel / 60f)); //modify this to change damage charge
                    Projectile.Resize((int)(40 * Projectile.scale), (int)(40 * Projectile.scale));
                    chargeLevel = -1;
                }

                return base.PreAI();
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction;
            player.ChangeDir(Projectile.direction);
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.itemTime = 2;
            player.itemAnimation = 2;
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation += MathHelper.ToRadians(45f);
            }
            else
            {
                Projectile.rotation += MathHelper.ToRadians(135f);
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int count = (int)Math.Round(MathHelper.Lerp(1, 7, Projectile.localAI[1] / 150f));

            if (Projectile.numHits > 1)
                return;

            for (int i = 0; i < count; i++)
            {
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * 10,
                    ProjectileID.FairyQueenMagicItemShot, Projectile.damage / 9, Projectile.knockBack, Projectile.owner, -1, Main.rand.NextFloat(1)); //random ai1 decides color completely randomly
                if (Main.projectile[p] != null && p != Main.maxProjectiles)
                {
                    Main.projectile[p].DamageType = DamageClass.MeleeNoSpeed;
                    Main.projectile[p].noEnchantmentVisuals = true;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            Vector2 pos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);


            if (!Main.player[Projectile.owner].channel)
            {
                for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                {
                    Color color27 = color26;
                    color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Vector2 value4 = Projectile.oldPos[i];
                    float num165 = Projectile.rotation;//Projectile.oldRot[i];
                    Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
                }
            }

            //offset glow
            for (int j = 0; j < 16; j++)
            {
                float offsetDistance = 4f * (Projectile.localAI[1] / maxCharge);
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * offsetDistance;
                Color glowColor = Main.DiscoColor * 0.3f;
                Main.spriteBatch.Draw(texture2D13, pos + afterimageOffset, null, glowColor, Projectile.rotation, origin2, Projectile.scale, effects, 0f);
            }

            Main.EntitySpriteDraw(texture2D13, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}