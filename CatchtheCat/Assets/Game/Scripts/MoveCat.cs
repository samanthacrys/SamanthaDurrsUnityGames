using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

namespace SamGame
{
    /// <summary>
    /// The cat script is controlled by the computer. You can use the physics if want to
    /// or you can use the transform potion. You will need to use Unity's Random function
    /// which is Random.Range().
    ///
    /// You can control all of the timing with invoke, a coroutine or even in update if
    /// you don't mind checking the time manually for example:
    ///
    /// Invoke() and InvokeRepeating() can be called from start and you can simply
    /// do something like InvokeRepeating(1, MyFunction) and every 1 second it will
    /// call MyFunction()
    /// This checks a variable for the next time to update and if it is update time
    /// does something.
    /// 
    /// private float waitTime = 1f;
    /// private float checkTime = 0f;

    /// private void Update()
    /// {
    ///     if (Time.time > checkTime)
    ///     {
    ///         //Time to do something...
    ///         checkTime = Time.time + waitTime;
    ///     }
    /// }
    /// rb.AddForce(new Vector2(speedLeft, 0));
    /// </summary>
    public class MoveCat : MonoBehaviour
    {
        public Text score;
        public Transform target;
        public float speedLeft = -100f;
        public float speedRight = 100f;
        public float speedUp = 100f;
        public Rigidbody2D rb;
        private ParticleSystem _psystem;

        //turns on the particle system for the cat.
        private void Awake()
        {
            _psystem = GetComponent<ParticleSystem>();
        }

        //calls to the moveme method to make the cat move.
        private void Start()
        {
            InvokeRepeating("MoveMe", 1f, 1f);
        }

        //a method that determines randomly which direction the cat goes and adds force to do it.
        private void MoveMe()
        {
            int value = Random.Range(0, 100);

            if (value < 25)
            {
                rb.AddForce(new Vector2(0, speedUp));
            }
            else if (value >= 25 && value < 50)
            {
                rb.AddForce(new Vector2(speedLeft, 0));
                transform.eulerAngles = new Vector2(0, 180);
            }
            else if (value >= 50 && value < 75)
            {
                rb.AddForce(new Vector2(speedRight, 0));
                transform.eulerAngles = new Vector2(0, 0);
            }
        }


        //when  the cat collides wit hthe dog, it ensures that theat meows and plays its effect.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("dog"))
            {
                SoundEffects.Instance.Play(SoundEffectClips.Meow);
                _psystem.Play();
            }
        }
    }
} 