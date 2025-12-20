using System;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.BloodMoon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Buffs
{
    public class FusedBomb : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Buffs", Name);
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 40;
            Projectile.tileCollide = false;
        }

        public int BuffTimer;
        public int BuffTimerMax;
        ref float Playerowner => ref Projectile.ai[0];
        ref float Npcowner => ref Projectile.ai[1];
        public override void OnSpawn(IEntitySource source)
        {
            if (Playerowner != -1)
            {
                for (int i = 0; i < Player.MaxBuffs; i++)
                {
                    int type = Main.player[(int)Playerowner].buffType[i];
                    if (type > 0 && type == ModContent.BuffType<FusedBuff>())
                        BuffTimerMax = Main.player[(int)Playerowner].buffTime[i];
                }
            }
        }
        public override void AI()
        {
            Entity owner = GetOwner();
            if (owner == null)
            {
                Projectile.Kill();
                return;
            }
            if (BuffTimer <= 2 || !owner.active || (owner is Player p && !p.Alive()))
            {
                Projectile.Kill();
                KillDebuff(owner, Projectile);
                return;
            }

            float ratio = (float)Math.Abs(BuffTimer - BuffTimerMax) / (float)BuffTimerMax;
            Projectile.timeLeft = 2;
            Projectile.Center = owner.Top - 30f * Vector2.UnitY;

            //diffuse if wet or exposed to rain
            if ((owner.wet || (Main.raining && Main.raining && owner.position.Y < Main.worldSurface * 16 
                && Framing.GetTileSafely(owner.Center).WallType == WallID.None)) && ratio > 0.05f)
            {
                Projectile.ai[2] = 1;
                Projectile.Kill();
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Item151 with { Pitch = 0.5f }, Projectile.Center);
                    for (int i = 0; i <= 12; i++)
                    {
                        Vector2 vel = Main.rand.NextVector2Circular(4, 4);
                        Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + vel, vel, 99);
                    }
                }
                return;
            }

            if (BuffTimer < 600)
            {
                if (BuffTimer % 10 > 5)
                    Projectile.scale = MathHelper.Lerp(Projectile.scale, 0.5f, 0.2f * ratio);
                else Projectile.scale = MathHelper.Lerp(Projectile.scale, 1.5f, 0.2f * ratio);
            }
            else
            {
                float num395 = (Main.mouseTextColor / 200f - 0.35f) * 0.2f;
                Projectile.scale = num395 + 0.95f;
                if (BuffTimer == 600)
                    Projectile.scale = 1;
            }

            if (BuffTimer % 2 == 0)
            {
                Vector2 pos = new(Projectile.Top.X + 4, Projectile.Top.Y - 2);
                Dust f = Dust.NewDustDirect(pos, 0, 0, DustID.Torch, Projectile.velocity.X * 0.4f, Projectile.velocity.Y * 0.4f);
                f.velocity.Y -= 0.5f + 2.5f * ratio;
                f.velocity *= 1f + 3f * ratio;
                f.scale = 0.5f + 2f * ratio;
            }
            //Main.NewText($"{FargoSoulsUtil.SineInOut(ratio)}, {ratio}");
        }

        public void KillDebuff(Entity owner, Projectile projectile)
        {
            if (owner is Player p)
            {
                p.ClearBuff(ModContent.BuffType<FusedBuff>());
                p.FargoSouls().FusedSpawnedBomb = false;
            }
            else if (owner is NPC n)
            {
                int i = n.FindBuffIndex(ModContent.BuffType<FusedBuff>());
                if (i != -1)
                    n.DelBuff(i);
            }
        }

        public Entity GetOwner()
        {
            Entity owner = null;
            if (Playerowner != -1)
            {
                owner = Main.player[(int)Playerowner];
                for (int i = 0; i < Player.MaxBuffs; i++)
                {
                    int type = Main.player[(int)Playerowner].buffType[i];
                    if (type > 0 && type == ModContent.BuffType<FusedBuff>())
                    {
                        BuffTimer = Main.player[(int)Playerowner].buffTime[i];
                        break;
                    }
                }
            }
            else if (Npcowner != -1)
            {
                owner = Main.npc[(int)Npcowner];
                for (int i = 0; i < NPC.maxBuffs; i++)
                {
                    int type = Main.npc[(int)Npcowner].buffType[i];
                    if (type > 0 && type == ModContent.BuffType<FusedBuff>())
                    {
                        BuffTimer = Main.npc[(int)Npcowner].buffTime[i];
                        break;
                    }
                }
            }
            return owner;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            Color color = Color.White;
            if (BuffTimer < 300)
            {
                color = Color.Lerp(Color.Red, Color.White, 0.2f);
                if (BuffTimer % 10 > 5)
                    color = Color.Lerp(Color.White, Color.Red, 0.2f);
            }
            return color * Projectile.Opacity;
        }

        public override void OnKill(int timeLeft)
        {
            KillDebuff(GetOwner(), Projectile);
            if (FargoSoulsUtil.HostCheck && Projectile.ai[2] == 0)
            {
                if (Playerowner != -1)
                {
                    Player player = Main.player[(int)Playerowner];
                    player.immune = false;
                    player.immuneTime = 0;
                    int damage = (int)(Math.Max(player.statLife, player.statLifeMax) * 2.0 / 3.0);
                    // TODO: 1.4.4 porting: I have no idea what previous falses were
                    LocalizedText DeathText = Language.GetText("Mods.FargowiltasSouls.DeathMessage.Fused");
                    player.Hurt(PlayerDeathReason.ByCustomReason(DeathText.ToNetworkText(player.name)), damage, 0, dodgeable: false);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FusedExplosion>(), damage, 12f, Main.myPlayer);
                }
                else
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FusedExplosion>(), 400, 12f, Main.myPlayer);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}