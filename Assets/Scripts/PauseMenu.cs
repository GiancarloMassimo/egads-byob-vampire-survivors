using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    private bool isPaused = false;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame){
            if (isPaused){
                pauseMenu.SetActive(false);
                isPaused = false;
                Time.timeScale = 1;
            }
            else{
                pauseMenu.SetActive(true);
                isPaused = true;
                Time.timeScale = 0;
            }
            
        }
    }
}
