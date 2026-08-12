using System;
using System.Collections.Generic;
using UnityEngine;

namespace DuetCatsPlayable {
    public enum RhythmPhase {
        SongSelect,
        Tutorial,
        Playing,
        Transition
    }

    public enum RhythmTransitionStep {
        None,
        Waiting,
        Closing,
        CatPawn,
        CatPawnHold,
        Opening
    }

    public sealed class RhythmRoundState {
        public RhythmPhase phase;
        public int nextNote;
        public int score;
        public int lives;
        public int dragLane = -1;
        public float songTime;
        public float feedbackUntil;
        public bool installCtaActive;
    }

    public sealed class RhythmTutorialState {
        public float songChoiceHandTime;
        public float songChoiceHandOffsetX;
        public float dragTutorialTime;
        public Vector3 leftHandStart;
        public Vector3 rightHandStart;
        public Vector3 leftArrowStart;
        public Vector3 rightArrowStart;
    }

    public sealed class RhythmTransitionState {
        public RhythmTransitionStep step;
        public float time;
        public float holdDuration;
        public Vector3 catPawnBaseScale;
    }

    [Serializable]
    public sealed class RhythmMidiNote {
        public int id;
        public int n;
        public int v;
        public int pid;
        public float ta;
        public float ts;
        public float d;
    }

    public sealed class RhythmActiveNote {
        public RhythmMidiNote source;
        public int lane;
        public float x;
        public RhythmGameController.NoteView view;
    }

    public sealed class RhythmNoteState {
        public readonly List<RhythmActiveNote> activeNotes = new List<RhythmActiveNote>();
        public RhythmMidiNote[] chart = new RhythmMidiNote[0];
    }
}
