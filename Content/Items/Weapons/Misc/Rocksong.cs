using Fargowiltas.Common.Systems.Recipes;
using FargowiltasSouls.Assets.Sounds;
 
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class Rocksong : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.Rocksong.KEY;

        public override void SetDefaults()
        {
            Item.damage = 15;
            Item.DamageType = DamageClass.Magic;
            Item.width = 38;
            Item.height = 46;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Green;
            Item.mana = 10;
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RocksongHeld>();
            Item.shootSpeed = 12f;
            Item.channel = true;
            Item.noUseGraphic = true;
        }

        public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, Item.shoot, Item.damage, Item.knockBack, player.whoAmI);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.Book)
            .AddIngredient(ItemID.StoneBlock, 250)
            .AddRecipeGroup(RecipeGroups.AnyEvilBar, 10)
            .AddTile(TileID.Bookcases)
            .Register();
        }
    }

    public class RocksongHeld : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.RocksongHeld.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            ProjectileID.Sets.NoLiquidDistortion[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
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

        public override bool? CanDamage() => false;
        public ref float Timer => ref Projectile.ai[0];
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner == null || !owner.Alive() || owner.CannotUseItems())
            {
                Projectile.Kill();
                return;
            }

            //direction
            Vector2 pcenter = owner.RotatedRelativePoint(owner.MountedCenter);
            Projectile.spriteDirection = Projectile.direction = owner.HorizontalDirectionTo(owner.FargoSouls().GetLocalMousePosition()).NonZeroSign();
            Projectile.position = pcenter + new Vector2(24f * owner.direction, 0) - Projectile.Size / 2f;
            Projectile.position = Projectile.position.Floor();
            owner.ChangeDir(Projectile.direction);
            owner.heldProj = Projectile.whoAmI;
            owner.SetDummyItemTime(2);
            owner.itemRotation = Projectile.rotation * Projectile.direction;
            Vector2 visualCenter = Projectile.Center + new Vector2(-6 * Projectile.direction, 0);

            if (Timer <= 0) // proj
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    bool nearGround = false;

                    Vector2 pos = owner.Center;
                    Point tilePos = FargoSoulsUtil.FindGround(pos.ToTileCoordinates());
                    tilePos.Y += 1;
                    if (WorldGen.SolidTile(tilePos) || WorldGen.SolidTile(new Point(tilePos.X, tilePos.Y - 1)))
                    {
                        pos = tilePos.ToWorldCoordinates();
                        if (pos.Distance(owner.Center) < 16 * 8)
                        {
                            nearGround = true;
                        }
                    }

                    int amt = nearGround ? 2 : 1;
                    for (int i = 0; i < amt; i++)
                    {
                        int minBound = !nearGround || i == 0 ? -16 * 4 : 16;
                        int maxBound = !nearGround || i != 0 ? 16 * 4 : -16;
                        pos = owner.Center;
                        bool ground = false;
                        for (int atp = 0; atp < 50; atp++)
                        {
                            pos = owner.Center + Vector2.UnitX * Main.rand.NextFloat(minBound, maxBound);
                            var pos2 = FargoSoulsUtil.FindGround(pos);
                            if (Math.Abs(pos2.Y - owner.Center.Y) < 16 * 8)
                            {
                                pos = pos2;
                                ground = true;
                                break;
                            }
                                
                        }

                        Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos + Vector2.UnitX * 8, -Vector2.UnitY * Main.rand.NextFloat(4.5f, 8.5f), ModContent.ProjectileType<RocksongProj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai2: ground.ToInt());
                        
                    }
                }
            }

            Timer += owner.FargoSouls().CachedAttackSpeed;

            if (Timer >= 30)
            {
                if (!owner.channel || !owner.CheckMana(owner.HeldItem, -1, true))
                {
                    Projectile.Kill();
                    return;
                }
                    
                Timer = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = Projectile.GetDefaultFrame();
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.Draw(t, Projectile.GetDrawPosition().Floor(), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }

    public class RocksongProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.RocksongProj.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.tileCollide = false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(SoundID.Item69 with { Pitch = 0.5f, Volume = 0.5f }, Projectile.Center);

                if (Projectile.ai[2] != 0)
                {
                    for (int i = 0; i < 16; i++)
                    {
                        int d = Dust.NewDust(Projectile.Bottom - Vector2.UnitX * Projectile.width / 2, Projectile.width, 4, DustID.Stone);
                        Main.dust[d].noGravity = true;
                        Main.dust[d].velocity = -Vector2.UnitY * Main.rand.NextFloat(1, 5) + Vector2.UnitX * Main.rand.NextFloat(-1, 1) * 1.4f;
                    }
                }
            }

            Player player = Main.player[Projectile.owner];

            int primeTime = 15;

            ref float timer = ref Projectile.ai[0];

            timer++;
            if (timer < primeTime)
            {
                if (Main.myPlayer == Projectile.owner && Main.mouseRight && player.channel && Main.projectile.Where(p => p.TypeAlive(Type) && p.owner == Projectile.owner && p.whoAmI > Projectile.whoAmI).Count() < 8)
                    timer--;
                Projectile.velocity *= 0.92f;
            }
            else if (timer == primeTime)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.velocity = Projectile.DirectionTo(Main.MouseWorld) * 1.5f;
                    Projectile.netUpdate = true;
                    NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, Projectile.whoAmI);
                }
            }
            else
            {
                //only gain tile collision once it has been outside tiles
                if (!Projectile.tileCollide && !Collision.SolidTiles(Projectile.position, Projectile.width, Projectile.height))
                    Projectile.tileCollide = true;

                int max = 24;
                if (Projectile.velocity.LengthSquared() < max * max)
                    Projectile.velocity *= 1.2f;
                else
                    Projectile.velocity = Projectile.velocity.ClampLength(0, max);
            }

            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X >= 0 ? 1 : -1;
            Projectile.rotation += 0.3f * Projectile.direction;

            if (Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WhiteTorch);
                d.noGravity = true;
                d.noLight = true;
            }

            if (Projectile.tileCollide) //no pyramid cheesing lolll fuck you lollll
                Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.4f);  
        }
        int counter = 0;
        public override bool? CanHitNPC(NPC target)
        {
            if (counter > 6)
                return false;
            return base.CanHitNPC(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            counter++;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);

            int dusts = 24;
            for (int i = 0; i < dusts; i++)
            {
                //Vector2 vel = Vector2.UnitX.RotatedBy(MathF.Tau * i / dusts) * 7.4f * Projectile.scale;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }

            const int ExplosionDiameter = 120;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(ExplosionDiameter * Projectile.scale);
            Projectile.Center = Projectile.position;

            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();

            for (int i = 0; i < 24; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PortalBoltTrail, newColor: Color.White);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = Projectile.Center.DirectionTo(Main.dust[d].position) * Main.dust[d].velocity.Length();
            }
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.SlateGray, Color.Transparent, completionRatio) * 0.7f;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);


            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.SlateGray * 0.8f, 2f);
            return false;
        }

    }
}