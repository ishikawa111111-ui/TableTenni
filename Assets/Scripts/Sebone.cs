using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.VisualScripting.Icons;
using static UnityEditor.Experimental.GraphView.GraphView;

public enum GameState           // ゲームの状態：GameStateという自作の型 enum 列挙型
{
    Title,      //タイトル画面シーン
    GameStart,  // 開始演出(ボール射出)
    InGame,     // ゲーム中
    Pause,      //ポーズ
    Result,     // ゲームセット（終了）
    Winner,    // ゲーム終了演出
}

public enum Winner
{
    None,
    Left,
    Right
}


public class Sebone : MonoBehaviour
{
    public static GameState gameState = GameState.InGame;    // ゲームの状態
    [Header("テキストGreen")]
    [SerializeField] private TextMeshProUGUI _txtGreen;


    [Header("テキストInfo")]
    [SerializeField] private TextMeshProUGUI _txtResult;    //開幕に表示を消す＆PAUSE

    /*
    [Header("Pause")]
    [SerializeField] private GameObject _pauseTxt;
    */

    /*
    RegionInfo _region = RegionInfo.CurrentRegion;
    SystemLanguage _language = Application.systemLanguage;
    TimeZoneInfo _tmz = TimeZoneInfo.Local;
    */
    //    string _dateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

    /*
    string _language = Application.systemLanguage.ToString();
    string _country = RegionInfo.CurrentRegion.Name;
    string _timezone = TimeZoneInfo.Local.DisplayName;
    */

    // [HideInInspector] public int scoreLeft  = 0;
    //    [HideInInspector] public int scoreRight = 0;
    public int scoreRight = 0;
    public int scoreLeft = 0;

    public int rally = 0;

    public static Winner winner = Winner.None;


    [SerializeField] private Cpu _cpuL;
    [SerializeField] private PlayerMove _playerL;


    //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
    void Start()
    {
        gameState = GameState.InGame;

        //string _language = Application.systemLanguage.ToString();
        //string _country = RegionInfo.CurrentRegion.Name;
        //string _timezone = TimeZoneInfo.Local.DisplayName;

        //スコア初期化
        scoreLeft = 0;
        scoreRight = 0;
        rally = 0;

        _txtResult.enabled = false;

        switch (GameData.gameMode)
        {
            case GameMode.CpuVsP1:
                _cpuL.enabled = true;
                _playerL.enabled = false;
                break;

            case GameMode.P1VsP1:
                _cpuL.enabled = false;
                _playerL.enabled = true;
                break;
        }
    }

    //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
    void Update()
    {
        /*
        _txtGreen.text = ($"{DateTime.Now}" +
            $"\nOS言語：{_language}" +
            $"\n国・地域：{_region.DisplayName}({_region.DisplayName})" +
            $"\nタイムゾーン：{_tmz}");
        */
        //_txtGreen.text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        _txtGreen.text =
            $"タイムゾーン: {TimeZoneInfo.Local.DisplayName}\n" +
            $"{DateTime.Now}\n" +
            $"地域: {RegionInfo.CurrentRegion.Name}\n" +
            $"言語: {Application.systemLanguage}\n";


        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (gameState == GameState.InGame)
            {
                PauseGame();
            }
            else if (gameState == GameState.Pause)
            {
                ResumeGame();
            }
        }
    }
    void PauseGame()    //ポーズ
    {
        //_txtResult.SetActive(true);
        _txtResult.enabled = true;
        _txtResult.text = "PAUSE";

        gameState = GameState.Pause;
        Time.timeScale = 0f;        //進行速度をゼロ（ストップ）に
    }
    void ResumeGame()   //ポーズ復帰
    {
        _txtResult.enabled = false;
        _txtResult.text = "";   //念のためテキストも空に
        gameState = GameState.InGame;
        Time.timeScale = 1f;        //進行速度を1f(1.0f倍＝通常速度)に
    }
}
