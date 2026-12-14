
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject optionsPanel;

    public void StartGame()
    {
        SceneManager.LoadScene("Level01_UrbanAlley");
    }

    public void ShowTutorial()
    {
        ShowPanel(tutorialPanel);
    }

    public void ShowOptions()
    {
        ShowPanel(optionsPanel);
    }

    public void ReturnToMenu()
    {
        ShowPanel(mainPanel);
    }

    private void ShowPanel(GameObject selectedPanel)
    {
        if (mainPanel != null)
            mainPanel.SetActive(selectedPanel == mainPanel);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(selectedPanel == tutorialPanel);

        if (optionsPanel != null)
            optionsPanel.SetActive(selectedPanel == optionsPanel);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting game...");
        Application.Quit();
    }
}
