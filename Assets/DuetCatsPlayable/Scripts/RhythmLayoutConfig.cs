using UnityEngine;

namespace DuetCatsPlayable {
    [CreateAssetMenu(menuName = "Duet Cats/Rhythm Layout Config", fileName = "RhythmLayoutConfig")]
    public sealed class RhythmLayoutConfig : ScriptableObject {
        [Header("Camera")]
        public Vector2 designSize = new Vector2(7.2f, 12.8f);
        [Min(0f)] public float cameraPadding;
        [Min(0f)] public float noteSpawnPadding = .25f;

        [Header("Content offsets")]
        public Vector3 stageOffset;
        public Vector3 songSelectionOffset;
        [Min(.1f)] public float songSelectionScale = 1f;
        public Vector3 tutorialOffset;
        [Min(.1f)] public float tutorialScale = 1f;
        public Vector3 gameplayOffset;
        [Min(.1f)] public float gameplayScale = 1f;

        [Header("Gameplay bottom anchor")]
        public bool anchorGameplayToBottom;
        [Min(0f)] public float gameplayBottomPadding = .35f;

        [Header("Note columns")]
        public Vector4 noteColumnX = new Vector4(-2.55f, -.85f, .85f, 2.55f);
        public bool fitNoteColumnsToPlatforms;
        [Tooltip("Normalized positions inside the reachable range of the left two and right two note columns.")]
        public Vector4 platformNotePositions = new Vector4(.25f, .75f, .25f, .75f);

        [HideInInspector] public Vector3 landscapeStageOffset = new Vector3(0f, 1.05f, 0f);
        [HideInInspector] public Vector3 landscapeSongSelectionOffset = new Vector3(0f, -.7f, 0f);
        [HideInInspector] public float landscapeSongSelectionScale = .8f;
        [HideInInspector] public Vector3 landscapeTutorialOffset = new Vector3(0f, 2.8f, 0f);
        [HideInInspector] public float landscapeTutorialScale = .8f;
        [HideInInspector] public Vector3 landscapeGameplayOffset = new Vector3(0f, -1.8f, 0f);
        [HideInInspector] public float landscapeGameplayScale = .85f;
    }
}
