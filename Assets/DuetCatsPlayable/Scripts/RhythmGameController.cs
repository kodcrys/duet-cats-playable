using System;
using Luna.Unity;
using Spine.Unity;
using UnityEngine;
using Phase = DuetCatsPlayable.RhythmPhase;
using TransitionStep = DuetCatsPlayable.RhythmTransitionStep;

namespace DuetCatsPlayable {
    public sealed class RhythmGameController : MonoBehaviour {
        [Serializable]
        public sealed class NoteView {
            [Tooltip("Pre-created note object in the World prefab.")]
            public GameObject root;

            public SpriteRenderer renderer;
        }

        [Header("Data")]
        [SerializeField] private SongDefinition[] songDefinitions;
        [SerializeField, Min(0)] private int defaultSongIndex;
        [SerializeField] private RhythmSceneReferences sceneReferences;
        [SerializeField] private RhythmGameplayConfig gameplayConfig;
        [SerializeField] private RhythmLayoutConfig portraitLayoutConfig;
        [SerializeField] private RhythmLayoutConfig landscapeLayoutConfig;
        [SerializeField] private RhythmScoringConfig scoringConfig;

        private readonly RhythmRoundState round = new RhythmRoundState();
        private readonly RhythmTutorialState tutorial = new RhythmTutorialState();
        private readonly RhythmTransitionState transition = new RhythmTransitionState();
        private readonly RhythmNoteState notes = new RhythmNoteState();
        private readonly SongChoiceHoverAnimator songChoiceHover = new SongChoiceHoverAnimator();
        private RhythmLayoutController layout;
        private SongDefinition activeSong;
        private static readonly int IrisSizeId = Shader.PropertyToID("_IrisSize");

        private RhythmPhase phase {
            get => round.phase;
            set => round.phase = value;
        }

        private int nextNote {
            get => round.nextNote;
            set => round.nextNote = value;
        }

        private int score {
            get => round.score;
            set => round.score = value;
        }

        private int lives {
            get => round.lives;
            set => round.lives = value;
        }

        private int dragLane {
            get => round.dragLane;
            set => round.dragLane = value;
        }

        private float songTime {
            get => round.songTime;
            set => round.songTime = value;
        }

        private float feedbackUntil {
            get => round.feedbackUntil;
            set => round.feedbackUntil = value;
        }

        private bool installCtaActive {
            get => round.installCtaActive;
            set => round.installCtaActive = value;
        }

        private RhythmTransitionStep transitionStep {
            get => transition.step;
            set => transition.step = value;
        }

        private float transitionTime {
            get => transition.time;
            set => transition.time = value;
        }

        private float transitionHoldDuration {
            get => transition.holdDuration;
            set => transition.holdDuration = value;
        }

        private Vector3 catPawnBaseScale {
            get => transition.catPawnBaseScale;
            set => transition.catPawnBaseScale = value;
        }

        private float songChoiceHandTime {
            get => tutorial.songChoiceHandTime;
            set => tutorial.songChoiceHandTime = value;
        }

        private float songChoiceHandOffsetX {
            get => tutorial.songChoiceHandOffsetX;
            set => tutorial.songChoiceHandOffsetX = value;
        }

        private float dragTutorialTime {
            get => tutorial.dragTutorialTime;
            set => tutorial.dragTutorialTime = value;
        }

        private Vector3 tutorialLeftHandStart {
            get => tutorial.leftHandStart;
            set => tutorial.leftHandStart = value;
        }

        private Vector3 tutorialRightHandStart {
            get => tutorial.rightHandStart;
            set => tutorial.rightHandStart = value;
        }

        private Vector3 tutorialLeftArrowStart {
            get => tutorial.leftArrowStart;
            set => tutorial.leftArrowStart = value;
        }

        private Vector3 tutorialRightArrowStart {
            get => tutorial.rightArrowStart;
            set => tutorial.rightArrowStart = value;
        }

