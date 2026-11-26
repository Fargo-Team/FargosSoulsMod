using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SkyAndRain
{
    public class MeteorHead : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.MeteorHead);

        public int Counter;
        public int ParticleTimer;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(Counter);
            binaryWriter.Write(ParticleTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            Counter = binaryReader.ReadInt32();
            ParticleTimer = binaryReader.ReadInt32();
        }
        float lockedDirection;
        float lockedRotation;
        public override void AI(NPC npc)
        {
            base.AI(npc);

            int dashStart = 240;
            int dashReal = 320;
            Counter++;
            if (Counter == dashStart - 2)
            {
                npc.TargetClosest();
                npc.netUpdate = true;
            }

            if (Counter == dashStart)
            {
                int t = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();
                if (!(t != -1 && Main.player[t] is Player p && p.Alive() && npc.Distance(p.Center) < 600))
                {
                    Counter = 0;
                    npc.netUpdate = true;
                    NetSync(npc);
                }

                lockedRotation = npc.rotation;
                var dir = npc.rotation.ToRotationVector2();
                dir.X *= npc.spriteDirection;
                lockedDirection = dir.ToRotation();
            }

            if (Counter > dashStart)
            {
                npc.rotation = lockedRotation;
                float progress = LumUtils.InverseLerp(dashStart, dashReal, Counter);
                float mod = progress < 0.5f ? -0.7f : 2f;
                mod /= 3;
                npc.velocity += lockedDirection.ToRotationVector2() * mod;
                npc.velocity = npc.velocity.ClampLength(0, 8);
                int dif = (dashReal - dashStart) / 2;
                if (Counter == dashStart + dif + 8)
                    ParticleTimer = 20 + dif;
                if (progress >= 1)
                {
                    Counter = Main.rand.Next(-160, 0);
                    npc.netUpdate = true;
                    NetSync(npc);
                }
            }

            if (ParticleTimer > 0)
            {
                ParticleTimer--;
                for (int i = -1; i < 2; i += 2)
                {
                    if (ParticleTimer % 2 == 0)
                    {
                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = npc.Center - npc.velocity,
                            Velocity = -npc.velocity.RotatedBy(i * Math.PI / 20),
                            DrawColor = Color.OrangeRed,
                            Scale = new(1f),
                            Lifetime = 40
                        });
                    }
                }
            }

            //EModeGlobalNPC.Aura(npc, 100, BuffID.OnFire, false, DustID.Torch);
        }
    }
}
