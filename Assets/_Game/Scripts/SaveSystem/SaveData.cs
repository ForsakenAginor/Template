using System;

namespace Source.Scripts.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public GameSettings GameSettings { get; set; } = new();

        public PlayerData PlayerData { get; set; } = new();
    }

    [Serializable]
    public class PlayerData
    {
    }

    [Serializable]
    public class GameSettings
    {
        public string SelectedLanguage { get; set; } = "English";

        public ScreenSettings ScreenSettings { get; set; } = new();

        public AudioSettings AudioSettings { get; set; } = new();
    }

    [Serializable]
    public class ScreenSettings
    {
        public int Index { get; set; } = 4;

        public bool IsFullScreen { get; set; } = true;
    }

    [Serializable]
    public class AudioSettings
    {
        public float MasterVolume { get; set; } = 0.8f;

        public float EffectsVolume { get; set; } = 0.5f;

        public float MusicVolume { get; set; } = 0.4f;
    }
}
