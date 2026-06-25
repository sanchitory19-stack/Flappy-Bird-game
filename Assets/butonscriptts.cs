using UnityEngine;
using UnityEngine.SceneManagement;
public class buttonscriptts : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void playgame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
