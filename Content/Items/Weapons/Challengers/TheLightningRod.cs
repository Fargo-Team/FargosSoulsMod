
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    
    public class TheLightningRod : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Challengers.TheLightningRod.KEY;

        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.shootSpeed = 1f;
            Item.knockBack = 0.1f;
            Item.width = 68;
            Item.height = 68;
            Item.rare = ItemRarityID.Green;
            //Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<TheLightningRodProj>();
            Item.value = Item.sellPrice(0, 2);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTurn = false;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;

            Item.shootSpeed = 16f;
        }
        public override bool CanUseItem(Player player)
        {
            //if (player.ownedProjectileCounts[Item.shoot] > 0)
            //    return false;
            return base.CanUseItem(player);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.IronBar, 10)
            .AddIngredient(ItemID.Diamond)
            .AddIngredient(ItemID.Topaz, 2)
            .AddIngredient(ItemID.DemoniteBar, 7)
            .AddIngredient(ItemID.ShadowScale, 7)
            .AddTile(TileID.Anvils)
            .Register();

            CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.IronBar, 10)
            .AddIngredient(ItemID.Diamond)
            .AddIngredient(ItemID.Topaz, 2)
            .AddIngredient(ItemID.CrimtaneBar, 7)
            .AddIngredient(ItemID.TissueSample, 7)
            .AddTile(TileID.Anvils)
            .Register();
        }
    }
    public class TheLightningRodProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.ChallengerItems.TheLightningRodProj.KEY;
        public int damage;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 142;
            Projectile.height = 146;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.alpha = 0;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }
        public bool Swinging = false;
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float VisualScale => ref Projectile.localAI[0];

        public bool thrown = false;
        public bool hasHit;
        private float savedRotation;
        public int ProjectileTimer;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            if (++ProjectileTimer % 15 == 0)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    var n = Projectile.FindTargetWithinRange(250, true);
                    if (n != null)
                    {
                        Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                        Vector2 target = n.Hitbox.ClosestPointInRect(pos);
                        Vector2 dif = target - pos;


                        Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos, dif.SafeNormalize(Vector2.Zero), ModContent.ProjectileType<GlaiveLightning>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, dif.Length() + 30);
                    }
                }
            }

            if (Main.rand.NextBool(8) && VisualScale >= 1f)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UnusedBrown, Scale: 0.7f);
                if (!Main.rand.NextBool(3))
                {
                    d.noGravity = true;
                    d.scale *= 1.7f;
                }
            }


            if (thrown || Swinging)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 doff = new Vector2(Projectile.width / 2, 0).RotatedBy(Projectile.rotation + (i == 1 ? MathHelper.Pi / 1.7f : -MathHelper.Pi / 2.5f));
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PortalBoltTrail, Scale: 0.9f);
                    d.position += doff;
                    d.color = Color.LightBlue;
                    d.velocity *= 0.1f;
                    d.velocity += new Vector2(2).RotatedBy(doff.ToRotation());
                    d.noGravity = true;
                }
            }

            if (thrown)
            {
                if (player.itemTime < 2)
                    player.itemTime = 2;
                if (player.itemAnimation < 2)
                    player.itemAnimation = 2;
                float recallStart = 77f;
                if (Projectile.timeLeft < recallStart)
                {
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, player.Center + player.velocity, Projectile.velocity, 1f, 1f, true);
                }
                if (Projectile.Distance(player.Center) < 60f && Projectile.timeLeft < recallStart)
                    Projectile.Kill();

                Projectile.rotation += savedRotation * Projectile.spriteDirection;
                if (Projectile.timeLeft < 10f)
                    Projectile.Opacity -= 0.1f;

                return false;
            }

            const int SwingTime = 30;
            float progress = ItemTime / SwingTime;

            if (VisualScale < 1f)
                VisualScale += 1f / 8f;


            float increment = player.GetAttackSpeed(DamageClass.Melee) + player.FargoSouls().CachedAttackSpeed - 1f;

            ItemTime += increment * 1f;

            float maxAngle = MathHelper.PiOver2 * 2.5f;


            if (progress < 1f)
            {
                float swingProgress = progress;
                if (swingProgress > 0.2f)
                {
                    if (!Swinging)
                    {
                        Swinging = true;
                        Projectile.netUpdate = true;
                    }
                    if (ItemTime % 10 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                    }
                }
                savedRotation = SwingRotation;
                SwingRotation = MathHelper.Lerp(-maxAngle, maxAngle, MathF.Pow(swingProgress, 2f));
                savedRotation = SwingRotation - savedRotation;
            }
            else
            {
                Projectile.Center = Vector2.Lerp(Projectile.Center, player.Center, 0.5f); //to make it aim more accurately to the mouse
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * player.HeldItem.shootSpeed;
                }
                    
                thrown = true;
                Projectile.timeLeft = 95;
                Projectile.tileCollide = false;
                Projectile.ownerHitCheck = false;
                Projectile.netUpdate = true;
                Projectile.hide = false;
                Projectile.ResetLocalNPCHitImmunity();

                foreach (var npc in Main.ActiveNPCs)
                {
                    if (npc.Hostile() && !npc.dontTakeDamage && player.CanNPCBeHitByPlayerOrPlayerProjectile(npc) && Projectile.Colliding(Projectile.Hitbox, npc.Hitbox))
                    {
                        hasHit = true;
                        Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 1.7f;
                        Projectile.timeLeft += 22;
                        break;
                    }
                }

                SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                float delay = 40f;
                player.itemTime = (int)(delay / increment);
                player.itemAnimation = (int)(delay / increment);

                for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                {
                    Projectile.oldPos[i] = Vector2.Zero;
                }

                return false;
            }

            bool cancel = player.HeldItem == null || player.CannotUseItems();
            if (cancel)
            {
                Projectile.Kill();
                return false;
            }
            Vector2 playerRotatedPoint = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.velocity = player.DirectionTo(Main.MouseWorld);
            }

            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;
            Projectile.rotation += SwingRotation * Projectile.direction;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            float offset = 10f * VisualScale * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            player.ChangeDir(Projectile.direction);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);


            Projectile.timeLeft = 2;

            //player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] == 0f) //less damage when held
                modifiers.SourceDamage /= 2;

            modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (thrown && !hasHit)
            {
                hasHit = true;
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 1.7f;
                Projectile.timeLeft += 22;
            }
        }

        public override bool? CanDamage()
        {
            return true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Projectile.Distance(FargoSoulsUtil.ClosestPointInHitbox(targetHitbox, Projectile.Center)) <= Projectile.width / 2;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.numHits >= 20)
                return false;
            if (!target.noTileCollide && !Collision.CanHitLine(Projectile.Center, 0, 0, target.Center, 0, 0))
                return false;

            return base.CanHitNPC(target);
        }

        public override bool PreDraw(ref Color lightColor)
        {

            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = FargoTexture.Content.Projectiles.Weapons.ChallengerItems.TheLightningRodProj_glow.Asset.Value;
            Texture2D outline = FargoTexture.Content.Projectiles.Weapons.ChallengerItems.TheLightningRodProj_outline.Asset.Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects dir = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            if (thrown)
            {
                Color color26 = Color.SkyBlue;//lightColor;
                                              //color26 = Projectile.GetAlpha(color26);
                for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                {
                    Color color27 = Projectile.GetAlpha(color26) * 0.3f;
                    color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Vector2 value4 = Projectile.oldPos[i];
                    float num165 = Projectile.oldRot[i];
                    Main.EntitySpriteDraw(outline, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, dir, 0);
                }
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, dir, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle),
                Color.White, Projectile.rotation, origin2, Projectile.scale, dir, 0);

            return false;
        }
    }
}