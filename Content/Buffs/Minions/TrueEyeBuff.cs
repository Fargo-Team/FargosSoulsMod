 
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Minions
{
    public class TrueEyeBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Minions.TrueEyeBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, int buffIndex, ref BuffDrawParams drawParams)
        {
            if (Main.LocalPlayer.FargoSouls().SoulofTheMaster)
            {
                Texture2D tex = FargoTexture.Content.Buffs.Minions.TrueEyeBuff2.Asset.Value;
                drawParams.Texture = tex;
            }
            return base.PreDraw(spriteBatch, buffIndex, ref drawParams);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().TrueEye = true;
            if (player.whoAmI == Main.myPlayer)
            {
                if (player.ownedProjectileCounts[ModContent.ProjectileType<TrueEyeMinion>()] < 1)
                    Projectile.NewProjectile(player.GetSource_Buff(buffIndex), player.Center, Vector2.Zero, ModContent.ProjectileType<TrueEyeMinion>(), 0, 3f, player.whoAmI);
            }
        }
    }
}