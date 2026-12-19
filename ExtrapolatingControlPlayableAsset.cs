using System.ComponentModel;
using UnityEngine.Timeline;

namespace TimelineTools
{
    /// <summary>
    /// Enables Timeline's extrapolation modes on a Control clip so it can hold
    /// the first or last sample of a nested Timeline outside the clip.
    /// </summary>
    [DisplayName("Control Playable Asset With Extrapolation")]
    public sealed class ExtrapolatingControlPlayableAsset : ControlPlayableAsset, ITimelineClipAsset
    {
        ClipCaps ITimelineClipAsset.clipCaps => base.clipCaps | ClipCaps.Extrapolation;
    }
}
