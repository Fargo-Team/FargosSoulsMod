using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class RuneWizard : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.RuneWizard);

        public int Attack = 0;
        public int AttackTimer;
        

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.lavaImmune = true;
            npc.lifeMax *= 4;
            npc.damage /= 2;

            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern.RuneWizard_Arm.KEY;
            swordTexture = FargoTexture.Content.Items.Weapons.Misc.RuneWizardStaff.KEY;
            
            //sword
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Attack == 1)
            {
                Asset<Texture2D> t = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern.RuneWizard_Armless.Asset;
                spriteBatch.Draw(t.Value, npc.Bottom - Main.screenPosition, new Rectangle(0, 0, t.Width(), t.Height() / 3), drawColor, 0, new Vector2(t.Width()/2,t.Height()/3-4), npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                ShoulderOffset = new Microsoft.Xna.Framework.Vector2(9, 1);
                DrawArm(npc, spriteBatch, drawColor);
                return false;
            }
            //DrawArm(npc, spriteBatch, drawColor);
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.OnFire] = true;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => false;
        public override bool SafePreAI(NPC npc)
        {
            npc.ai[0] = 0; // absolutely no vanilla ai allowed
            npc.ai[1] = 0;

            // vanilla ai stuff
            npc.velocity.X *= 0.93f;
            if (npc.velocity.X > -0.1 && npc.velocity.X < 0.1)
            {
                npc.velocity.X = 0f;
            }

            npc.TargetClosest(Attack == 0);

            if (!npc.HasPlayerTarget)
                return false;



            Player target = Main.player[npc.target];

            switch (Attack)
            {
                case 0: // teleport -> aura nuke
                    npc.knockBackResist = 0;
                    if (AttackTimer == 0)
                    {
                        int targetTileX = (int)target.Center.X / 16;
                        int targetTileY = (int)target.Center.Y / 16;
                        int xRand = Main.rand.Next(14, 30);
                        int yRand = Main.rand.Next(5, 10);
                        targetTileX += xRand * (Main.rand.NextBool() ? 1 : -1);
                        targetTileY += yRand * (Main.rand.NextBool() ? 1 : -1);
                        Vector2 chosenTile = Vector2.Zero;
                        if (npc.AI_AttemptToFindTeleportSpot(ref chosenTile, targetTileX, targetTileY))
                        {
                            npc.ai[2] = chosenTile.X;
                            npc.ai[3] = chosenTile.Y;
                        }
                        npc.netUpdate = true;
                    }
                    int startup = ModeHandler.MasochistMode ? 100 : 140;
                    if (AttackTimer == startup)
                    {
                        // teleport
                        npc.position += npc.netOffset;
                        SoundEngine.PlaySound(SoundID.Item8, npc.position);
                        for (int num70 = 0; num70 < 50; num70++)
                        {
                            int num76 = Dust.NewDust(npc.Center, npc.width, npc.height, DustID.RuneWizard, 0f, 0f, 100, default(Color), 2.5f);
                            Dust dust = Main.dust[num76];
                            dust.velocity *= 3f;
                            Main.dust[num76].noGravity = true;
                        }
                        npc.position -= npc.netOffset;
                        npc.position.X = npc.ai[2] * 16f - (float)(npc.width / 2) + 8f;
                        npc.position.Y = npc.ai[3] * 16f - (float)npc.height;
                        npc.netOffset *= 0f;
                        npc.velocity.X = 0f;
                        npc.velocity.Y = 0f;
                        npc.ai[2] = 0f;
                        npc.ai[3] = 0f;
                        SoundEngine.PlaySound(SoundID.Item8, npc.position);
                    }
                    if (AttackTimer < startup + 1)
                        AttackTimer++;
                    if (AttackTimer == startup)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<RuneWizardAura>(), 30, 0f, Main.myPlayer, npc.whoAmI);
                    }

                    Projectile proj = null;
                    foreach (var p in Main.ActiveProjectiles)
                    {
                        if (p.TypeAlive<RuneWizardAura>() && p.ai[0] == npc.whoAmI)
                        {
                            proj = p;
                            break;
                        }

                    }

                    if (AttackTimer > startup && proj == null)
                        AttackTimer++;
                    if (AttackTimer >= startup + (ModeHandler.MasochistMode ? 120 : 180))
                    {
                        Attack = 1;
                        AttackTimer = 0;
                        break;
                    }
                    break;
                case 1: // swing blasts
                    npc.knockBackResist = 0.2f;
                    int duration = 60 * 12;
                    if (AttackTimer == 0)
                    {
                        if (FargoSoulsUtil.HostCheck)
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<RuneWizardStaffHostile>(), 30, 0f, Main.myPlayer, npc.whoAmI);
                    }
                    AttackTimer++;
                    if (AttackTimer >= duration)
                    {
                        Attack = 0;
                        AttackTimer = 0;
                        break;
                    }
                    break;
            }



            //EModeGlobalNPC.Aura(npc, 450f, true, 74, Color.GreenYellow, ModContent.BuffType<HexedBuff>());
            //EModeGlobalNPC.Aura(npc, 150f, false, 73, default, ModContent.BuffType<HexedBuff>(), BuffID.Suffocation);
            return false;
        }
        public override void AI(NPC npc)
        {

        }
    }
}
