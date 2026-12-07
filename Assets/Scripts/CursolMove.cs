using UnityEngine;
using UnityEngine.InputSystem;

public class CursolMove : MonoBehaviour
{
    public float cursolMoveSpeed = 0.04f;
    private float _cursolPosX;

    void Start()
    {
    }

    void Update()
    {
        //MoveCursol();

        // InGame中なら、カーソル動かせる
        if (Sebone.gameState == GameState.InGame) MoveCursol2();
    }

    /*
    private void MoveCursol()
    {
        Vector2 _mousePos = Mouse.current.position.ReadValue();
        Vector3 _worldPos = Camera.main.ScreenToWorldPoint(_mousePos);
        Vector3 pos = transform.position;
        if (_worldPos.x < -8.5f) _worldPos.x =  8.5f;
        if (_worldPos.x >  8.5f) _worldPos.y = -8.5f;
        pos.x = _worldPos.x;
        transform.position = pos;
    }
    */

    private void MoveCursol2()
    {
        Vector2 _delta = Mouse.current.delta.ReadValue();

        transform.position += new Vector3(_delta.x * cursolMoveSpeed, 0, 0);

        _cursolPosX = transform.position.x;  //カーソルのX座標を取得
        if (_cursolPosX < -9) transform.position = new Vector3( 9, -2.5f, 0);
        if (_cursolPosX >  9) transform.position = new Vector3(-9, -2.5f, 0);

    }

}