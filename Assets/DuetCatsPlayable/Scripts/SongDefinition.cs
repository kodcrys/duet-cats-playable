using UnityEngine;

namespace DuetCatsPlayable {
    [CreateAssetMenu(menuName = "Duet Cats/Song Definition", fileName = "SongDefinition")]
    public sealed class SongDefinition : ScriptableObject {
        [SerializeField] private string id;
        [SerializeField] private TextAsset chart;
        [SerializeField] private AudioClip musicClip;

        public string Id => id;
        public TextAsset Chart => chart;
        public AudioClip MusicClip => musicClip;
    }
}
