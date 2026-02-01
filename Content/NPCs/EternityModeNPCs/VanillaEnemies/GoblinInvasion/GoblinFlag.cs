using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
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
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinFlag : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", Name);
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            this.ExcludeFromBestiary();

            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            NPC.damage = 30;
            NPC.lifeMax = 1000;
            NPC.width = 10;
            NPC.height = 250;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f };
            NPC.DeathSound = FargosSoundRegistry.TrojanHeadDeath;
            NPC.friendly = false;
            base.SetDefaults();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            //NPC.spriteDirection = -GoblinSystem.InvasionSide;
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Asset<Texture2D> floor = TextureAssets.Extra[ExtrasID.PortalGateHalo2];
            int pieces = 25;
            for (int i = 0; i < pieces; i++)
            {
                Rectangle source = new(0, t.Height() - (t.Height() / pieces * (i+1)), t.Width(), t.Height() / pieces);
                float x = NPC.ai[1] / 60;
                float rotation = Utils.AngleLerp(0, MathHelper.ToRadians(i) * NPC.spriteDirection, MathF.Sin(5 * MathF.PI * x) * x);
                Vector2 drawpos = NPC.Bottom + new Vector2(0, - (i)*((float)t.Height()/pieces)).RotatedBy(rotation/2);
                //Main.NewText(rotation);
                spriteBatch.Draw(t.Value, drawpos - screenPos, source, drawColor, rotation, new Vector2(source.Width / 2, source.Height / 2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            }

            Rectangle mid = new Rectangle(44, 0, 44, 88);
            Rectangle left = new Rectangle(34, 0, 10, 88);
            Rectangle right = new Rectangle(88, 0, 10, 88);
            spriteBatch.UseBlendState(BlendState.Additive);
            Color color = Color.Purple * (NPC.localAI[2] / 60);
            Vector2 pos = new Vector2(NPC.localAI[0], NPC.localAI[1]) - Main.screenPosition;

            spriteBatch.Draw(floor.Value, pos + new Vector2(-220,0), left, color, 0, new Vector2(left.Width, left.Height-4), new Vector2(1, 1), SpriteEffects.None, 0);
            spriteBatch.Draw(floor.Value, pos, mid, color, 0, new Vector2(mid.Width/2, mid.Height-4), new Vector2(10, 1), SpriteEffects.None, 0);
            spriteBatch.Draw(floor.Value, pos + new Vector2(220, 0), right, color, 0, new Vector2(0, right.Height - 4), new Vector2(1, 1), SpriteEffects.None, 0);
            spriteBatch.ResetToDefault();
            //spriteBatch.Draw(t.Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, new Vector2(t.Width()/2, t.Height()/2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            return false;
        }
        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            
            if (damageDone > NPC.ai[1])
            NPC.ai[1] = damageDone;
            base.OnHitByProjectile(projectile, hit, damageDone);
        }
        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (damageDone > NPC.ai[1])
                NPC.ai[1] = damageDone;
            base.OnHitByItem(player, item, hit, damageDone);
        }
        public override bool? CanFallThroughPlatforms()
        {
            return true;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
            //base.DrawBehind(index);
        }
        public override void AI()
        {
            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
            }
            NPC.hide = true;
            //NPC.spriteDirection = 1;
            NPC owner = Main.npc[(int)NPC.ai[0]];
            //place flag if owner dead or close to player
            if ((!owner.active || owner.type != NPCID.GoblinPeon || (owner.HasValidTarget && owner.Distance(Main.player[owner.target].Center) < 400)) && NPC.ai[2] == 0)
            {
                NPC.ai[2] = 1;
                NPC.velocity = new Vector2(1 * owner.direction, -5);
                NPC.netUpdate = true;
                return;
            }
            //place flag if close to a camping archer
            else if (NPC.ai[2] == 0)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.active && n.type == NPCID.GoblinArcher && n.TryGetGlobalNPC(out GoblinArcher archer) && archer.shootTimer > 0 && n.Distance(NPC.Center) < 80)
                    {
                        NPC.ai[2] = 1;
                        NPC.velocity = new Vector2(1 * owner.direction, -5);
                        NPC.netUpdate = true;
                        return;
                    }
                }
            }
            if (NPC.ai[2] == 2)
            {
                if (NPC.localAI[2] < 60) NPC.localAI[2]++;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (Goblins.GoblinTypes.Contains(Main.npc[i].type) && Main.npc[i].active && NPC.Bottom.Distance(Main.npc[i].Center) < 200)
                    {

                        Main.npc[i].GetGlobalNPC<Goblins>().BuffedTime = 60;
                    }
                }
                
            }
            if (NPC.ai[2] == 1)
            {

                
                NPC.noTileCollide = false;
                if (NPC.collideY && Collision.SolidCollision(NPC.BottomLeft, NPC.width, 5, true))
                {
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Bottom);
                    for (int i = 0; i < 5; i++)
                    {
                        Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, Main.rand.Next(11, 14));
                    }
                    NPC.ai[2] = 2;
                    for (int i = (int)NPC.Bottom.X - 230; i < NPC.Bottom.X + 230; i += 16)
                    {
                        int y = LumUtils.FindGroundVertical(new Vector2(i, NPC.Bottom.Y).ToTileCoordinates()).Y;
                        if (y > NPC.localAI[1] / 16)
                        {
                            
                            NPC.localAI[1] = y*16+16;
                            
                        }
                        //Dust.QuickDust((int)i / 16, y, Color.Red);

                    }
                    NPC.localAI[0] = NPC.Bottom.X;
                    //NPC.localAI[1] = NPC.Bottom.Y;
                    NPC.netUpdate = true;
                }
                if (NPC.localAI[2] > 0) NPC.localAI[2]--;
                NPC.velocity.Y += 0.3f;
            }
            else if (NPC.ai[2] == 0)
            {
                
                NPC.spriteDirection = -owner.spriteDirection;
                NPC.Bottom = owner.Center + new Vector2(0 * owner.spriteDirection, -(owner.frame.Y/owner.frame.Height/2)%4);
            }
            if (NPC.ai[1] > 0)
                NPC.ai[1] -= 1.5f;
            
            //NPC.life = NPC.lifeMax;
            base.AI();
        }

    }
}
