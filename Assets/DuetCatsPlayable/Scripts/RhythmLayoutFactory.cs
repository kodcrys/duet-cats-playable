using UnityEngine;

namespace DuetCatsPlayable {
    public static class RhythmLayoutFactory {
        public static RhythmLayoutView Create(GameObject prefab, Transform parent) {
            if (prefab == null) {
                Debug.LogError("Could not create rhythm layout because its prefab reference is missing.");
                return null;
            }

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            RhythmLayoutView view = instance.GetComponent<RhythmLayoutView>();
            if (view != null && view.Resolve()) {
                return view;
            }

            Debug.LogError($"Rhythm layout '{prefab.name}' is missing required view references.", instance);
            Object.Destroy(instance);
            return null;
        }
    }
}