        private RhythmMidiNote[] chart {
            get => notes.chart;
            set => notes.chart = value;
        }

        private System.Collections.Generic.List<RhythmActiveNote> activeNotes => notes.activeNotes;
        private float spawnY => layout.SpawnY;
        private float catchY => layout.CatchY;
        private float catchRadius => layout.CatchRadius;
        private Vector3 whiteCatStartPosition => layout.WhiteCatStartPosition;
        private Vector3 brownCatStartPosition => layout.BrownCatStartPosition;

        private Camera gameCamera => sceneReferences.gameCamera;
        private AudioSource music => sceneReferences.music;
        private RhythmLayoutView activeLayout => layout != null ? layout.View : null;
        private RhythmContentReferences activeContent => layout != null ? layout.Content : null;
        private RhythmLayoutConfig activeLayoutConfig => layout != null ? layout.Config : null;
        private SpriteRenderer background => activeLayout.Background;
        private SkeletonAnimation whiteCat => activeContent.WhiteCat;
        private SkeletonAnimation brownCat => activeContent.BrownCat;
        private SpriteRenderer leftPlatform => activeContent.LeftPlatform;
        private SpriteRenderer rightPlatform => activeContent.RightPlatform;
        private GameObject selectionRoot => activeContent.SelectionRoot;
        private GameObject tutorialRoot => activeContent.TutorialRoot;
        private GameObject gameplayRoot => activeContent.GameplayRoot;
        private Transform songChoiceHand => activeContent.SongChoiceHand;
        private Transform tutorialLeftHand => activeContent.TutorialLeftHand;
        private Transform tutorialRightHand => activeContent.TutorialRightHand;
        private Transform tutorialLeftArrow => activeContent.TutorialLeftArrow;
        private Transform tutorialRightArrow => activeContent.TutorialRightArrow;
        private GameObject transitionRoot => sceneReferences.transitionRoot;
        private SpriteRenderer irisOverlay => sceneReferences.irisOverlay;
        private SpriteRenderer transitionCatPawn => sceneReferences.transitionCatPawn;
        private Collider2D[] songButtons => activeContent.SongButtons;
        private SpriteRenderer[] hearts => activeContent.Hearts;
        private Sprite fullHeart => sceneReferences.fullHeart;
        private Sprite emptyHeart => sceneReferences.emptyHeart;
        private SpriteTextRenderer scoreText => activeContent.ScoreText;
        private SpriteTextRenderer feedbackText => activeContent.FeedbackText;
        private NoteView[] notePool => activeContent.NotePool;
        private Sprite whiteNormalNote => sceneReferences.whiteNormalNote;
        private Sprite whiteStrongNote => sceneReferences.whiteStrongNote;
        private Sprite brownNormalNote => sceneReferences.brownNormalNote;
        private Sprite brownStrongNote => sceneReferences.brownStrongNote;
        private TextAsset ActiveChart => activeSong.Chart;
        private float LeadTime => gameplayConfig.leadTime;
        private float MinimumCatSeparation => gameplayConfig.minimumCatSeparation;
        private float PlatformEdgePadding => gameplayConfig.platformEdgePadding;
        private float CatFootprintHalfWidthPerScale => gameplayConfig.catFootprintHalfWidthPerScale;
        private float SongChoiceHandTravelDuration => gameplayConfig.songChoiceHandTravelDuration;
        private float SongChoiceHoverScale => gameplayConfig.songChoiceHoverScale;
        private float SongChoiceScaleResponseDuration => gameplayConfig.songChoiceScaleResponseDuration;
        private float DragTutorialTravelDuration => gameplayConfig.dragTutorialTravelDuration;
        private float TutorialHandInwardDistance => gameplayConfig.tutorialHandInwardDistance;
        private float TutorialArrowInwardDistance => gameplayConfig.tutorialArrowInwardDistance;
        private float IrisCloseDuration => gameplayConfig.irisCloseDuration;
        private float CatPawnScaleDuration => gameplayConfig.catPawnScaleDuration;
        private float CatPawnHoldDuration => gameplayConfig.catPawnHoldDuration;
        private float IrisOpenDuration => gameplayConfig.irisOpenDuration;
        private float WinAnimationHoldDuration => gameplayConfig.winAnimationHoldDuration;
        private float LoseAnimationHoldDuration => gameplayConfig.loseAnimationHoldDuration;
        private float IrisOpenSize => gameplayConfig.irisOpenSize;
        private float MouthHeightFromCatOrigin => gameplayConfig.mouthHeightFromCatOrigin;
        private float CatchRadiusPerCatScale => gameplayConfig.catchRadiusPerCatScale;
        private int NormalNoteScore => scoringConfig.normalNoteScore;
        private int StrongNoteScore => scoringConfig.strongNoteScore;
        private float FeedbackDuration => scoringConfig.feedbackDuration;

