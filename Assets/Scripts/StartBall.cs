using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.GraphView.GraphView;

public class StartBall : MonoBehaviour
{
    [Header("スタート時のボールスピード")]
    public float startBallSpeed = 10.0f;
    //[SerializeField] private float _startBallSpeed = 10.0f;

    private Rigidbody2D _rb;
    private bool _isStarted = false;

    //ボール位置用
    private float _ballPosY = 1.5f; //デフォ位置は中央

    [Header("テキストClick")]
    [SerializeField] private TextMeshProUGUI _txtResult;

    [Header("テキストRally")]
    [SerializeField] private TextMeshProUGUI _txtRally;

    [Header("Sebone")]
    [SerializeField] private Sebone _sebone;    //Seboneを参照アタッチ



    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();           // このオブジェクト（ball）のRigidbodyを取得
        // _rb.linearVelocity = Vector2.right * speed;  //Vector2.right は(1, 0)と同じです。

        ResetBall();    //ボール位置を初期化

        //Vector2 baseDir = Random.Range(0, 2) == 0 ? Vector2.left : Vector2.right;
        //Debug.Log("Start実行");
        //Debug.Log(_rb);
    }

    void Update()
    {
        if (!_isStarted && Mouse.current.leftButton.wasPressedThisFrame)    //スタートしていない＆クリックで開始
        {
            _isStarted = true;  //スタートしました

            //ランダムに角度をつけて
            float _angle = Random.Range(-45f, 45f);
            // Debug.Log($"角度:{_angle}");

            // 右方向へ発射
            //Vector2 _dir = Quaternion.Euler(0, 0, _angle) * Vector2.right;
            //Vector2 _dir = Quaternion.Euler(0, 0, _angle) * Vector2.left;

            //ランダム整数型では最大値は含まれない。0,2は、0または1
            // ? 三項演算子。if(a){A;}else(b){B;}と同じ。
            Vector2 _baseDir = Random.Range(0, 2) == 0 ? Vector2.left : Vector2.right;
            Vector2 _dir = Quaternion.Euler(0, 0, _angle) * _baseDir;

            //Debug.Log($"_dir:{_dir}");

            _rb.linearVelocity = _dir * startBallSpeed;

            // Debug.Log(_rb.linearVelocity);
            // Debug.Log($"速度{_rb.linearVelocity.magnitude}");    //ボール速度確認

            _txtResult.enabled = false;  //非表示のリザルト枠を表示
            _txtResult.text = ""; //念のためテキストを空に

            _sebone.rally = 0;   //ラリー回数初期化
            _txtRally.text = $"Rally: {_sebone.rally}"; //ラリー数表示更新


        }
    }

    /*
    void FixedUpdate()  //物理演算のタイミング
    {
        //_rb.linearVelocity = _rb.linearVelocity.normalized * speed;   
        //　減速しないように、毎回速度を一定に保つ

        // _rb.linearVelocity = Vector2.right * speed;

        if (!_isStarted) return;

        // _rb.linearVelocity = _rb.linearVelocity.normalized * ballSpeed;

    }
    */

    public void ResetBall()
    {
        // ボールの開始位置ランダム決定
        _ballPosY = Random.Range(4.8f, -2.2f);
        transform.position = new Vector3(0, _ballPosY, 0);

        _rb.linearVelocity = Vector2.zero;

        _isStarted = false;

        _txtResult.enabled = true;  //非表示のリザルト枠を表示
        _txtResult.text = "Click to serve!";
    }
}