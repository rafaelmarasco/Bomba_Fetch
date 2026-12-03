using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseSystem : MonoBehaviour
{
    private bool isGameFrozzen = false;
    [SerializeField] private GameObject prefabPauseScreen;
    private GameObject pauseScreen;

    private void OnEnable() => EventManager.Instance.OnPause += AlternatePauseState;

    private void AlternatePauseState()
    {
        isGameFrozzen = !isGameFrozzen;

        if (pauseScreen == null)
            pauseScreen = Instantiate(prefabPauseScreen, transform.position, Quaternion.identity);


        if (isGameFrozzen)
            Pause();
        else if (!isGameFrozzen)
            Resume();
    }

    private void Pause()
    {
        Time.timeScale = 0f;

        if (pauseScreen.activeInHierarchy == false)
            pauseScreen.SetActive(true);

        UINavigationController.Instance.SetNavigation(true);
    }

    private void Resume()
    {
        Time.timeScale = 1f;
        if (pauseScreen.activeInHierarchy == true)
            pauseScreen.SetActive(false);

        UINavigationController.Instance.SetNavigation(false);
    }
}
