using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenController : MonoBehaviour
{
    public void GoToHomeScreen()
    {
        SceneManager.LoadScene("MainMenu");
    }
}