using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WinManager: MonoBehaviour
{

    [SerializeField] private Transform _winDisp;    //勝敗画像（左右反転する）

    [SerializeField] private TextMeshProUGUI _txtSerifuUI;

    [Header("テキストWinner")]
    [SerializeField] private TextMeshProUGUI _txtResult;

    string[] _serifuTxt =
    {
        "くにへ　かえるんだな\nどのツラ下げて？",
        "俺より強いやつに　会いにいくので",
        "覇王昇降拳を　使わざるまでも\nなかったな",
        "……ふ～ん"
    };

    void Start()
    {
        Sebone.gameState = GameState.Winner;

        int index = Random.Range(0, _serifuTxt.Length);
        _txtSerifuUI.text = _serifuTxt[index];

        if (Sebone.winner == Winner.Left)
        {
            _winDisp.localScale = new Vector3(-1, 1, 1);    // Xをマイナス1にして左右反転
            _txtResult.text = "LEFT WIN!";
        }
        else
        {
            _winDisp.localScale = new Vector3(1, 1, 1);
            _txtResult.text = "RIGHT WIN!";
        }
    }


    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)    //クリックで開始
        {
            SceneManager.LoadScene("Title");
        }
    }
}
