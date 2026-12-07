using UnityEngine;

public class Cpu : MonoBehaviour
{
    [SerializeField] private Transform _ball;
    [SerializeField] private Rigidbody2D _ballRb;
    [SerializeField] private float _moveSpeed = 4.0f;
    //private GameObject _nowSerifu;
    //[Header("セリフプレハブ")]
    //[SerializeField] private GameObject _serifuPrefab; //Serifuをアタッチ


    void Update()
    {
        if (Sebone.gameState == GameState.InGame) MoveCpuPaddle(); //InGame中なら、CPUパドル動かせる
    }
    /*
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))      //ボールに接触
        {
            if (_nowSerifu != null) Destroy(_nowSerifu);

            int index = Random.Range(0, SerifuData.SerifuTxt.Length);

            _nowSerifu = Instantiate(_serifuPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
            _nowSerifu.GetComponent<Serifu>().SetMessage(SerifuData.SerifuTxt[index]);
            _nowSerifu.GetComponent<SerifuFollow>().target = transform;

            Destroy(_nowSerifu, 1.5f);
        }
    }
    */

    void MoveCpuPaddle()
    {
        float targetY = _ball.position.y + Random.Range(-0.75f, 0.75f);

        // ボールが向かっている時だけ追う
        if (_ballRb.linearVelocity.x < 0)   //左に向かっている
        {
            Vector3 pos = transform.position;

            pos.y = Mathf.MoveTowards(
                pos.y,
                _ball.position.y,
                _moveSpeed * Time.deltaTime
            );

            // pos.y = Mathf.Clamp(pos.y, -2f, 4.5f);

            transform.position = pos;
        }
    }


}