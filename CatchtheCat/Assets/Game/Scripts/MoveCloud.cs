using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SamGame
{
    /// <summary>
    /// This class is made to move the cloud in the background across the sky and return it.
    /// </summary>
    public class MoveCloud : MonoBehaviour
    {
        public float speed = 5f;

        private void Update()
        {
            transform.Translate(-speed * Time.deltaTime, 0 , 0);
        }
    }
}
