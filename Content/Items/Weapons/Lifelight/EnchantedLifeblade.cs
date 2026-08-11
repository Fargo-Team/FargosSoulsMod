using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Lifelight
{
    public class EnchantedLifeblade : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Lifelight", Name);

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.BonusAttackSpeedMultiplier[Item.type] = 0.25f;

            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 80;
            Item.height = 80;
            Item.damage = 53;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = Item.useTime = 40;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            //Item.channel = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.shoot = ModContent.ProjectileType<EnchantedLifebladeProjectile>();
            Item.shootSpeed = 30f;
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<LifelightBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class EnchantedLifebladeProjectile : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Lifelight", Name);
        public bool PlayedSound = false;

        public static Asset<Texture2D> glowMask;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;

            if (!Main.dedServ)
                glowMask = FargoAssets.GetTexture2D("Content/Items/Weapons/Lifelight", Name + "_glow");
        }
        public override void SetDefaults()
        {
            Projectile.width = 54; //sqrt(sprite width^2 / 2) since diagonal
            Projectile.height = 54;
            Projectile.aiStyle = 0;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.penetrate = -1;
        }
        private Vector2 Aim = Vector2.Zero;
        private Vector2 AimDir = Vector2.Zero;
        const int ProjSpriteWidth = 74;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(Aim);
            writer.WriteVector2(AimDir);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Aim = reader.ReadVector2();
            AimDir = reader.ReadVector2();
        }

        public override void AI()
        {
            const int SpinTime = 15 + 1;
            const int ChargeTime = 15;
            const int ChargeSpeed = 30;

            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            //for a duration, stays in place and spins around
            //after timer, dash towards mouse and then reset timer and spin again

            Player player = Main.player[Projectile.owner];
            Vector2 vector = Vector2.Normalize(Main.MouseWorld - player.Center);

            if (Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[1] < 5) //number of charges
                {
                    if (Projectile.ai[0] == 0)
                    {
                        Projectile.ai[0] = SpinTime;
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.ai[0] == SpinTime)
                    {
                        Aim = vector * Math.Min((Main.MouseWorld - player.Center).Length(), 450);
                        //AimDir = Vector2.Normalize(Aim - Position); move dependent on player variant
                        AimDir = Vector2.Normalize(player.Center + Aim - Projectile.Center); //move independently variant
                        if (AimDir.HasNaNs())
                            AimDir = Vector2.UnitX * player.direction;
                        AimDir = AimDir.RotatedByRandom(MathHelper.ToRadians(10));
                        SoundEngine.PlaySound(SoundID.DD2_SonicBoomBladeSlash with { MaxInstances = 4 }, player.Center);
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.ai[0] >= SpinTime)
                    {
                        Projectile.velocity = AimDir * ChargeSpeed; //move independently variant
                        Projectile.friendly = true;

                        new SparkParticle(Projectile.Center, -Projectile.velocity * 0.01f, Color.DeepPink, 1, 10, true, Color.Pink).Spawn();
                    }
                    if (Projectile.ai[0] == SpinTime + ChargeTime)
                    {
                        if (Projectile.ai[1] != 4)
                            Projectile.velocity = Vector2.Zero; //move independently
                        Projectile.ai[0] = 1;
                        Projectile.ai[1]++; //number of charges
                        Projectile.netUpdate = true;
                    }
                }
                else //if no longer holding, die
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(ProjSpriteWidth / 2, ProjSpriteWidth / 2), ProjSpriteWidth, ProjSpriteWidth, DustID.CrystalPulse2, Scale: 1.4f);
                        d.velocity = Main.rand.NextVector2CircularEdge(4, 4) + (Projectile.velocity / 10);
                        d.fadeIn = 0.5f;
                        d.noGravity = true;
                    }
                    Projectile.Kill();
                }
            }
            DrawOffsetX = -(ProjSpriteWidth - Projectile.width);


            //rotation
            if (Projectile.ai[0] < SpinTime)
            {
                Projectile.rotation += MathHelper.ToRadians(360 / 15) * Projectile.direction;
            }
            if (Projectile.ai[0] == SpinTime)
            {
                Projectile.rotation = AimDir.ToRotation() + MathHelper.PiOver4;
                Projectile.netUpdate = true;
            }

            player.ChangeDir(Aim.X < 0 ? -1 : 1);

            Tile tile = Framing.GetTileSafely(Projectile.Center);
            if (!(tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]))
                Lighting.AddLight(Projectile.Center, torchID: TorchID.Pink);

            Projectile.ai[0]++;

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Damage > 2)
            {
                for (int j = -1; j <= 1; j += 2)
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        new RectangleParticle(target.Center, Projectile.velocity / 2 + Main.rand.NextVector2Circular(8, 8), Color.DeepPink, 0.25f, 45, true).Spawn();
                    }
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int height = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frame = height * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, frame, texture.Width, height);
            Vector2 origin = rectangle.Size() / 2f;

            Color color = Projectile.GetAlpha(lightColor);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 0.5f)
            {
                Color afterImageColor = new Color(255, 51, 153) * Projectile.Opacity * 0.5f;
                afterImageColor.A = (byte)(color.A / 2);
                float fade = (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                afterImageColor *= fade * fade;
                int max = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max < 0)
                    continue;
                float num165 = Projectile.oldRot[max];
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max], 1 - i % 1);
                center += Projectile.Size / 2;
                Main.EntitySpriteDraw(texture, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), afterImageColor, num165, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color, Projectile.rotation, origin, Projectile.scale, effects, 0);

            Main.EntitySpriteDraw(glowMask.Value, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}