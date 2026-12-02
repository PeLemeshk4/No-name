using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadTestScene : MonoBehaviour
{
    public void LoadScene()
    {
        CMS.Init();
        SceneManager.LoadScene("Test");
    }
}
