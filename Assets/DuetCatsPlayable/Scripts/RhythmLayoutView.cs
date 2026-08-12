using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class RhythmLayoutView : MonoBehaviour {
        public RhythmContentReferences Content { get; private set; }
        public SpriteRenderer Background { get; private set; }

        public bool Resolve() {
            Content = GetComponentInChildren<RhythmContentReferences>(true);
            Background = null;
            for (int index = 0; index < transform.childCount; index++) {
                SpriteRenderer renderer = transform.GetChild(index).GetComponent<SpriteRenderer>();
                if (renderer == null) {
                    continue;
                }

                Background = renderer;
                break;
            }

            return Content != null && Background != null && Content.Resolve();
        }
    }
}
