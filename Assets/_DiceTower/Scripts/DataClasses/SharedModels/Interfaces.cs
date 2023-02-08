namespace _DiceTower.Scripts.DataClasses.SharedModels {
    /// <summary> Class used by the RoomController. </summary>
    public interface IMinigame {
        DataBaseManager DataBaseManager { get; set; }
        MinigameData MinigameData { get; set; }
        MinigameResult MinigameResult { get; set; }

        public virtual void SetMinigame(RoomType _minigameSegmentType) =>
            MinigameData = DataBaseManager.GetRandomMinigameData(_minigameSegmentType);

        void StartMinigame();
        void FinishMinigame() {
            switch (MinigameResult) {
                case MinigameResult.Win: Win(); break;
                case MinigameResult.Tie: Tie(); break;
                case MinigameResult.Lose: Lose(); break;
                default:
                    break;
            }
        }

        void Win();
        void Tie();
        void Lose();
    }
}