using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Graphics;
using Terraria.Graphics.Capture;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class HallowSword : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);
        private Vector2 mousePos;
        private int syncTimer;

        public Vector2 handlePos = Vector2.Zero;
        private int HitsLeft = 0;
        public int SlashCDMax = 60 * 2;
        public const int MaxDistance = 300;
        public bool Reflected = false;
        ref float SlashCD => ref Projectile.ai[1];

        ref float SlashRotation => ref Projectile.localAI[0];
        ref float SlashArc => ref Projectile.localAI[1];
        ref float Action => ref Projectile.localAI[2];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("HallowSword");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            //ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.CloneDefaults(ProjectileID.EmpressBlade);
            AIType = -1;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minion = true;
            Projectile.timeLeft = 18000;
            Projectile.minionSlots = 0;
            Projectile.hide = false;

            Projectile.scale = 1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(mousePos.X);
            writer.Write(mousePos.Y);
            writer.Write(Action);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Vector2 buffer;
            buffer.X = reader.ReadSingle();
            buffer.Y = reader.ReadSingle();
            float actionBuffer = reader.ReadSingle();
            if (Projectile.owner != Main.myPlayer)
            {
                mousePos = buffer;
                Action = actionBuffer;
            }
        }

        //actions:
        //0: idle
        //1: slashing
        //2: recovering
        public override void AI()
        {
            if (handlePos == Vector2.Zero)
            {
                handlePos = Projectile.position + Vector2.UnitY * Projectile.height;
            }
            Player player = Main.player[Projectile.owner];

            if (player.whoAmI == Main.myPlayer && (player.dead || !player.HasEffect<AncientHallowMinion>()))
            {
                Projectile.Kill();
                return;
            }

            //why does this exist if it's instantly cleared?????
            //List<int> ai156_blacklistedTargets = new();

            DelegateMethods.v3_1 = Color.Transparent.ToVector3();
            Point point2 = Projectile.Center.ToTileCoordinates();
            DelegateMethods.CastLightOpen(point2.X, point2.Y);

            Position(player);

            if (Action == 1)
            {
                Action = 2;
            }
            if (Action == 2)
            {
                Recover(player);
            }

            if (CheckRightClick(player) && SlashCD <= 0 && Projectile.owner == Main.myPlayer)
            {
                Action = 22;
                Projectile.netUpdate = true;
            }
            if (Action == 22)
            {
                HitsLeft = 10;
                Slash(player);
                Projectile.netUpdate = true;
            }
            //ai156_blacklistedTargets.Clear();

            if (Projectile.TryGetOwner(out Player owner))
            {
                Projectile.originalDamage = AncientHallowEnchant.BaseDamage(owner);
            }
        }
        private void Position(Player player)
        {
            const int offsetX = 50;
            Vector2 offset = Vector2.UnitX * offsetX * Projectile.scale * GetSide(player) + Vector2.UnitY * 0;

            if (player.whoAmI == Main.myPlayer)
            {
                mousePos = MousePos(player);

                if (++syncTimer > 20)
                {
                    syncTimer = 0;
                    Projectile.netUpdate = true;
                }
            }


            Vector2 desiredPos = mousePos + offset;
            handlePos = Vector2.Lerp(handlePos, desiredPos, 0.5f);

            Vector2 desiredCenter = handlePos;
            //Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, Main.MouseWorld, Projectile.velocity, 1f, 1f);
            Projectile.velocity = (desiredCenter - Projectile.Center) / 3;

            if (Action == 0)
            {
                Projectile.rotation = Wobble();
            }
        }
        private float Wobble()
        {
            const int resist = 200;
            if (Projectile.velocity.ToRotation() > MathHelper.Pi)
            {
                return 0f - MathHelper.Pi * Projectile.velocity.X / resist;
            }
            else
            {
                return 0f + MathHelper.Pi * Projectile.velocity.X / resist;
            }
        }
        private void Slash(Player player)
        {
            Action = 1;
            Projectile.knockBack = 3;
            SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
            SlashRotation = Projectile.rotation;
            Projectile.rotation -= GetSide(player) * MathHelper.Pi * 0.9f;
            SlashArc = (Projectile.rotation - SlashRotation + MathHelper.Pi + MathHelper.TwoPi) % MathHelper.TwoPi - MathHelper.Pi;

            for (int i = 0; i < Projectile.localNPCImmunity.Length; i++)
            {
                Projectile.localNPCImmunity[i] = 0;
            }
            Reflected = false;
            if (!player.HasBuff<HallowCooldownBuff>())
            {
                Reflect(Projectile);
            }
            SlashCDMax = Reflected ? 60 * 2 : 60;
            SlashCD = SlashCDMax;
        }
        private void Recover(Player player)
        {
            if (SlashCD <= SlashCDMax - 10)
            {
                float desiredRot = Wobble();
                RotateTowards(desiredRot, 2f / ((float)SlashCD / SlashCDMax));
            }
            if (SlashCD > 0)
            {
                SlashCD--;
                if (SlashCD <= 0)
                {
                    Action = 0;
                }
            }
        }
        private void RotateTowards(float rotToAlignWith, float speed)
        {
            Vector2 PV = rotToAlignWith.ToRotationVector2();
            Vector2 LV = Projectile.rotation.ToRotationVector2();
            float anglediff = (float)Math.Atan2(PV.Y * LV.X - PV.X * LV.Y, LV.X * PV.X + LV.Y * PV.Y); //real
                                                                                                         //change rotation towards target
            Projectile.rotation = Projectile.rotation.ToRotationVector2().RotatedBy(Math.Sign(anglediff) * Math.Min(Math.Abs(anglediff), speed * MathHelper.Pi / 180)).ToRotation();
        }
        private int GetSide(Player player)
        {
            return -Math.Sign(MousePos(player).X - player.Center.X);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Player player = Main.player[Projectile.owner];
            if (player == null || !player.active || player.dead || HitsLeft <= 0)
            {
                return false;
            }
            int width = TextureAssets.Projectile[Type].Value.Width;
            int height = TextureAssets.Projectile[Type].Value.Height;
            if (Action != 1)
            {
                return false;
            }
            if (projHitbox.ClosestPointInRect(handlePos).Distance(handlePos) > width * Projectile.scale) //optimization, don't do any laser checks if too far away
            {
                return false;
            }
            const int CollisionChecks = 25; //maybe excessive
            for (int i = 0; i < CollisionChecks; i++)
            {
                float frac = (float)i / CollisionChecks;
                float angle = SlashRotation + SlashArc * frac - MathHelper.PiOver2;
                float num6 = 0f;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), handlePos, handlePos + angle.ToRotationVector2() * width * Projectile.scale, height * Projectile.scale, ref num6))
                {
                    HitsLeft--;
                    return true;
                }
            }
            return false;
        }

        private void Reflect(Projectile sword)
        {
            Player player = Main.player[sword.owner];
            if (player == null || !player.active)
            {
                return;
            }
            int damageCap = player.FargoSouls().ForceEffect<AncientHallowEnchant>() ? 200 : 150;

            foreach (Projectile p in Main.projectile.Where(p => p.active && p.hostile && p.damage > 0 && FargoSoulsUtil.CanDeleteProjectile(p) && p.damage <= damageCap && sword.Colliding(sword.Hitbox, p.Hitbox)))
            {
                SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/parrynmuse"), p.Center);
                Reflected = true;
                p.FargoSouls().Reflected = true;
                p.hostile = false;
                p.friendly = true;
                player.AddBuff(ModContent.BuffType<HallowCooldownBuff>(), 60 * 15);
                p.owner = sword.owner;
                p.damage = (int)(sword.damage * 1.5f);
                p.DamageType = sword.DamageType;
                const int speed = 30;
                Vector2 targetVel = Vector2.Normalize(-p.velocity) * speed; //by default, reverse velocity
                NPC targetNPC = p.GetSourceNPC();
                if (!(targetNPC != null && targetNPC.active && !targetNPC.townNPC)) //if cannot find source npc, send towards closest npc instead
                {
                    int target = p.FindTargetWithLineOfSight(800);
                    targetNPC = Main.npc[target];
                }
                if (targetNPC != null && targetNPC.active && !targetNPC.townNPC) //check if found any of the above npc checks, if so, send towards the npc
                {
                    targetVel = Vector2.Normalize(targetNPC.Center - p.Center) * speed;
                }
                p.velocity = targetVel;
                // Don't know if this will help but here it is
                p.netUpdate = true;

            }

        }
        private Vector2 MousePos(Player player)
        {
            return player.Center + player.Center.SafeDirectionTo(Main.MouseWorld) * Math.Min((Main.MouseWorld - player.Center).Length(), MaxDistance);
        }
        private bool CheckRightClick(Player player)
        {
            return player.controlUseTile && !player.tileInteractionHappened && !player.mouseInterface && !CaptureManager.Instance.Active && !Main.HoveringOverAnNPC
                && !Main.SmartInteractShowingGenuine && PlayerInput.Triggers.Current.MouseRight;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 vector = Projectile.Center - Main.screenPosition;
            Texture2D value = TextureAssets.Projectile[Type].Value;
            Texture2D glowValue = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/Minions", Name + "_glow").Value;

            vector += (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * value.Width * Projectile.scale / 2;
            Vector2 origin = value.Size() / 2f;
            float scale = Projectile.scale;
            float rot = Projectile.rotation - MathHelper.PiOver2;

            const float slashTime = 5;
            float fade = (float)(SlashCD + slashTime - SlashCDMax) / slashTime;
            Color fadeColor = Color.Lerp(Color.Transparent, Color.Silver with { A = 0 }, fade);
            if (Action == 2 && SlashCD >= SlashCDMax - slashTime)
            {
                const int SlashImages = 100; //lol
                for (int i = 0; i < SlashImages; i++)
                {
                    float frac = 1 - (float)i / SlashImages;
                    float angle = SlashRotation + SlashArc * frac;
                    Vector2 imagePos = Projectile.Center - Main.screenPosition + (angle - MathHelper.PiOver2).ToRotationVector2() * value.Width * Projectile.scale / 2;
                    float imageRot = angle - MathHelper.PiOver2;
                    Color imageColor = Color.Lerp(Color.Transparent, fadeColor, frac);
                    Main.EntitySpriteDraw(glowValue, imagePos, null, imageColor, imageRot, origin, scale, SpriteEffects.None, 0);
                }
            }
            Main.EntitySpriteDraw(value, vector, null, lightColor, rot, origin, scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(glowValue, vector, null, Color.White * Projectile.Opacity * Math.Max(fade, 0.6f), rot, origin, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}