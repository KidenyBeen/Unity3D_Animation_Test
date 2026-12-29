using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMenuControl : MonoBehaviour
{
    public GameObject MainCanvas;
    public GameObject SelectCanvas;
    // Start is called before the first frame update
    public void SelectCanvasOn()
    {
        MainCanvas.SetActive(false);
        SelectCanvas.SetActive(true);
       //Time.timeScale = 1.0f;
    }
    public void SelectOneScene()    //첫번째 씬으로 이동하는 버튼 누른경우
    {
        if (SceneManager.GetActiveScene().name != "Main")
        {
            SceneManager.LoadScene("Main");
        }
        else
        {
            MainCanvas.SetActive(false);
            SelectCanvas.SetActive(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        Time.timeScale = 1.0f;
    }
    public void SelectTwoScene()    //두 번째 씬으로 이동하는 버튼 누른경우
    {
        if (SceneManager.GetActiveScene().name != "TerrainScene")
        {
            SceneManager.LoadScene("TerrainScene");

        }
        else 
        {
            MainCanvas.SetActive(false);
            SelectCanvas.SetActive(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        Time.timeScale = 1.0f;
    }
    public void Back()
    {
        if (SelectCanvas.activeSelf)
        {
            MainCanvas.SetActive(true);
            SelectCanvas.SetActive(false);
        }

        else if (MainCanvas.activeSelf)
        {
            Application.Quit();
        }
    }

    void Start()
    {
        //MainCanvas.SetActive(true);
        //SelectCanvas.SetActive(false);
        Time.timeScale = 0.0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    void Update()
    {
    
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC 눌림");
            if (!SelectCanvas.activeSelf && !MainCanvas.activeSelf)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                SelectCanvas.SetActive(true);
                Time.timeScale = 0.0f;
            }
            else if (SelectCanvas.activeSelf && !MainCanvas.activeSelf)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                SelectCanvas.SetActive(false);
                Time.timeScale = 1.0f;
            }

        }

    }
}
