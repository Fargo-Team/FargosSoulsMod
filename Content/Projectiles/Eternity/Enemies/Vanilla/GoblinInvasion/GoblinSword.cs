using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    //functions two purposes im sorry if thats evil
    //- extended hitbox for goblin warrior attack (ai[1] == 1)
    //- dropped sword for thieves to throw (ai[1] == 0)
    public class GoblinSword : ModProjectile
    {
        public override string Texture => "Terraria/Images/Gore_" + 410;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60 * 10;
            Projectile.scale = 1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            
            if (Projectile.ai[0] == 1)
            {
                float brightness = (lightColor.R + lightColor.G + lightColor.B) / 3 /255f;
                Color color = (Color.IndianRed * brightness) with { A = 255 }; 
                for (int i = 0; i < 5; i++)
                {
                    Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size/2 - Main.screenPosition, null, Projectile.GetAlpha(color * (1 - i/5f)), Projectile.oldRot[i], t.Size() / 2, 1, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
                }
            }
            
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size()/2, 1, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            
            base.OnSpawn(source);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.oldVelocity.LengthSquared() > 0.5f)
            {
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            }
            Projectile.rotation = MathHelper.Pi;
            Projectile.velocity = Vector2.Zero;
            if (Projectile.ai[1] == 0)
            {
                Projectile.ai[0] = 0;
                Projectile.ai[1] = 1;
            }
            return false ;
        }
        public override bool CanHitPlayer(Player target)
        {
            return Projectile.ai[1] == 0;
        }
        public override void AI()
        {
            if (Projectile.ai[1] != 1)
                Projectile.timeLeft = 60 * 10;

            if (Projectile.timeLeft < 60)
                Projectile.Opacity = MathHelper.Lerp(0, 1, Projectile.timeLeft / 60f);
            else
                Projectile.Opacity = 1;

            if (Projectile.ai[2] >= Goblins.ThiefSwordDurability && Projectile.ai[1] == 1)
            {

                Projectile.Kill();
            }
            CombatText.NewText(Projectile.Hitbox, Color.White, Projectile.ai[0] + " " + Projectile.ai[1] + " " + Projectile.ai[2] + " " + Projectile.timeLeft);


            Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length() * 3);
            Projectile.velocity.Y += 0.2f;
            if (Projectile.ai[1] == 1 && FargoSoulsUtil.HostCheck)
            {

                for (int i = 0; i < Main.npc.Length; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.Alive() && n.type == NPCID.GoblinThief && n.Distance(Projectile.Center) < 400 && n.GetGlobalNPC<GoblinThief>().WeaponDurability == -1 && n.GetGlobalNPC<GoblinThief>().PossibleWeapon == -1 && n.GetGlobalNPC<GoblinThief>().StabTimer <= 20 && n.GetGlobalNPC<GoblinThief>().Timer == 0)
                    {

                        n.GetGlobalNPC<GoblinThief>().PossibleWeapon = Projectile.whoAmI;
                        n.netUpdate = true;
                        break;
                    }
                }
            }


            if (Main.invasionType != InvasionID.GoblinArmy)
            {
                Projectile.Kill();
            }
            base.AI();
        }
    }
}
