using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class MainScript : MonoBehaviour
{

    bool xTurn = true;
    bool gameOver = false;

    public static bool vsCOmputer = false;

    public TMP_Text winnerText;
    public GameObject winnerPanel;
    public RectTransform winningLine;

    public RectTransform buttonPanel;



    public AudioSource audioSource;

    public AudioClip buttonClickedSound;


   // public TextMeshProUGUI winnerText;


    int moveCounter = 0;
    public Button[] cells;

    string[] board = new string[9];
    int[,] winningCombination =
    {
        {0,1,2},
        {3,4,5},
        {6,7,8},
        {0,3,6},
        {1,4,7},
        {2,5,8},
        {0,4,8},
        {2,4,6},
    };
    public MainScript instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        instance = this;
    }
    void CellClickedSound()
    {
        if (audioSource == null)
        {
            Debug.LogError("empty sound");
        }
        if(buttonClickedSound == null)
        {
            Debug.Log("null sound");
        }
        Debug.Log("sound");
        audioSource.PlayOneShot(buttonClickedSound);
    }
    public void ClickedCell(int index)
    {
        if (gameOver == true)
        {
            return;
            
        }
        


        TMP_Text cellText = cells[index].GetComponentInChildren<TMPro.TMP_Text>();
        if (cellText.text != "" )
        {
            return ;
        }
        CellClickedSound();

        if(vsCOmputer )
        {
            cellText.text = "X";
        }
        else
        {
            if (xTurn)
            {
                cellText.text = "X";
                //board[index] = cellText.text;
            }
            else
            {
                cellText.text = "O";
                // board[index ] = cellText.text;  
            }
        }
        moveCounter++;
        CheckWinner();
        if (vsCOmputer && !gameOver)
        {
            ComputerMove();
        }
        else
        {
            xTurn = !xTurn;
        }
    }
    string CellText(int index)
    {
        return cells[index].GetComponentInChildren<TMPro.TMP_Text>().text;
    }

    void CheckWinner()
    {
        
        if (CellText(0) != "" &&  CellText(1) ==CellText(2) && CellText(0) == CellText(1))
        {
            winnerText.text = CellText(0) + " WINS";
            Debug.Log("SOMEONE WON" +" "+ CellText(0));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(0,1,2);
        }
        else if (CellText(3) != "" && CellText(3) == CellText(4) && CellText(4) == CellText(5))
        {
            winnerText.text = CellText(3) + " WINS";
            Debug.Log("SOMEONE WON" + " " +CellText(3));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(3,4,5);
        }
        else if (CellText(6) != "" && CellText(6) == CellText(7) && CellText(7) == CellText(8))
        {
            winnerText.text = CellText(6) + " WINS";
            Debug.Log("SOMEONE WON" +" " +  CellText(6));
            gameOver = true;
            WinnerBoard();  
            ShowWinningLine(6,7,8);
        }
        else if (CellText(0) != "" && CellText(0) == CellText(3) && CellText(3) == CellText(6))
        {
            winnerText.text = CellText(0) + " WINS";
            Debug.Log("SOMEONE WON" +" " + CellText(0));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(0,3,6);
        }
        else if (CellText(1) != "" && CellText(1) == CellText(4) && CellText(4) == CellText(7))
        {
            winnerText.text = CellText(1) + " WINS";
            Debug.Log("SOMEONE WON" +" "+  CellText(1));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(1,4,7);
        }
        else if (CellText(2) != "" && CellText(2) == CellText(5) && CellText(5) == CellText(8))
        {
            winnerText.text = CellText(2) + " WINS";
            Debug.Log("SOMEONE WON" +" " + CellText(2));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(2,5,8);
        }
        else if (CellText(0) != "" && CellText(0) == CellText(4) && CellText(4) == CellText(8))
        {
            winnerText.text = CellText(0) + " WINS";
            Debug.Log("SOMEONE WON" + " " + CellText(0));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(0,4,8);
        }
        else if (CellText(2) != "" && CellText(2) == CellText(4) && CellText(4) == CellText(6))
        {
            winnerText.text = CellText(2) + " WINS";
            Debug.Log("SOMEONE WON" +" "+  CellText(2));
            gameOver = true;
            WinnerBoard();
            ShowWinningLine(2,4,6);
        }
        else if(moveCounter==9)
        {
            Debug.Log("DRAW");
            gameOver = true;
            WinnerBoard();
        }


    }

    // easy Mode

    //public void ComputerMove()
    //{
    //    List<int> emptyCell = new List<int>();
    //    for (int i=0; i < cells.Length; i++)
    //    {
    //        if (CellText(i) =="")
    //        {
    //            emptyCell.Add(i);
    //        }

    //    }
    //    if (emptyCell.Count > 0)
    //    {
    //        int randomIndex = UnityEngine.Random.Range(0, emptyCell.Count);
    //        int chosenCell = emptyCell[randomIndex];
    //        cells[chosenCell].GetComponentInChildren<TMPro.TMP_Text>().text = "O";
    //        moveCounter++;
    //        CheckWinner();

    //    }
    //}

    //hard mode
    public void ComputerMove()
    {
        int chosenCell = FindWinningMove("O");

        if (chosenCell == -1)
        {
            chosenCell = FindWinningMove("X");
        }

        if (chosenCell == -1)
        {
            List<int> emptyCell = new List<int>();

            for (int i = 0; i < cells.Length; i++)
            {
                if (CellText(i) == "")
                {
                    emptyCell.Add(i);
                }
            }

            if (emptyCell.Count > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, emptyCell.Count);
                chosenCell = emptyCell[randomIndex];
            }
        }

        if (chosenCell != -1)
        {
            cells[chosenCell].GetComponentInChildren<TMP_Text>().text = "O";

            moveCounter++;

            CheckWinner();
        }
    }
    //public void WinnerBoard()
    //{

    //    //if (gameOver == true)
    //    //{
    //    //    winnerPanel.gameObject.SetActive(true);
    //    //    if (moveCounter == 9 && !xTurn)
    //    //    {
    //    //        winnerText.text = "DRAW";
    //    //    }
    //    //    else
    //    //    {
    //    //        winnerText.text = !xTurn ? "O WINS" : "X WINS";
    //    //    }
    //    //}



    //}
    public void WinnerBoard()
    {
        if (gameOver)
        {
            winnerPanel.SetActive(true);

            if (moveCounter == 9 && !IsWinner())
            {
                winnerText.text = "DRAW";
            }
        }
    }

    bool IsWinner()
    {
        for (int i = 0; i < winningCombination.GetLength(0); i++)
        {
            int a = winningCombination[i, 0];
            int b = winningCombination[i, 1];
            int c = winningCombination[i, 2];

            if (CellText(a) != "" &&
                CellText(a) == CellText(b) &&
                CellText(b) == CellText(c))
            {
                winnerText.text = CellText(a) + " WINS";
                return true;
            }
        }

        return false;
    }

    int FindWinningMove(string symbol)
    {
        for (int i = 0; i < winningCombination.GetLength(0); i++)
        {
            int a = winningCombination[i, 0];
            int b = winningCombination[i, 1];
            int c = winningCombination[i, 2];

            if (CellText(a) == symbol &&
                CellText(b) == symbol &&
                CellText(c) == "")
            {
                return c;
            }

            if (CellText(a) == symbol &&
                CellText(c) == symbol &&
                CellText(b) == "")
            {
                return b;
            }

            if (CellText(b) == symbol &&
                CellText(c) == symbol &&
                CellText(a) == "")
            {
                return a;
            }
        }

        return -1;
    }

    public void ShowWinningLine(int a,int b,int c)
    {
        Vector3 firstcell = cells[a].transform.position;
        Vector3 lastcell = cells[c].transform.position;
        winningLine.position = (firstcell   + lastcell)/2f;
        Vector3 direction =lastcell- firstcell;
        float angle =Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;
        winningLine.rotation = Quaternion.Euler(0,0,angle);
        winningLine.gameObject.SetActive(true);
    }
    public void loadScene()
    {
        SceneManager.LoadScene(0);
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void VsAi()
    {
        vsCOmputer = true;
    }
    public void Player()
    {
        vsCOmputer = false;
    }
}
