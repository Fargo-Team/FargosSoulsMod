using System;
using System.Linq;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class DicerYoyo : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            // Vanilla values range from 3f(Wood) to 16f(Chik), and defaults to -1f. Leaving as -1 will make the time infinite.
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            // Vanilla values range from 130f(Wood) to 400f(Terrarian), and defaults to 200f
            ProjectileID.Sets.YoyosMaximumRange[Type] = 400f;
            // Vanilla values range from 9f(Wood) to 17.5f(Terrarian), and defaults to 10f
            ProjectileID.Sets.YoyosTopSpeed[Type] = 16f;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public ref float LevelToDecrement => ref Projectile.ai[2];
        public float Buildup;
        public const int BreakingOffTime = 180;
        public int Level = 0;
        public float HitCooldown;
        public float PostHitDir;
        public ref float PostGrow => ref Projectile.localAI[2];
        public bool secondaryYoyo; //from yoyo bag/glove
        public override bool PreAI()
        {
            if (PostGrow > 0.4f)
            {
                Projectile.aiStyle = -1; //briefly disables ai
                Projectile.velocity = Projectile.velocity.RotatedBy(PostHitDir);
            }
            return base.PreAI();
        }

        public override void AI()
        {
            if (!secondaryYoyo)
            {
                Projectile p = Main.projectile.FirstOrDefault(p => p.active && p.type == Type && p.owner == Projectile.owner, null);
                if (p != null && Projectile.whoAmI != p.whoAmI) //earlier index means it cant be from yoyo bag
                {
                    secondaryYoyo = true;
                }
            }
            else Buildup = 0;

            //buildup can decrease beyond 0 but this is only used to detect when to decrement a level
            if (HitCooldown <= 0)
                Buildup--;

            if (!secondaryYoyo)
            {
                if (Buildup <= -180 && Level > 0)
                {
                    Buildup = 0;
                    LevelToDecrement = -Level * 2; //tells orbitals to break

                    if (Level == 1) //mirror this for the secondary yoyo, this is a shitty way to do this but whatever
                    {
                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.owner == Projectile.owner))
                        {
                            if (p.whoAmI != Projectile.whoAmI)
                            {
                                p.ai[2] = -Level * 2;
                                break;
                            }
                        }
                    }

                    Level -= 1;
                    Projectile.netUpdate = true;
                }
                else LevelToDecrement = -1;
            }

            if (PostGrow > 0)
                PostGrow -= 0.025f;

            if (HitCooldown > 0)
                HitCooldown--;

            if (Projectile.aiStyle != ProjAIStyleID.Yoyo && !secondaryYoyo)
            {
                Player owner = Main.player[Projectile.owner];
                owner.heldProj = Projectile.whoAmI;
                owner.SetDummyItemTime(2);
                if (Projectile.Center.X > owner.Center.X)
                {
                    owner.ChangeDir(1);
                    Projectile.direction = 1;
                }
                else
                {
                    owner.ChangeDir(-1);
                    Projectile.direction = -1;
                }
                Projectile.aiStyle = ProjAIStyleID.Yoyo; //retains hit behaviors but not yoyo movement
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (HitCooldown <= 0 && !secondaryYoyo)
            {
                HitCooldown = Projectile.idStaticNPCHitCooldown;
                if (Buildup < 0)
                    Buildup = 0;
                if (Level < 3)
                    Buildup += 12;

                SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.5f}, Projectile.Center);

                if (Buildup >= 60 && Level < 3) //level up
                {
                    Buildup = 0;

                    Level += 1;
                    PostGrow = 0.5f;
                    PostHitDir = MathHelper.TwoPi * (Main.rand.NextBool() ? -1 : 1) / 10;
                    SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
                    Projectile.velocity *= 2;

                    for (int i = 0; i < 6 * Level; i++)
                    {
                        FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<DicerPetal>(), Projectile.damage / 4, Projectile.knockBack / 4, Projectile.owner, i, Level * 2, Projectile.whoAmI);
                    }

                    if (Level == 1) //grow one set of orbitals for the secondary yoyo
                    {
                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.owner == Projectile.owner))
                        {
                            if (p.whoAmI != Projectile.whoAmI)
                            {
                                for (int i = 0; i < 6; i++)
                                {
                                    FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<DicerPetal>(), p.damage / 4, p.knockBack / 4, p.owner, i, Level * 2, p.whoAmI);
                                }
                                break;
                            }
                        }
                    }
                }

                Projectile.netUpdate = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), t.Bounds, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size() / 2f, Projectile.scale + PostGrow, spriteEffects, 0);
            return false;
        }

        #region improving the string drawing since the vanilla one isnt built for larger scale yoyos
        public override void Load() => On_Main.DrawProj_DrawYoyoString += DrawStringBetter;
        public override void Unload() => On_Main.DrawProj_DrawYoyoString -= DrawStringBetter;
        private void DrawStringBetter(On_Main.orig_DrawProj_DrawYoyoString orig, Main self, Projectile proj, Vector2 mountedCenter)
        {
            if (proj.type != ModContent.ProjectileType<DicerYoyo>() && proj.type != ModContent.ProjectileType<BlenderYoyoProj>())
            {
                orig(self, proj, mountedCenter);
                return;
            }

            Vector2 vector = mountedCenter;
            vector.Y += Main.player[proj.owner].gfxOffY;
            float num = proj.Center.X - vector.X;
            float num2 = proj.Center.Y - vector.Y;
            Math.Sqrt(num * num + num2 * num2);
            float num3 = (float)Math.Atan2(num2, num) - 1.57f;
            if (!proj.counterweight)
            {
                int num4 = -1;
                if (proj.Center.X < Main.player[proj.owner].position.X + (float)(Main.player[proj.owner].width / 2))
                    num4 = 1;

                num4 *= -1;
                Main.player[proj.owner].itemRotation = (float)Math.Atan2(num2 * (float)num4, num * (float)num4);
            }

            bool flag = true;
            bool flag2 = true;
            if (num == 0f && num2 == 0f)
            {
                flag = false;
            }
            else
            {
                float num5 = (float)Math.Sqrt(num * num + num2 * num2);
                num5 = 12f / num5;
                num *= num5;
                num2 *= num5;
                vector.X -= num * 0.1f;
                vector.Y -= num2 * 0.1f;
                num = proj.Center.X - vector.X;
                num2 = proj.Center.Y - vector.Y;
            }

            while (flag)
            {
                float num6 = 12f;
                float num7 = (float)Math.Sqrt(num * num + num2 * num2);
                float num8 = num7;
                if (float.IsNaN(num7) || float.IsNaN(num8))
                {
                    flag = false;
                    continue;
                }

                if (num7 < 20f)
                {
                    num6 = num7 - 8f;
                    flag = false;
                }

                num7 = 12f / num7;
                num *= num7;
                num2 *= num7;
                if (flag2)
                {
                    flag2 = false;
                }
                else
                {
                    vector.X += num;
                    vector.Y += num2;
                }

                num = proj.Center.X - vector.X;
                num2 = proj.Center.Y - (proj.height * 0.25f) - vector.Y;
                if (num8 > 12f)
                {
                    float num9 = 0.3f;
                    float num10 = Math.Abs(proj.velocity.X) + Math.Abs(proj.velocity.Y);
                    if (num10 > 16f)
                        num10 = 16f;

                    num10 = 1f - num10 / 16f;
                    num9 *= num10;
                    num10 = num8 / 80f;
                    if (num10 > 1f)
                        num10 = 1f;

                    num9 *= num10;
                    if (num9 < 0f)
                        num9 = 0f;

                    num9 *= num10;
                    num9 *= 0.5f;
                    if (num2 > 0f)
                    {
                        num2 *= 1f + num9;
                        num *= 1f - num9;
                    }
                    else
                    {
                        num10 = Math.Abs(proj.velocity.X) / 3f;
                        if (num10 > 1f)
                            num10 = 1f;

                        num10 -= 0.5f;
                        num9 *= num10;
                        if (num9 > 0f)
                            num9 *= 2f;

                        num2 *= 1f + num9;
                        num *= 1f - num9;
                    }
                }

                num3 = (float)Math.Atan2(num2, num) - 1.57f;
                Color c = Color.Lerp(WorldGen.paintColor(5), Color.HotPink, (Main.mouseTextColor - 190f) / 65f); //why the fuck is the string color method private
                c.A = (byte)((float)(int)c.A * 0.4f);
                float num11 = 0.5f;
                c = Lighting.GetColor((int)vector.X / 16, (int)(vector.Y / 16f), c);
                Main.EntitySpriteDraw(color: new Color((byte)((float)(int)c.R * num11), (byte)((float)(int)c.G * num11), (byte)((float)(int)c.B * num11), (byte)((float)(int)c.A * num11)), texture: TextureAssets.FishingLine.Value, position: new Vector2(vector.X - Main.screenPosition.X + (float)TextureAssets.FishingLine.Width() * 0.5f, vector.Y - Main.screenPosition.Y + (float)TextureAssets.FishingLine.Height() * 0.5f) - new Vector2(6f, 0f), sourceRectangle: new Microsoft.Xna.Framework.Rectangle(0, 0, TextureAssets.FishingLine.Width(), (int)num6), rotation: num3, origin: new Vector2((float)TextureAssets.FishingLine.Width() * 0.5f, 0f), scale: 1f, effects: SpriteEffects.None);
            }
        }
        #endregion
    }
}
