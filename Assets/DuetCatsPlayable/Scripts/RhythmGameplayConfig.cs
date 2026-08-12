using UnityEngine;

namespace DuetCatsPlayable {
    [CreateAssetMenu(menuName = "Duet Cats/Rhythm Gameplay Config", fileName = "RhythmGameplayConfig")]
    public sealed class RhythmGameplayConfig : ScriptableObject {
        [Min(.1f)] public float leadTime = 1.25f;
        [Min(.1f)] public float minimumCatSeparation = 1.5f;
        [Min(0f)] public float platformEdgePadding = .08f;
        [Min(.1f)] public float catFootprintHalfWidthPerScale = .55f;
        [Min(.1f)] public float songChoiceHandTravelDuration = 1.1f;
        [Min(1f)] public float songChoiceHoverScale = 1.08f;
        [Min(.01f)] public float songChoiceScaleResponseDuration = .12f;
        [Min(.1f)] public float dragTutorialTravelDuration = .8f;
        [Min(0f)] public float tutorialHandInwardDistance = 1.05f;
        [Min(0f)] public float tutorialArrowInwardDistance = .55f;
        [Min(.1f)] public float irisCloseDuration = .65f;
        [Min(.1f)] public float catPawnScaleDuration = 1f;
        [Min(0f)] public float catPawnHoldDuration = .85f;
        [Min(.1f)] public float irisOpenDuration = .65f;
        [Min(0f)] public float winAnimationHoldDuration = 2f;
        [Min(0f)] public float loseAnimationHoldDuration = 2f;
        [Min(.1f)] public float irisOpenSize = 2.6f;
        public float mouthHeightFromCatOrigin = 1.3f;
        public float catchRadiusPerCatScale = 1.2f;
    }
}
