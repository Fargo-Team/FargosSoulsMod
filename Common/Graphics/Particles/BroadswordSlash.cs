using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Patreon.DanielTheRobot;
using FargowiltasSouls.Content.Projectiles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class BroadswordSlash : Particle
    {
        int whoDoIBelongTo;
        Color Color;
        bool Glow = false;

        public override string AtlasTextureName => "FargowiltasSouls.BroadswordSlash";

        public BroadswordSlash(Player player, Color color, bool glow)
        {
            Position = player.Center;
            Velocity = Vector2.Zero;
            Scale = new(1f);
            Lifetime = player.itemAnimationMax;
            Color = color;
            Glow = glow;
            whoDoIBelongTo = player.whoAmI;
            Opacity = 0f;
        }
        Player Owner => Main.player[whoDoIBelongTo];
        public override void Draw(SpriteBatch spriteBatch)
        {
            float rot = Owner.itemRotation - MathHelper.ToRadians(Owner.direction == 1 ? 45 : 135) + MathHelper.ToRadians(45f);
            Color col = Color.MultiplyRGBA(new(Opacity, Opacity, Opacity, Glow ? 0f : Opacity));
            float itemScale = Owner.GetAdjustedItemScale(Owner.HeldItem);
            if (!Glow) col = col.MultiplyRGBA(Lighting.GetColor((Owner.Center / 16).ToPoint()));
            var asset = FargoAssets.BroadswordSlash;
            spriteBatch.Draw(
                asset.Value, Owner.itemLocation - Main.screenPosition, asset.Frame(), col, rot,
                new Vector2(0 + 30, 128 - 30), 1f * (TextureAssets.Item[Owner.HeldItem.type].Value.Size().Length() * itemScale / 90f), SpriteEffects.None, 0f
                );
        }
        public override void Update()
        {
            int amount = (int)(Math.Min(8f / Owner.itemAnimationMax, 0.23f) * Owner.itemAnimationMax);

            if (Owner.itemAnimation > Owner.itemAnimationMax - amount) Opacity = MathHelper.Lerp(Opacity, 0.7f, 0.4f);
            else Opacity = MathHelper.Lerp(Opacity, -0.5f, 0.2f);
            Opacity = MathHelper.Clamp(Opacity, 0f, 1f);

            if (Opacity == 0f) Kill();
        }
    }
}
