using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SamGame
{
    public class ObstacleFactory : MonoBehaviour
    {
        public GameObject obstacle;
        public Vector3 ObstaclePosStart;

        private void Awake()
        {
            //Sets the game object to off before the game starts.
            obstacle.SetActive(false);
        }

        private void Start()
        {
            //spawns the obstacles to fall from the sky.
            for (int i = 0; i < 2; i++)
            {
                StartCoroutine(TimedObstacle(i * 2));
            }
        }

        //causes a time delay between the obstacles appearances.
        IEnumerator TimedObstacle(float timed)
        {
            yield return new WaitForSeconds(timed);
            SpawnObstacle();
        }

        //Creates the objects to spawn at random intervals and sets true.
        private void SpawnObstacle()
        {
            Vector3 ObstacleSpawnPos = ObstaclePosStart;
            ObstacleSpawnPos.y = 6;
            ObstacleSpawnPos.x += Random.Range(-6, 8);
            GameObject go = Instantiate(obstacle);
            go.SetActive(true);
            go.transform.position = ObstacleSpawnPos;
        }
    }
}
