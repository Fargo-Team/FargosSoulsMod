using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class PalmwoodAcorn : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 180;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            //go through platforms briefly on spawn so you can plant something below the platform ur on
            fallThrough = Projectile.timeLeft >= 175;
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            if (player.HasEffect<PalmwoodEffect>() && player.HasEffectEnchant<PalmwoodEffect>() && FargoSoulsUtil.HostCheck)
            {
                if (player.whoAmI == Main.myPlayer)
                {
                    FargoSoulsPlayer modPlayer = player.FargoSouls();
                    bool forceEffect = modPlayer.ForceEffect<PalmWoodEnchant>();
                    if (player.ownedProjectileCounts[ModContent.ProjectileType<PalmTreeSentry>()] > 0)
                    {
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            Projectile proj = Main.projectile[i];

                            if (proj.active && proj.type == ModContent.ProjectileType<PalmTreeSentry>() && proj.owner == player.whoAmI)
                            {
                                proj.Kill();
                                break;
                            }
                        }
                    }
                    SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
                    Vector2 offset = forceEffect ? (-40 * Vector2.UnitX) + (-113f * Vector2.UnitY) : (-31f * Vector2.UnitY);
                    FargoSoulsUtil.NewSummonProjectile(player.GetSource_EffectItem<PalmwoodEffect>(), Projectile.Center + offset, Vector2.Zero, ModContent.ProjectileType<PalmTreeSentry>(), 0, 0f, player.whoAmI, ai1: -30);
                }
            }
        }
    }
}
