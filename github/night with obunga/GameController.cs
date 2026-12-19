using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    Modes modes;
    Main main;
    PlayerMove player;
    soundManager sm;
    public GameObject[] canvases;
    private void Start()
    {
        modes = FindObjectOfType<Modes>();
        sm = FindObjectOfType<soundManager>();
        main = FindObjectOfType<Main>();
        player = FindObjectOfType<PlayerMove>();
        //soundSource.volume = (float)PlayerPrefs.GetInt("SoundVolume") / 100;
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.M))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            MainMenu();
        }
    }
    // метод проигрыша
    public void Lose() 
    {
        for (int i = 0; i < canvases.Length; i++)
        {
            canvases[i].SetActive(false);
        }
        main.panels[0].SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f; // останавливаем время
        player.enabled = false; // запрещаем игроку двигаться
    }
    // метод победы
    public void Win()
    {
        for (int i = 0; i < canvases.Length; i++)
        {
            canvases[i].SetActive(false);
        }
        main.panels[1].SetActive(true);
        sm.PlayWinSound();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f; // останавливаем время
        player.enabled = false;// запрещаем игроку двигаться
        if (modes.returnMode() == 3) // если мы прошли игру на HARD
        {
            PlayerPrefs.SetInt("completeGame", 1); // сохраняем прохождение игры
        }
    } 
    // метод продолжения игры
    public void Live() 
    {
        Debug.Log("");
    }
    // метод рестарта игры
    public void RestartGame()
    {
        SceneManager.LoadScene("Level"); // запускаем открытую сцену
        Time.timeScale = 1f; // восстанавливаем время
        player.enabled = true; // разрешаем игроку двигаться
    }
    // метод возвращение в меню игры
    public void MainMenu()
    {
        SceneManager.LoadScene("Menu"); // запускаем сцену меню
        Time.timeScale = 1f; // восстанавливаем время
    }
    // метод выбора уровня сложности
    public void changeMode(int _mode)
    {
        modes.changeModeGame(_mode); // выбор сложности на int _mode
    }
    // загружаем уровень
    public void LoadLevel()
    {
        SceneManager.LoadScene("Level"); // запускаем сцену игры
        Time.timeScale = 1f; // восстанавливаем время
        //player.enabled = true;  // разрешаем игроку двигаться
    }
    public void LoadChangeMode()
    {
        SceneManager.LoadScene("ChangeMode"); // запускаем сцену выбора уровня сложности
    }
    public void Quit()
    {
        Application.Quit(); // выход из игры
    }
}
