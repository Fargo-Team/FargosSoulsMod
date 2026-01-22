using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Projectiles.Accessories.PureHeart;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class GelatinMinion : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_660";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.netImportant = true;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.extraUpdates = 0;
            Projectile.tileCollide = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public ref float Timer => ref Projectile.ai[0];
        bool Dashing = false;

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Dashing = reader.ReadBoolean();
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Dashing);
        }

        public override void AI()
        {
            if (Projectile.frameCounter++ > 8)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            Player player = Main.player[Projectile.owner];
            if (!player.Alive() || !player.HasBuff(ModContent.BuffType<GelatinMinionBuff>()))
            {
                Projectile.Kill();
            }
            else
                Projectile.timeLeft = 2;

            Vector2 cursorPos = Main.MouseWorld;
            float rotToCursor = Projectile.Center.AngleTo(cursorPos);
            float cursorDist = Projectile.Distance(cursorPos);

            if (!Dashing)
            {
                float deadzone = 15f;
                if (cursorDist > deadzone)
                {
                    float speed = (cursorDist * cursorDist - cursorDist) / 100000f;
                    Projectile.velocity += speed * Vector2.UnitX.RotatedBy(rotToCursor);
                    Projectile.velocity = Projectile.velocity.ClampLength(0, 10);
                }
            }
            else
            {
                Projectile.velocity *= 0.98f;
            }

            Projectile.spriteDirection = (int)Projectile.HorizontalDirectionTo(Projectile.Center - Projectile.velocity);

            if (Timer++ == 30 && Dashing)
                Dashing = false;

            int target = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 1000, true);
            if (target >= 0 && Timer > 90)
            {

                NPC npc = Main.npc[target];
                if (!npc.Alive())
                    return;

                Timer = 0;

                FargoSoulsUtil.DustRing(Projectile.Center, 10, DustID.Grubby, 2f, scale: 1.5f);
                if (npc.Distance(cursorPos) > 200)
                {
                    SoundEngine.PlaySound(SoundID.Item17, Projectile.Center);
                    if (Main.myPlayer == Projectile.owner)
                        Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center, 30f * Vector2.UnitX.RotatedBy(Projectile.Center.AngleTo(npc.Center)), ModContent.ProjectileType<GelicWingSpike>(), Projectile.damage, 0f, Projectile.owner);
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                    Projectile.velocity = 20 * Vector2.UnitX.RotatedBy(Projectile.Center.AngleTo(npc.Center));
                    Dashing = true;
                }
                Projectile.netUpdate = true;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool MinionContactDamage() => Dashing;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;


            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (Dashing)
            {
                for (int k = Projectile.oldPos.Length - 1; k >= 0; k--)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + Projectile.Size / 2 + new Vector2(0f, Projectile.gfxOffY);
                    Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / ((float)Projectile.oldPos.Length * 2));
                    Main.EntitySpriteDraw(texture2D13, drawPos, rectangle, color, Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
                }
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
