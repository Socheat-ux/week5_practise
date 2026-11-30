using UnityEngine;
using TMPro;

public class GameOverDisplay : MonoBehaviour
{
    public TMP_Text resultText;

    void Start()
    {
        resultText.text = GameData.Result + "\n\n" + GameData.YouScore + "   :   " + GameData.ComScore;
    }
}