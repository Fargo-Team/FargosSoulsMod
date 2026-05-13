using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies
{
    public class LeapingFish : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Piranha,
            NPCID.Shark,
            NPCID.Arapaima,
            NPCID.BloodFeeder,
            NPCID.SandShark, //sand sharks dont really do anything unless theyre in water but may as well
            NPCID.SandsharkCorrupt,
            NPCID.SandsharkCrimson,
            NPCID.SandsharkHallow);

        public int JumpTimer;
        public Vector2 StoredDestination;
        public bool InWater;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(JumpTimer);
            binaryWriter.WriteVector2(StoredDestination);
            binaryWriter.Write(InWater);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            JumpTimer = binaryReader.ReadInt32();
            StoredDestination = binaryReader.ReadVector2();
            InWater = binaryReader.ReadBoolean();
        }
        public override void AI(NPC npc)
        {
            Player target = Main.player[npc.target];
            bool piranha = npc.type == NPCID.Piranha;
            bool arapaima = npc.type == NPCID.Arapaima;
            Vector2 mouthpos = npc.Center + npc.velocity + new Vector2(npc.width / 2 * npc.direction, npc.height / 4 + npc.rotation * 30 * npc.spriteDirection);
            bool vulnerableTarget = npc.HasValidTarget && (target.bleed || !piranha && npc.GetLifePercent() < 0.5f);
            const float time = 20;
            const float grav = 0.5f;

            if (vulnerableTarget)
            {
                npc.TargetClosest();
                if (npc.wet)
                {
                    if (!Collision.SolidCollision(npc.position + npc.velocity, npc.width, npc.height))
                        npc.position += npc.velocity * (arapaima ? 0.6f : 1f);
                    InWater = true;

                    if (!target.wet) //swim veritcally to reach target
                    {
                        float speciesmult = piranha ? 1f : arapaima ? 2f : 1.5f;
                        npc.velocity.Y += npc.directionY * 0.1f * speciesmult;
                        if (npc.velocity.Y > 2f * speciesmult) npc.velocity.Y = 2f * speciesmult;
                        if (npc.velocity.Y < -2f * speciesmult) npc.velocity.Y = -2f * speciesmult;
                    }

                    Dust r = Dust.NewDustPerfect(mouthpos + Main.rand.NextVector2Circular(4, 4), DustID.LifeDrain, Vector2.Zero, 100);
                    r.velocity -= npc.velocity;
                    r.noGravity = true;
                }
                else if (InWater) //first frame out of water
                {
                    InWater = false;
                    JumpTimer = (int)time;
                    StoredDestination = target.Center - npc.Bottom;
                    StoredDestination.X /= time;
                    StoredDestination.Y = StoredDestination.Y / time - 0.5f * grav * time;

                    if (!Main.dedServ)
                    {
                        if (npc.type != NPCID.Shark)
                            SoundEngine.PlaySound(SoundID.Zombie7 with { Pitch = 0.5f }, npc.Center);
                        else SoundEngine.PlaySound(SoundID.Zombie39 with { Pitch = 1f }, npc.Center);
                    }
                }
                else if (piranha || arapaima || JumpTimer > 0)
                {
                    if (npc.collideY && JumpTimer <= 0)
                        npc.velocity.X = 2 * npc.direction;
                    for (int i = 0; i < (JumpTimer > 0 ? 5 : 1); i++)
                        Dust.NewDust(npc.position, npc.width, npc.height, DustID.SomethingRed, Scale: 1.2f);
                }

                if (JumpTimer > 0)
                {
                    JumpTimer--;
                    if (!Collision.SolidCollision(npc.position, npc.width, npc.height))
                    {
                        npc.velocity = StoredDestination;
                        float cap = 10f;
                        if (npc.velocity.Y > cap) npc.velocity.Y = cap;
                        if (npc.velocity.Y < -cap) npc.velocity.Y = -cap;
                        if (npc.velocity.X > cap) npc.velocity.X = cap;
                        if (npc.velocity.X < -cap) npc.velocity.X = -cap;
                    }
                    else JumpTimer = 0;
                    StoredDestination.Y += grav;
                }
                else StoredDestination = default;
            }
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Bleeding, 300);
        }

        public override void OnKill(NPC npc)
        {
            //this was in the old shark file and idk what it does but it seems harmless
            if (npc.type == NPCID.Shark && !Main.dedServ && Main.rand.NextBool(1000))
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/VanillaEternity/a"), npc.Center);
                CombatText.NewText(npc.Hitbox, Color.Blue, "a", true);
                for (int i = 0; i < 100; i++)
                {
                    int d = Dust.NewDust(npc.position, npc.width, npc.height, Main.rand.Next(new int[]
                    {
                        DustID.Confetti,
                        DustID.Confetti_Blue,
                        DustID.Confetti_Green,
                        DustID.Confetti_Pink,
                        DustID.Confetti_Yellow
                    }), 0f, 0f, 0, default, 2.5f);
                    Main.dust[d].noGravity = Main.rand.NextBool(3);
                    Main.dust[d].velocity *= 6f;
                }
            }
        }
    }
}
