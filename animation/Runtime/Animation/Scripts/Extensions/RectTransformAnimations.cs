using Soso.UI.Animation.Operations.RectTransforms;
using Soso.UI.Core.Types;
using UnityEngine;

namespace Soso.UI.Animation
{
    public static class RectTransformAnimations
    {
        public static AnchorPositionOp AnimateAnchorPosition(this RectTransform transform, Vector2 position, float duration, EASING anim = EASING.Lerp)
        {
            return new AnchorPositionOp(transform, position, duration, anim);
        }
        
        public static SizeDeltaOp AnimateSizeDelta(this RectTransform transform, Vector2 size, float duration, EASING anim = EASING.Lerp)
        {
            return new SizeDeltaOp(transform, size, duration, anim);
        }

    }
}