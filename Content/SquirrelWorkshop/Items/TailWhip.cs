using System;
using System.Collections.Generic;
using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Items
{
    public class TailWhip : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.TailWhip.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<TailWhipProj>(), 12, 0.3f, 3, 20);
            Item.UseSound = SoundID.Item152 with { Pitch = 0.2f };
            Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 50));
        }

        public override bool MeleePrefix() => true;
    }

    public class TailWhipProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.TailWhipProj.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.aiStyle = -1;

            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.WhipSettings.RangeMultiplier = 1.25f; //annoyingly, fast whips are decreased in length but this only updates on relog??
            Projectile.WhipSettings.Segments = 10;
            Projectile.rotation += Projectile.ai[0];
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.ai[0] += 1f;
            Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);
            Projectile.Center = Main.GetPlayerArmPosition(Projectile) + Projectile.velocity * (Projectile.ai[0] - 1f);
            Projectile.spriteDirection = ((!(Vector2.Dot(Projectile.velocity, Vector2.UnitX) < 0f)) ? 1 : (-1));
            if (Projectile.ai[0] >= timeToFlyOut)
            {
                Projectile.Kill();
                return;
            }

            player.heldProj = Projectile.whoAmI;
            player.MatchItemTimeToItemAnimation();

            Projectile.WhipPointsForCollision.Clear();
            Projectile.FillWhipControlPoints(Projectile, Projectile.WhipPointsForCollision);
            Vector2 vector = Projectile.WhipPointsForCollision[^1];

            Rectangle r6 = Utils.CenteredRectangle(vector, new Vector2(30f, 30f));
            Vector2 vector5 = Projectile.WhipPointsForCollision[^2].DirectionTo(vector).SafeNormalize(Vector2.Zero);
            float t3 = Projectile.ai[0] / timeToFlyOut;
            float num8 = Utils.GetLerpValue(0.1f, 0.7f, t3, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, t3, clamped: true);
            if ((num8 > 0.85f && Projectile.timeLeft % 2 == 0) || (num8 > 0.3f && Main.rand.NextBool(12)))
            {
                Dust d = Dust.NewDustDirect(r6.TopLeft(), r6.Width, r6.Height, DustID.Smoke, Alpha: 150);
                d.velocity *= Main.rand.NextFloat() * 0.8f;
                d.noGravity = true;
                d.fadeIn = Main.rand.NextFloat() * 0.9f;
                d.velocity += vector5 * 2f;

                if (Main.rand.NextBool(5))
                {
                    d = Dust.NewDustDirect(r6.TopLeft(), r6.Width, r6.Height, DustID.FoodPiece, newColor: Color.RosyBrown, Scale: 1.2f);
                    d.velocity += vector5 * 2;
                }
            }

            if (Projectile.ai[0] == (int)(timeToFlyOut / 2f)) //originally timeToFlyOut / 2f
            {
                SoundEngine.PlaySound(SoundID.Item156 with { Pitch = 0.5f}, Projectile.Center);
            }
        }

        public override void Load() => On_Projectile.FillWhipControlPoints += CustomFillWhipControlPoints;
        public override void Unload() => On_Projectile.FillWhipControlPoints -= CustomFillWhipControlPoints;

        //FillWhipControlPoints is called at basically every part of whip position interactions
        //by detouring it we can make basically any movements we want. this is mostly decompiled whip code with some clarity and function edits.
        private void CustomFillWhipControlPoints(On_Projectile.orig_FillWhipControlPoints orig, Projectile proj, List<Vector2> controlPoints)
        {
            if (proj.type != ModContent.ProjectileType<TailWhipProj>())
            {
                orig(proj, controlPoints);
                return;
            }


            Projectile.GetWhipSettings(proj, out var timeToFlyOut, out var segments, out var rangeMultiplier);
            float progress = proj.ai[0] / timeToFlyOut;

            progress = Utils.Remap(progress, 0f, 1f, 0.3f, 0.9f); //removes jumble of unconnected sprites before unfurling

            float centerPoint = 0.5f; //at what progress point the whip is straight out (1 = earlier 0 = later). originally 0.5f
            float maxAngleMult = 10f; //how wide the angle should cover. originally 10f
            float retractCurveMult = 0.5f; //how much it can curve while retracting. originally 1f

            float num3 = 1f + centerPoint;
            float curvedPoint = MathHelper.Pi * maxAngleMult * (1f - progress * num3) * (float)(-proj.spriteDirection) / (float)segments;
            float extensionValue = progress * num3;
            float retractingValue = 0f;
            if (extensionValue > 1f)
            {
                retractingValue = (extensionValue - 1f) / centerPoint;
                extensionValue = MathHelper.Lerp(1f, 0f, retractingValue);
            }
            float itemTime = (float)(ContentSamples.ItemsByType[Main.player[proj.owner].HeldItem.type].useAnimation * 2) * progress * Main.player[proj.owner].whipRangeMultiplier;
            float dist = proj.velocity.Length() * itemTime * extensionValue * rangeMultiplier / (float)segments;
            Vector2 playerArmPosition = Main.GetPlayerArmPosition(proj);
            Vector2 vector = playerArmPosition;
            Vector2 vector2 = vector;
            Vector2 vector3 = vector;
            float num10 = -MathHelper.PiOver2;
            float num11 = MathHelper.PiOver2 + MathHelper.PiOver2 * (float)proj.spriteDirection;
            float num12 = MathHelper.PiOver2;
            controlPoints.Add(playerArmPosition);
            for (int i = 0; i < segments; i++)
            {
                float distmult = 2f; //originally 2f
                float curveMult = 1f; //originally 1f

                float num13 = (float)i / (float)segments;
                float num14 = curvedPoint * num13 * curveMult;
                Vector2 vector4 = vector + num10.ToRotationVector2() * dist;
                Vector2 vector5 = vector3 + num12.ToRotationVector2() * (dist * distmult);
                Vector2 vector6 = vector2 + num11.ToRotationVector2() * (dist * distmult);
                float num15 = 1f - extensionValue;
                float num16 = 1f - (retractingValue != 0 ? 0 : num15 * num15);
                Vector2 value = Vector2.Lerp(vector5, vector4, num16 * 0.9f + 0.1f);
                Vector2 vector7 = Vector2.Lerp(vector6, value, num16 * 0.7f + 0.3f);
                Vector2 spinningpoint = playerArmPosition + (vector7 - playerArmPosition) * new Vector2(1f, num3);
                float num17 = retractingValue;
                num17 *= num17;
                Vector2 item = spinningpoint.RotatedBy(proj.rotation + (MathHelper.Pi * 1.5f * retractCurveMult * num17 * (float)proj.spriteDirection), playerArmPosition);
                controlPoints.Add(item);
                num10 += num14;
                num12 += num14;
                num11 += num14;
                vector = vector4;
                vector3 = vector5;
                vector2 = vector6;
            }
        }

        private void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 2; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.Lerp(Color.RosyBrown, Color.Black, 0.25f));
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);
                scale.X *= 2f;

                if (i > 1)
                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = [];
            Projectile.FillWhipControlPoints(Projectile, list);
            Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);

            DrawLine(list); //only here just in case it gets really long due to buffs

            //electric eel drawing code
            int num = 5;
            SpriteEffects val = 0;
            if (Projectile.spriteDirection == 1)
                val ^= (SpriteEffects)1;
            Texture2D value = TextureAssets.Projectile[Type].Value;
            Rectangle val2 = value.Frame(1, num);
            int height = val2.Height;
            val2.Height -= 2;
            Vector2 val3 = val2.Size() / 2f;
            Vector2 val4 = list[0];
            float whipAnimationPercent = Projectile.ai[0] / timeToFlyOut;
            int num2 = list.Count - 1;
            for (int i = 0; i < num2; i++)
            {
                bool flag = true;
                Vector2 val5 = val3;
                Vector2 spinningpoint = Vector2.Zero;
                switch (i)
                {
                    case 0:
                        flag = false;
                        break;
                    case 1:
                        val2.Y = 0;
                        spinningpoint = new Vector2(-6f * Utils.MultiLerp(whipAnimationPercent, 0f, 1f, 0f), 0f);
                        break;
                    default:
                        {
                            if (i == num2 - 1)
                            {
                                val2.Y = height * (num - 1);
                                break;
                            }
                            int num3 = ((i < 25) ? 1 : ((i < 35) ? 2 : 3));
                            val2.Y = height * num3;
                            break;
                        }
                }
                Vector2 val6 = list[i];
                Vector2 val7 = list[i + 1] - val6;
                if (flag)
                {
                    float num4 = val7.ToRotation();
                    float num5 = num4 - (float)Math.PI / 2f;
                    Vector2 val8 = new Vector2(Utils.Remap(i, 2f, num2 - 5, 0.5f, 1f), 1.01f) * Projectile.scale;
                    Color color = Lighting.GetColor(val6.ToTileCoordinates());
                    Main.spriteBatch.Draw(value, val4 - Main.screenPosition + spinningpoint.RotatedBy(num4), (Rectangle?)val2, color, num5, val5, val8, val, 0f);
                }
                val4 += val7;
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Whip damage falloff
            Projectile.damage = (int)(Projectile.damage * 0.4);

            // IsAWhip does not cover the targeting reticle
            if (target.active)
                Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;

            //Tag debuff (for now)
            target.AddBuff(ModContent.BuffType<TailWhipDebuff>(), 900);
        }
    }


    public class TailWhipDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.SugarGlider;
        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (npc.TryGetGlobalNPC<TailWhipTag>(out var tag))
            {
                tag.TailWhipTagged = true;
                if (tag.CurrentTag <= 0)
                    npc.buffTime[buffIndex] = 1;
            }
        }

        public override bool ReApply(NPC npc, int time, int buffIndex)
        {
            if (npc.TryGetGlobalNPC<TailWhipTag>(out var tag))
            {
                if (tag.CurrentTag < 8)
                    tag.CurrentTag += 1;
                tag.TagTimer = 90;
            }
            return base.ReApply(npc, time, buffIndex);
        }
    }

    public class TailWhipTag : GlobalNPC
    {
        public bool TailWhipTagged;
        public int CurrentTag;
        public int TagTimer;
        public override bool InstancePerEntity => true;
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (TailWhipTagged && projectile.IsMinionOrSentryRelated)
                modifiers.FlatBonusDamage += CurrentTag;
        }

        public override void ResetEffects(NPC npc)
        {
            if (TailWhipTagged)
            {
                if (TagTimer > 0)
                    TagTimer -= CurrentTag;
                else if (CurrentTag > 0)
                {
                    CurrentTag -= 1;
                    TagTimer = 90;
                }
            }
            else
            {
                TagTimer = 0;
                CurrentTag = 0;
            }
            TailWhipTagged = false;
        }
    }
}
