using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void Menu()
    {
        SceneManager.LoadScene("Mein");
    }
    public void test()
    {
        SceneManager.LoadScene("test");
    }
    public void res()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
