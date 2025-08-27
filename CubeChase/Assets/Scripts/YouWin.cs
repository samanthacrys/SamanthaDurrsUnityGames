using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace SquareChase
{
    public class YouWin : MonoBehaviour
    {
        public static YouWin Instance;

        private void Awake()
        {
            Instance = this;
            gameObject.SetActive(false);
        }

        public static void Show()
        {
            Instance.gameObject.SetActive(true);
        }
    }
}
