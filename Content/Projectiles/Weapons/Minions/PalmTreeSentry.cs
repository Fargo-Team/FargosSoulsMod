using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class PalmTreeSentry : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 82;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.timeLeft = 36000;
            Projectile.hide = true;
        }

        public float Scale;
        public override void OnSpawn(IEntitySource source)
        {
            //we do this in onspawn too so it doesnt draw weird for 1 frame 
            Projectile.scale = Main.player[Projectile.owner].FargoSouls().ForceEffect<PalmWoodEnchant>() ? 2 : 1;
            Projectile.height = 82 * (int)Projectile.scale;
            Projectile.width = 16 * (int)Projectile.scale;
            Scale = Projectile.scale;

            int force = (Main.player[Projectile.owner].ForceEffect<PalmwoodEffect>()) ? 2 : 1;
            //vanilla tree spawning effects
            for (int i = 0; i > -3 * force; i--)
            {
                for (int l = -force; l < force; l++)
                {
                    Vector2 pos = Projectile.Center + new Vector2(8f, 8f) + new Vector2(16f * l, i * 16) - new Vector2(5f, 7f);
                    int leaf = Gore.NewGore(Projectile.GetSource_FromThis(), pos, Utils.RandomVector2(Main.rand, 0f - 10f, 10f), GoreID.TreeLeaf_Palm, 0.7f + Main.rand.NextFloat() * 0.6f);
                    if (leaf.IsWithinBounds(Main.maxGore))
                        Main.gore[leaf].timeLeft /= 2;
                }
            }
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (!(player.Alive() && player.HasEffect<PalmwoodEffect>() && !player.HasEffect<TimberEffect>()))
            {
                Projectile.Kill();
                return;
            }//this is to work properly with sentry despawning
            bool forceEffect = modPlayer.ForceEffect<PalmWoodEnchant>();

            //BIG palm sentry!
            Projectile.scale = forceEffect ? 2 : 1;
            Projectile.height = 82 * (int)Projectile.scale;
            Projectile.width = 16 * (int)Projectile.scale;
            if (Scale != Projectile.scale)
            {
                Vector2 offset = new(-40, -82);
                Projectile.position += offset * (Scale > Projectile.scale ? -1 : 1);
                Scale = Projectile.scale;
            }

            Projectile.velocity.Y = Projectile.velocity.Y + 0.2f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;

            Projectile.ai[1]++;
            int attackRate = forceEffect ? 30 : 60;

            if (Projectile.ai[1] >= attackRate)
            {
                int target = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 720, true);
                if (target != -1)
                {
                    NPC n = Main.npc[target];
                    if (n.Alive() && n.Hostile())
                    {
                        float speed = forceEffect ? 24 : 16;
                        Vector2 offset = -Vector2.UnitY * 55 * MathHelper.Clamp(Projectile.Distance(n.Center) / 720, 0, 1);
                        Vector2 velocity = Vector2.Normalize(n.Center + offset - Projectile.Center) * speed;
                        velocity.Y -= 32 / speed; //account for gravity
                        velocity += n.velocity * 0.5f;
                        if (Projectile.owner == Main.myPlayer)
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<PalmwoodShot>(), PalmwoodEffect.BaseDamage(player), forceEffect ? 16 : 10, Projectile.owner);
                    }
                    Projectile.ai[1] = 0f;
                }
            }

            //kill if too far away
            if (Vector2.Distance(Main.player[Projectile.owner].Center, Projectile.Center) > 2000)
            {
                Projectile.Kill();
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 pos = new(Projectile.Center.X, Projectile.Center.Y + (2 * Projectile.scale));
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: pos);
            /*Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value,
                pos - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation,
                TextureAssets.Projectile[Type].Size() / 2, // this is the only reason why
                Projectile.scale,
                SpriteEffects.None);*/
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position += Projectile.velocity;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
    }
}
