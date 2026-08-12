using Spine.Unity;
using UnityEngine;

namespace DuetCatsPlayable {
    public sealed class RhythmLayoutController {
        private readonly RhythmSceneReferences scene;
        private readonly RhythmGameplayConfig gameplay;
        private readonly RhythmLayoutConfig portraitConfig;
        private readonly RhythmLayoutConfig landscapeConfig;

        private int lastScreenWidth;
        private int lastScreenHeight;
        private Vector3 whiteCatBaseLocalPosition;
        private Vector3 brownCatBaseLocalPosition;
        private Vector3 leftPlatformBaseLocalPosition;
        private Vector3 rightPlatformBaseLocalPosition;
        private Vector3 selectionBaseLocalPosition;
        private Vector3 selectionBaseLocalScale;
        private Vector3 tutorialBaseLocalPosition;
        private Vector3 tutorialBaseLocalScale;
        private Vector3 gameplayBaseLocalPosition;
        private Vector3 gameplayBaseLocalScale;

        public RhythmLayoutView View { get; private set; }
        public RhythmContentReferences Content { get; private set; }
        public RhythmLayoutConfig Config { get; private set; }
        public bool IsLandscape { get; private set; }
        public float SpawnY { get; private set; }
        public float CatchY { get; private set; }
        public float CatchRadius { get; private set; }
        public Vector3 WhiteCatStartPosition { get; private set; }
        public Vector3 BrownCatStartPosition { get; private set; }

        private Camera GameCamera => scene.gameCamera;
        private SpriteRenderer Background => View.Background;
        private SkeletonAnimation WhiteCat => Content.WhiteCat;
        private SkeletonAnimation BrownCat => Content.BrownCat;
        private SpriteRenderer LeftPlatform => Content.LeftPlatform;
        private SpriteRenderer RightPlatform => Content.RightPlatform;

        public RhythmLayoutController(RhythmSceneReferences sceneReferences, RhythmGameplayConfig gameplayConfig,
            RhythmLayoutConfig portraitLayoutConfig, RhythmLayoutConfig landscapeLayoutConfig) {
            scene = sceneReferences;
            gameplay = gameplayConfig;
            portraitConfig = portraitLayoutConfig;
            landscapeConfig = landscapeLayoutConfig;
        }

        public bool CreateInitialLayout() {
            IsLandscape = Screen.width > Screen.height;
            Config = IsLandscape ? landscapeConfig : portraitConfig;
            GameObject prefab = IsLandscape ? scene.landscapeLayoutPrefab : scene.portraitLayoutPrefab;
            View = RhythmLayoutFactory.Create(prefab, scene.layoutRoot);
            Content = View != null ? View.Content : null;
            return View != null && Content != null;
        }

        public void CaptureBaseLayout() {
            WhiteCatStartPosition = WhiteCat.transform.position;
            BrownCatStartPosition = BrownCat.transform.position;
            whiteCatBaseLocalPosition = WhiteCat.transform.localPosition;
            brownCatBaseLocalPosition = BrownCat.transform.localPosition;
            leftPlatformBaseLocalPosition = LeftPlatform.transform.localPosition;
            rightPlatformBaseLocalPosition = RightPlatform.transform.localPosition;
            selectionBaseLocalPosition = Content.SelectionRoot.transform.localPosition;
            selectionBaseLocalScale = Content.SelectionRoot.transform.localScale;
            tutorialBaseLocalPosition = Content.TutorialRoot.transform.localPosition;
            tutorialBaseLocalScale = Content.TutorialRoot.transform.localScale;
            gameplayBaseLocalPosition = Content.GameplayRoot.transform.localPosition;
            gameplayBaseLocalScale = Content.GameplayRoot.transform.localScale;
        }

        public bool Refresh(bool force) {
            if (!force && Screen.width == lastScreenWidth && Screen.height == lastScreenHeight) {
                return false;
            }

            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;

            float aspect = Mathf.Max(.01f, (float)Screen.width / Mathf.Max(1, Screen.height));
            ApplyOrientationLayout();
            GameCamera.orthographic = true;
            float designHalfWidth = Config.designSize.x * .5f;
            float designHalfHeight = Config.designSize.y * .5f;
            GameCamera.orthographicSize = Mathf.Max(designHalfHeight, designHalfWidth / aspect) + Config.cameraPadding;
            ApplyGameplayBottomAnchor();
            ApplyScreenCover(aspect);

            Vector3 cameraPosition = GameCamera.transform.position;
            SpawnY = cameraPosition.y + GameCamera.orthographicSize + Config.noteSpawnPadding;
            CaptureCatGameplayBounds();
            return true;
        }

        public Vector3 WorldPoint(Vector2 screenPoint) {
            Vector3 point = GameCamera.ScreenToWorldPoint(
                new Vector3(screenPoint.x, screenPoint.y, -GameCamera.transform.position.z));
            return new Vector3(point.x, point.y, 0f);
        }

