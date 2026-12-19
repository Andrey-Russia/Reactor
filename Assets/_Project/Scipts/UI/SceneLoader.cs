using UnityEngine;
using UnityEngine.SceneManagement;

namespace CoinGame.UI
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}