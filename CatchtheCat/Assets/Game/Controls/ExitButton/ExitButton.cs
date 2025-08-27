using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SamGame
{
    public class ExitButton : MonoBehaviour
    {
        public void OnClick()
        {
            SceneManager.LoadScene("menuScene");
        }
    }
}