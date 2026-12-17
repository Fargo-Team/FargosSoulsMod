using FargowiltasSouls.Common.Utilities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.CameraModifiers;

namespace FargowiltasSouls.Common.Graphics.Camera;

public class PanCameraChainModifier : ICameraModifier
{
    public record PanCameraEvent
    {
        public Vector2 TargetPosition;
        public int DurationTowards;
        public int DurationHold;
        public Func<float, float> PanTowardsEasingFunction = Easing.InOutSine;
        public int ID;

        /// <summary>
        /// The total duration of this camera pan event.
        /// </summary>
        public int TotalDuration => DurationTowards + DurationHold;
    }

    private static Vector2 _centerOffset => new Vector2(-Main.screenWidth * 0.5f, -Main.screenHeight * 0.5f);

    public Queue<PanCameraEvent> Events = [];
    public PanCameraEvent? CurrentPanEvent = null;

    private Vector2? _previousCameraPosition;
    private float _localTimer = -1f;
    private int _maxCameraEventID = 0;

    public string UniqueIdentity => "Fargo's Souls - Camera Modifier - Pan Camera";
    public bool Finished => false;

    public void QueueCameraPanEvent(Vector2 targetPosition, int durationTowards, int durationHold, Func<float, float>? easingFunction = null)
    {
        int currentID = Events.Count;
        PanCameraEvent cameraEvent = new()
        {
            TargetPosition = targetPosition,
            DurationTowards = durationTowards,
            DurationHold = durationHold,
            PanTowardsEasingFunction = easingFunction ?? Easing.InOutSine,
            ID = currentID
        };

        _maxCameraEventID = cameraEvent.ID;
        Events.Enqueue(cameraEvent);
    }

    public void Update(ref CameraInfo cameraInfo)
    {
        if (_localTimer <= -1f)
        {
            if (Events.Count <= 0)
            {
                CurrentPanEvent = null;
                _previousCameraPosition = null;
                return;
            }

            //Main.NewText(cameraInfo.CameraPosition);
            if (Events.TryDequeue(out var panEvent))
            {
                CurrentPanEvent = panEvent;
                _localTimer++;
            }

            if (_previousCameraPosition != null)
                cameraInfo.CameraPosition = _previousCameraPosition.Value + _centerOffset;
        }
        else
        {
            if (_localTimer <= CurrentPanEvent?.DurationTowards)
            {
                float interpolant = Utils.GetLerpValue(0, CurrentPanEvent.DurationTowards, _localTimer, true);
                Vector2 startingPosition = cameraInfo.OriginalCameraPosition;
                if (_previousCameraPosition.HasValue)
                    startingPosition = _previousCameraPosition.Value + _centerOffset;
                cameraInfo.CameraPosition = Vector2.Lerp(startingPosition, CurrentPanEvent.TargetPosition + _centerOffset, CurrentPanEvent.PanTowardsEasingFunction(interpolant));
            }
            else
            {
                if (CurrentPanEvent != null)
                    cameraInfo.CameraPosition = CurrentPanEvent.TargetPosition + _centerOffset;
            }

            _localTimer++;
            if (_localTimer >= CurrentPanEvent?.TotalDuration || CurrentPanEvent == null)
            {
                // Return the camera automatically on the last pan event.
                if (CurrentPanEvent?.ID == _maxCameraEventID && Events.Count <= 0)
                    Main.SetCameraLerp(0.08f, 45);

                _previousCameraPosition = CurrentPanEvent?.TargetPosition;
                _localTimer = -1f;
            }
        }
    }

    public void Reset()
    {
        if (Events.Count > 0)
            Events.Clear();

        CurrentPanEvent = null;
        _localTimer = -1f;
        _maxCameraEventID = 0;
        _previousCameraPosition = null;
    }
}
