using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Items;

public class SquirrelPawcart : SoulsItem
{
    public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.SquirrelPawcart.KEY;
    public override void SetDefaults()
    {
        Item.mountType = ModContent.MountType<SquirrelPawcartMount>();
        Item.height = 42;
        Item.width = 22;
        Item.rare = ItemRarityID.Blue;
    }
}

public class SquirrelPawcartBuff : ModBuff
{
    public override string Texture => FargoTexture.Content.SquirrelWorkshop.Items.SquirrelPawcartBuff.KEY;
    public override LocalizedText DisplayName => ModContent.GetInstance<SquirrelPawcart>().DisplayName;

    public override LocalizedText Description => Language.GetText("BuffDescription.MinecartLeft");

    public override void SetStaticDefaults()
    {
        BuffID.Sets.BasicMountData[Type] = new BuffID.Sets.BuffMountData()
        {
            mountID = ModContent.MountType<SquirrelPawcartMount>()
        };
    }
}

public class SquirrelPawcartMount : ModMount
{
    public override void SetStaticDefaults()
    {
        MountID.Sets.Cart[Type] = true;
        MountID.Sets.FacePlayersVelocity[Type] = true;

        /*
        Mount.SetAsMinecart(
            MountData,
            ModContent.BuffType<SquirrelPawcartBuff>(),
            MountData.frontTexture

        );
        */

        // FUCK YOU FUCK YOU FUCK YOU FUCK YOU FUCK YOU FUCK YOU FUCK YOU

        MountData.Minecart = true;
        MountData.delegations = new Mount.MountDelegatesData
        {
            MinecartDust = DelegateMethods.Minecart.Sparks
        };
        MountData.spawnDust = DustID.WoodFurniture;
        MountData.buff = ModContent.BuffType<SquirrelPawcartBuff>();
        MountData.extraBuff = ModContent.BuffType<SquirrelPawcartBuff>();
        MountData.heightBoost = 10;
        MountData.flightTimeMax = 0;
        MountData.fallDamage = 1f;
        MountData.runSpeed = 13f;
        MountData.dashSpeed = 13f;
        MountData.acceleration = 0.04f;
        MountData.jumpHeight = 15;
        MountData.jumpSpeed = 5.15f;
        MountData.blockExtraJumps = true;
        MountData.totalFrames = 4;
        MountData.bodyFrame = 3;
        int[] array = new int[MountData.totalFrames];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = 8 - 0 + 0;
        }

        MountData.playerYOffsets = array;
        MountData.xOffset = 1;
        MountData.yOffset = 13 + 0;
        MountData.playerHeadOffset = 14;
        MountData.standingFrameCount = 1;
        MountData.standingFrameDelay = 12;
        MountData.standingFrameStart = 0;
        MountData.runningFrameCount = 4;
        MountData.runningFrameDelay = 12;
        MountData.runningFrameStart = 0;
        MountData.flyingFrameCount = 0;
        MountData.flyingFrameDelay = 0;
        MountData.flyingFrameStart = 0;
        MountData.inAirFrameCount = 0;
        MountData.inAirFrameDelay = 0;
        MountData.inAirFrameStart = 0;
        MountData.idleFrameCount = 0;
        MountData.idleFrameDelay = 0;
        MountData.idleFrameStart = 0;
        MountData.idleFrameLoop = false;
        if (!Main.dedServ)
        {
            MountData.backTexture = Asset<Texture2D>.Empty;
            MountData.backTextureExtra = Asset<Texture2D>.Empty;
            MountData.frontTexture = FargoTexture.Content.SquirrelWorkshop.Items.SquirrelPawcartMount_Front.Asset;
            MountData.frontTextureExtra = Asset<Texture2D>.Empty;
            MountData.textureWidth = 84;
            MountData.textureHeight = 176;
        }
    }
}
