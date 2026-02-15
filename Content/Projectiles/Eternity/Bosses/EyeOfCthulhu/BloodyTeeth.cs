using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EyeOfCthulhu
{
    public class BloodyTeeth : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public ref float randomize => ref Projectile.ai[0];
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/Plantera", "PlanteraToothSmall");

        public bool recolor => SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.DemonSickle);
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 300;
            CooldownSlot = ImmunityCooldownID.General;

            Projectile.tileCollide = true;

            randomize = 0;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity != Vector2.Zero ? Projectile.velocity.ToRotation() + MathHelper.PiOver2 : Projectile.rotation;

            if (Projectile.velocity.LengthSquared() < 9 * 9)
                Projectile.velocity *= 1.03f;

            //for (int i = 0; i < 3; i++)
            //{
            Vector2 offset = new Vector2(0, -20).RotatedBy(Projectile.rotation);
            offset = offset.RotatedByRandom(MathHelper.Pi / 6);

            if (Projectile.timeLeft < 40)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 40f);
            }
            //}

        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.hostile = false;
            Projectile.position += Projectile.velocity * 3; // lodge in

            Projectile.velocity *= 0;
            if (Projectile.timeLeft > 70)
                Projectile.timeLeft = 70;
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 0.6f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(recolor ? Color.Teal : Color.DarkRed, Color.Transparent, completionRatio) * 0.7f;
        }

        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 25);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (randomize == 0)
            {
                randomize += Main.rand.Next(1, 4);
                Projectile.netUpdate = true;
            }
            Texture2D texture = recolor ? FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Bosses/Plantera", "PlanteraToothSmall").Value : FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Bosses/Plantera", "PlanteraToothVanillaSmall").Value;

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, texture: texture);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 180);
        }
    }
}
