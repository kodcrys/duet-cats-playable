using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class SpriteTextRenderer : MonoBehaviour {
        [SerializeField] private string glyphCharacters;
        [SerializeField] private Sprite[] glyphSprites;
        [SerializeField] private string value;
        [SerializeField] private Color color = Color.white;
        [SerializeField, Min(.01f)] private float characterSize = .55f;
        [SerializeField, Min(0f)] private float characterSpacing = .025f;
        [SerializeField, Min(0f)] private float spaceWidth = .3f;
        [SerializeField, Min(1)] private int capacity = 32;
        [SerializeField] private string sortingLayerName = "Default";
        [SerializeField] private int sortingOrder;

        private SpriteRenderer[] renderers;

        public string Text {
            get => value;
            set {
                this.value = value ?? string.Empty;
                Refresh();
            }
        }

        public Color Color {
            get => color;
            set {
                color = value;
                RefreshColors();
            }
        }

        private void Awake() {
            EnsureRenderers();
            Refresh();
        }

        private void OnEnable() {
            if (Application.isPlaying) {
                Refresh();
            }
        }

        public bool Resolve() {
            return !string.IsNullOrEmpty(glyphCharacters) && glyphSprites != null
                && glyphSprites.Length == glyphCharacters.Length;
        }

        private void EnsureRenderers() {
            if (renderers != null && renderers.Length == capacity) {
                return;
            }

            renderers = new SpriteRenderer[capacity];

            for (int index = 0; index < capacity; index++) {
                Transform child = index < transform.childCount ? transform.GetChild(index) : null;
                if (child == null) {
                    var glyph = new GameObject("Glyph " + index);
                    child = glyph.transform;
                    child.SetParent(transform, false);
                }
                var renderer = child.GetComponent<SpriteRenderer>();
                if (renderer == null) {
                    renderer = child.gameObject.AddComponent<SpriteRenderer>();
                }

                renderer.sortingLayerName = sortingLayerName;
                renderer.sortingOrder = sortingOrder;
                renderers[index] = renderer;
            }
        }

        private void Refresh() {
            if (!isActiveAndEnabled) {
                return;
            }

            EnsureRenderers();
            float totalWidth = Measure(value);
            float cursor = -.5f * totalWidth;
            int rendererIndex = 0;
            for (int textIndex = 0; textIndex < value.Length && rendererIndex < renderers.Length; textIndex++) {
                char character = value[textIndex];
                if (character == ' ') {
                    cursor += spaceWidth * characterSize;
                    continue;
                }

                Sprite sprite = GetGlyph(character);
                if (sprite == null) {
                    continue;
                }

                float width = sprite.bounds.size.x * characterSize;
                SpriteRenderer renderer = renderers[rendererIndex++];
                renderer.sprite = sprite;
                renderer.color = color;
                renderer.transform.localPosition = new Vector3(cursor + width * .5f, 0f, 0f);
                renderer.transform.localScale = Vector3.one * characterSize;
                renderer.gameObject.SetActive(true);
                cursor += width + characterSpacing * characterSize;
            }

            for (; rendererIndex < renderers.Length; rendererIndex++) {
                renderers[rendererIndex].gameObject.SetActive(false);
            }
        }

        private float Measure(string text) {
            float width = 0f;
            int visibleCharacters = 0;
            for (int index = 0; index < text.Length; index++) {
                if (text[index] == ' ') {
                    width += spaceWidth * characterSize;
                    continue;
                }

                Sprite sprite = GetGlyph(text[index]);
                if (sprite == null) {
                    continue;
                }

                width += sprite.bounds.size.x * characterSize;
                visibleCharacters++;
            }
            if (visibleCharacters > 1) {
                width += (visibleCharacters - 1) * characterSpacing * characterSize;
            }

            return width;
        }

        private Sprite GetGlyph(char character) {
            int index = glyphCharacters != null ? glyphCharacters.IndexOf(character) : -1;
            return index >= 0 && glyphSprites != null && index < glyphSprites.Length ? glyphSprites[index] : null;
        }

        private void RefreshColors() {
            if (renderers == null) {
                return;
            }

            for (int index = 0; index < renderers.Length; index++) {
                if (renderers[index] != null) {
                    renderers[index].color = color;
                }
            }
        }
    }
}
