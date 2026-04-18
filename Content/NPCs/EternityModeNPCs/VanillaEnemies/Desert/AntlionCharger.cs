using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class AntlionCharger : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.WalkingAntlion);
        int DigTimer = 0;
        public override bool SafePreAI(NPC npc)
        {
            if (npc.HasPlayerTarget)
            {
                Player player = Main.player[npc.target];
                if (player.Alive())
                {
                    if (DigTimer >= 0)
                    {
                        npc.rotation = 0;
                        if (npc.Distance(player.Center) < 400 && !Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1) && Main.rand.NextBool(600) && Collision.SolidCollision(npc.Center + npc.DirectionTo(player.Center) * (MathF.Min(npc.width, npc.height) + 10) - Vector2.One * 4, 8, 8))
                        {
                            DigTimer = -1;
                        }
                    }
                    else
                    {
                        DigTimer--;
                        if (DigTimer % 40 == 0)
                            SoundEngine.PlaySound(SoundID.WormDig, npc.Center);
                        npc.noTileCollide = true;
                        npc.velocity *= 0.95f;
                        npc.velocity = npc.velocity.ClampLength(0, 0.3f);
                        npc.velocity += npc.DirectionTo(player.Center) * 0.1f;
                        npc.noGravity = true;
                        npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();

                        float desiredRot = npc.velocity.ToRotation();
                        if (npc.direction < 0)
                        {
                            desiredRot += MathHelper.Pi;
                            desiredRot = MathHelper.WrapAngle(desiredRot);
                        }
                            
                        npc.rotation = MathHelper.Lerp(npc.rotation, desiredRot, 1f);
                        if (!Collision.SolidCollision(npc.position, npc.width, npc.height) && Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1))
                        {
                            DigTimer = 0;
                            npc.noTileCollide = false;
                            npc.noGravity = false;
                        }
                        return false;
                    }
                }
                else
                {
                    DigTimer = 0;
                    npc.noTileCollide = false;
                    npc.noGravity = false;
                    npc.rotation = 0;
                }
            }
            else
            {
                DigTimer = 0;
                npc.noTileCollide = false;
                npc.noGravity = false;
                npc.rotation = 0;
            }
                
            return base.SafePreAI(npc);
        }
        public override void FindFrame(NPC npc, int frameHeight)
        {
            int num = 1;
            if (!Main.dedServ)
            {
                if (!TextureAssets.Npc[npc.type].IsLoaded)
                    return;

                num = TextureAssets.Npc[npc.type].Height() / Main.npcFrameCount[npc.type];
            }
            if (DigTimer < 0)
            {
                int start = 2;
                int end = Main.npcFrameCount[npc.type];
                int frame = (int)(DigTimer / 5) % (end - start - 1);
                frame += start;
                npc.frame.Y = num * frame;
            }
        }
    }
}
