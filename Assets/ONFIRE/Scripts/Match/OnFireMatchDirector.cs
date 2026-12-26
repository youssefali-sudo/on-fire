using System;
using UnityEngine;

namespace OnFire.Match
{
    /// <summary>Drives a simple local practice match countdown and duration.</summary>
    public sealed class OnFireMatchDirector : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float lobbyCountdown = 5f;
        [SerializeField, Min(30f)] private float matchDuration = 600f;
        [SerializeField] private bool autoStart = true;

        public OnFireMatchPhase Phase { get; private set; } = OnFireMatchPhase.WaitingForPlayers;
        public float TimeRemaining { get; private set; }
        public event Action<OnFireMatchPhase> PhaseChanged;
        public event Action<float> TimerChanged;

        private float countdown;

        private void Start()
        {
            if (autoStart) StartPracticeMatch();
        }

        public void StartPracticeMatch()
        {
            if (Phase != OnFireMatchPhase.WaitingForPlayers) return;
            countdown = lobbyCountdown;
            SetPhase(OnFireMatchPhase.Starting);
        }

        private void Update()
        {
            if (Phase == OnFireMatchPhase.Starting)
            {
                countdown -= Time.deltaTime;
                TimerChanged?.Invoke(Mathf.Max(0f, countdown));
                if (countdown <= 0f)
                {
                    TimeRemaining = matchDuration;
                    SetPhase(OnFireMatchPhase.InProgress);
                }
            }
            else if (Phase == OnFireMatchPhase.InProgress)
            {
                TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
                TimerChanged?.Invoke(TimeRemaining);
                if (TimeRemaining <= 0f) FinishMatch();
            }
        }

        public void FinishMatch()
        {
            if (Phase != OnFireMatchPhase.InProgress) return;
            SetPhase(OnFireMatchPhase.Finished);
        }

        public void ResetMatch()
        {
            TimeRemaining = 0f;
            countdown = 0f;
            SetPhase(OnFireMatchPhase.WaitingForPlayers);
        }

        private void SetPhase(OnFireMatchPhase value)
        {
            Phase = value;
            PhaseChanged?.Invoke(value);
        }
    }
}
