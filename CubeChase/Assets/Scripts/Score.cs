using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace SquareChase
{
    public class Score : MonoBehaviour
    {
        public TMP_Text text;

        public static Score Instance;

        private int scoreValue;

        public static int Value
        {
            get
            {
                return Instance.scoreValue;
            }
            set
            {
                Instance.scoreValue = value;
                Instance.text.text = value.ToString();
            }
        }

        private void Awake()
        {
            Instance = this;
        }

        public static void Show()
        {
            Instance.gameObject.SetActive(true);
        }
    }
}