using UnityEngine;

public class SerifuFollow : MonoBehaviour
{
    [HideInInspector] public Transform target;
    [SerializeField] private Vector3 _offset = new Vector3(0, 2f, 0);
    [SerializeField] private Transform _trianglePivot;
    private float _serifuPosX = 0f;
    private float _serifuPosY = 0f;
    private float _sippoPosX = 0f;
    private float _sippoPosY = 0f;

    void Update()
    {
        if (target == null) return;


        // 吹き出し位置、上下の出し分け
        /*
        if (target.position.y < 3.5)
        {
            _offset = new Vector3(0, 2f, 0);
        }
        else
        {
            _offset = new Vector3(0, -2f, 0);
        }
        */

        if (target.position.y < 3.0)
        {
            _serifuPosY = 1.0f;
            _sippoPosY = -0.1f;
        }
        else
        {
            _serifuPosY = -1.0f;
            _sippoPosY = 0.1f;
        }
        if (target.position.x < 0)
        {
            _serifuPosX = 2.0f;
            _sippoPosX = -2.0f;
        }
        else
        {
            _serifuPosX = -2.0f;
            _sippoPosX = 2.0f;
        }
        _offset = new Vector3(_serifuPosX, _serifuPosY, 0);

        // 吹き出しの位置
        transform.position = target.position + _offset;

        //しっぽ位置
        _trianglePivot.transform.position = target.position + _offset + new Vector3(0,_sippoPosY,0);


        //しっぽ角度
        Vector2 dir = target.position - _trianglePivot.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        _trianglePivot.rotation = Quaternion.Euler(0, 0, angle + 90);

    }
}