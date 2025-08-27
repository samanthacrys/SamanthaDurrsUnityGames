using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace SquareChase
{
    public class Square : MonoBehaviour, IPointerDownHandler
    {
        public Rigidbody2D rb;
        public BoxCollider2D boxColloder2D;

        public float speedLeft = -100f;
        public float speedRight = 100f;
        public float speedUp = 100f;
        public float speed = 100f;

        public Sprite spriteClicked;
        public Sprite spriteNotClicked;

        public Image image;
        public RectTransform rectTransform;

        private bool isClickable = true;

        private void Awake()
        {
            image.sprite = spriteNotClicked;
            image.color = Random.ColorHSV();
            rectTransform.sizeDelta = new Vector2(Random.Range(50, 100), Random.Range(50, 100));
            boxColloder2D.size = rectTransform.sizeDelta;
        }

        private void Start()
        {
            InvokeRepeating("MoveSquare", 1f, 1f);
        }

        public void MoveSquare()
        {
            int value = Random.Range(0, 100);

            if (value < 25)
            {
                rb.AddForce(new Vector2(0, speedUp));
            }
            else if (value >= 25 && value < 50)
            {
                rb.AddForce(new Vector2(speedLeft, 0));
            }
            else if (value >= 50 && value < 75)
            {
                rb.AddForce(new Vector2(speedRight, 0));
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (isClickable == false)
            {
                return;
            }

            ++Score.Value;
            if (GameController.Instance.HandleWinCondition())
            {
                //do something special on win.
            }
            if (Score.Value % 4 == 0)
            {
                isClickable = false;

                image.sprite = spriteClicked;

                GameController.Instance.CreateSquare();
            }
        }
    }
}