using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("セリフプレハブ")]
    [SerializeField] private GameObject _serifuPrefab; //Serifuをアタッチ

    private GameObject _nowSerifu;

    void Start()
    {
        Application.targetFrameRate = 30;
    }

    void Update()
    {
        if(Sebone.gameState == GameState.InGame) MovePaddle(); //InGame中なら、パドル動かせる
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))      //ボールに接触＝短いセリフ表示
        {
            /*
            if (_nowSerifu != null) Destroy(_nowSerifu);
            int index = Random.Range(0, _serifuTxt.Length);
            */
            if (_nowSerifu != null) Destroy(_nowSerifu);

            int index = Random.Range(0, SerifuData.SerifuTxt.Length);
            //_nowSerifu.GetComponent<Serifu>() .SetMessage(SerifuData.SerifuTxt[index]);


            _nowSerifu = Instantiate(_serifuPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
            _nowSerifu.GetComponent<Serifu>().SetMessage(SerifuData.SerifuTxt[index]);
            //_nowSerifu.GetComponent<Serifu>().SetMessage(_serifuTxt[index]);
            _nowSerifu.GetComponent<SerifuFollow>().target = transform;

            Destroy(_nowSerifu, 1.5f);

            //セリフ表示位置
            //_paddlePosY = transform.position.y;  //パドルのY座標を取得

            //Vector3 _pos = transform.position + Vector3.up * 1.5f;

            //GameObject _serifu = Instantiate(_serifuPrefab, _pos, Quaternion.identity, transform);
            /*
            GameObject _serifu = Instantiate(_serifuPrefab, transform.position + Vector3.up, Quaternion.identity);

            _serifu.GetComponent<Serifu>().SetMessage(_serifuTxt[index]);
            _serifu.GetComponent<SerifuFollow>().target = transform;    //表示場所（パドルの上）

                        // テキスト変更
            TMP_Text _txt = _serifu.GetComponentInChildren<TMP_Text>();
            _txt.text = _serifuTxt[index];
            
            Destroy(_serifu, 1.5f);   //２秒後に消す
            */

        }
    }


    private void MovePaddle()
    {
        Vector2 _mousePos = Mouse.current.position.ReadValue(); // マウスポインタの座標を取得
        Vector3 _worldPos = Camera.main.ScreenToWorldPoint(_mousePos);    // ゲーム画面上の座標に変換
        Vector3 _pos = transform.position;
        if (_worldPos.y < -2.0f) _worldPos.y = -2.0f;
        if (_worldPos.y > 4.5f) _worldPos.y = 4.5f;
        _pos.y = _worldPos.y;
        transform.position = _pos;


        //float _paddlePosX = transform.position.x;
        //_worldPos.x = _paddlePosX;  // バーが左右に動かないように、移動前の位置を次の移動位置へ上書き
        //_worldPos.z = 0.0f;  // z座標：バーが画面手前や奥へ行かないように固定
        //transform.position = _worldPos;  // アタッチされたオブジェの座標をマウスの座標へ表示
    }
}