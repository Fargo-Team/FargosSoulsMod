// Camera zooming functionality, including ZoomIn and ZooOut functions, taken from Luminance.
// License: https://github.com/LucilleKarma/Luminance/blob/main/LICENSE
// Full notice in this project's LICENSE.md file.

using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Graphics;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Camera;

public class CameraSystem : ModSystem
{
    public static PanCameraChainModifier PanCameraChain = new();
    public static SlideCameraModifier SlideCamera = new();
    public static float Zoom { get; private set; }

    /// <summary>
    /// Creates a screenshake effect at a specified position.
    /// </summary>
    /// <param name="impactPosition">The impact position of the shake.</param>
    /// <param name="strength">The strength of the shake.</param>
    /// <param name="shakeTime">How long the shake should last in frames.</param>
    /// <param name="direction">What direction the screen is allowed to shake towards. Defaults to any random direction if left null.</param>
    /// <param name="vibrationCyclesPerSecond">How many vibrations the shake makes per second. Higher values will result in quicker shifts in the camera position. <br/> 
    /// Defaults to 5.</param>
    /// <param name="distanceFallOff">The distance at which this shake effect begins to fall off at. <br/>
    /// Defaults to <b><c>2000 pixels</c></b> in distance. <br/> 
    /// Set this to <b><c>-1</c></b> to have no falloff at all.</param>
    /// <param name="uniqueIdentifier">A unique identifier for this shake. By default, vanilla removes Camera Modifiers with the same identifier as another which is already active. <br/> 
    /// Defaults to <i><b>"Fargo's Souls - Camera Modifier - Screenshake"</b></i></param>
    public static void StartScreenshake(Vector2 impactPosition, float strength, int shakeTime, Vector2? direction = null, float vibrationCyclesPerSecond = 10f, float distanceFallOff = 2000f, string? uniqueIdentifier = null)
    {
        if (ClientConfig.Instance.ScreenshakeStrength <= 0f || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        float adjustedStrength = strength * ClientConfig.Instance.ScreenshakeStrength;
        ShakeCameraModifier shake = new(impactPosition, adjustedStrength, vibrationCyclesPerSecond, shakeTime, direction, distanceFallOff, uniqueIdentifier);
        Main.instance.CameraModifiers.Add(shake);
    }

    /// <summary>
    /// Creates a screenshake effect which doesn't have any distance falloff and is unaffected by other active screenshake instances.
    /// </summary>
    /// <param name="strength">The strength of the shake.</param>
    /// <param name="shakeTime">How long the shake should last in frames.</param>
    /// <param name="direction">What direction the screen is allowed to shake towards. Defaults to any random direction if left null.</param>
    /// <param name="vibrationCyclesPerSecond">How many vibrations the shake makes per second. Higher values will result in quicker shifts in the camera position. <br/> 
    /// Defaults to 5.</param>
    public static void StartUniversalScreenshake(float strength, int shakeTime, Vector2? direction = null, float vibrationCyclesPerSecond = 5f)
    {
        if (ClientConfig.Instance.ScreenshakeStrength <= 0f || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        string identifier = "Fargo's Souls - Camera Modifier - Universal Screenshake";
        StartScreenshake(Main.LocalPlayer.Center, strength, shakeTime, direction, vibrationCyclesPerSecond, -1f, identifier);
    }

    /// <summary>
    /// Queues an event that'll pan the camera over to a specified location. <br/>
    /// Queue multiple events to create a chain of camera pans. <br/>
    /// The camera will automatically slide back to the player's position after all events are done.
    /// </summary>
    /// <param name="targetPosition">The position to pan over to.</param>
    /// <param name="durationTowards">How long the camera takes to pan over to the target location.</param>
    /// <param name="durationHold">How long the camera stays holding on its target position.</param>
    /// <param name="easingFunction">An optional easing function that controls how the camera moves when panning to the target location.</param>
    public static void QueueCameraPanEvent(Vector2 targetPosition, int durationTowards, int durationHold, Func<float, float>? easingFunction = null, bool clearPreviousQueue = false)
    {
        if (!ClientConfig.Instance.AllowCameraEffects || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        if (clearPreviousQueue)
            PanCameraChain.Reset();
        PanCameraChain.QueueCameraPanEvent(targetPosition, durationTowards, durationHold, easingFunction);
    }
    
    /// <summary>
    /// Slides the camera between the player and a specified location based on the current movement progrss from 0-1.
    /// </summary>
    /// <param name="targetPosition">the target location to move towards.</param>
    /// <param name="progress">How far along the camera has moved between the player and its destinaton. Try to keep this between 0 and 1.</param>
    /// <param name="easingFunction">An optional easing function which controls how the camera moves between its two positions.</param>
    public static void SlideCameraToPosition(Vector2 targetPosition, float progress, Func<float, float>? easingFunction = null)
    {
        if (!ClientConfig.Instance.AllowCameraEffects || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        SlideCamera.LockPosition = targetPosition;
        SlideCamera.MoveProgress = progress;
        SlideCamera.EasingFunction = easingFunction ?? Easing.InOutSine;
    }

    /// <summary>
    /// Zooms in the camera by a specified amount. <br/>
    /// 0 gives no change, 1 gives 2x zoom, 2 gives 3x, and so on.
    /// </summary>
    public static void ZoomIn(float zoom)
    {
        if (!ClientConfig.Instance.AllowCameraEffects || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        if (zoom < 0f)
            zoom = 0f;
        Zoom = zoom;
    }

    /// <summary>
    /// Zooms in the camera by a specified amount. <br/>
    /// 0 gives no change, 1 gives 0.5x zoom, 2 gives 0.333x, and so on.
    /// </summary>
    public static void ZoomOut(float zoom)
    {
        if (!ClientConfig.Instance.AllowCameraEffects || Main.dedServ || Main.gamePaused || Main.gameMenu)
            return;

        if (zoom < 0f)
            zoom = 0f;
        Zoom = 1f / (zoom + 1f) - 1f;
    }

    public override void OnWorldLoad()
    {
        Zoom = 0f;
        PanCameraChain.Reset();
        SlideCamera.Reset();
    }

    public override void OnWorldUnload()
    {
        Zoom = 0f;
        PanCameraChain.Reset();
        SlideCamera.Reset();
    }

    public override void ModifyScreenPosition()
    {
        if (!ClientConfig.Instance.AllowCameraEffects || Main.dedServ)
            return;

        Main.instance.CameraModifiers.Add(PanCameraChain);
        Main.instance.CameraModifiers.Add(SlideCamera);
    }

    public override void PreUpdateEntities()
    {
        // Reset stuff.
        if (!Main.gamePaused && !Main.dedServ && ClientConfig.Instance.AllowCameraEffects)
        {
            Zoom -= 1 / 30f;
            Zoom = MathHelper.Clamp(Zoom, 0f, 1f);

            if (SlideCamera.MoveProgress > 0f)
            {
                SlideCamera.MoveProgress -= 1 / 45f;
                SlideCamera.MoveProgress = MathHelper.Clamp(SlideCamera.MoveProgress, 0f, 1f);
            }
            else
            {
                SlideCamera.Reset();
            }
        }
    }

    public override void ModifyTransformMatrix(ref SpriteViewMatrix Transform)
    {
        if (ClientConfig.Instance.AllowCameraEffects)
            Transform.Zoom *= 1f + Zoom;
    }
}
