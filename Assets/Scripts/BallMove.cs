using UnityEngine;
using TMPro;


public class BallMove : MonoBehaviour
{
    private Rigidbody2D _rb;

    //[Header("スタート時のボールスピード(スクリプト)")]
    //[SerializeField] StartBall _startBallSpeed;
    private StartBall _startBall;
    private float _ballSpeed;
    private float _ballx;

    //public int rally;


    [Header("テキストボール座標")]
    [SerializeField] private TextMeshProUGUI _txtBallPos;   //ボール座標表示

    [Header("テキストScore")]
    [SerializeField] private TextMeshProUGUI _txtScore;
    [SerializeField] private Sebone _sebone;    //Seboneを参照（スコア用）アタッチ

    [Header("テキストRally")]
    [SerializeField] private TextMeshProUGUI _txtRally;

    [Header("ボール残像用")]
    public GameObject afterImagePrefab; //残像プレハブのアタッチ
    private float _timer;
    [SerializeField] private float _zanzoSeiseiTime = 0.02f ;

    [Header("パーティクル")]
    [SerializeField] private GameObject _hitEffectPrefab; //HitEffectをアタッチ

    [Header("勝利点数")]
    [SerializeField] private int _winCount = 10; //デフォルトは10


    //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
    void Start()
    {
        _startBall = GetComponent<StartBall>();
        _ballSpeed = _startBall.startBallSpeed;
        _rb = GetComponent<Rigidbody2D>();  //StartでGetしておく
        //_rb.linearVelocity = _rb.linearVelocity.normalized * _ballSpeed;

        //初期スコア表示
        _txtScore.text = $"{_sebone.scoreLeft} ― {_sebone.scoreRight}";

        _sebone.rally =0;   //ラリー回数初期化
        _txtRally.text = $"Rally: {_sebone.rally}"; //ラリー数表示更新

    }

    //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
    void Update()
    {
        if (Sebone.gameState == GameState.InGame)   //InGame中なら、各種判定とボール演出
        {
            _ballx = transform.position.x;  //ボールのX座標を取得
            if (_ballx < -9 || _ballx > 9) Hajikko();  //ボールが画面外に出た判定との処理
            Zanzo();    //ボールの残像を描画
        }


        //_txtBallPos.text = (_ballx).ToString(); //デバッグ表示・ボールの座標
    }

    //■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■■
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //撃ち返すたびに加速
            _ballSpeed += 1.0f;
            //_rb.linearVelocity = _rb.linearVelocity.normalized * _ballSpeed;
            //Debug.Log($"速度{_rb.linearVelocity.magnitude}");    //ボール速度確認


            /* ランダム角度はボツ
            //今のボールの角度を取得して
            float _angleNow = Mathf.Atan2(_rb.linearVelocity.y,_rb.linearVelocity.x) * Mathf.Rad2Deg;
            Vector2 _dirNow = _rb.linearVelocity.normalized;

            //ちょっとだけランダムに角度をつけて
            float _angleAdd = Random.Range(-5.0f, 5.0f);
            //Vector2 _baseDir = Random.Range(0, 2) == 0 ? Vector2.left : Vector2.right;
            _angleNow =+ _angleAdd;
            */

            //ボールとパドルの接触位置を取得
            //ContactPoint2D contact = collision.contacts[0];
            //Debug.Log("接触位置：" + contact.point);

            float paddleY = collision.transform.position.y;
            float hitY = transform.position.y;

            // -1 ～ 1
            float offset = (hitY - paddleY) / 1.5f;
            Vector2 dir = new Vector2(-Mathf.Sign(_rb.linearVelocity.x),offset).normalized;

            _rb.linearVelocity = dir * _ballSpeed;  //ボール射出！


            _sebone.rally++;   //ラリー回数+1
            _txtRally.text = $"Rally: {_sebone.rally}"; //ラリー数表示更新

        }

        //ヒットエフェクト
        GameObject _hitEffect = Instantiate(_hitEffectPrefab,transform.position,Quaternion.identity);
        Destroy(_hitEffect, 1.0f);
    }

    void Hajikko()  //ボールが画面外に出たか判定
    {
        //float _ballx = transform.position.x;
        if (_ballx < -9) //ボールが左端に！
        {
            _rb.linearVelocity = Vector2.zero;  //ボールを止める

            // Destroy(gameObject);    //ボールを消す（のは、やめた）
            _sebone.scoreRight += 1;    //右プレイヤースコア加算
        }

        if (_ballx > 9) //ボールが右端に！
        {
            _rb.linearVelocity = Vector2.zero;  //ボールを止める
            _sebone.scoreLeft += 1;    //左プレイヤースコア加算
        }
        _txtScore.text = $"{_sebone.scoreLeft} - {_sebone.scoreRight}"; //スコア表示更新

        if (_sebone.scoreLeft >= _winCount)
        {
            Sebone.winner = Winner.Left;
            Sebone.gameState = GameState.Result;
            return;
        }

        if (_sebone.scoreRight >= _winCount)
        {
            Sebone.winner = Winner.Right;
            Sebone.gameState = GameState.Result;
            return;
        }

        _ballSpeed = _startBall.startBallSpeed; //加速の初期化
        _startBall.ResetBall(); //ボール位置の初期化

    }

    void Zanzo()    //ボールの残像をインスタンティエートで生成
    {
        _timer += Time.deltaTime;

        if (_timer > _zanzoSeiseiTime)
        {
            GameObject afterImage =
                Instantiate(
                    afterImagePrefab,
                    transform.position,
                    transform.rotation
                );

            //Destroy(afterImage, 0.5f);    //残像削除は残像自身(AfterImage.cs)で行う

            _timer = 0;
        }
    }
}
