using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

namespace SamGame
{
    /// <summary>
    /// In this script you need to create the code that will let the player move
    /// the dog left, right and jump. You can do this any why you, for example
    /// can make physics with rigidbodies and collider2D or you can make it move
    /// using just the transform.position. Your choice.
    /// </summary>
    public class MoveDog : MonoBehaviour
    {
        public Text score;
        private int total;
        public Rigidbody2D rb;
        public Vector2 upForce;
        public Vector2 leftForce;
        public Vector2 rightForce;
        public GameObject cat;
        public SpriteRenderer rend;
        public GameObject continueButton;

        //removes the continue button from the screen until ready to be active.
        private void Start()
        {
            continueButton.SetActive(false);
        }
        private void Update()
        {
            //the control of the dog to let it move and turn around.

            if (Input.GetKey(KeyCode.A))
            {
                rb.AddForce(leftForce);
                transform.eulerAngles = new Vector2(0, 0);
            }
            if (Input.GetKey(KeyCode.D))
            {
                rb.AddForce(rightForce);
                transform.eulerAngles = new Vector2(0, 180);
            }
            if (Input.GetKey(KeyCode.W))
            {
                rb.AddForce(upForce);
            }
            //calls the youwin method when the player reaches five.
            if (total == 5)
            {
                print("This is an Example");
                YouWin();
            }
        }

        //when the dog colliders with the cat, it plays the woof and increases the score.
        private void OnTriggerEnter2D(Collider2D other)
        {
            AddScore();
            SoundEffects.Instance.Play(SoundEffectClips.Woof);
        }

        //increases the score by one and displays it on the screen.
        void AddScore()
        {
            total++;
            score.text = total.ToString();
        }

        //ends the level, changes the score, activates the button, and removes hte cat from the game.
        void YouWin()
        {
            ChangeFont();
            score.text = "You Win";
            continueButton.SetActive(true);
            CatExplode();
        }

        //exits the game after a certain period of time.
        public void OnExitToMenu()
        {
            Time.timeScale = oldTimeScale;
        }


        private float oldTimeScale;

        //Ends the level.
        void EndGame()
        {
            oldTimeScale = Time.timeScale;
            Time.timeScale = 0;
        }

        //Changes the appearance of the font.
        private void ChangeFont()
        {
            score.color = Color.red;
            score.fontStyle = FontStyle.BoldAndItalic;
            score.fontSize = 90;
        }

        //removes the cat sprite from the game when the criteria is met.
        private void CatExplode()
        {
            if (cat.gameObject.tag == "cat" && total == 5)
            {
                cat.SetActive(false);
            }
        }
    }
}