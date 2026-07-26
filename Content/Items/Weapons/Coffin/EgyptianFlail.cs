using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Coffin
{
    public class EgyptianFlail : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<EgyptianFlailProjectile>(), 10, 2, 4, 40);
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 2);
        }

        public static int maxCooldown = 60 * 4;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            for (float i = -10f; i <= 10f; i += 10f)
            {
                Projectile.NewProjectile(source, player.Center, velocity, ModContent.ProjectileType<EgyptianFlailProjectile>(), damage, knockback, player.whoAmI, i, modPlayer.EgyptianFlailCD);
            }
            return false;
        }

        public override void HoldItem(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (Main.myPlayer == player.whoAmI && modPlayer.EgyptianFlailCD <= 0 && player.HandPosition != null)
            {
                Dust d = Dust.NewDustPerfect(player.HandPosition.Value - player.velocity, DustID.Shadowflame, Scale: 1.5f);
                d.velocity *= 0f;
                d.noGravity = true;
                d.fadeIn = 1;
                d.velocity += player.velocity;

                if (Main.rand.NextBool(2))
                {
                    d.position += Utils.RandomVector2(Main.rand, -4f, 4f);
                    d.scale += Main.rand.NextFloat();
                }
                else if (Main.rand.NextBool(2))
                    d.velocity = Main.rand.NextVector2Circular(3, 3);
            }
        }

        public override bool MeleePrefix() => true;

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class EgyptianFlailProjectile : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.RangeMultiplier = 0.65f;
            Projectile.rotation += Projectile.ai[0];
        }

        private void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new Vector2(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.Gold);
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[1] <= 0)
            {
                Projectile.ai[1] = 1;
                Player player = Main.player[Projectile.owner];
                if (player.Alive() && player.FargoSouls() is FargoSoulsPlayer modPlayer && modPlayer.EgyptianFlailCD <= 0)
                {
                    WhipExplosion(target);
                    modPlayer.EgyptianFlailCD = EgyptianFlail.maxCooldown;
                    if (player.whoAmI == Main.myPlayer)
                        CooldownBarManager.Activate("NekhakhaCooldown", FargoAssets.GetTexture2D("Content/Items/Weapons/Coffin", "EgyptianFlail").Value, Color.DarkMagenta,
                            () => 1 - (float)modPlayer.EgyptianFlailCD / EgyptianFlail.maxCooldown, activeFunction: () => player.HeldItem != null && player.HeldItem.type == ModContent.ItemType<EgyptianFlail>());
                }
            }

            // Whip damage falloff
            Projectile.damage = (int)(Projectile.damage * 0.7);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = [];
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);


            Main.DrawWhip_CoolWhip(Projectile, list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            return false;
        }

        public void WhipExplosion(NPC target)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.CoffinShot with { Volume = 0.8f }, target.Center);
            int dam = Projectile.damage * 3;
            Projectile.NewProjectile(target.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<NekhakhaExplosion>(), dam, 4f, Projectile.owner);

            /*

            Vector2 vel = Main.rand.NextVector2Unit();
            vel *= 3f;



            int dam = Projectile.damage * 3;

            void ShootTentacle(Vector2 baseVel, float variance, int aiMin, int aiMax)
            {
                Vector2 speed = baseVel.RotatedBy(variance * (Main.rand.NextDouble() - 0.5));
                float ai0 = Main.rand.Next(aiMin, aiMax) * (1f / 1000f);
                if (Main.rand.NextBool())
                    ai0 *= -1f;
                float ai1 = Main.rand.Next(aiMin, aiMax) * (1f / 1000f);
                if (Main.rand.NextBool())
                    ai1 *= -1f;
                Projectile.NewProjectile(target.GetSource_FromThis(), target.Center, speed, ModContent.ProjectileType<ShadowflameTentacle>(), dam, 4f, Projectile.owner, ai0, ai1);
            };

            int max = 5;
            float rotationOffset = MathHelper.TwoPi / max;
            for (int i = 0; i < max; i++) {
                ShootTentacle(vel.RotatedBy(rotationOffset * i), rotationOffset, 30, 50);
            }
            */
        }
    }

    public class NekhakhaExplosion : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }

        private int fpf = 4;
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.projFrames[Type] * fpf;
            Projectile.tileCollide = false;
            Projectile.light = 0.75f;
            Projectile.ignoreWater = true;
            //Projectile.extraUpdates = 1;
            AIType = ProjectileID.Bullet;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
            Projectile.FargoSouls().CanSplit = false;

            Projectile.scale = 1f;

        }
        public override void OnSpawn(IEntitySource source)
        {
            //SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter > fpf)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }

            if (Projectile.frame >= Main.projFrames[Type])
            {
                Projectile.Kill();
            }
            Projectile.velocity = Vector2.Zero;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 300);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
