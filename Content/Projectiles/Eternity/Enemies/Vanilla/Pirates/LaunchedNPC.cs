using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class LaunchedNPC : ModProjectile
    {
        public override string Texture => "Terraria/Images/Extra_48";
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 5;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Rectangle source = new(10, 676, 12, 14);
            Vector2 pos = Projectile.Center + FlyingDutchman.BGOffset(1, Projectile.Center);
            Main.EntitySpriteDraw(t.Value, pos - Main.screenPosition, source, lightColor, Projectile.rotation, source.Size() / 2, 1, SpriteEffects.None);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            shader.Apply();
            Main.EntitySpriteDraw(t.Value, pos - Main.screenPosition, source, Main.ColorOfTheSkies * 0.2f, Projectile.rotation, source.Size() / 2, 1, SpriteEffects.None);

            Main.spriteBatch.ResetToDefault();
            return false;
        }
        public override void AI()
        {

            base.AI();
        }
    }
}
