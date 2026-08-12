using UnityEngine;

namespace DuetCatsPlayable {
    [CreateAssetMenu(menuName = "Duet Cats/Rhythm Scoring Config", fileName = "RhythmScoringConfig")]
    public sealed class RhythmScoringConfig : ScriptableObject {
        [Min(0)] public int normalNoteScore = 3;
        [Min(0)] public int strongNoteScore = 4;
        [Min(0f)] public float feedbackDuration = .55f;
        public string[] hitFeedback = { "Sweet!", "Tasty!", "Yummy!" };
        public string missFeedback = "Miss!";
        public Color whiteLaneFeedbackColor = new Color(1f, .72f, .18f);
        public Color brownLaneFeedbackColor = new Color(1f, .35f, .65f);
        public Color missFeedbackColor = new Color(1f, .82f, .82f);
    }
}
