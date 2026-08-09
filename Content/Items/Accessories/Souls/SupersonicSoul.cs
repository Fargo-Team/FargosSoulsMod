using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.Shoes)]
    public class SupersonicSoul : BaseSoul
    {
        public Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 37));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            if (!Main.dedServ)
                glowTexture = FargoAssets.GetTexture2D("Content/Items/Accessories/Souls", Name + "_ShoesGlow");
        }
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData with { texture = glowTexture.Value, color = Color.White });
            return false;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.value = 750000;
        }
        public static readonly Color ItemColor = new(238, 0, 69);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            AddEffects(player, Item, hideVisual, 0.5f);
        }
        public static void AddEffects(Player player, Item item, bool hideVisual, float moveSpeed = 0.125f)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            player.AddEffect<MasoAeolusFrog>(item);
            player.AddEffect<MasoAeolusFlower>(item);
            //player.AddEffect<ZephyrJump>(item);

            modPlayer.SupersonicSoul = true;

            //calculated to match flight mastery soul, 7.5 same as aeolus
            player.accRunSpeed = player.AddEffect<RunSpeed>(item) ? 15.6f : 7.5f;

            if (player.AddEffect<NoMomentum>(item))
                modPlayer.NoMomentum = true;

            player.moveSpeed += moveSpeed;

            if (player.AddEffect<SupersonicRocketBoots>(item))
            {
                player.rocketBoots = ArmorIDs.RocketBoots.TerrasparkBoots;
                player.vanityRocketBoots = ArmorIDs.RocketBoots.SimpleRocketBoots;
                player.rocketTimeMax = 14;
            }

            player.iceSkate = true;

            //lava waders
            player.waterWalk = true;
            player.fireWalk = true;
            player.lavaImmune = true;
            player.noFallDmg = true;

            //bundle
            if (player.AddEffect<SupersonicJumps>(item))
            {
                player.GetJumpState<SupersonicJump1>().Enable();
                player.GetJumpState<SupersonicJump2>().Enable();
                player.GetJumpState<SupersonicJump3>().Enable();
                player.GetJumpState<SupersonicJump4>().Enable();
            }

            //magic carpet
            if (player.whoAmI == Main.myPlayer && player.AddEffect<SupersonicCarpet>(item))
            {
                player.carpet = true;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncPlayer, number: player.whoAmI);

                if (player.canCarpet)
                {
                    modPlayer.extraCarpetDuration = true;
                }
                else if (modPlayer.extraCarpetDuration)
                {
                    modPlayer.extraCarpetDuration = false;
                    player.carpetTime = 1000;
                }
            }

            //ninja gear
            if (player.AddEffect<SupersonicDashEffect>(item))
                player.dashType = 1;

            if (player.AddEffect<SupersonicClimbing>(item))
                player.spikedBoots = 2;

            player.AddEffect<SupersonicDodge>(item);

            if (player.AddEffect<SupersonicPanic>(item))
                player.panic = true;

            // hallowed pendant
            HallowedPendant.ActiveEffects(player, item);
            // BoC
            //player.AddEffect<DefenseBrainEffect>(item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<AeolusBoots>()
            .AddIngredient<HallowedPendant>()
            .AddIngredient(ItemID.MasterNinjaGear)
            .AddIngredient(ItemID.EoCShield)
            .AddIngredient(ItemID.BrainOfConfusion)
            .AddIngredient(ItemID.FlyingCarpet)
            .AddIngredient(ItemID.HorseshoeBundle)
            .AddRecipeGroup("FargowiltasSouls:AnyPanicNecklace")

            .AddTile<LuminiteOmniforgeTile>()


            .Register();
        }
    }
    // AAAAAAAAAAAAAAAAAAA
    public class RunSpeed : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();

        public override int ToggleItemType => ModContent.ItemType<SupersonicSoul>();
    }
    public class NoMomentum : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();
        public override int ToggleItemType => ModContent.ItemType<SupersonicSoul>();

    }
    public class SupersonicRocketBoots : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();
        public override int ToggleItemType => ItemID.RocketBoots;

    }
    public class SupersonicJumps : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();
        public override int ToggleItemType => ModContent.ItemType<SupersonicSoul>();
        public override bool ExtraJumpEffect => true;
    }
    public class SupersonicCarpet : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();
        public override int ToggleItemType => ItemID.FlyingCarpet;

    }
    public class SupersonicDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();
        public override int ToggleItemType => ModContent.ItemType<SupersonicSoul>();
        public static void AddDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.HasDash = true;
            modPlayer.FargoDash = DashManager.DashType.Supersonic;
        }

        public static void SupersonicDash(Player player, int dir)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            float dashSpeed = 50f;
            player.velocity.X = dashSpeed * dir;

            if (modPlayer.IsDashingTimer < 10)
                modPlayer.IsDashingTimer = 10;
            player.dashDelay = 60;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);

            player.SetCooldown<SupersonicDashEffect>(10);

            for (int i = 1; i <= 2; i++)
            {
                Vector2 ring = new Vector2(16f, 24f) * i;
                for (int l = 0; l < 6 * i; l++)
                {
                    Vector2 spinningpoint = Vector2.UnitY.RotatedBy(l * MathHelper.Pi / (6f * i)) * ring;
                    spinningpoint = spinningpoint.RotatedBy(dir > 0 ? 0 : MathHelper.Pi);
                    Dust d = Dust.NewDustPerfect(player.Center, DustID.SparksMech, newColor: SupersonicSoul.ItemColor, Scale: 2.5f);
                    d.noGravity = true;
                    d.position += spinningpoint;
                    d.velocity = -player.velocity / 3;
                    d.fadeIn = 3.5f;
                    d.shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                }
            }
        }

        public static void WhileDashing(Player player)
        {
            player.velocity.X *= 0.95f; //dash will automatically stop below 10 vel
            //combined with high initial velocity this makes more burstful for postml speed
            //also makes it spammable, but this has no additional effects so thats ok

            player.shadowPos = new Vector2[3]; //try to kill normal dash afterimages

            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 pos = player.Center + (Vector2.UnitY * 8 * i);
                Dust d = Dust.NewDustPerfect(pos, DustID.SparksMech, newColor: SupersonicSoul.ItemColor, Scale: 4);
                d.velocity *= 0;
                d.velocity.X -= player.velocity.X / 2;
                d.noGravity = true;
                d.shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            }
        }
    }
    public class SupersonicDodge : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();

        public override int ToggleItemType => ItemID.BlackBelt;
        public override void PostUpdateEquips(Player player)
        {
            player.FargoSouls().SupersonicDodge = true;
        }
    }
    public class SupersonicClimbing : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();

        public override int ToggleItemType => ItemID.TigerClimbingGear;
    }
    public class SupersonicPanic : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupersonicHeader>();

        public override int ToggleItemType => ItemID.PanicNecklace;
    }


    public class SupersonicJump1 : ExtraJump
    {
        public override Position GetDefaultPosition() => BeforeBottleJumps;
        public override float GetDurationMultiplier(Player player) => 2.5f;
        public override void UpdateHorizontalSpeeds(Player player)
        {
            player.runAcceleration *= 5f;
            player.maxRunSpeed *= 2f;
        }

        public override void OnStarted(Player player, ref bool playSound)
        {
            Vector2 pos = player.gravDir == -1f ? player.Top : player.Bottom;
            for (int l = 0; l < 12; l++)
            {
                Vector2 spinningpoint = -Vector2.UnitY.RotatedBy(l * MathHelper.Pi / 6f) * new Vector2(16f, 24f);
                spinningpoint = spinningpoint.RotatedBy(player.velocity.ToRotation());
                Dust d = Dust.NewDustPerfect(pos, DustID.SparksMech, newColor: SupersonicSoul.ItemColor, Scale: 3);
                d.noGravity = true;
                d.position += spinningpoint;
                d.velocity = -player.velocity * 0.5f;
                d.velocity.Y += 2;
                d.fadeIn = 4;
                d.shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            }

            playSound = false;
            if (!Main.dedServ)
                SoundEngine.PlaySound(FargosSoundRegistry.ElectricOrbShot with { Volume = 0.5f, Pitch = 0.5f }, player.Center);
        }

        public override void ShowVisuals(Player player)
        {
            int offsetY = player.gravDir == -1f ? -12 : player.height - 6;
            Vector2 pos = new Vector2(player.position.X, player.position.Y + offsetY) + player.velocity;
            if (player.miscCounter % 8 > 4 && player.itemAnimation == 0 && ((player.gravDir == 1f && player.velocity.Y < 0f) || (player.gravDir == -1f && player.velocity.Y > 0f)))
                player.ChangeDir(-player.direction);

            Dust d = Dust.NewDustDirect(pos, player.width, 12, DustID.SparksMech, player.velocity.X * 0.03f, player.velocity.Y * 0.03f, newColor: SupersonicSoul.ItemColor, Scale: 3);
            d.noGravity = true;
            d.velocity.Y += 2;
            d.fadeIn = 4;
            d.shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
        }
    }

    public class SupersonicJump2 : SupersonicJump1 { }
    public class SupersonicJump3 : SupersonicJump1 { }
    public class SupersonicJump4 : SupersonicJump1 { }
}