        public void GetPlatformRange(int lane, out float minX, out float maxX) {
            SkeletonAnimation cat = lane == 0 ? WhiteCat : BrownCat;
            SpriteRenderer platform = lane == 0 ? LeftPlatform : RightPlatform;
            float footprintHalfWidth = Mathf.Max(.2f,
                Mathf.Abs(cat.transform.lossyScale.x) * gameplay.catFootprintHalfWidthPerScale);
            minX = platform.bounds.min.x + gameplay.platformEdgePadding + footprintHalfWidth;
            maxX = platform.bounds.max.x - gameplay.platformEdgePadding - footprintHalfWidth;
            if (minX <= maxX) {
                return;
            }

            minX = maxX = platform.bounds.center.x;
        }

        public float ColumnX(int note) {
            Vector4 columns = Config.noteColumnX;
            if (!Config.fitNoteColumnsToPlatforms) {
                return note == 96 ? columns.x : note == 98 ? columns.y : note == 99 ? columns.z : columns.w;
            }

            int lane = note >= 99 ? 1 : 0;
            GetPlatformRange(lane, out float minX, out float maxX);
            Vector4 positions = Config.platformNotePositions;
            float normalizedPosition = note == 96 ? positions.x
                : note == 98 ? positions.y
                : note == 99 ? positions.z
                : positions.w;
            return Mathf.Lerp(minX, maxX, Mathf.Clamp01(normalizedPosition));
        }

        private void ApplyOrientationLayout() {
            Vector3 stageOffset = Config.stageOffset;
            WhiteCat.transform.localPosition = whiteCatBaseLocalPosition + stageOffset;
            BrownCat.transform.localPosition = brownCatBaseLocalPosition + stageOffset;
            LeftPlatform.transform.localPosition = leftPlatformBaseLocalPosition + stageOffset;
            RightPlatform.transform.localPosition = rightPlatformBaseLocalPosition + stageOffset;
            ApplyGroupLayout(Content.SelectionRoot.transform, selectionBaseLocalPosition, selectionBaseLocalScale,
                Config.songSelectionOffset, Config.songSelectionScale);
            ApplyGroupLayout(Content.TutorialRoot.transform, tutorialBaseLocalPosition, tutorialBaseLocalScale,
                Config.tutorialOffset, Config.tutorialScale);
            ApplyGroupLayout(Content.GameplayRoot.transform, gameplayBaseLocalPosition, gameplayBaseLocalScale,
                Config.gameplayOffset, Config.gameplayScale);
        }

        private static void ApplyGroupLayout(Transform target, Vector3 basePosition, Vector3 baseScale,
            Vector3 offset, float scale) {
            target.localPosition = basePosition + offset;
            target.localScale = baseScale * scale;
        }

        private void ApplyGameplayBottomAnchor() {
            if (!Config.anchorGameplayToBottom) {
                return;
            }

            float cameraBottom = GameCamera.transform.position.y - GameCamera.orthographicSize;
            float stageBottom = Mathf.Min(LeftPlatform.bounds.min.y, RightPlatform.bounds.min.y);
            Vector3 worldOffset = Vector3.up * (cameraBottom + Config.gameplayBottomPadding - stageBottom);
            WhiteCat.transform.position += worldOffset;
            BrownCat.transform.position += worldOffset;
            LeftPlatform.transform.position += worldOffset;
            RightPlatform.transform.position += worldOffset;
            Content.GameplayRoot.transform.position += worldOffset;
            Content.TutorialRoot.transform.position += worldOffset;
        }

        private void ApplyScreenCover(float aspect) {
            if (Background.sprite == null) {
                return;
            }

            Vector2 spriteSize = Background.sprite.bounds.size;
            float viewHeight = GameCamera.orthographicSize * 2f;
            float viewWidth = viewHeight * aspect;
            float coverScale = Mathf.Max(viewWidth / spriteSize.x, viewHeight / spriteSize.y);
            Background.transform.localScale = new Vector3(coverScale, coverScale, 1f);
            Vector3 cameraPosition = GameCamera.transform.position;
            Background.transform.position = new Vector3(
                cameraPosition.x,
                cameraPosition.y,
                Background.transform.position.z);

            SpriteRenderer iris = scene.irisOverlay;
            if (iris == null || iris.sprite == null) {
                return;
            }

            Vector2 irisSize = iris.sprite.bounds.size;
            iris.transform.position = new Vector3(cameraPosition.x, cameraPosition.y, iris.transform.position.z);
            if (IsLandscape) {
                float uniformCoverScale = Mathf.Max(viewWidth / irisSize.x, viewHeight / irisSize.y);
                iris.transform.localScale = new Vector3(uniformCoverScale, uniformCoverScale, 1f);
            } else {
                iris.transform.localScale = new Vector3(viewWidth / irisSize.x, viewHeight / irisSize.y, 1f);
            }
        }

        private void CaptureCatGameplayBounds() {
            WhiteCatStartPosition = WhiteCat.transform.position;
            BrownCatStartPosition = BrownCat.transform.position;
            CatchY = (WhiteCatStartPosition.y + BrownCatStartPosition.y) * .5f + gameplay.mouthHeightFromCatOrigin;
            float catScale = Mathf.Max(
                Mathf.Abs(WhiteCat.transform.lossyScale.x),
                Mathf.Abs(BrownCat.transform.lossyScale.x));
            CatchRadius = Mathf.Max(.65f, catScale * gameplay.catchRadiusPerCatScale);
        }
    }
}
