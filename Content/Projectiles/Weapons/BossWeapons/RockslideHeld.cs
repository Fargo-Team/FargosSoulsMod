using System.Linq;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class RockslideHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", "RockSlide");
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 25;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.FargoSouls().DeletionImmuneRank = 1;

            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public float shakeAmount;
        public override bool? CanDamage() => false;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner == null || !owner.Alive() || !owner.channel || owner.CannotUseItems())
            {
                Projectile.Kill();
                return;
            }

            //this holdout literally just exists to change player direction and spawn the rock

            //spawn proj
            int rock = ModContent.ProjectileType<RockslideRock>();
            if (!Main.projectile.Where(p => p.active && p.type == rock && p.ai[2] == 0 && p.owner == owner.whoAmI).Any())
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter - Vector2.UnitY * 200, Main.rand.NextVector2CircularEdge(1, 1), rock, Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
            }

            //rotate
            Vector2 pcenter = owner.RotatedRelativePoint(owner.MountedCenter);
            if (Main.myPlayer == Projectile.owner)
                Projectile.spriteDirection = Projectile.direction = owner.HorizontalDirectionTo(Main.MouseWorld).NonZeroSign();
            Projectile.position = pcenter + new Vector2(24f * owner.direction, 0) - Projectile.Size / 2f;
            owner.ChangeDir(Projectile.direction);
            owner.heldProj = Projectile.whoAmI;
            owner.SetDummyItemTime(2);
            owner.itemRotation = Projectile.rotation * Projectile.direction;

            //dust
            Projectile p = Main.projectile.FirstOrDefault(p => p.active && p.type == rock && p.ai[2] == 0 && p.owner == owner.whoAmI, null);
            if (p != null)
            {
                shakeAmount = p.ai[1] - 4f;
                if ((p.ai[1] < 5 && Main.rand.NextBool(2)) || Main.rand.NextBool(5))
                {
                    float scale = 1f + (0.1f * p.ai[1]);
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(2, 2), ModContent.DustType<RockslideDust>(), Scale: scale);
                    d.velocity = Main.rand.NextVector2Circular(10, 10);
                    d.customData = p;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 pos = shakeAmount <= 0 ? Projectile.Center : Projectile.Center + Main.rand.NextVector2CircularEdge(shakeAmount, shakeAmount);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: pos);
            /*if (glowAmount > 3)
            {
                Vector2 pos = new(player.Center.X, player.Center.Y - 32.5f * 16);
                Vector2 scale = Vector2.One * Projectile.scale;
                scale.X *= glowAmount;
                scale.Y *= 2;
                Texture2D gate = TextureAssets.Extra[ExtrasID.PortalGateHalo2].Value;
                Texture2D glow = TextureAssets.Extra[ExtrasID.PortalGateHalo].Value;
                Color c = Color.Goldenrod;
                c.A = 0;
                c *= 0.3f;
                Main.EntitySpriteDraw(gate, pos - Main.screenPosition, null, c, MathHelper.Pi, gate.Size() / 2, scale, SpriteEffects.None);
                c *= 0.5f;
                Main.EntitySpriteDraw(glow, pos - Main.screenPosition, null, c, MathHelper.Pi, glow.Size() / 2, scale * 0.9f, SpriteEffects.None);
            }*/

            return false;
        }
    }
}