        private void Awake() {
            SelectDefaultSongDefinition();
            layout = new RhythmLayoutController(sceneReferences, gameplayConfig,
                portraitLayoutConfig,
                landscapeLayoutConfig);
            SelectInitialOrientation();
            if (!ValidateReferences()) {
                enabled = false;
                return;
            }
            LoadChart();
            HideAllNotes();
            layout.CaptureBaseLayout();
            RefreshLayout(true);
            CaptureDragTutorialSetup();
            catPawnBaseScale = transitionCatPawn.transform.localScale;
            ShowSongSelect();
        }

        private void SelectInitialOrientation() {
            layout.CreateInitialLayout();
        }

        private void Update() {
            RefreshLayout(false);
            if (phase == Phase.SongSelect) {
                AnimateSongChoiceHand();
            }

            if (phase == Phase.Tutorial) {
                AnimateDragTutorial();
            }

            if (phase == Phase.Transition) {
                UpdateEndTransition();
                return;
            }

            HandleInput();
            if (phase != Phase.Playing) {
                return;
            }

            songTime = music != null && music.clip != null ? music.time : songTime + Time.deltaTime;
            SpawnDueNotes();
            UpdateFallingNotes();
            if (Time.time > feedbackUntil) {
                feedbackText.Text = string.Empty;
            }

            if (nextNote >= chart.Length && activeNotes.Count == 0) {
                Finish(true);
            }
        }

        public void SelectSong() {
            CancelInvoke();
            songChoiceHover.Reset();
            ResetRoundState();
            SetGameplayCharactersVisible(true);
            selectionRoot.SetActive(false);
            gameplayRoot.SetActive(true);
            tutorialRoot.SetActive(true);
            ResetDragTutorialAnimation();
            phase = Phase.Tutorial;
            SetCatAnimation(whiteCat, "Idle_Start", true);
            SetCatAnimation(brownCat, "Idle_Start", true);
        }

        private void StartRound() {
            phase = Phase.Playing;
            tutorialRoot.SetActive(false);
            nextNote = score = 0;
            lives = hearts.Length;
            songTime = 0;
            scoreText.Text = "0";
            feedbackText.Text = string.Empty;
            feedbackUntil = 0f;
            SetHeartState();
            if (music != null && music.clip != null) {
                music.time = 0;
                music.Play();
            }
        }

        private void HandleInput() {
            if (Input.touchCount > 0) {
                foreach (var touch in Input.touches) {
                    if (touch.phase == TouchPhase.Began) {
                        BeginPointer(touch.position);
                    }

                    if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) {
                        DragPointer(touch.position, touch.position.x < Screen.width * .5f ? 0 : 1);
                    }

                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) {
                        dragLane = -1;
                    }
                }

                return;
            }

            if (Input.GetMouseButtonDown(0)) {
                BeginPointer(Input.mousePosition);
            }

