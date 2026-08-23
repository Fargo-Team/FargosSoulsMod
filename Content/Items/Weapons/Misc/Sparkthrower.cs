using Fargowiltas.Content.Items.Misc;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Weapons.Tyrantlion;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class Sparkthrower : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", Name);
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 30;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;
            Item.damage = 12;
            Item.knockBack = 2;
            Item.useTime = Item.useAnimation = 45;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.DamageType = DamageClass.Ranged;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAmmo = AmmoID.Gel;
            Item.shoot = ModContent.ProjectileType<SparkthrowerHoldout>();
            Item.autoReuse = true;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<SparkthrowerHoldout>()] >= 1)
                return false;
            if (player.wet)
                return false;
            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int held = ModContent.ProjectileType<SparkthrowerHoldout>();
            velocity = Vector2.Zero;
            Projectile.NewProjectile(source, position, velocity, held, damage, knockback, player.whoAmI, ai2: type);

            return false;
        }

        public override void AddRecipes()
        {
            Recipe.Create(Type)
                .AddIngredient<GizmoParts>(2)
                .AddIngredient<Planks>(15)
                .AddTile(TileID.Anvils)
                .Register();           
        }
    }

    public class SparkthrowerHoldout : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 30;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.penetrate = -1;
            Projectile.hide = true;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            player.ChangeDir(player.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).X.NonZeroSign());
            Projectile.direction = Projectile.spriteDirection = player.direction;

            Projectile.rotation = Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).ToRotation();

            if (Projectile.direction == -1)
                Projectile.rotation -= MathHelper.Pi;

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center += (Projectile.direction * Vector2.UnitX.RotatedBy(Projectile.rotation) * 28 - (Vector2.UnitY * 7));

            float armRot = Projectile.rotation - (Projectile.direction == -1 ? -MathHelper.PiOver2 : MathHelper.PiOver2);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);

            if (player.channel && !player.wet)
            {
                Projectile.localAI[0] = 0;
                player.SetDummyItemTime(30);
            }
            
            if (!player.channel || player.wet)
            {
                Projectile.ai[1] = 0;
                Projectile.frame = 0;
                if (++Projectile.localAI[0] >= 45)
                    Projectile.Kill();
            }

            if (++Projectile.ai[1] >= 35)
            {   
                if (Projectile.ai[1] == 35)
                {
                    SoundEngine.PlaySound(SoundID.Tink, Projectile.Center);
                }
                if (++Projectile.frameCounter >= 3)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = 1;
                }
                if (++Projectile.ai[2] % 8 == 2)
                {
                    //consume a gel every 6 embers fired because otherwise it would burn through gel reserves super quickly
                    if (++Projectile.ai[0] >= 6)
                    {
                        Projectile.ai[0] = 0;
                        player.PickAmmo(player.inventory[player.selectedItem], out int _, out float _, out int _, out float _, out int _);
                    }
                    
                    if (Projectile.owner == Main.myPlayer)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 0.33f }, Projectile.Center);

                        Vector2 smokePosition = Projectile.Center + Projectile.direction * Vector2.UnitX.RotatedBy(Projectile.rotation) * 12;
                        new SmokeCloudParticle(smokePosition, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -4), Color.Gray, 90, 0.3f, 0.8f).Spawn();
                        new SmokeCloudParticle(smokePosition, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -4), Color.WhiteSmoke, 90, 0.45f, 0.8f).Spawn();

                        Vector2 vel = player.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)) * 15;
                        vel.Y += Main.rand.NextFloat(-2f, 2f);
                        int p = Projectile.NewProjectile(
                            Projectile.GetSource_FromThis(), 
                            Projectile.Center, 
                            vel, 
                            ModContent.ProjectileType<SparkthrowerEmber>(), 
                            Projectile.damage, 
                            Projectile.knockBack, 
                            Main.myPlayer);

                        Projectile.netUpdate = true;
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D glowMask = FargoAssets.GetTexture2D("Content/Items/Weapons/Misc", Name + "_Glow").Value;
            Vector2 position = Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);
            Rectangle rect = new(0, 30 * Projectile.frame, 58, 30);
            Vector2 origin = rect.Size() / 2f;

            Player player = Main.player[Projectile.owner];
            SpriteEffects effect = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, position.Floor(), rect, lightColor * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effect, 0);
            Main.EntitySpriteDraw(glowMask, position, rect, Color.White * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effect, 0);
            return false;
        }
    }

    public class SparkthrowerEmber : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanEmber";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.Opacity = 1f;
            Projectile.light = 0.3f;
            Projectile.timeLeft = 60 * 1;

        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity.X *= 0.99f;
            Projectile.velocity.Y += 0.2f;
            if (++Projectile.frameCounter >= 5)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            Projectile.ai[1] += 0.03f;
            Projectile.ai[1] = MathHelper.Clamp(Projectile.ai[1], 0, 1);

            if (Projectile.timeLeft < 30)
            {
                Projectile.Opacity -= 1f / 30;
                Projectile.scale -= 1f / 30;
                if (Projectile.Opacity < 0.4f)
                    Projectile.damage = 0;
            }
        }

        public override void OnSpawn(IEntitySource source)
        {   
            /*
            byte color = (byte)(Main.rgbToHsl(Color.Yellow).X * 255f);
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.ChlorophyteLeafCrystalShot, new ParticleOrchestraSettings
            {
                PositionInWorld = Projectile.Center,
                MovementVector = Projectile.velocity,

                UniqueInfoPiece = color
            });
            */
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);
            Rectangle rect = new(0, 20 * Projectile.frame, 10, 20);
            Vector2 origin = rect.Size() / 2f;

            Main.EntitySpriteDraw(texture, position, rect, Color.White * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.FlipVertically, 0);

            float lerp = MathHelper.Lerp(1, 0, Projectile.ai[1]);
            Texture2D theForbidden = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle sparkRect = theForbidden.Frame();
            Vector2 sparkOrigin = sparkRect.Size() / 2f;

            //Main.NewText(lerp);
            Color sparkColor = Color.Orange with { A = 150 } * lerp;
            float scale = 0.75f * lerp;
            Main.EntitySpriteDraw(theForbidden, position, sparkRect, sparkColor * lerp, 0, sparkOrigin, scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(theForbidden, position, sparkRect, sparkColor * lerp, 1.6f, sparkOrigin, scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 90);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2CircularEdge(1, 1) - (Vector2.UnitY * Main.rand.NextFloat(1, 3)), 0, Scale: 1f * Projectile.scale);
            }
        }

    }
}
