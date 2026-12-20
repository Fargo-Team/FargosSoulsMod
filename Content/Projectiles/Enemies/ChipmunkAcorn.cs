using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Enemies
{
    public class ChipmunkAcorn : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.ProjectileNPC[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true });
        }

        public override void SetDefaults()
        {
            NPC.width = 8;
            NPC.height = 8;
            NPC.damage = 17;
            NPC.defense = 0;
            NPC.lifeMax = 1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.ShowNameOnHover = false;
            NPC.npcSlots = 0;
            NPC.DeathSound = SoundID.Dig;
        }
        public static float Gravity => 0.2f;
        public override void AI()
        {
            if (NPC.noTileCollide && NPC.velocity.Y > 0)
            {
                Tile tile = Framing.GetTileSafely(NPC.Center);
                if (!(tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]))
                {
                    if (NPC.localAI[1]++ > 10)
                        NPC.noTileCollide = false;
                }
            }

            if ((NPC.collideX || NPC.collideY) && !NPC.noTileCollide)
                NPC.StrikeInstantKill();
            NPC.velocity.Y += Gravity;

            NPC.rotation += NPC.velocity.X / 20;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.WoodFurniture, Alpha: 50, Scale: Main.rand.NextFloat(0.75f, 1.25f));
                d.velocity *= 1.5f;
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
            Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BrownMoss, Alpha: 50, Scale: Main.rand.NextFloat(0.6f, 0.8f));
        }

        public override bool? CanFallThroughPlatforms() => true;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D t = TextureAssets.Npc[Type].Value;
            SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (!NPC.IsABestiaryIconDummy)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Color color27 = Color.White * NPC.Opacity * 0.25f;
                    color27 *= (float)(NPCID.Sets.TrailCacheLength[Type] - i) / NPCID.Sets.TrailCacheLength[Type];
                    spriteBatch.Draw(t, NPC.oldPos[i] + NPC.Size / 2 - screenPos + Vector2.UnitY * NPC.gfxOffY, NPC.frame, NPC.GetNPCColorTintedByBuffs(color27), NPC.oldRot[i], t.Size() / 2, NPC.scale, effects, 0);
                }
                FargoSoulsUtil.DrawGlow(TextureAssets.Npc[Type], NPC.Center, NPC.rotation, NPC.scale, NPC.GetAlpha(Color.Beige * 0.3f), 2, source: NPC.frame, spriteDir: (int)effects);
            }
            spriteBatch.Draw(t, NPC.GetDrawPosition(), NPC.frame, NPC.GetNPCColorTintedByBuffs(drawColor), NPC.rotation, t.Size() / 2, NPC.scale, effects, 0);

            return false;
        }
    }
}