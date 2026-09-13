using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class CorpseFlower : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons", Name);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 46;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.sentry = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y > 0f)
                Projectile.velocity.Y = 0f;

            return false;
        }

        private NPC FindClosestOnSide(bool left)
        {
            NPC closest = null;
            float best = 240f; // max dist

            foreach (NPC n in Main.ActiveNPCs)
            {
                if (!n.CanBeChasedBy())
                    continue;
                bool isLeft = n.Center.X < Projectile.Center.X;
                if (isLeft != left)
                    continue;
                float dist = n.Distance(Projectile.Center);
                if (dist < best && Collision.CanHitLine(Projectile.Center, 0, 0, n.Center, 0, 0))
                {
                    best = dist;
                    closest = n;
                }
            }
            return closest;
        }

        private int PickAttack(out NPC target)
        {
            NPC left = FindClosestOnSide(true);
            NPC right = FindClosestOnSide(false);

            if (left != null && right != null)
            {
                bool useRight = Projectile.ai[0] == 1;
                Projectile.ai[0] = useRight ? 2 : 1;
                target = useRight ? right : left;
                return useRight ? 2 : 1;
            }
            if (left != null)
            {
                Projectile.ai[0] = 1;
                target = left;
                return 1;
            }
            if (right != null)
            {
                Projectile.ai[0] = 2;
                target = right;
                return 2;
            }

            target = null;
            return 0;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            Projectile.velocity.Y += 0.2f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
            if (Projectile.localAI[1] > 0)
                Projectile.localAI[1]--;

            int state = (int)Projectile.ai[1];

            if (state == 0)
            {
                int column = PickAttack(out NPC target);

                if (column != 0)
                {
                    Projectile.ai[1] = column;
                    Projectile.localAI[0] = target.whoAmI + 1;
                    Projectile.frame = 0;
                    Projectile.frameCounter = 0;
                    Projectile.localAI[1] = 6;
                }
                else if (++Projectile.frameCounter >= 10)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
                }
            }
            else
            {
                int npcIndex = (int)Projectile.localAI[0] - 1;
                NPC target = npcIndex >= 0 && npcIndex < Main.maxNPCs && Main.npc[npcIndex].active ? Main.npc[npcIndex] : null;

                if (++Projectile.frameCounter >= 8)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame == 1 && target != null)
                    {
                        bool targetIsLeft = target.Center.X < Projectile.Center.X;
                        Vector2 spawnPosition = Projectile.Center + (targetIsLeft ? new Vector2(-15f, -9f) : new Vector2(13f, -10f));
                        Vector2 destination = target.Center;
                        Vector2 velocity = (destination - spawnPosition).SafeNormalize(Vector2.UnitY) * 4f;
                        if (Projectile.owner == Main.myPlayer)
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPosition, velocity, ModContent.ProjectileType<PollenProjectile>(), Projectile.damage, 0.5f, Projectile.owner, destination.X, destination.Y);
                        for (int i = 0; i < 6; i++)
                        {
                            Dust d = Dust.NewDustPerfect(spawnPosition, DustID.CorruptPlants);
                            if (!Main.rand.NextBool(3))
                                d.noGravity = true;
                            else d.scale *= 0.6f;
                            d.velocity += velocity / 3f;
                        }
                        SoundEngine.PlaySound(SoundID.Item66 with { Pitch = 1.5f, Volume = 0.6f }, Projectile.Center);
                    }

                    if (Projectile.frame >= 4)
                    {
                        Projectile.frame = 0;
                        int column = PickAttack(out NPC nextTarget);

                        if (column != 0)
                        {
                            Projectile.ai[1] = column;
                            Projectile.localAI[0] = nextTarget.whoAmI + 1;
                            Projectile.localAI[1] = 6;
                        }
                        else
                        {
                            Projectile.ai[1] = 0;
                            Projectile.localAI[0] = 0;
                        }
                    }
                }
            }
            if (Vector2.Distance(owner.Center, Projectile.Center) > 2000)
                Projectile.Kill();

            float targetStretch = Projectile.ai[1] != 0 && Projectile.localAI[1] > 0 ? 0.12f : 0f;
            Projectile.localAI[2] = MathHelper.Lerp(Projectile.localAI[2], targetStretch, 0.2f);
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D flowerTexture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D potTexture = FargoAssets.GetTexture2D("Content/Projectiles/Weapons", Name + "Pot").Value;

            int frameHeight = flowerTexture.Height / Main.projFrames[Projectile.type];
            int frameWidth = flowerTexture.Width / 3;
            int column = (int)Projectile.ai[1];

            Rectangle rectangle = new(column * frameWidth, Projectile.frame * frameHeight, frameWidth, frameHeight);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 scale = new(Projectile.scale + Projectile.localAI[2], Projectile.scale);
            Vector2 offset = Vector2.Zero;

            if (column != 0 && Projectile.localAI[1] > 0)
            {
                int npcIndex = (int)Projectile.localAI[0] - 1;

                NPC target = npcIndex >= 0 && npcIndex < Main.maxNPCs && Main.npc[npcIndex].active ? Main.npc[npcIndex] : null;
                if (target != null)
                {
                    float direction = target.Center.X < Projectile.Center.X ? -1f : 1f;
                    offset.X = direction.NonZeroSign() * (Projectile.localAI[2] * 30);
                }
            }
            Main.EntitySpriteDraw(flowerTexture, Projectile.Center + offset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, scale, SpriteEffects.None);
            Main.EntitySpriteDraw(potTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}