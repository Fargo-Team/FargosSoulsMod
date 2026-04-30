using FargowiltasSouls.Core.Globals;
using System.IO;
using Terraria;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies
{
    public abstract class Shooters : EModeNPCBehaviour
    {
        protected readonly int AttackThreshold;
        protected readonly int ProjectileType;
        protected readonly int DustType;
        protected readonly float Distance;
        protected readonly float Speed;
        protected readonly float DamageMultiplier;
        protected readonly int Telegraph;
        protected readonly bool NeedLineOfSight;

        protected Shooters(int attackThreshold, int projectileType, float speed, float damageMultiplier = 1f, int dustType = 159, float distance = 1000, int telegraph = 30, bool needLineOfSight = false)
        {
            AttackThreshold = attackThreshold;
            ProjectileType = projectileType;
            DustType = dustType;
            Distance = distance;
            Speed = speed;
            DamageMultiplier = damageMultiplier;
            Telegraph = telegraph;
            NeedLineOfSight = needLineOfSight;
        }

        public int AttackTimer;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            AttackTimer = -Main.rand.Next(60);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);

            AttackTimer++;

            if (AttackTimer == AttackThreshold - Telegraph)
            {
                if (!npc.HasPlayerTarget || npc.Distance(Main.player[npc.target].Center) > Distance
                    || (NeedLineOfSight && !Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)))
                {
                    AttackTimer = 0;
                }
                else if (DustType != -1)
                {
                    FargoSoulsUtil.DustRing(npc.Center, 32, DustType, 5f, default, 2f);
                }

                npc.netUpdate = true;
                NetSync(npc);
            }

            if (AttackTimer > AttackThreshold - Telegraph)
            {
                npc.position -= npc.velocity;
            }

            if (AttackTimer > AttackThreshold)
            {
                AttackTimer = 0;

                npc.netUpdate = true;
                NetSync(npc);

                if (npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) < Distance
                    && (!NeedLineOfSight || NeedLineOfSight && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0))
                    && FargoSoulsUtil.HostCheck && ProjectileType > 0)
                {
                    int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Speed * npc.SafeDirectionTo(Main.player[npc.target].Center), ProjectileType, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, DamageMultiplier), 0, Main.myPlayer);
                    if (p.IsWithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].friendly = false;
                        Main.projectile[p].hostile = true;
                        Main.projectile[p].netUpdate = true;
                    }
                }
            }
        }
    }
}
