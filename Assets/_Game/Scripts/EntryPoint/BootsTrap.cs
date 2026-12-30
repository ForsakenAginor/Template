using System.Collections;
using Source.Scripts.General;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Source.Scripts.EntryPoint
{
    public class BootsTrap : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return null;
            SceneManager.LoadScene(Scenes.Menu.ToString());
        }
    }
}
