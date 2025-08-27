using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SamGame
{
    public class RespawnClouds : MonoBehaviour
    {
        public CloudFactory cloudFactory;

        //destroys the clouds when they hit the left edge collider and turns on the spawn cloud function.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.tag == "clouds")
            {
                Destroy(other.gameObject);
                    cloudFactory.SpawnCloud();
            }
        }
    }
}