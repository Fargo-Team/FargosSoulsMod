using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ReLogic.Content;
using Terraria.GameContent;
using FargowiltasSouls.Common.Graphics.Verlet;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class Parachute : ModProjectile
    {
        public override string Texture => "Terraria/Images/Extra_" + ExtrasID.PirateShipSail2;

        public override void SetDefaults()
        {
            Projectile.tileCollide = false;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.width = Projectile.height = 20;
            Main.projFrames[Type] = 4;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            base.SetDefaults();
        }
        List<VerletSegment> Rope;
        List<VerletSegment> Rope2;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Asset<Texture2D> rope = TextureAssets.Item[ItemID.Rope];
            Rectangle ropesource = new(2, 12, 6, 16);
            float rotation = 0;
            lightColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates());
            if (Projectile.ai[1] == 0 && FargoSoulsUtil.NPCExists((int)Projectile.ai[0], NPCID.PirateDeadeye, NPCID.PirateDeckhand, NPCID.PirateCrossbower, NPCID.PirateCorsair) is NPC npc && npc != null)
            {
                rotation = MathHelper.ToRadians(2) * -npc.velocity.X;
                

            }
            if (Rope != null)
                for (int i = 0; i < Rope.Count; i++)
                {
                    float roperot = i == 0 ? Rope[i].Position.AngleTo(Rope[i + 1].Position) : Rope[i].Position.AngleTo(Rope[i - 1].Position);
                    Main.EntitySpriteDraw(rope.Value, Rope[i].Position - Main.screenPosition, ropesource, lightColor * Projectile.Opacity, roperot - MathHelper.PiOver2, new Vector2(ropesource.Width / 2, 2), 1, SpriteEffects.None);
                }
            if (Rope2 != null)
                for (int i = 0; i < Rope2.Count; i++)
                {
                    float roperot = i == 0 ? Rope2[i].Position.AngleTo(Rope2[i + 1].Position) : Rope2[i].Position.AngleTo(Rope2[i - 1].Position);
                    Main.EntitySpriteDraw(rope.Value, Rope2[i].Position - Main.screenPosition, ropesource, lightColor * Projectile.Opacity, roperot - MathHelper.PiOver2, new Vector2(ropesource.Width / 2, 2), 1, SpriteEffects.None);
                }
            Rectangle frame = new(0, t.Height() / 4 * Projectile.frame, t.Width(), t.Height() / 4);

            

            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition + new Vector2(0, -100).RotatedBy(rotation), frame, lightColor * Projectile.Opacity, rotation - MathHelper.PiOver2, frame.Size() / 2, 1, SpriteEffects.None);

            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override void AI()
        {
            if (Rope == null)
            {
                Rope = new List<VerletSegment>(7);
                for (int i = 0; i < 7; i++)
                {
                    VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);

                    Rope.Add(segment);
                }
            }
            if (Rope2 == null)
            {
                Rope2 = new List<VerletSegment>(7);
                for (int i = 0; i < 7; i++)
                {
                    VerletSegment segment = new(Projectile.Center + Vector2.UnitY * i);

                    Rope2.Add(segment);
                }
            }


            Rope = VerletSegment.VerletSimulation(Rope, 12, 1);
            Rope[0].Locked = true;
            Rope[0].Position = Projectile.Center + new Vector2(-40, -80).RotatedBy(Projectile.rotation);

            Rope2 = VerletSegment.VerletSimulation(Rope2, 12, 1);
            Rope2[0].Locked = true;
            Rope2[0].Position = Projectile.Center + new Vector2(35, -80).RotatedBy(Projectile.rotation);


            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 10)
            {
                Projectile.frame++;
                if (Projectile.frame >= 4)
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
            if (Projectile.ai[1] == 0 && FargoSoulsUtil.NPCExists((int)Projectile.ai[0], NPCID.PirateDeadeye, NPCID.PirateDeckhand, NPCID.PirateCrossbower, NPCID.PirateCorsair) is NPC npc && npc != null)
            {
                Projectile.rotation = MathHelper.ToRadians(2) * -npc.velocity.X;
                Projectile.Center = npc.Center;
                Projectile.velocity = npc.velocity;
                Projectile.timeLeft = 2;
                Rope[Rope.Count - 1].Locked = true;
                Rope[Rope.Count - 1].Position = npc.Center;
                Rope[Rope.Count - 1].oldPosition = npc.Center;

                Rope2[Rope2.Count - 1].Locked = true;
                Rope2[Rope2.Count - 1].Position = npc.Center;
                Rope2[Rope2.Count - 1].oldPosition = npc.Center;
            }
            else if (Projectile.ai[1] == 0)
            {
                Projectile.netUpdate = true;
                Projectile.timeLeft = 60;
                Projectile.ai[1] = 1;
            }
            if (Projectile.ai[1] == 1)
            {
                Projectile.rotation = 0;
                Rope[Rope.Count-1].Locked = false;
                Rope2[Rope2.Count - 1].Locked = false;
                Projectile.velocity.Y -= 0.2f;
                Projectile.Opacity -= 1 / 60f;
            }
            base.AI();
        }
        
    }
}
