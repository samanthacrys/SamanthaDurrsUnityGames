using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CapsuleCatchGame
{
    public class Player : MonoBehaviour
    {
        public static Player Instance;

        public GameObject cube;
        public Rigidbody rb;

        private void Awake()
        {
            //TraceLog.Trace(System.Reflection.MethodBase.GetCurrentMethod());
            Instance = this;
            Color newColor = Random.ColorHSV();
            GetComponent<Renderer>().material.color = newColor;
        }

        private void FixedUpdate()
        {
            //TraceLog.Trace(System.Reflection.MethodBase.GetCurrentMethod());
            Vector3 m_Input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

            rb.AddForce(m_Input, ForceMode.VelocityChange);
        }
    }
}
