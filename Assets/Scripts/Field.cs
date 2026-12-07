using UnityEngine;

public class Field : MonoBehaviour
{
    [Header("フィールドの縦サイズ")]
    [SerializeField] float _fieldSize = 7.5f;

    [Header("中央の縦線・横線")]
    [SerializeField] private GameObject _lineCenterV;
    [SerializeField] private GameObject _lineCenterH;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Transform>().localScale = new Vector3(1,_fieldSize,1);

        /*
            ArrowController arrow = arrowObj.GetComponent<ArrowController>();

        // 矢を発射するベクトルを作る
        float x = Mathf.Cos(currentAngleZ * Mathf.Deg2Rad); //角度をVector底辺ラジアンに置き換えている
        float y = Mathf.Sin(currentAngleZ * Mathf.Deg2Rad); //角度をVector高さラジアンに置き換えている
        Vector3 v = new Vector3(x, y) * _shootSpeed;    //Vector2でもOK
                                                        //長辺を１とした場合の数値が出るので、↓

        // 矢に力を加える
        Rigidbody2D body = arrowObj.GetComponent<Rigidbody2D>();
        body.AddForce(v, ForceMode2D.Impulse);
        */
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
