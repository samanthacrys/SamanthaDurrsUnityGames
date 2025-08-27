using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SquareChase
{
    public class GameController : MonoBehaviour
    {
        public static GameController Instance;
        public List<Square> squares;
        public Square template;

        private void Awake()
        {
            Instance = this;
            squares = new List<Square>();
            Score.Value = 0;

            CreateSquare();
        }

        public Square CreateSquare()
        {
            Square newSquare = Instantiate(template);
            newSquare.transform.SetParent(transform.parent, false);

            newSquare.gameObject.SetActive(true);

            if (squares.Count > 0)
            {
                newSquare.transform.position = squares[squares.Count - 1].transform.position;
                newSquare.MoveSquare();
            }

            squares.Add(newSquare);

            return newSquare;
        }

        public bool HandleWinCondition()
        {
            bool rc = false;
            if (squares.Count == 3)
            {
                YouWin.Show();
                rc = true;
            }

            return rc;
        }



    }
}

