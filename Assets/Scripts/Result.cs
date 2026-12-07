using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Result : MonoBehaviour
{
    [Header("テキストWinner")]
    [SerializeField] private TextMeshProUGUI _txtResult;

    void Update()
    {
        if (Sebone.gameState != GameState.Result) return;

        _txtResult.enabled = true;  //非表示のリザルト枠を表示

        if (Sebone.winner == Winner.Left)
        {
            _txtResult.text = "LEFT WIN!";
        }
        else
        {
            _txtResult.text = "RIGHT WIN!";
        }
        Invoke("LoadResult", 3.0f);
    }

    public void LoadResult()
    {
        Debug.Log("Winner");
        SceneManager.LoadScene("Winner");
    }
}
