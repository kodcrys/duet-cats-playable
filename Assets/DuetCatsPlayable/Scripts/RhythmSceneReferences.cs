using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class RhythmSceneReferences : MonoBehaviour {
        [Header("Camera and audio")]
        public Camera gameCamera;
        public AudioSource music;

        [Header("Layout factory")]
        public Transform layoutRoot;
        public GameObject portraitLayoutPrefab;
        public GameObject landscapeLayoutPrefab;

        [Header("Shared transition")]
        public GameObject transitionRoot;
        public SpriteRenderer irisOverlay;
        public SpriteRenderer transitionCatPawn;

        [Header("Shared sprites")]
        public Sprite fullHeart;
        public Sprite emptyHeart;
        public Sprite whiteNormalNote;
        public Sprite whiteStrongNote;
        public Sprite brownNormalNote;
        public Sprite brownStrongNote;
    }
}
