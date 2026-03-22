using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.BloodMoon;
using FargowiltasSouls.Content.Projectiles.Eternity.Environment;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies
{
    public class SwordHitbox : ModProjectile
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
            Projectile.timeLeft = 10;
            base.SetDefaults();
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.timeLeft = (int)Projectile.ai[2];
            base.OnSpawn(source);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.localAI[0]);
            writer.Write(Projectile.localAI[1]);
            base.SendExtraAI(writer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.localAI[0] = reader.ReadSingle();
            Projectile.localAI[1] = reader.ReadSingle();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float rotangle = Projectile.rotation;
            float coll = 0;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + rotangle.ToRotationVector2() * Projectile.ai[1], 22f * Projectile.scale, ref coll))
            {
                return true;
            }
            return false;
        }
        public override void AI()
        {

            if (!((int)Projectile.ai[0]).IsWithinBounds(Main.maxNPCs) || Main.npc[(int)Projectile.ai[0]] == null || !Main.npc[(int)Projectile.ai[0]].active)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                
                NPC owner = Main.npc[(int)Projectile.ai[0]];
                ArmedFighter fighter = null;
                for (int i = 0; i < owner.EntityGlobals.Length; i++)
                {
                    if (owner.EntityGlobals[i] is ArmedFighter fighter2 && fighter2.armTexture != string.Empty)
                    {
                        fighter = fighter2;
                    }
                    
                }
                if (fighter == null)
                {
                    Projectile.Kill();
                    return;
                }

                Vector2 armrot = fighter.armRotation.ToRotationVector2();
                armrot.Y *= owner.spriteDirection;
                int frameNumber = owner.frame.Height > 0 ? owner.frame.Y / owner.frame.Height : 0;
                bool upShoulder = (frameNumber >= 3 && frameNumber <= 5) || frameNumber == 11 || frameNumber == 12; //based on goblin warrior sheet seeing where the shoulder is up 2 pixels
                Vector2 armPos = owner.Center - new Vector2(fighter.ShoulderOffset.X * owner.spriteDirection, fighter.ShoulderOffset.Y + (upShoulder ? 2 : 0));
                Rectangle armSource = new Rectangle(0, 0, 16, 8);
                Vector2 handPos = armPos + armrot.RotatedBy(owner.spriteDirection == -1 ? MathF.PI : 0) * armSource.Width * 0.6f * owner.scale;

                Projectile.Center = handPos;
                Projectile.rotation = owner.rotation + armrot.ToRotation() + MathHelper.ToRadians(owner.spriteDirection == 1 ? 225 : 225+90) + (fighter.swordRotation + Projectile.localAI[0]) * owner.spriteDirection;

                if (Projectile.localAI[1] == 1)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.ai[1], DustID.TintableDust);
                    d.noGravity = true;
                    d.velocity *= 0;
                }
            }
            base.AI();
        }
    }
}
