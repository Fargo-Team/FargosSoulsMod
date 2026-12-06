using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class FakeHeart : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern.FakeHeart.KEY;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.timeLeft = 60 * 6;
            Projectile.hostile = true;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.TileContactDamage;
        }
        public override void SetStaticDefaults()
        {
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
        }
        public override void AI()
        {
            if (Projectile.timeLeft >= 60 * 6 - 1)
            {
                Projectile.scale = 0f;
            }
            float gravity = .1f;
            float yMax = 7f;

            Projectile.velocity.Y += gravity;
            if (Projectile.velocity.Y > yMax)
                Projectile.velocity.Y = yMax;
            Projectile.velocity.X *= .95f;
            if (Projectile.velocity.X < .1f && Projectile.velocity.X > -.1f)
                Projectile.velocity.X = 0f;

            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            if (Projectile.timeLeft < 30)
            {
                Projectile.damage = 0;
                Projectile.scale -= 1f / 30;
            }
            else
            {
                if (Projectile.scale < 1)
                    Projectile.scale += 1f / 10;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool? CanCutTiles()
        {
            return false;
        }

        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.Colliding(Projectile.Hitbox, target.Hitbox) && target.hurtCooldowns[0] == 0)
            {
                if (target.FargoSouls().DevianttHeartItem == null)
                {
                    var defense = target.statDefense;
                    float endurance = target.endurance;
                    target.statDefense.FinalMultiplier *= 0;
                    target.endurance = 0;
                    LocalizedText DeathText = Language.GetText("Mods.FargowiltasSouls.DeathMessage.FakeHeart");
                    target.Hurt(PlayerDeathReason.ByCustomReason(DeathText.ToNetworkText(target.name)), Projectile.damage, 0, false, false, 0, false);
                    target.statDefense = defense;
                    target.endurance = endurance;

                    if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()))
                    {
                        target.AddBuff(ModContent.BuffType<HexedBuff>(), 240);
                        if (Projectile.GetSourceNPC() != null)
                        target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
                    }
                }
                else
                {
                    target.statLife += 1;
                    target.HealEffect(1);
                }

                Projectile.timeLeft = 0;
            }
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, lightColor.G, lightColor.B, lightColor.A);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}