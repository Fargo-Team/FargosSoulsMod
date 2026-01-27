using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.BloodMoon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class BoneSword : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureItem(ItemID.BoneSword);
        public ref float AttackTimer => ref Projectile.ai[2];
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.aiStyle = -1;
            Projectile.hide = true;
            Projectile.penetrate = -1;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!((int)Projectile.ai[0]).IsWithinBounds(Main.maxNPCs) || Main.npc[(int)Projectile.ai[0]] == null || !Main.npc[(int)Projectile.ai[0]].active || !Skeletons.MeleeSkeletons.Contains(Main.npc[(int)Projectile.ai[0]].type))
            {

                Projectile.ai[0] = -1;
                return false;
            }
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Vector2 origin = (Projectile.spriteDirection == -1 ? t.Size() : Vector2.UnitY * t.Height()) - Vector2.UnitY * 8;
            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;

            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Color glowColorBase = AngryBones.weaponGlowColor((int)Projectile.localAI[0]);
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, origin, 1, effects);

            float fade = 30;
            if (AttackTimer > 0 && AttackTimer < Skeletons.TelegraphTime + fade)
            {
                float progress = AttackTimer / Skeletons.TelegraphTime;
                if (progress > 1)
                    progress = 1 - (AttackTimer - Skeletons.TelegraphTime) / fade;
                progress *= progress;
                Main.spriteBatch.UseBlendState(BlendState.Additive);
                ArmorShaderData shader3 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
                shader3.Apply(Projectile, new Terraria.DataStructures.DrawData?());

                Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor * progress * 2.5f, Projectile.rotation, origin, 1, effects);

                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
                d.velocity *= 0.5f;
            }
            base.OnKill(timeLeft);
        }
        public override bool CanHitPlayer(Player target)
        {
            return AttackTimer > Skeletons.TelegraphTime && AttackTimer < Skeletons.TelegraphTime + Skeletons.AttackTime ? base.CanHitPlayer(target) : false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float rotangle = Projectile.rotation - MathHelper.PiOver4;
            if (Projectile.spriteDirection < 0)
                rotangle -= MathHelper.PiOver2;

            float num6 = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + rotangle.ToRotationVector2() * 80, 22f * Projectile.scale, ref num6))
            {
                return true;
            }
            return false;
        }
        public override void AI()
        {

            if (!((int)Projectile.ai[0]).IsWithinBounds(Main.maxNPCs) || Main.npc[(int)Projectile.ai[0]] == null || !Main.npc[(int)Projectile.ai[0]].active || !Skeletons.MeleeSkeletons.Contains(Main.npc[(int)Projectile.ai[0]].type))
            {
                Projectile.Kill();
                return;
            }
            else
            {
                NPC owner = Main.npc[(int)Projectile.ai[0]];
                Projectile.spriteDirection = owner.spriteDirection;
                Projectile.localAI[0] = owner.type;
                Projectile.timeLeft = 200;

                if (owner.TryGetGlobalNPC(out Skeletons skele))
                    AttackTimer = skele.AttackTimer;

                if (owner.spriteDirection == 1)
                {
                    Projectile.Center = owner.Left + new Vector2(16, 3);
                }
                else
                {
                    Projectile.Center = owner.Right + new Vector2(-16, 3);
                }
                Projectile.velocity = Vector2.Zero;

                //if (owner.spriteDirection == 1)
                //{
                //  Projectile.rotation = MathHelper.ToRadians(135);
                //}
                //else
                //{
                //    Projectile.rotation = MathHelper.ToRadians(315);
                //}
                float downAngle = owner.spriteDirection == 1 ? -20 : -20;
                float upAngle = owner.spriteDirection == 1 ?  10: 10;

                float lerpSpeed = 0.08f;
                if (AttackTimer > 0)
                {
                    lerpSpeed = 0.2f;
                    float angle = upAngle;
                    float startAngle = -80;
                    float endAngle = 140;
                    if (AttackTimer < Skeletons.TelegraphTime)
                    {
                        float progress = AttackTimer / Skeletons.TelegraphTime;
                        progress = MathF.Sqrt(progress);
                        angle = MathHelper.SmoothStep(angle, startAngle, progress);
                    }
                    else if (AttackTimer < Skeletons.TelegraphTime + Skeletons.AttackTime)
                    {
                        float progress = (AttackTimer - Skeletons.TelegraphTime) / Skeletons.AttackTime;
                        angle = MathHelper.SmoothStep(startAngle, endAngle, progress);
                    }

                        downAngle = upAngle = angle;
                }

                //Main.NewText(owner.frame.Y);
                if (owner.spriteDirection < 0)
                {
                    downAngle *= -1;
                    upAngle *= -1;
                }
                    
                if (owner.frame.Y >= 5 * owner.frame.Height && owner.frame.Y <= 7 * owner.frame.Height || owner.frame.Y >= 12 * owner.frame.Height && owner.frame.Y <= 14 * owner.frame.Height)
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(downAngle), lerpSpeed);
                }
                else
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(upAngle), lerpSpeed);
                }
            }
            base.AI();
        }
    }
}
