using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Rock - Paper - Scissors : starter script
// Follow the slides and complete every TODO.
// 1 = Rock, 2 = Paper, 3 = Scissors, 4 = Unknown ("?")
public class GameController : MonoBehaviour
{
    Image ImgYou;       // your selected image (rock, paper, scissor)
    Image ImgCom;       // computer selected image (rock, paper, scissor)

    TMP_Text TxtYou;        // the score you win
    TMP_Text TxtCom;        // the score computer win
    TMP_Text TxtResult;     // the result

    int cntYou = 0;     // number you win
    int cntCom = 0;     // number computer win
    bool isGameOver = false; 


    private void InitGame()
    {
        // TODO (slides 37-40): find the UI objects by name and get their components.
        // Example:
        // imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        // Also find: ImgCom, TxtYou, TxtCom, TxtResult_

        // TODO: set the text of txtResult to "Select the button below"
        ImgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        ImgCom = GameObject.Find("ImgCom").GetComponent<Image>();

        TxtYou = GameObject.Find("TxtYou").GetComponent<TMP_Text>();
        TxtCom = GameObject.Find("TxtCom").GetComponent<TMP_Text>();
        TxtResult = GameObject.Find("TxtResult").GetComponent<TMP_Text>();

        TxtResult.text = "Select the button below";
    }

    void Start()
    {
        // init the game
        InitGame();
    }

    // Update is called once per frame
    void Update()
    {
        // exit if press escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    // Slides 24-31: link this function to the On Click () event of every button.
    // Pass the button itself as the GameObject parameter.
    public void OnButtonClick(GameObject buttonObject)
    {
        if (isGameOver) return;
        
        Debug.Log(buttonObject.name + " clicked ");

        // TODO (slide 34): get the number from the first character of the button name
        // int you = int.Parse(buttonObject.name.Substring(0, 1));
        // CheckResult(you);
        int you = int.Parse(buttonObject.name.Substring(0, 1));

        CheckResult(you);
    }

    void CheckResult(int yourResult)
    {
        // TODO (slide 33): game logic
        // 1. com = random number 1..3  ->  UnityEngine.Random.Range(1, 4)
        // 2. k = you - com
        // 3. k == 0              -> "Draw."
        //    k == 1 or k == -2   -> "You win."       (cntYou++)
        //    otherwise           -> "Computer win."  (cntCom++)
        // 4. call SetResult(yourResult, comResult)
        int comResult = Random.Range(1, 4);

        int k = yourResult - comResult;

        if (k == 0)
        {
            TxtResult.text = "Draw.";
        }
        else if (k == 1 || k == -2)
        {
            cntYou++;
            TxtResult.text = "You win.";
        }
        else
        {
            cntCom++;
            TxtResult.text = "Computer win.";
        }

        SetResult(yourResult, comResult);

    }

    void SetResult(int you, int com)
    {
        // TODO (slide 41):
        // 1. change imgYou.sprite and imgCom.sprite
        //    Resources.Load("img_" + you, typeof(Sprite)) as Sprite
        // 2. flip the computer image on the x axis: localScale = (-1, 1, 1)
        // 3. update txtYou.text and txtCom.text with the scores
        ImgYou.sprite = Resources.Load<Sprite>("img_" + you);

        ImgCom.sprite = Resources.Load<Sprite>("img_" + com);

        ImgCom.transform.localScale = new Vector3(-1, 1, 1);

        TxtYou.text = cntYou.ToString();

        TxtCom.text = cntCom.ToString();

        if (cntYou >= 3 || cntCom >= 3)
        {
            isGameOver = true;
            GameData.YouScore = cntYou;
            GameData.ComScore = cntCom;
            GameData.Result = cntYou >= 3 ? "You Win!" : "Computer Wins!";
            StartCoroutine(GoToGameOver());
        }
    }

    IEnumerator GoToGameOver()
    {
        yield return new WaitForSeconds(1.5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOverScene");
    }
}