using Spine.Unity;
using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class RhythmContentReferences : MonoBehaviour {
        [Header("Characters and platforms")]
        [SerializeField] private SkeletonAnimation whiteCat;
        [SerializeField] private SkeletonAnimation brownCat;
        [SerializeField] private SpriteRenderer leftPlatform;
        [SerializeField] private SpriteRenderer rightPlatform;

        [Header("Feature roots")]
        [SerializeField] private GameObject selectionRoot;
        [SerializeField] private GameObject tutorialRoot;
        [SerializeField] private GameObject gameplayRoot;

        [Header("Tutorial")]
        [SerializeField] private Transform songChoiceHand;
        [SerializeField] private Transform tutorialLeftHand;
        [SerializeField] private Transform tutorialRightHand;
        [SerializeField] private Transform tutorialLeftArrow;
        [SerializeField] private Transform tutorialRightArrow;

        [Header("Gameplay")]
        [SerializeField] private Collider2D[] songButtons;
        [SerializeField] private SpriteRenderer[] hearts;
        [SerializeField] private SpriteTextRenderer scoreText;
        [SerializeField] private SpriteTextRenderer feedbackText;
        [SerializeField] private RhythmGameController.NoteView[] notePool;

        public SkeletonAnimation WhiteCat => whiteCat;
        public SkeletonAnimation BrownCat => brownCat;
        public SpriteRenderer LeftPlatform => leftPlatform;
        public SpriteRenderer RightPlatform => rightPlatform;
        public GameObject SelectionRoot => selectionRoot;
        public GameObject TutorialRoot => tutorialRoot;
        public GameObject GameplayRoot => gameplayRoot;
        public Transform SongChoiceHand => songChoiceHand;
        public Transform TutorialLeftHand => tutorialLeftHand;
        public Transform TutorialRightHand => tutorialRightHand;
        public Transform TutorialLeftArrow => tutorialLeftArrow;
        public Transform TutorialRightArrow => tutorialRightArrow;
        public Collider2D[] SongButtons => songButtons;
        public SpriteRenderer[] Hearts => hearts;
        public SpriteTextRenderer ScoreText => scoreText;
        public SpriteTextRenderer FeedbackText => feedbackText;
        public RhythmGameController.NoteView[] NotePool => notePool;

        public bool Resolve() {
            return whiteCat != null && brownCat != null && leftPlatform != null && rightPlatform != null
                && selectionRoot != null && tutorialRoot != null && gameplayRoot != null
                && songChoiceHand != null && tutorialLeftHand != null && tutorialRightHand != null
                && tutorialLeftArrow != null && tutorialRightArrow != null
                && songButtons != null && songButtons.Length >= 2 && SongButtonsAreValid()
                && hearts != null && hearts.Length > 0 && HeartsAreValid()
                && scoreText != null && scoreText.Resolve() && feedbackText != null && feedbackText.Resolve()
                && notePool != null && notePool.Length > 0 && NoteViewsAreValid();
        }

        private bool SongButtonsAreValid() {
            for (int index = 0; index < songButtons.Length; index++) {
                if (songButtons[index] == null) {
                    return false;
                }
            }

            return true;
        }

        private bool HeartsAreValid() {
            for (int index = 0; index < hearts.Length; index++) {
                if (hearts[index] == null) {
                    return false;
                }
            }

            return true;
        }

        private bool NoteViewsAreValid() {
            for (int index = 0; index < notePool.Length; index++) {
                if (notePool[index] == null || notePool[index].root == null || notePool[index].renderer == null) {
                    return false;
                }
            }

            return true;
        }
    }
}
