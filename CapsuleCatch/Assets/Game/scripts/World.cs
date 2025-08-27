using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

namespace CapsuleCatchGame
{

    public class World : MonoBehaviour
    {
        public static World Instance;
        public Level activeLevel;
        public Score score;
        public Timer timer;
        public List<PointEarning> capsules;
        public List<string> allLevels;
        public WinLosePanel winLosePanel;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            TraceLog.Trace(System.Reflection.MethodBase.GetCurrentMethod());
            SceneManager.LoadScene(
                allLevels[Random.Range(0, allLevels.Count)], LoadSceneMode.Additive);
        }

        public void GameEnd(bool winLose)
        {
            TraceLog.Trace(System.Reflection.MethodBase.GetCurrentMethod());
            winLosePanel.Show(winLose);
        }
    }

}