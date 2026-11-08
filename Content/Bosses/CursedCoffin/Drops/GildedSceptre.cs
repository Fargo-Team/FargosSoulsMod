using System;
using System.Collections.Generic;
using System.Linq;
using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.BossBags;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin.Drops
{
    public class GildedSceptre : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.Drops.GildedSceptre.KEY;
        private int delay = 0;
        private bool lastLMouse = false;
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 6));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            Item.staff[Type] = true;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 8;
            Item.DamageType = DamageClass.Magic;
            Item.width = 56;
            Item.height = 56;
            Item.useTime = 7;
            Item.useAnimation = 7;
            Item.channel = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 1f;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = Bosses.CursedCoffin.CursedCoffin.ShotSFX;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<GildedSceptreProj>();
            Item.shootSpeed = 1f;
            Item.noMelee = true;
            Item.mana = 4;
        }
        public override void HoldItem(Player player)
        {
            if (lastLMouse && !Main.mouseLeft && delay == 0 && FargoSoulsUtil.ActuallyClickingInGameplay(player))
                delay = 50;
            if (delay > 0)
                delay--;
            if (delay == 1)
            {
                //dust
                double spread = 2 * Math.PI / 36;
                for (int i = 0; i < 36; i++)
                {
                    Vector2 velocity = new Vector2(2, 2).RotatedBy(spread * i);

                    int index2 = Dust.NewDust(player.Center, 0, 0, DustID.ShadowbeamStaff, velocity.X, velocity.Y, 100);
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].noLight = true;
                }
            }
            lastLMouse = Main.mouseLeft;

            FunnyCircle(player);
        }
        private void FunnyCircle(Player player)
        {
            const float Threshold = 0.195f; // Average error% to circle must be lower than this 
            IEnumerable<Projectile> shots = Main.projectile.Where(p => p.TypeAlive(Item.shoot) && p.owner == player.whoAmI && p.ai[2] != 1);
            if (!shots.Any())
                return;
            int shotCount = shots.Count();
            bool notAttacking = player.FargoSouls().WeaponUseTimer <= 0;

            if (shotCount < 4)
            {
                if (notAttacking)
                {
                    foreach (var shot in shots)
                    {
                        shot.Kill();
                    }
                }
                return;
            }
            Vector2 circleCenter = Vector2.Zero;
            foreach (var shot in shots)
            {
                circleCenter += shot.Center;
            }
            circleCenter /= shotCount;
            float circleRadius = 0;
            foreach (var shot in shots)
            {
                circleRadius += shot.Distance(circleCenter);
            }
            circleRadius /= shotCount;
            float error = 0;
            foreach (var shot in shots)
            {
                error += shot.Distance(circleCenter + circleCenter.DirectionTo(shot.Center) * circleRadius) / circleRadius;
            }
            error /= shotCount;
            if (error < Threshold)
            {
                if (notAttacking)
                {
                    foreach (var shot in shots)
                    {
                        shot.ai[2] = 1;
                        shot.ai[1] = 1;
                        shot.ai[0] = -1;
                        shot.velocity = shot.DirectionTo(circleCenter) * 18;
                        shot.netUpdate = true;
                        shot.damage = (int)(shot.damage * 1.7f);
                    }
                    SoundEngine.PlaySound(CursedCoffin.BigShotSFX, circleCenter);
                }
            }
            else if (notAttacking)
            {
                float bonus = 0.5f * (Threshold / error);
                bonus = MathHelper.Clamp(bonus, 0, 0.5f);
                foreach (var shot in shots)
                {
                    shot.ai[2] = 1;
                    shot.ai[0] = -1;
                    shot.velocity = shot.DirectionTo(circleCenter) * 18;
                    shot.netUpdate = true;
                    shot.damage = (int)(shot.damage * (1f + bonus));
                }
                SoundEngine.PlaySound(CursedCoffin.BigShotSFX with { Pitch = -0.4f }, circleCenter);
            }
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(0, 0f);
        }
        public override bool CanUseItem(Player player)
        {
            return delay <= 1 && !Main.projectile.Any(p => p.TypeAlive(Item.shoot) && p.owner == player.whoAmI && p.Distance(Main.MouseWorld) < 32) && !Collision.IsWorldPointSolid(Main.MouseWorld);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 pos = Main.MouseWorld;
            Projectile.NewProjectile(source, pos.X, pos.Y, 0f, 0f, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class GildedSceptreProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.Drops.GildedSceptreProj.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.light = 1;
            Projectile.timeLeft = 60 * 8;
            Projectile.Opacity = 1;
        }
        public ref float Triggered => ref Projectile.ai[2];

        private bool foundTarget = false;

        private Vector2 originPos = Vector2.Zero;
        public override void AI()
        {
            if (Projectile.localAI[0] < 6)
            {
                Projectile.localAI[0]++;
                Projectile.scale = MathHelper.Lerp(0, 1, Projectile.localAI[0] / 6);
            }
            if (Triggered == 0)
            {
                if (!Projectile.owner.IsWithinBounds(Main.maxPlayers) || !Main.player[Projectile.owner].Alive() || Main.player[Projectile.owner].HeldItem.type != ModContent.ItemType<GildedSceptre>())
                {
                    Projectile.Kill();
                    return;
                }
                if (originPos == Vector2.Zero)
                    originPos = Projectile.Center;
                //Vector2 desiredPos = originPos + (MathF.Tau * (Projectile.ai[1] % 20) / 20).ToRotationVector2() * 6;
                //Projectile.velocity = desiredPos - Projectile.Center;
            }
            if (Triggered != 0) // home onto closest 
            {
                Projectile.frame = 1;
                #region Targeting
                if (!foundTarget && Projectile.ai[0] == -1)
                {
                    // find target
                    Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 2000, true);
                    foundTarget = Projectile.ai[0] != -1;
                    Projectile.netUpdate = true;
                }
                Projectile.friendly = foundTarget;
                #endregion
                if (foundTarget && Projectile.ai[0] > 0)
                {

                    NPC npc = Main.npc[(int)Projectile.ai[0]];
                    if (npc.active && npc.CanBeChasedBy()) //target is still valid
                    {
                        Vector2 targetCenter = npc.Center;
                        float inertia = 15f;
                        float deadzone = 25f;
                        Vector2 vectorToIdlePosition = targetCenter - Projectile.Center;
                        float num = vectorToIdlePosition.Length();
                        if (num > deadzone)
                        {
                            vectorToIdlePosition.Normalize();
                            vectorToIdlePosition *= 16;
                            Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                        }
                        else if (Projectile.velocity == Vector2.Zero)
                        {
                            Projectile.velocity.X = -0.15f;
                            Projectile.velocity.Y = -0.05f;
                        }
                    }
                    else //we lost em boys
                    {
                        Projectile.ai[0] = -1;
                        foundTarget = false;
                        Projectile.netUpdate = true;
                    }
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int index1 = 0; index1 < 40; ++index1)
            {
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.ShadowbeamStaff, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-3, 3));
                Main.dust[index2].noGravity = true;
                Dust dust1 = Main.dust[index2];
                dust1.velocity *= 3f;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 60 * 4);
        }
        private static readonly Color GlowColor = new(224, 196, 252, 0);

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {

            if (Projectile.owner != Main.myPlayer && Triggered == 0)
                return false;

            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            float rot = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            int height = texture.Height / Main.projFrames[Type];
            int y = height * Projectile.frame;
            Rectangle rectangle = new(0, y, texture.Width, height);
            Vector2 origin = rectangle.Size() / 2f;
            if (Triggered == 0)
            {
                for (int j = 0; j < 12; j++)
                {
                    float spinOffset = Main.GameUpdateCount * 0.001f * j % 12;
                    float magnitude = 1f + j % 5 * 1f * MathF.Sin(Main.GameUpdateCount * MathHelper.TwoPi / (10 + (j - 6f) * 28f));
                    Vector2 afterimageOffset = (MathHelper.TwoPi * (j + spinOffset) / 12f).ToRotationVector2() * magnitude * Projectile.scale;
                    Color glowColor = GlowColor;

                    Main.spriteBatch.Draw(texture, drawPos + afterimageOffset, rectangle, glowColor, rot, origin, Projectile.scale, SpriteEffects.None, 0f);
                }
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, default, default, rot);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 0.5f;
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            if (completionRatio < 0.08f)
                return Color.Transparent;
            Color color = Color.Lerp(Color.Lerp(Color.MediumPurple, Color.DeepPink, 0.5f), GlowColor, 0.5f);
            if (Projectile.ai[1] != 0)
                color = Color.Lerp(color, Color.Red, 0.6f);
            return Color.Lerp(color, Projectile.GetAlpha(GlowColor with { A = 100 }) * 0.5f, completionRatio);

            //return Color.Lerp(GlowColor, Color.Transparent, completionRatio) * 0.7f;
        }
    }
}
