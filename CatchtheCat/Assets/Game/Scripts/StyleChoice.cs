using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SamGame
{
    /// <summary>
    /// This class manages the style choice menu.
    /// </summary>
    public class StyleChoice : MonoBehaviour
    {
        //will load a scene that is determined by the button called.
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        //exits the game when clicking the button.
        public void exitGame()
        {
            Application.Quit();
        }
    }
}
