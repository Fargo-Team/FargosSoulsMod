using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class FlyingDutchman : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateShip);

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.noTileCollide = true;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> ship = TextureAssets.Npc[NPCID.PirateShip];
            Asset<Texture2D> flag = TextureAssets.Extra[ExtrasID.PirateShipFlag];
            Asset<Texture2D> smallsail = TextureAssets.Extra[ExtrasID.PirateShipSail2];
            Asset<Texture2D> medsail = TextureAssets.Extra[ExtrasID.PirateShipSail3];
            Asset<Texture2D> largesail = TextureAssets.Extra[ExtrasID.PirateShipSail1];
            Asset<Texture2D> wonkysail = TextureAssets.Extra[ExtrasID.PirateShipSail4];
            Asset<Texture2D> oar = TextureAssets.Extra[ExtrasID.PirateShipOar];


            Rectangle flagrect = new Rectangle(0, flag.Height() / 4 * (int)(PartsFraming / 10), flag.Width(), flag.Height() / 4);
            Rectangle smallsailrect = new Rectangle(0, smallsail.Height() / 4 * (int)(PartsFraming / 10), smallsail.Width(), smallsail.Height() / 4);
            Rectangle medsailrect = new Rectangle(0, medsail.Height() / 4 * (int)(PartsFraming / 10), medsail.Width(), medsail.Height() / 4);
            Rectangle largesailrect = new Rectangle(0, largesail.Height() / 4 * (int)(PartsFraming / 10), largesail.Width(), largesail.Height() / 4);
            Rectangle wonkysailrect = new Rectangle(0, wonkysail.Height() / 4 * (int)(PartsFraming / 10), wonkysail.Width(), wonkysail.Height() / 4);

            float BGAmount = BGTimer;

            //drawColor = Color.Lerp(drawColor, Color.LightSkyBlue with { A = 200 }, MathHelper.Lerp(0, 0.4f, BGEasing(BGAmount)));
            //drawColor *= 0.95f;

            Vector2 off = BGOffset(BGAmount, npc.Center) - Main.screenPosition;

            Vector2 flagpos = GetRelativePosition(npc, 94, -406);
            Vector2 smallsailpos1 = GetRelativePosition(npc, -144, -399);
            Vector2 smallsailpos2 = GetRelativePosition(npc, 34, -399);
            Vector2 medsailpos = GetRelativePosition(npc, -142, -246);
            Vector2 largesailpos1 = GetRelativePosition(npc, 44, -222);
            Vector2 largesailpos2 = GetRelativePosition(npc, 150, -222);
            Vector2 wonkysailpos = GetRelativePosition(npc, -69, -254);
            Vector2 oarpos = GetRelativePosition(npc, -104, 118);
            SpriteEffects effects = npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            DrawShip(drawColor);
            if (BGEasing(BGAmount) > 0)
            {
                spriteBatch.PrepareForShaders();
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                //Main.NewText(Main.ColorOfTheSkies);
                shader.Apply();
                DrawShip(Main.ColorOfTheSkies * MathHelper.Lerp(0, 0.2f, BGEasing(BGAmount)));
                spriteBatch.ResetToDefault();
            }
            
            
            void DrawShip(Color color)
            {
                Main.EntitySpriteDraw(ship.Value, npc.Center + off, null, color, npc.rotation, new Vector2(216, 460), npc.scale, effects);

                Main.EntitySpriteDraw(flag.Value, flagpos + off, flagrect, color, npc.rotation, new Vector2(flag.Width(), flag.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(smallsail.Value, smallsailpos1 + off, smallsailrect, color, npc.rotation, new Vector2(smallsail.Width(), smallsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(smallsail.Value, smallsailpos2 + off, smallsailrect, color, npc.rotation, new Vector2(smallsail.Width(), smallsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(medsail.Value, medsailpos + off, medsailrect, color, npc.rotation, new Vector2(medsail.Width(), medsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(largesail.Value, largesailpos1 + off, largesailrect, color, npc.rotation, new Vector2(largesail.Width(), largesail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(largesail.Value, largesailpos2 + off, largesailrect, color, npc.rotation, new Vector2(largesail.Width(), largesail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(wonkysail.Value, wonkysailpos + off, wonkysailrect, color, npc.rotation, new Vector2(wonkysail.Width(), wonkysail.Height() / 4) / 2, npc.scale, effects);

                for (int i = 0; i < 5; i++)
                {
                    int ding = ((int)PartsFraming + i);
                    while (ding >= 40)
                    {
                        ding -= 40;
                    }
                    Rectangle oarrect = new Rectangle(0, oar.Height() / 8 * (int)(ding / 5), oar.Width(), oar.Height() / 8);
                    Main.EntitySpriteDraw(oar.Value, oarpos + off + new Vector2(i * 34 + (npc.spriteDirection == -1 ? 0 : -159+22), 0).RotatedBy(npc.rotation)  * npc.scale, oarrect, color, npc.rotation, new Vector2(oar.Width(), oar.Height() / 4) / 2, npc.scale, effects);
                }
            }
            return false;
        }
        public Vector2 GetRelativePosition(NPC npc, float x, float y)
        {
            return npc.Center + new Vector2(x * -npc.spriteDirection + (npc.spriteDirection == -1 ? 0 : 159), y).RotatedBy(npc.rotation) * npc.scale;
        }
        private static float BGEasing(float x)
        {
            return x < 0.5 ? 4 * x * x * x : 1 - MathF.Pow(-2 * x + 2, 3) / 2;
        }
        public override void DrawBehind(NPC npc, int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
            base.DrawBehind(npc, index);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            for (int i = 0; i < 4; i++)
            {
                NPC n = NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, NPCID.PirateShipCannon, npc.whoAmI, ai0: npc.whoAmI, ai1: i);
                npc.ai[i] = n.whoAmI;
            }
        }
        public static Vector2 BGOffset(float BGAmount, Vector2 truePos)
        {
            float x = BGEasing(BGAmount);
            return (truePos - Main.LocalPlayer.Center + new Vector2(0, 500)) * MathHelper.Lerp(0, -0.3f, x);
        }
        public float PartsFraming;
        public float BGTimer;
        public override bool SafePreAI(NPC npc)
        {
            PartsFraming++;
            if (PartsFraming >= 10 * 4)
            {
                PartsFraming = 0;
            }
            float BGAmount = BGTimer;
            if (BGTimer < 1 && npc.ai[0] == 1)
            {
                BGTimer += 0.005f;
            }
            else if (BGTimer > 0)
            {
                BGTimer -= 0.005f;
            }
            npc.hide = false;
            if (BGTimer > 0.1f)
            {
                npc.hide = true;
            }
            npc.ai[0] = 1;
            npc.scale = MathHelper.Lerp(1, 0.5f, BGEasing(BGAmount));
            //npc.spriteDirection = 1;

            VanillaShipAI(npc);
            return false;
        }
        public void VanillaShipAI(NPC npc)
        {
            int num1598 = (int)npc.ai[0];
            npc.TargetClosest(true);
            int num1438 = (int)npc.Center.X / 16 + Math.Sign(npc.velocity.X) * 10;
            int num1439 = (int)(npc.position.Y + (float)npc.height) / 16;
            int num1440 = 0;
            if (Main.tile[num1438, num1439].HasTile && Main.tileSolid[(int)(Main.tile[num1438, num1439].TileType)] && !Main.tileSolidTop[(int)(Main.tile[num1438, num1439].TileType)])
            {
                num1440 = 1;
            }
            else
            {
                while (num1440 < 150 && num1439 + num1440 < Main.maxTilesY)
                {
                    int num1441 = num1439 + num1440;
                    if (Main.tile[num1438, num1441].HasTile && Main.tileSolid[(int)(Main.tile[num1438, num1441].TileType)] && !Main.tileSolidTop[(int)(Main.tile[num1438, num1441].TileType)])
                    {
                        num1598 = num1440;
                        num1440 = num1598 - 1;
                        break;
                    }
                    num1598 = num1440;
                    num1440 = num1598 + 1;
                }
            }
            float num1442 = (float)(num1440 * 16);
            if (num1442 < 350f)
            {
                float num1443 = num1442 - 350f;
                if (num1443 < -4f)
                {
                    num1443 = -4f;
                }
                npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, num1443, 0.05f);
            }
            else if (num1442 > 450f)
            {
                float num1444 = num1442 - 350f;
                if (num1444 > 4f)
                {
                    num1444 = 4f;
                }
                npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, num1444, 0.05f);
            }
            else
            {
                npc.velocity.Y *= 0.95f;
            }
            float num1445 = Main.player[npc.target].Center.X - npc.Center.X;
            if (Math.Abs(num1445) >= 300f && (Math.Abs(npc.velocity.X) < 6f || Math.Sign(npc.velocity.X) != npc.direction))
            {
                 npc.velocity.X += (float)npc.direction * 0.06f;
            }
            npc.rotation = npc.velocity.X * 0.025f;
            npc.spriteDirection = -Math.Sign(npc.velocity.X);
            for (int num1446 = 0; num1446 < 2; num1446 = num1598 + 1)
            {
                if (Main.rand.Next(2) != 0)
                {
                    float BGAmount = BGTimer;
                    Vector2 off = ((npc.Center - Main.LocalPlayer.Center + new Vector2(0, 500)) * MathHelper.Lerp(0, -0.3f, BGEasing(BGAmount)));
                    Vector2 spinningpoint38 = new Vector2((Main.rand.NextFloat() - 0.5f) * (float)(npc.width * npc.scale - 70), (Main.rand.NextFloat() - 0.5f) * 20f + (float)(npc.height * npc.scale / 2) + 10f);
                    double radians32 = (double)npc.rotation;
                    Vector2 vector318 = default(Vector2);
                    Vector2 vector281 = spinningpoint38.RotatedBy(radians32, vector318);
                    Dust dust58 = Main.dust[Dust.NewDust(npc.Center, 0, 0, 228, 0f, 0f, 0, default(Color), 1f)];
                    dust58.position = npc.Center + vector281 + off;
                    dust58.velocity = Vector2.Zero;
                    dust58.noGravity = true;
                    dust58.noLight = true;
                    dust58.fadeIn = 1.5f;
                    dust58.scale = 0.5f * npc.scale;
                }
                num1598 = num1446;
            }
            return;
        }
    }

    public class FlyingDutchmanCannon : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateShipCannon);


        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
        }

        public override void AI(NPC npc)
        {
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npc, npcLoot);

            FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ModContent.ItemType<SecurityWallet>(), 5));
            FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.CoinGun, 50));
            FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.LuckyCoin, 50));
        }
    }
}

