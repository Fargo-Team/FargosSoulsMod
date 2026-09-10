using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantQueenGel : ModProjectile, ILocalizedModType
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.QueenSlimeGelAttack);

        private static Asset<Texture2D> resprite;

        public override void SetStaticDefaults()
        {
            if (!Main.dedServ)
                resprite = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/EModeResprites/Projectile_{ProjectileID.QueenSlimeGelAttack}");
        }
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.QueenSlimeGelAttack);
            AIType = ProjectileID.QueenSlimeGelAttack;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = WorldSavingSystem.EternityMode && SoulConfig.Instance.BossRecolors ? resprite.Value : TextureAssets.Projectile[ProjectileID.QueenSlimeGelAttack].Value;

            Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int j = 0; j < 8; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 6f * Projectile.scale;
                Color glowColor = Color.Lavender;
                Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + afterimageOffset, null, Projectile.GetAlpha(glowColor), Projectile.rotation, tex.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            }
            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}
