using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinArcher : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GoblinArcher);
        }
        public override void SetDefaults(NPC entity)
        {
            //they spawn in groups, if left default causes low amounts of other enemies
            entity.npcSlots = 0.8f;
        }
        public bool groupSpawned;
        public float desiredDistance = 600;
        public int shootTimer;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.ai[0] == 1)
            {
                groupSpawned = true;

            }
            desiredDistance = Main.rand.NextFloat(540, 720);
            npc.netUpdate = true;
            base.OnSpawn(npc, source);
        }
        public override void OnFirstTick(NPC npc)
        {

            if (!groupSpawned)
            {
                if (NPC.CountNPCS(NPCID.GoblinArcher) > 3)
                    npc.active = false;
                else if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < Goblins.ArcherGroupAmount - 1; i++)
                    {
                        NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X + Main.rand.Next(-30, 30), (int)npc.Center.Y - 16, npc.type, ai0: 1);
                    }
                }
            }

            base.OnFirstTick(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (shootTimer > 0 && npc.collideY)
            {
                FargoSoulsUtil.SetVanillaNPCShootAngleFrame(npc, -MathHelper.PiOver2);
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(groupSpawned);
            binaryWriter.Write(desiredDistance);
            binaryWriter.Write7BitEncodedInt(shootTimer);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            groupSpawned = binaryReader.ReadBoolean();
            desiredDistance = binaryReader.ReadSingle();
            shootTimer = binaryReader.Read7BitEncodedInt();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public override bool SafePreAI(NPC npc)
        {
            if (!npc.HasValidTarget)
            {
                shootTimer = 0;
                int dir = Math.Sign(npc.Center.X - Main.spawnTileX * 16);
                //npc.spriteDirection = -dir;
                FargoSoulsUtil.FighterAI(npc, Goblins.ArcherSpeed, 8, targetRect: npc.Hitbox with { X = (int)npc.position.X + dir*10});
                //npc.EncourageDespawn(120);
                return false;
            }
            if (npc.HasValidTarget)
            {
                Player player = Main.player[npc.target];
                bool colliding = false;
                foreach (var other in Main.ActiveNPCs)
                {
                    if (other.type == npc.type && other.DistanceSQ(npc.Center) < npc.Size.LengthSquared() / 3 && npc.DistanceSQ(player.Center) < other.DistanceSQ(player.Center))
                    {
                        colliding = true;
                        break;
                    }
                }
                //guessed position arrows will start falling at, if they dont have line collision the archer cannot hit player from this position and should move
                Vector2 lobPos = npc.Center + new Vector2(350 * npc.spriteDirection, -940);
                if ((npc.Distance(player.Center) < desiredDistance || shootTimer > 0) && npc.collideY && Collision.CanHitLine(lobPos, 1, 1, player.Center, 1, 1) && !colliding)
                {
                    shootTimer++;
                    npc.direction = npc.spriteDirection = npc.Center.X > player.Center.X ? -1 : 1;
                    if (npc.Distance(player.Center) > 1000)
                    {
                        shootTimer = 0;
                    }
                    if (shootTimer == Goblins.ArcherArrowCD)
                    {
                        SoundEngine.PlaySound(SoundID.Item5, npc.Center);

                        if (FargoSoulsUtil.HostCheck)
                        {
                            Vector2 vel = new Vector2(0, -19); //initial y launch vel
                            float g = 0.2f; //grav accel of the arrow proj
                            float y = player.Center.Y - npc.Center.Y; //change in y between start and target pos
                            float time = (-vel.Y + MathF.Sqrt(vel.Y * vel.Y + 2 * g * y)) / -g; //time it takes for gravity to pull proj back down to target y
                            float x = (player.Center.X - npc.Center.X) / time; //x velocity in order to reach target x in same amount of time 
                            vel.X = -x;//idk why i need to negative this but it works
                            vel.X += Main.rand.NextFloat(-0.3f, 0.3f);
                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, vel, ModContent.ProjectileType<GoblinArrow>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, ai0: player.whoAmI, ai1: (npc.TryGetGlobalNPC(out Goblins goblin) && goblin.BuffedTime > 0) ? 1 : 0);
                        }
                        shootTimer = 1;
                    }
                    if (npc.collideY)
                    {
                        npc.velocity.X *= 0.9f;
                    }
                    return false;
                }
                else
                {
                    shootTimer = 0;
                }
            }
            FargoSoulsUtil.FighterAI(npc, Goblins.ArcherSpeed, 8, 0.1f);
            return false;
        }
    }
}
