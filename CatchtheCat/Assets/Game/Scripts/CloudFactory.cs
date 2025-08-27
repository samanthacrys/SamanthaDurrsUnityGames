using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SamGame
{

    public class CloudFactory : MonoBehaviour
    {
        public GameObject template;
        public Vector3 startingPosition;
        public Vector2 Scaling;

        private void Awake()
        {
            //Sets the initial cloud game object to off.
            template.SetActive(false);
        }

        private void Start()
        {
            //creates the clouds that will scroll across the screen.
            for (int i = 0; i < 3; i++)
            {
                SpawnCloud();
            }
        }

        //Spawns the clouds and changes their size.
        public void SpawnCloud()
        {
            Vector3 spawnLocation = startingPosition;
            spawnLocation.y = Random.Range(-1.46f, 3.81f);
            spawnLocation.x += Random.Range(0, 10);
            Scaling = new Vector2(Random.Range(0.4f, 3.0f), Random.Range(0.5f, 1.5f));
            GameObject go = Instantiate(template);
            go.SetActive(true);
            go.transform.position = spawnLocation;
            go.transform.localScale = Scaling;
        }

    }
}   