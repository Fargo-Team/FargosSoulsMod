 
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Projectiles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class SolarFlareBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.SolarFlareBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().SolarFlare = true;

            if (npc.buffTime[buffIndex] < 2)
            {
                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<Explosion>(), 1000, 0f, Main.myPlayer, npc.whoAmI);
                if (p != Main.maxProjectiles)
                    Main.projectile[p].FargoSouls().CanSplit = false;
            }
            else
            {
                float rotation = Main.rand.NextFloat(0, 2 * MathHelper.Pi);
                SparkParticleEmitter.SpawnSpark(new()
                {
                    SpawnPosition = npc.Center,
                    Velocity = (8f * Vector2.UnitX).RotatedBy(rotation),
                    DrawColor = Color.OrangeRed,
                    Scale = new(0.15f),
                    Lifetime = 5
                });
            }
        }

        public override bool ReApply(NPC npc, int time, int buffIndex)
        {
            return true;
        }
    }
}