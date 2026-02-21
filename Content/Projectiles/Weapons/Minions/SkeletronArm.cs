using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories.SupremeDeathbringerFairy;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class SkeletronArm : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/Skeletron", "SkeletronPunch");

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Skeletron Hand");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.timeLeft *= 5;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool? CanCutTiles()
        {
            return false;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.active && !player.dead && player.FargoSouls().SkeletronArms)
                Projectile.timeLeft = 2;

            //if (Projectile.damage == 0)
            //{
            //    Projectile.damage = 18;
            //    if (player.FargoSouls().SupremeDeathbringerFairy)
            //        Projectile.damage = 24;
            //    if (player.FargoSouls().MasochistSoul)
            //        Projectile.damage = 48;
            //    Projectile.damage = (int)(Projectile.damage * player.GetDamage(DamageClass.Summon));
            //}
            float scaler = 0.5f * Projectile.scale;

            Vector2 restingPos = player.Center + new Vector2(140 * Projectile.ai[0], -40) * scaler;
            NPC npc = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 200, center: player.Center));
            if (npc != null && (Collision.CanHitLine(player.Center, 0, 0, npc.Center, 0, 0) || player.Center.Distance(npc.Center) <= 80)) //line of collision or if enemy is too close
            {
                if (Projectile.scale < 1)
                    Projectile.scale += 0.05f;
                else
                    Projectile.scale = 1;


                if (Projectile.ai[1] == -2)
                {
                    Projectile.ai[1] = Projectile.ai[0] == 1 ? 25 : 0;
                }
                Projectile.ai[2] = 1;
                if (Projectile.scale < 1)
                {
                    Projectile.ai[1] = 10 + (Projectile.ai[0] == 1 ? 25 : 0);
                }
                else
                    restingPos = npc.Center + npc.AngleTo(player.Center).ToRotationVector2().RotatedBy(MathHelper.ToRadians(30 * -Projectile.ai[0])) * (170 + npc.width) * scaler;
                Projectile.rotation = npc.AngleTo(Projectile.Center);
                if (Projectile.ai[1] <= 0)
                {
                    if (Projectile.ai[1] == 0)
                    {
                        Projectile.velocity = -Projectile.AngleTo(npc.Center).ToRotationVector2() * 35;
                        Projectile.ai[1] = -1;
                    }
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(npc.Center).ToRotationVector2() * 45, 0.08f);
                    if (Projectile.Hitbox.Intersects(npc.Hitbox))
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit2, Projectile.Center);
                        Projectile.ai[1] = 40;
                        Projectile.velocity = Projectile.AngleTo(restingPos).ToRotationVector2() * 10;
                    }
                }
                else
                {
                    Projectile.ai[1]--;
                    
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(restingPos).ToRotationVector2() * Projectile.Distance(restingPos) / 5, 0.08f);
                }
            }
            else
            {
                if (Projectile.scale > 0)
                    Projectile.scale -= 0.05f;
                else
                    Projectile.scale = 0;
                    Projectile.ai[2] = 0;
                Projectile.ai[1] = -2;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.AngleTo(restingPos).ToRotationVector2() * Projectile.Distance(restingPos) / 5, 0.08f);
                Projectile.rotation = MathHelper.ToRadians(90);
            }
            Projectile.Opacity = Projectile.scale;
            //max distance from player
            if (Projectile.Distance(player.Center) > 300)
            {
                Projectile.Center = player.Center + Projectile.AngleFrom(player.Center).ToRotationVector2() * 300;
                
            }
        }
        /*
        public override bool? CanHitNPC(NPC target)
        {
            return Projectile.ai[1] == -1 ? base.CanHitNPC(target) : false;
        }
        */
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (player.FargoSouls().SupremeDeathbringerFairy)
            {
                target.AddBuff(BuffID.Slimed, 120);
                Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Main.rand.NextVector2FromRectangle(target.Hitbox), Vector2.Zero, ModContent.ProjectileType<SlimeBloodsplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai0: target.whoAmI);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead || !player.FargoSouls().SkeletronArms)
                return false;
            string path = "Content/Projectiles/Accessories/SupremeDeathbringerFairy";
            var fist = FargoAssets.GetTexture2D(path, "NecroBrewHand");
            var arm = FargoAssets.GetTexture2D(path, "NecroBrewArmInner");
            var arm2 = FargoAssets.GetTexture2D(path, "NecroBrewArmOuter");

            Vector2 wrist = Projectile.Center + new Vector2(0, Projectile.height/2).RotatedBy(Projectile.rotation - MathHelper.PiOver2);

            float distPlayer = wrist.Distance(player.Center);
            float armlength = 64 * Projectile.scale;
            float armlengthsqr = MathF.Pow(armlength, 2);
            
            float forarmAngle = MathF.Acos((MathF.Pow(distPlayer, 2)) / (2*distPlayer*armlength));
            if (MathHelper.ToDegrees(forarmAngle) is float.NaN) forarmAngle = 0;
            
            //if (Projectile.ai[0] == 1)
            //Main.NewText(MathHelper.ToDegrees(forarmAngle));
            Vector2 jointPos = wrist + (wrist.AngleTo(player.Center) + forarmAngle * -Projectile.ai[0]).ToRotationVector2()*armlength;
            float armScale = Projectile.scale;

            Main.EntitySpriteDraw(arm2.Value, wrist - Main.screenPosition, null, Projectile.GetAlpha(lightColor), wrist.AngleTo(jointPos) - MathHelper.PiOver2, new Vector2(arm2.Value.Width, -20) / 2, armScale, SpriteEffects.None);
            Main.EntitySpriteDraw(arm.Value, jointPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), jointPos.AngleTo(player.Center) - MathHelper.PiOver2, new Vector2(arm.Value.Width, -10) / 2, armScale, SpriteEffects.None);

            if (Projectile.ai[1] == -1)
            {
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(fist.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, Projectile.GetAlpha(lightColor) * 0.5f * (1 - (float)i / Projectile.oldPos.Length), Projectile.rotation, fist.Value.Size() / 2, Projectile.scale, Projectile.ai[0] == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally, 0);
                }
            }

            Main.EntitySpriteDraw(fist.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, fist.Value.Size() / 2, Projectile.scale, Projectile.ai[0] == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally, 0);
            return false;
        }
    }
}