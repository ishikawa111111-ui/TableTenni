using UnityEngine;
using UnityEngine.SceneManagement;


public enum GameMode
{
    CpuVsP1, 
    P1VsP1
}
public static class GameData
{
    public static GameMode gameMode;
}

public class Title : MonoBehaviour
{
    //[Header("移動先シーン名")]
    //[SerializeField] private string _sceneName;

    /*
    private void Load() //シーンを切り替えるメソッド。Invokeに入れたいのでメソッド化
    {
        SceneManager.LoadScene(_sceneName);
    }
    */
    /*
    public void LoadMain()  //モード選択なし
    {
        SceneManager.LoadScene("Main");
    }
    */

    public void StartCpuVsP1()
    {
        GameData.gameMode = GameMode.CpuVsP1;
        SceneManager.LoadScene("Main");
    }
    public void StartP1VsP1()
    {
        GameData.gameMode = GameMode.P1VsP1;
        SceneManager.LoadScene("Main");
    }
}