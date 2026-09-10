using Fargowiltas;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities.Terraria.Utilities;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class GhostCutlass : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons", "GhostCutlass");
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.Opacity = 0;
            Projectile.scale = 1.3f;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            lightColor = Color.White;
            Vector2 origin = new(t.Width()*0.4f, t.Height()*0.6f);
            if (Projectile.spriteDirection == -1) origin.X = t.Width() -origin.X;
            Vector2 drawPos = new Vector2(-18 * Projectile.spriteDirection, 22).RotatedBy(Projectile.rotation);
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, lightColor * Projectile.Opacity * (1 - (float)i / Projectile.oldPos.Length)*0.2f, Projectile.oldRot[i], origin, Projectile.scale, Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor with { A = 80 } * Projectile.Opacity * 0.4f, Projectile.rotation, origin, Projectile.scale, Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] = Projectile.timeLeft;
            Projectile.ai[1] = 3;
            Vector2 pos = target.position + new Vector2(Main.rand.NextFloat(0, target.width), Main.rand.NextFloat(0, target.height));
            SparkParticle p = new(pos, pos.DirectionTo(target.Center) * 6, Color.Aqua, new Vector2(0.8f, 1), 10);
            p.Spawn();

            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 1, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, Volume = 2 }, target.Center);
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = 0.1f, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, Volume = 0.5f}, target.Center);
        }
        static float maxTime = 40;
        public override void AI()
        {
            if (!Projectile.TryGetOwner(out Player owner))
            {
                Projectile.Kill();
                return;
            }
            float effectiveMaxTime = maxTime / (owner.GetWeaponAttackSpeed(owner.HeldItem));
            float effectiveDist = 200 * (owner.GetWeaponAttackSpeed(owner.HeldItem));
            if (Projectile.timeLeft > 10 && Projectile.Opacity < 1) Projectile.Opacity += 0.2f;
            if (Projectile.timeLeft < 5) Projectile.Opacity -= 0.2f;
            if (Projectile.timeLeft == maxTime)
            {
                Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
                Projectile.Resize((int)(Projectile.scale * 44), (int)(Projectile.scale * 44));
                Projectile.timeLeft = (int)effectiveMaxTime-1;
                SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
                Projectile.Center = owner.Center + new Vector2(1, 0).RotatedBy(owner.AngleTo(owner.FargoSouls().LocalMousePosition));
            }
            if (Projectile.ai[1] > 0)
            {
                Projectile.ai[1]--;
                Projectile.timeLeft = (int)Projectile.ai[0];
            }
            else
            {
                Projectile.rotation += MathHelper.ToRadians(15 * Projectile.spriteDirection * owner.GetWeaponAttackSpeed(owner.HeldItem));
            }

            Projectile.spriteDirection = Projectile.direction = (int)Projectile.ai[2];

            float lerp = Easing.OutSine((effectiveMaxTime - Projectile.timeLeft) / (effectiveMaxTime / 2));
            if (Projectile.timeLeft < effectiveMaxTime / 2) lerp = 1 -Easing.InSine((effectiveMaxTime - Projectile.timeLeft - effectiveMaxTime / 2) / (effectiveMaxTime / 2));

            float dist = MathHelper.Lerp(10, effectiveDist, lerp);
            float curAngle = Projectile.AngleFrom(owner.Center);
            float desiredAngle = owner.AngleTo(owner.FargoSouls().LocalMousePosition);

            Vector2 pos = owner.Center + new Vector2(dist, 0).RotatedBy(Utils.AngleLerp(curAngle, desiredAngle, 0.06f));
            //Projectile.velocity = Projectile.Center - pos;
            Projectile.Center = pos;
            base.AI();
        }
    }
}
