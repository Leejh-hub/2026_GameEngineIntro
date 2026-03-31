using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ButtonLog()
    {
        Debug.Log("Button Clicked");
    }

    // Update is called once per frame
    public GameObject helpPanel;
    public GameObject menuPanel;

    public void GameStart()
    {
        SceneManager.LoadScene("PlayScene_door1");
    }

    public void GameClose()
    {
        SceneManager.LoadScene("TitleScene");
    }
    public void OpenHelp()
    {
        helpPanel.SetActive(true);
    }

    public void CloseHelp()
    {
            helpPanel.SetActive(false);
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
    }

    public void HideMenu()
    {
            menuPanel.SetActive(false);
    }

    
}
