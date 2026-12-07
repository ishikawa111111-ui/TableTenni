using TMPro;
using UnityEngine;

public class Serifu : MonoBehaviour
{
    [SerializeField] private TMP_Text _txt;
    [SerializeField] private Transform _capsule;
    private Vector3 _baseScale;

    private void Awake()
    {
        _baseScale = _capsule.localScale;
    }

    public void SetMessage(string message)
    {
        Debug.Log(_baseScale);

        _txt.text = message;
        // Debug.Log("せりふ～");

        _txt.ForceMeshUpdate();



        Vector2 size = _txt.GetRenderedValues(false);
        //Debug.Log(size);

        //元の大きさ＋文字数による大きさ＋余白
        _capsule.localScale = new Vector3(_baseScale.x + size.x +15f, _baseScale.y + size.y +0.5f, _baseScale.z);


        //Debug.Log(_capsule.localScale);

        /*
        Vector3 scale = _capsule.localScale;

        scale.x = Mathf.Max(1f, size.x * 0.02f);
        scale.y = Mathf.Max(1f, size.y * 0.05f);
        _capsule.localScale = scale;
        */
    }
}