using System.Collections.Generic;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanAcorn : TimberAcorn
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanAcorn";

        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = true;
            CooldownSlot = ImmunityCooldownID.General;
            Projectile.width = Projectile.height = 32;
        }

        public override void AI()
        {
            base.AI();
            if (Projectile.ai[1] >= 1)
            {
                Projectile.timeLeft = 2;
                Projectile.position = Projectile.oldPosition;
                if (Projectile.ai[1]++ >= 10)
                    Projectile.Opacity -= 0.1f;
                if (Projectile.Opacity <= 0f)
                    Projectile.Kill();
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 4;
            height /= 4;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            //IF YOU DRAW BEHIND TREES I WILL KILL MYSELF
            behindNPCsAndTiles.Add(index);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.X != Projectile.velocity.X || oldVelocity.Y < 0) //if hitting wall from side or bottom
                return base.OnTileCollide(oldVelocity);
            if (Projectile.ai[1] == 0)
                Projectile.ai[1] = 1;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.Opacity > 0f)
                base.OnKill(timeLeft);
        }
    }
}