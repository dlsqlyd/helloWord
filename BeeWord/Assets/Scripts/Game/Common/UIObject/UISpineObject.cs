#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using Spine.Unity;

namespace Slot.Game
{
    public class UISpineObject : MonoBehaviour
    {
        public GameObject shadow;
        public SkeletonGraphic skeletonGraphic;

        public void SetShadowActive(bool value)
        {
            if (shadow != null)
                shadow.SetActive(value);
        }

        public void SetAnimation(int trackIndex, string animationName, bool loop)
        {
            skeletonGraphic.AnimationState.SetAnimation(trackIndex, animationName, loop);
        }

        public void AddAnimation(int trackIndex, string animationName, bool loop, float delay)
        {
            //skeletonGraphic.AnimationState.AddAnimation(trackIndex, animationName, loop, delay);
        }

        public void AddEvent(Spine.AnimationState.TrackEntryEventDelegate eventDelegate)
        {
            //if (eventDelegate == null) return;
            //skeletonGraphic.AnimationState.Event -= eventDelegate;
            //skeletonGraphic.AnimationState.Event += eventDelegate;
        }
    }
}
#endif  // [disabled]
