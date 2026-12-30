using Source.Scripts.SaveSystem;
using UnityEditor;
using UnityEngine;

namespace Source.Scripts.Utility.Editor
{
    public static class PlayerPrefsTools
    {
        [MenuItem("Tools/Saves/Reset SavedData")]
        public static void ResetSave()
        {
            if (EditorUtility.DisplayDialog("Reset SavedData", "Delete the local save for this project?", "Reset", "Cancel") == false)
                return;

            PlayerPrefs.DeleteKey(PlayerPrefsSaveLoadService.DefaultKey);
            PlayerPrefs.Save();
        }

        [MenuItem("Tools/Saves/Reset All PlayerPrefs")]
        public static void ResetAllPlayerPrefs()
        {
            if (EditorUtility.DisplayDialog("Reset PlayerPrefs", "Delete every PlayerPrefs key for this project?", "Reset All", "Cancel") == false)
                return;

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
