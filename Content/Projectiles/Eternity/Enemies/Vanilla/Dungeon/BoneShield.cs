using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using rail;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class BoneShield : ModProjectile
    {
        public ref float OwnerIndex => ref Projectile.ai[0];
        public ref float ShieldHealth => ref Projectile.ai[1];
        public ref float ShieldMaxHealth => ref Projectile.localAI[1];
        public ref float AttackTimer => ref Projectile.ai[2];
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Dungeon", Name);
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 36;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.hide = false;
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            SpriteEffects effects = SpriteEffects.None;

            Color glowColorBase = AngryBones.weaponGlowColor((int)Projectile.localAI[0]);
            if (OwnerIndex > -1 && Main.npc[(int)OwnerIndex].spriteDirection == -1)
            {
                effects = SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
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


                    Main.EntitySpriteDraw(t.Value, Projectile.Center + afterimageOffset - Main.screenPosition, null, glowColor, Projectile.rotation, t.Size() / 2, Projectile.scale, effects);
                }
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, t.Size() / 2, 1, effects);
            if (OwnerIndex >= 0)
            {
                Main.instance.DrawHealthBar(Projectile.Bottom.X, Projectile.Bottom.Y, (int)ShieldHealth, (int)ShieldMaxHealth, 0.8f, 0.5f);
            }
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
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
        public override void OnSpawn(IEntitySource source)
        {
            if (OwnerIndex > -1)
            {
                NPC owner = Main.npc[(int)OwnerIndex];
                if (owner != null && owner.active && AngryBones.AllBones.Contains(owner.type))
                {
                    ShieldHealth = owner.lifeMax * 0.8f;
                    ShieldMaxHealth = ShieldHealth;
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
                d.velocity *= 0.5f;
            }
            if (FargoSoulsUtil.HostCheck)
            {
                if (AngryBones.HellBone.Contains((int)Projectile.localAI[0]))
                {
                    Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ProjectileID.InfernoHostileBlast, Projectile.damage, 10);
                    proj.timeLeft = 30;
                    NetMessage.SendData(MessageID.SyncProjectile, number: proj.whoAmI);
                }
                if (AngryBones.RustBone.Contains((int)Projectile.localAI[0]))
                {
                    Projectile.NewProjectileDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BloodDroplet>(), Projectile.damage, 10);
                }
            }
        }
        public override bool CanHitPlayer(Player target)
        {
            return AttackTimer > AngryBones.TelegraphTime && AttackTimer < AngryBones.TelegraphTime + AngryBones.AttackTime ? base.CanHitPlayer(target) : false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!AngryBones.BlueBone.Contains((int)Projectile.localAI[0]))
            {
                if (Collision.SolidCollision(Projectile.TopLeft, Projectile.width, -6))
                {
                    Projectile.velocity.Y = 5;

                    Projectile.velocity.X = oldVelocity.X;
                    return false;
                }
                if (Projectile.oldVelocity.Y <= 0)
                {
                    return false;
                }
            }
            else
            {
                if (oldVelocity.Y != Projectile.velocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
                if (oldVelocity.X != Projectile.velocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }
        public override void AI()
        {

            if ((int)OwnerIndex >= 0 && (Main.npc[(int)OwnerIndex] == null || !Main.npc[(int)OwnerIndex].Alive() || !AngryBones.AllBones.Contains(Main.npc[(int)OwnerIndex].type)))
            {
                OwnerIndex = -1;
            }
            if (OwnerIndex == -1)
            {
                Projectile.height = (int)(12 * Projectile.scale);
                Projectile.tileCollide = true;
                Projectile.velocity = new Vector2(0, -8).RotatedByRandom(MathHelper.ToRadians(10));
                OwnerIndex = -2;
            }
            else if (OwnerIndex == -2)
            {

                Projectile.velocity += new Vector2(0, 0.2f);
                Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length() * 2);
            }
            else
            {
                NPC owner = Main.npc[(int)OwnerIndex];
                Projectile.localAI[0] = owner.type;
                owner.knockBackResist = 0;
                if (owner.TryGetGlobalNPC(out AngryBones skele))
                    AttackTimer = skele.AttackTimer;

                Projectile.tileCollide = false;
                Projectile.timeLeft = 200;
                if (owner.spriteDirection == 1)
                {
                    Projectile.Center = owner.Left + new Vector2(20, 0);
                }
                else
                {
                    Projectile.Center = owner.Right + new Vector2(-20, 0);
                }
                //Projectile.Center += new Vector2(15 * owner.spriteDirection, 0);
                Projectile.velocity = Vector2.Zero;
                float downAngle = owner.spriteDirection == 1 ? 20 : -20;
                float upAngle = owner.spriteDirection == 1 ? -15 : 15;
                if (owner.frame.Y >= 5 * owner.frame.Height && owner.frame.Y <= 7 * owner.frame.Height || owner.frame.Y >= 12 * owner.frame.Height && owner.frame.Y <= 14 * owner.frame.Height)
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(downAngle), 0.08f);
                }
                else
                {
                    Projectile.rotation = Projectile.rotation.AngleLerp(MathHelper.ToRadians(upAngle), 0.08f);
                }
                if (Projectile.ai[1] <= 0)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath43, Projectile.Center);
                    owner.knockBackResist = 0.3f;
                    owner.GetGlobalNPC<AngryBones>().HeldProjectile = -1;
                    Projectile.Kill();

                }
            }
        }
    }
}
