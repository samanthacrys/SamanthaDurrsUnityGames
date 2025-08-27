using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CapsuleCatchGame
{

    public class PointsEarned : MonoBehaviour
    {
        public int value = 1;

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                //Increase score
                World.Instance.score.AddPoints(value);

                //create a new point earning.
                PointsEarned pointEarning = Instantiate(this);
                pointEarning.transform.position =
                    new Vector3(Random.Range(-20f, 20f),
                    5f,
                    Random.Range(-20f, 20f));
                Color capColor = Random.ColorHSV();
                pointEarning.GetComponent<Renderer>().material.color = capColor;
            }
        }

    }
}
