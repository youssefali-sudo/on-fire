namespace OnFire.Match
{
    public enum OnFireMatchPhase
    {
        WaitingForPlayers,
        Starting,
        InProgress,
        Finished
    }

    /// <summary>
    /// Small local match-state model for the prototype.
    /// The network session will later replicate authoritative phase changes.
    /// </summary>
    public sealed class OnFireMatchState
    {
        public OnFireMatchPhase Phase { get; private set; } =
            OnFireMatchPhase.WaitingForPlayers;

        public bool TryStart()
        {
            if (Phase != OnFireMatchPhase.WaitingForPlayers)
                return false;

            Phase = OnFireMatchPhase.Starting;
            return true;
        }

        public bool BeginMatch()
        {
            if (Phase != OnFireMatchPhase.Starting)
                return false;

            Phase = OnFireMatchPhase.InProgress;
            return true;
        }

        public bool FinishMatch()
        {
            if (Phase != OnFireMatchPhase.InProgress)
                return false;

            Phase = OnFireMatchPhase.Finished;
            return true;
        }

        public void Reset()
        {
            Phase = OnFireMatchPhase.WaitingForPlayers;
        }
    }
}