            if (Input.GetMouseButton(0) && dragLane >= 0) {
                DragPointer(Input.mousePosition, dragLane);
            }

            if (Input.GetMouseButtonUp(0)) {
                dragLane = -1;
            }
        }

        private void BeginPointer(Vector2 screenPosition) {
            if (phase == Phase.SongSelect) {
                if (installCtaActive) {
                    installCtaActive = false;
                    Playable.InstallFullGame();
                    return;
                }
                if (HitIndex(songButtons, screenPosition) >= 0) {
                    SelectSong();
                }

                return;
            }

            if (phase == Phase.Transition) {
                return;
            }

            dragLane = screenPosition.x < Screen.width * .5f ? 0 : 1;
            if (phase == Phase.Tutorial) {
                StartRound();
            }

            DragPointer(screenPosition, dragLane);
        }

        private void DragPointer(Vector2 screenPosition, int lane) {
            if (phase != Phase.Playing) {
                return;
            }

            var position = WorldPoint(screenPosition);
            var cat = lane == 0 ? whiteCat : brownCat;
            GetPlatformRange(lane, out float platformMin, out float platformMax);

            float x;
            if (lane == 0) {
                float dynamicMax = Mathf.Max(
                    platformMin,
                    Mathf.Min(platformMax, brownCat.transform.position.x - MinimumCatSeparation));
                x = Mathf.Clamp(position.x, platformMin, dynamicMax);
            } else {
                float dynamicMin = Mathf.Min(
                    platformMax,
                    Mathf.Max(platformMin, whiteCat.transform.position.x + MinimumCatSeparation));
                x = Mathf.Clamp(position.x, dynamicMin, platformMax);
            }

            cat.transform.position = new Vector3(x, cat.transform.position.y, cat.transform.position.z);
        }

        private void GetPlatformRange(int lane, out float minX, out float maxX) {
            layout.GetPlatformRange(lane, out minX, out maxX);
        }

        private int HitIndex(Collider2D[] colliders, Vector2 screenPosition) {
            var point = (Vector2)WorldPoint(screenPosition);
            for (int i = 0; i < colliders.Length; i++) {
                if (colliders[i] != null && colliders[i].OverlapPoint(point)) {
                    return i;
                }
            }

            return -1;
        }

        private Vector3 WorldPoint(Vector2 screenPoint) {
            return layout.WorldPoint(screenPoint);
        }

        private void RefreshLayout(bool force) {
            if (layout.Refresh(force) && phase == Phase.SongSelect && selectionRoot.activeInHierarchy) {
                CaptureSongChoiceHandSetup();
            }
        }

        private void CaptureSongChoiceHandSetup() {
            var rightButton = songButtons[songButtons.Length - 1];
            songChoiceHandOffsetX = songChoiceHand.position.x - rightButton.bounds.center.x;
            songChoiceHover.Bind(songButtons);
        }

        private void AnimateSongChoiceHand() {
            if (songButtons.Length < 2) {
                return;
            }

            songChoiceHandTime += Time.unscaledDeltaTime;
            float pingPong = Mathf.PingPong(songChoiceHandTime / SongChoiceHandTravelDuration, 1f);
            float smooth = Mathf.SmoothStep(0f, 1f, pingPong);
            float leftX = songButtons[0].bounds.center.x + songChoiceHandOffsetX;
            float rightX = songButtons[songButtons.Length - 1].bounds.center.x + songChoiceHandOffsetX;
            Vector3 position = songChoiceHand.position;
            position.x = Mathf.Lerp(leftX, rightX, smooth);
            songChoiceHand.position = position;
            songChoiceHover.Update(position.x - songChoiceHandOffsetX, SongChoiceHoverScale,
                SongChoiceScaleResponseDuration, Time.unscaledDeltaTime);
        }

        private void CaptureDragTutorialSetup() {
            tutorialLeftHandStart = tutorialLeftHand.localPosition;
            tutorialRightHandStart = tutorialRightHand.localPosition;
            tutorialLeftArrowStart = tutorialLeftArrow.localPosition;
            tutorialRightArrowStart = tutorialRightArrow.localPosition;
        }

        private void ResetDragTutorialAnimation() {
            dragTutorialTime = 0f;
            tutorialLeftHand.localPosition = tutorialLeftHandStart;
            tutorialRightHand.localPosition = tutorialRightHandStart;
            tutorialLeftArrow.localPosition = tutorialLeftArrowStart;
            tutorialRightArrow.localPosition = tutorialRightArrowStart;
        }

        private void AnimateDragTutorial() {
            dragTutorialTime += Time.unscaledDeltaTime;
            float pingPong = Mathf.PingPong(dragTutorialTime / DragTutorialTravelDuration, 1f);
            float inward = Mathf.SmoothStep(0f, 1f, pingPong);
            tutorialLeftHand.localPosition = MoveInward(tutorialLeftHandStart, TutorialHandInwardDistance, inward);
            tutorialRightHand.localPosition = MoveInward(tutorialRightHandStart, TutorialHandInwardDistance, inward);
            tutorialLeftArrow.localPosition = MoveInward(tutorialLeftArrowStart, TutorialArrowInwardDistance, inward);
            tutorialRightArrow.localPosition = MoveInward(tutorialRightArrowStart, TutorialArrowInwardDistance, inward);
        }

        private static Vector3 MoveInward(Vector3 start, float distance, float amount) {
            start.x -= Mathf.Sign(start.x) * distance * amount;
            return start;
        }

        private void LoadChart() {
            chart = RhythmChartParser.ParseOrdered(ActiveChart.text);
        }

        private void SelectDefaultSongDefinition() {
            if (songDefinitions == null || songDefinitions.Length == 0) {
                return;
            }

            int index = Mathf.Clamp(defaultSongIndex, 0, songDefinitions.Length - 1);
            activeSong = songDefinitions[index];

            if (activeSong != null && activeSong.MusicClip != null &&
                sceneReferences != null && sceneReferences.music != null) {
                sceneReferences.music.clip = activeSong.MusicClip;
            }
        }

        private void SpawnDueNotes() {
            while (nextNote < chart.Length && chart[nextNote].ta - LeadTime <= songTime) {
                var view = GetFreeNoteView();
                // Pool is full; wait until a note resolves.
                if (view == null) {
                    return;
                }

                var source = chart[nextNote++];
                int lane = source.n >= 99 ? 1 : 0;
                view.renderer.sprite = GetNoteSprite(lane, source.v >= 100);
                view.root.transform.position = new Vector3(ColumnX(source.n), spawnY, view.root.transform.position.z);
                view.root.transform.localScale = Vector3.one * .62f;
                view.root.SetActive(true);
                activeNotes.Add(new RhythmActiveNote {
                    source = source,
                    lane = lane,
                    x = ColumnX(source.n),
                    view = view
                });
            }
        }

        private void UpdateFallingNotes() {
            for (int i = activeNotes.Count - 1; i >= 0; i--) {
                // Resolving a miss can call Finish(), which clears the whole list.
                if (phase != Phase.Playing || i >= activeNotes.Count) {
                    return;
                }

                var note = activeNotes[i];
                float remaining = note.source.ta - songTime;
                float progress = 1f - Mathf.Clamp01(remaining / LeadTime);
                note.view.root.transform.position = new Vector3(
                    note.x,
                    Mathf.Lerp(spawnY, catchY, progress),
                    note.view.root.transform.position.z);
                note.view.root.transform.localScale = Vector3.one * Mathf.Lerp(.62f, .82f, progress);

                if (remaining <= 0) {
                    activeNotes.RemoveAt(i);
                    ResolveNote(note);

                    if (phase != Phase.Playing) {
                        return;
                    }
                }
            }
        }

        private void ResolveNote(RhythmActiveNote note) {
            var cat = note.lane == 0 ? whiteCat : brownCat;
            if (Mathf.Abs(cat.transform.position.x - note.x) <= catchRadius) {
                RegisterHit(note);
            } else {
                RegisterMiss(note.lane);
            }

            note.view.root.SetActive(false);
        }

        private void RegisterHit(RhythmActiveNote note) {
            score += note.source.v >= 100 ? StrongNoteScore : NormalNoteScore;
            scoreText.Text = score.ToString();
            string[] praise = scoringConfig != null &&
                scoringConfig.hitFeedback != null &&
                scoringConfig.hitFeedback.Length > 0
                    ? scoringConfig.hitFeedback
                    : new[] { "Sweet!", "Tasty!", "Yummy!" };
            feedbackText.Text = praise[(score / 3) % praise.Length];
            feedbackText.Color = note.lane == 0
                ? (scoringConfig != null ? scoringConfig.whiteLaneFeedbackColor : new Color(1f, .72f, .18f))
                : (scoringConfig != null ? scoringConfig.brownLaneFeedbackColor : new Color(1f, .35f, .65f));
            feedbackText.transform.position = new Vector3(note.x, catchY + 1.15f, feedbackText.transform.position.z);
            feedbackUntil = Time.time + FeedbackDuration;
            SetCatAnimation(note.lane == 0 ? whiteCat : brownCat, "Eating_Single_Object", false, "Idle_Playing");
        }

        private void RegisterMiss(int lane) {
            lives--;
            SetHeartState();
            var cat = lane == 0 ? whiteCat : brownCat;
            feedbackText.Text = scoringConfig != null ? scoringConfig.missFeedback : "Miss!";
            feedbackText.Color = scoringConfig != null ? scoringConfig.missFeedbackColor : new Color(1f, .82f, .82f);
            feedbackText.transform.position = cat.transform.position + Vector3.up * 1.4f;
            feedbackUntil = Time.time + FeedbackDuration;
            SetCatAnimation(cat, "Miss_Object", false, "Idle_Playing");
            if (lives <= 0) {
                Finish(false);
            }
        }

        private void Finish(bool won) {
            if (phase == Phase.Transition) {
                return;
            }

            phase = Phase.Transition;
            if (music != null) {
                music.Stop();
            }

            foreach (var note in activeNotes) {
                note.view.root.SetActive(false);
            }

            activeNotes.Clear();

            if (won) {
                SetCatAnimation(whiteCat, "Cheering_Happy _Victory", true);
                SetCatAnimation(brownCat, "Cheering_Happy _Victory", true);
            } else {
                SetCatAnimation(whiteCat, "Miss_Object_Lose_2", true);
                SetCatAnimation(brownCat, "Miss_Object_Lose_2", true);
            }
            StartEndTransition(won ? WinAnimationHoldDuration : LoseAnimationHoldDuration);
        }

        private void StartEndTransition(float delay) {
            transitionTime = 0f;
            transitionHoldDuration = Mathf.Max(0f, delay);
            feedbackUntil = 0f;
            feedbackText.Text = string.Empty;
            selectionRoot.SetActive(false);
            tutorialRoot.SetActive(false);
            transitionCatPawn.gameObject.SetActive(false);
            SetIrisSize(IrisOpenSize);
            if (transitionHoldDuration > 0f) {
                transitionStep = TransitionStep.Waiting;
                transitionRoot.SetActive(false);
                return;
            }
            BeginIrisClosing();
        }

        private void UpdateEndTransition() {
            transitionTime += Time.unscaledDeltaTime;
            if (transitionStep == TransitionStep.Waiting) {
                if (transitionTime >= transitionHoldDuration) {
                    BeginIrisClosing();
                }

                return;
            }

            if (transitionStep == TransitionStep.Closing) {
                float t = Mathf.Clamp01(transitionTime / IrisCloseDuration);
                SetIrisSize(Mathf.Lerp(IrisOpenSize, 0f, Mathf.SmoothStep(0f, 1f, t)));
                if (t >= 1f) {
                    BeginCatPawnTransition();
                }

                return;
            }

            if (transitionStep == TransitionStep.CatPawn) {
                float t = Mathf.Clamp01(transitionTime / CatPawnScaleDuration);
                float scale = t < .72f
                    ? Mathf.Lerp(.18f, 1.14f, Mathf.SmoothStep(0f, 1f, t / .72f))
                    : Mathf.Lerp(1.14f, 1f, Mathf.SmoothStep(0f, 1f, (t - .72f) / .28f));
                transitionCatPawn.transform.localScale = catPawnBaseScale * scale;
                if (t >= 1f) {
                    BeginCatPawnHold();
                }

                return;
            }

            if (transitionStep == TransitionStep.CatPawnHold) {
                if (transitionTime >= CatPawnHoldDuration) {
                    BeginIrisOpening();
                }

                return;
            }

            if (transitionStep == TransitionStep.Opening) {
                float t = Mathf.Clamp01(transitionTime / IrisOpenDuration);
                SetIrisSize(Mathf.Lerp(0f, IrisOpenSize, Mathf.SmoothStep(0f, 1f, t)));
                if (t >= 1f) {
                    CompleteEndTransition();
                }
            }
        }

        private void BeginIrisClosing() {
            transitionTime = 0f;
            transitionStep = TransitionStep.Closing;
            transitionRoot.SetActive(true);
            SetIrisSize(IrisOpenSize);
        }

        private void BeginCatPawnTransition() {
            transitionTime = 0f;
            transitionStep = TransitionStep.CatPawn;
            gameplayRoot.SetActive(false);
            SetGameplayCharactersVisible(false);
            transitionCatPawn.transform.localScale = catPawnBaseScale * .18f;
            transitionCatPawn.gameObject.SetActive(true);
        }

        private void BeginCatPawnHold() {
            transitionTime = 0f;
            transitionStep = TransitionStep.CatPawnHold;
            transitionCatPawn.transform.localScale = catPawnBaseScale;
            if (CatPawnHoldDuration <= 0f) {
                BeginIrisOpening();
            }
        }

        private void BeginIrisOpening() {
            transitionTime = 0f;
            transitionStep = TransitionStep.Opening;
            transitionCatPawn.gameObject.SetActive(false);
            PrepareSongSelectionVisuals();
            SetIrisSize(0f);
        }

        private void CompleteEndTransition() {
            transitionStep = TransitionStep.None;
            transitionRoot.SetActive(false);
            phase = Phase.SongSelect;
            LifeCycle.GameEnded();
            installCtaActive = true;
        }

        private void SetIrisSize(float size) {
            irisOverlay.sharedMaterial.SetFloat(IrisSizeId, size);
        }

        private void ShowSongSelect() {
            CancelInvoke();
            PrepareSongSelectionVisuals();
            transitionStep = TransitionStep.None;
            transitionRoot.SetActive(false);
            phase = Phase.SongSelect;
            CaptureSongChoiceHandSetup();
        }

        private void PrepareSongSelectionVisuals() {
            ResetRoundState();
            songChoiceHandTime = SongChoiceHandTravelDuration;
            dragLane = -1;
            installCtaActive = false;
            gameplayRoot.SetActive(false);
            tutorialRoot.SetActive(false);
            SetGameplayCharactersVisible(false);
            selectionRoot.SetActive(true);
        }

        private void ResetRoundState() {
            if (music != null) {
                music.Stop();

                if (music.clip != null) {
                    music.time = 0f;
                }
            }

            activeNotes.Clear();
            HideAllNotes();
            nextNote = 0;
            score = 0;
            lives = hearts.Length;
            songTime = 0f;
            feedbackUntil = 0f;
            feedbackText.Text = string.Empty;
            scoreText.Text = "0";
            SetHeartState();
            whiteCat.transform.position = whiteCatStartPosition;
            brownCat.transform.position = brownCatStartPosition;
        }

        private void SetGameplayCharactersVisible(bool visible) {
            whiteCat.gameObject.SetActive(visible);
            brownCat.gameObject.SetActive(visible);
            leftPlatform.gameObject.SetActive(visible);
            rightPlatform.gameObject.SetActive(visible);
        }

        private NoteView GetFreeNoteView() {
            foreach (var view in notePool) {
                if (view != null && view.root != null && !view.root.activeSelf) {
                    return view;
                }
            }

            return null;
        }

        private void HideAllNotes() {
            foreach (var view in notePool) {
                if (view != null && view.root != null) {
                    view.root.SetActive(false);
                }
            }
        }

        private Sprite GetNoteSprite(int lane, bool strong) {
            return lane == 0
                ? (strong ? whiteStrongNote : whiteNormalNote)
                : (strong ? brownStrongNote : brownNormalNote);
        }

        private float ColumnX(int note) {
            return layout.ColumnX(note);
        }

        private void SetHeartState() {
            for (int i = 0; i < hearts.Length; i++) {
                if (hearts[i] != null) {
                    hearts[i].sprite = i < lives ? fullHeart : emptyHeart;
                }
            }
        }

        private static void SetCatAnimation(SkeletonAnimation cat, string animation, bool loop, string queued = null) {
            if (cat == null || cat.AnimationState == null ||
                cat.SkeletonDataAsset.GetSkeletonData(false).FindAnimation(animation) == null) {
                return;
            }

            cat.AnimationState.SetAnimation(0, animation, loop);

            if (!string.IsNullOrEmpty(queued) &&
                cat.SkeletonDataAsset.GetSkeletonData(false).FindAnimation(queued) != null) {
                cat.AnimationState.AddAnimation(0, queued, true, 0);
            }
        }

        private bool ValidateReferences() {
            bool valid = sceneReferences != null &&
                gameplayConfig != null &&
                portraitLayoutConfig != null &&
                landscapeLayoutConfig != null &&
                activeLayoutConfig != null &&
                scoringConfig != null &&
                activeSong != null &&
                ActiveChart != null &&
                gameCamera != null &&
                music != null &&
                sceneReferences.layoutRoot != null &&
                activeLayout != null &&
                background != null &&
                activeContent != null &&
                activeContent.Resolve() &&
                whiteCat != null &&
                brownCat != null &&
                leftPlatform != null &&
                rightPlatform != null &&
                selectionRoot != null &&
                tutorialRoot != null &&
                gameplayRoot != null &&
                songChoiceHand != null &&
                tutorialLeftHand != null &&
                tutorialRightHand != null &&
                tutorialLeftArrow != null &&
                tutorialRightArrow != null &&
                transitionRoot != null &&
                irisOverlay != null &&
                irisOverlay.sharedMaterial != null &&
                transitionCatPawn != null &&
                SongButtonsAreValid() &&
                scoreText != null &&
                feedbackText != null &&
                notePool != null &&
                notePool.Length > 0 &&
                whiteNormalNote != null &&
                whiteStrongNote != null &&
                brownNormalNote != null &&
                brownStrongNote != null;

            if (!valid) {
                Debug.LogError(
                    "RhythmGameController is not configured. Assign its Song, Configs and RhythmSceneReferences.",
                    this);
            }

            return valid;
        }

        private bool SongButtonsAreValid() {
            if (songButtons == null || songButtons.Length < 2) {
                return false;
            }

            for (int index = 0; index < songButtons.Length; index++) {
                if (songButtons[index] == null) {
                    return false;
                }
            }

            return true;
        }
    }
}
