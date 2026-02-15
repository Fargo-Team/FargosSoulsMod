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
            //if (!((int)Projectile.ai[0]).IsWithinBounds(Main.maxNPCs) || Main.npc[(int)Projectile.ai[0]] == null || !Main.npc[(int)Projectile.ai[0]].active || !Skeletons.MeleeSkeletons.Contains(Main.npc[(int)Projectile.ai[0]].type))
            //{

            //    Projectile.ai[0] = -1;
            //    return false;
            //}
            //Asset<Texture2D> t = TextureAssets.Projectile[Type];
            //Vector2 origin = (Projectile.spriteDirection == -1 ? t.Size() : Vector2.UnitY * t.Height()) - Vector2.UnitY * 8;
            //lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            //float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;

            //SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            //Color glowColorBase = AngryBones.weaponGlowColor((int)Projectile.localAI[0]);
            //Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, origin, 1, effects);

            //float fade = 30;
            //if (AttackTimer > 0 && AttackTimer < Skeletons.TelegraphTime + fade)
            //{
            //    float progress = AttackTimer / Skeletons.TelegraphTime;
            //    if (progress > 1)
            //        progress = 1 - (AttackTimer - Skeletons.TelegraphTime) / fade;
            //    progress *= progress;
            //    Main.spriteBatch.UseBlendState(BlendState.Additive);
            //    ArmorShaderData shader3 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
            //    shader3.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            //    Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor * progress * 2.5f, Projectile.rotation, origin, 1, effects);

            //    Main.spriteBatch.ResetToDefault();
            //}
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
            float rotangle = Projectile.rotation /*- MathHelper.PiOver4*/;
            //if (Projectile.spriteDirection < 0)
            //    rotangle -= MathHelper.PiOver2;

            float num6 = 0f;
            
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + rotangle.ToRotationVector2() * 60, 22f * Projectile.scale, ref num6))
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
                Skeletons skele = owner.GetGlobalNPC<Skeletons>();
                Vector2 armrot = skele.ArmRotation.ToRotationVector2();
                armrot.Y *= owner.spriteDirection;
                int frameNumber = owner.frame.Height > 0 ? owner.frame.Y / owner.frame.Height : 0;
                int offx = -9;
                if (owner.type == NPCID.SkeletonAstonaut) offx = -6;
                Vector2 armpos = owner.Center + new Vector2(offx * owner.spriteDirection * owner.scale, -4 * owner.scale + (frameNumber % 5 == 0 ? 2 : 0));
                Rectangle armSource = new Rectangle(0, 0, 16, 8);
                Vector2 handPos = armpos + armrot.RotatedBy(owner.spriteDirection == -1 ? MathF.PI : 0) * armSource.Width * 0.6f * owner.scale;

                Projectile.Center = handPos;
                Projectile.rotation = owner.rotation + armrot.ToRotation() + MathHelper.ToRadians(owner.spriteDirection == 1 ? 225 : 225+90) + Math.Abs(skele.SwordRotation) * owner.spriteDirection;
                AttackTimer = skele.AttackTimer;
                Projectile.timeLeft = 2;
            }
            base.AI();
        }
    }
}
