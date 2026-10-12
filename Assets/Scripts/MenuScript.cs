using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuScript : MonoBehaviour
{
    //private  static bool vsComputer;
    public MainScript mainScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainScript = FindAnyObjectByType<MainScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void loadScene()
    {
        SceneManager.LoadScene(1);
    }
    public void PayerVsPlayer()
    {

    }
    public void PlayerVsAI()
    {

    }
    public void Main()
    {
        SceneManager.LoadScene(1);
    }
    public void VsAi()
    {
        //mainScript.VsAi();
        MainScript.vsCOmputer = true;
        Main();
    }
    public void VsPlayer()
    {
        //mainScript.Player();
        MainScript.vsCOmputer = false;
        Main();
    }


}
