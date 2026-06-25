using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerscore;
    public Text Scoretext;
    public AudioSource ding;
    public Text highscore;
    public GameObject gameoverscreen;

    void Start()
    {
        highscore.text = PlayerPrefs.GetInt("highscore", 0).ToString();
    }

    [ContextMenu("increase score")]
    public void addscore(int scoretoadd)
    {
        playerscore += scoretoadd;
        Scoretext.text = playerscore.ToString();
        ding.Play();

        int highscoreValue = PlayerPrefs.GetInt("highscore", 0);

        if (playerscore > highscoreValue)
        {
            PlayerPrefs.SetInt("highscore", playerscore);
            PlayerPrefs.Save();

            highscore.text = playerscore.ToString();
        }
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameover()
    {
        gameoverscreen.SetActive(true);
    }
}