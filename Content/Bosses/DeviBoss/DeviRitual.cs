using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviRitual : BaseArena
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public DeviRitual() : base(MathHelper.Pi / 140f, 1000f, ModContent.NPCType<DeviBoss>(), -1, 3) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        protected override void Movement(NPC npc)
        {
            if (npc.ai[0] <= 10)
                Projectile.Kill();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            if (Projectile.GetSourceNPC() != null)
            target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}