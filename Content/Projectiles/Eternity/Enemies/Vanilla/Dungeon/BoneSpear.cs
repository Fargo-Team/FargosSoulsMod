using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class BoneSpear : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Dungeon", Name);
        public static readonly Asset<Texture2D>[] Spear = new Asset<Texture2D>[3];
        public ref float OwnerIndex => ref Projectile.ai[0];
        public ref float AttackTimer => ref Projectile.ai[2];

        public override void Load()
        {
            for (int i = 0; i < Spear.Length; i++)
            {
                Spear[i] = FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Enemies/Vanilla/Dungeon", Name + "Variant" + i);
            }
        }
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
            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].active || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
                return false;
            }
            Asset<Texture2D> t = Main.npc[(int)OwnerIndex].type switch
            {   
                NPCID.AngryBones => TextureAssets.Projectile[Type],
                NPCID.AngryBonesBig => Spear[0],
                NPCID.AngryBonesBigMuscle => Spear[1],
                NPCID.AngryBonesBigHelmet => Spear[2],
                _ => TextureAssets.Projectile[Type]
            };
            Asset<Texture2D> head = FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Enemies/Vanilla/Dungeon", "BoneSpearHead");
            Rectangle rect = new(0, 54 * (Main.npc[(int)OwnerIndex].spriteDirection == -1 ? 0 : 1), 54, 54);
            Vector2 origin = rect.Size() - new Vector2(16, 16);
            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;

            SpriteEffects effects = SpriteEffects.None;
            Color glowColorBase = AngryBones.weaponGlowColor(Main.npc[(int)OwnerIndex].type);
            if (OwnerIndex > -1 && Main.npc[(int)OwnerIndex].spriteDirection == -1)
            {
                effects = SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
                origin = rect.Size() - new Vector2(38, 38);
            }
            float fade = 30;
            if (AttackTimer > 0 && AttackTimer < AngryBones.TelegraphTime + fade)
            {
                float progress = AttackTimer / AngryBones.TelegraphTime;
                if (progress > 1)
                    progress = 1 - (AttackTimer - AngryBones.TelegraphTime) / fade;
                progress *= progress;

                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2;
                    Color glowColor = glowColorBase with { A = 0 } * 0.7f * lightLevel * progress * 2f;


                    //Main.EntitySpriteDraw(head.Value, Projectile.Center + afterimageOffset - Main.screenPosition, null, glowColor, Projectile.rotation, origin, Projectile.scale, effects);
                }

            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, origin, Projectile.scale, effects);

            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override void OnKill(int timeLeft)
        {
            //SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
                d.velocity *= 0.5f;
            }
            base.OnKill(timeLeft);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 vec = Projectile.Center - new Vector2(29, 29).RotatedBy(Projectile.rotation) * Projectile.scale;
            if (OwnerIndex > -1 && Main.npc[(int)OwnerIndex].spriteDirection == -1)
            {
                vec = Projectile.Center + new Vector2(29, 29).RotatedBy(Projectile.rotation) * Projectile.scale;
            }

            Rectangle hitbox = new Rectangle((int)vec.X - 3, (int)vec.Y - 3, 6, 6);
            return targetHitbox.Intersects(hitbox);
        }
        public override bool CanHitPlayer(Player target)
        {
            return AttackTimer > AngryBones.TelegraphTime && AttackTimer < AngryBones.TelegraphTime + AngryBones.AttackTime + 15 ? base.CanHitPlayer(target) : false;
        }
        public override void AI()
        {
            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].active || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
                Projectile.Kill();
            }
            else
            {
                NPC owner = Main.npc[(int)OwnerIndex];

                if (owner.TryGetGlobalNPC(out AngryBones skele))
                    AttackTimer = skele.AttackTimer;

                Projectile.timeLeft = 200;

                if (owner.spriteDirection == 1)
                {
                    Projectile.Center = owner.Left + new Vector2(5, 0);
                }
                else
                {
                    Projectile.Center = owner.Right + new Vector2(-5, 0);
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
                float downAngle = owner.spriteDirection == 1 ? 155 : 115;
                float upAngle = owner.spriteDirection == 1 ? 125 : 145;
                //Main.NewText(owner.frame.Y);

                float lerpSpeed = 0.08f;
                if (AttackTimer > 0)
                {
                    lerpSpeed = 0.2f;

                    downAngle = upAngle = upAngle;
                }


                if (owner.frame.Y >= 5 * owner.frame.Height && owner.frame.Y <= 7 * owner.frame.Height || owner.frame.Y >= 12 * owner.frame.Height && owner.frame.Y <= 14 * owner.frame.Height)
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(downAngle), lerpSpeed);
                }
                else
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(upAngle), lerpSpeed);
                }

                if (AttackTimer > 0)
                {
                    float jut = 0;

                    if (AttackTimer < AngryBones.TelegraphTime)
                    {
                        float progress = AttackTimer / AngryBones.TelegraphTime;
                        progress = MathF.Sqrt(progress);
                        jut = MathHelper.SmoothStep(0, 0, progress);
                    }
                    else if (AttackTimer < AngryBones.TelegraphTime + AngryBones.AttackTime)
                    {
                        float progress = (AttackTimer - AngryBones.TelegraphTime) / AngryBones.AttackTime;
                        jut = MathF.Sin(MathF.PI * MathHelper.Clamp(MathHelper.SmoothStep(0, 1, progress), 0, 1)) * 34;
                    }
                    Projectile.Center += (Projectile.rotation + MathHelper.PiOver4).ToRotationVector2() * jut * -owner.spriteDirection;
                }

            }
            base.AI();
        }
    }
}
