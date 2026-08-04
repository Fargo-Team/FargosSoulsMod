using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class PalmwoodShot : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Accessories/Souls", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.SentryShot[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.scale = 1.2f;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 120;
            Projectile.penetrate = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.ai[2] = Main.rand.NextBool() ? 1 : 0;
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Projectile.localAI[2] = Main.rand.NextBool() ? 1 : -1;

            for (int l = 0; l < Main.rand.Next(4, 10); l++)
            {
                bool force = Main.player[Projectile.owner].ForceEffect<PalmwoodEffect>();
                int size = force ? 3 : 1;
                Vector2 offset = force ? new(-20, -41) : Vector2.Zero;
                Dust d = Dust.NewDustDirect(Projectile.position + offset, Projectile.width * size, Projectile.height * size, DustID.Plantera_Green);
                d.position += Projectile.velocity * size;
                d.velocity += Projectile.velocity / (force ? 2 : 4);
                d.velocity = d.velocity.RotatedByRandom(MathHelper.Pi / (force ? 4 : 8));

                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.localAI[2] * Projectile.velocity.Length() * MathHelper.TwoPi / 240f;
            Projectile.velocity.Y += 0.2f;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI) => behindProjectiles.Add(index);
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(Projectile.ai[2] == 0 ? SoundID.Item147 : SoundID.NPCDeath1 with { Pitch = 0.5f, Volume = 0.6f }, Projectile.Center);
            for (int i = 0; i < 12; i++)
            {
                int type = Projectile.ai[2] == 0 ? DustID.BrownMoss : DustID.GoldCritter_LessOutline;
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, type);
                Main.dust[d].velocity = Main.rand.NextVector2Circular(4, 4);
                Main.dust[d].velocity += Projectile.velocity / 10;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Projectile.ai[2] == 0 ? TextureAssets.Projectile[Type].Value : FargoAssets.GetTexture2D("Content/Projectiles/Accessories/Souls", "PalmwoodShot2").Value;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, tex);
            return false;
        }
    }
}