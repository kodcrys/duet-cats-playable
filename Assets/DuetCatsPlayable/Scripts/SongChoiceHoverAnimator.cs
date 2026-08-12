using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class SongChoiceHoverAnimator {
        private Collider2D[] buttons;
        private Transform[] targets;
        private Vector3[] baseScales;

        public void Bind(Collider2D[] source) {
            if (Matches(source)) {
                return;
            }

            Reset();
            buttons = source;

            if (buttons == null) {
                targets = null;
                baseScales = null;
                return;
            }

            targets = new Transform[buttons.Length];
            baseScales = new Vector3[buttons.Length];

            for (int index = 0; index < buttons.Length; index++) {
                targets[index] = buttons[index] != null ? buttons[index].transform : null;
                baseScales[index] = targets[index] != null ? targets[index].localScale : Vector3.one;
            }
        }

        public void Update(float pointerWorldX, float hoverScale, float responseDuration, float deltaTime) {
            if (buttons == null || targets == null || baseScales == null) {
                return;
            }

            float amount = Mathf.Clamp01(deltaTime / Mathf.Max(.01f, responseDuration));

            for (int index = 0; index < buttons.Length; index++) {
                if (buttons[index] == null || targets[index] == null) {
                    continue;
                }

                Bounds bounds = buttons[index].bounds;
                bool hovered = pointerWorldX >= bounds.min.x && pointerWorldX <= bounds.max.x;
                Vector3 targetScale = hovered ? baseScales[index] * hoverScale : baseScales[index];
                targets[index].localScale = Vector3.Lerp(targets[index].localScale, targetScale, amount);
            }
        }

        public void Reset() {
            if (targets == null || baseScales == null) {
                return;
            }

            for (int index = 0; index < targets.Length; index++) {
                if (targets[index] != null) {
                    targets[index].localScale = baseScales[index];
                }
            }
        }

        private bool Matches(Collider2D[] source) {
            if (source == null || buttons == null || source.Length != buttons.Length) {
                return false;
            }

            for (int index = 0; index < source.Length; index++) {
                if (source[index] != buttons[index]) {
                    return false;
                }
            }

            return true;
        }
    }
}
