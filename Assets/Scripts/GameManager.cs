using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int itemsCollected = 0;
    public int itemsNeeded = 2;

    public TMP_Text objectiveText;

    public GameObject winText;
    public GameObject loseText;
    public GameObject overlayPanel;

    bool gameEnded = false;

    void Start()
    {
        objectiveText.text = "Recoge los 2 objetos.";
    }

    void Update()
    {
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    public void CollectItem()
    {
        itemsCollected++;

        if (itemsCollected < itemsNeeded)
        {
            objectiveText.text = "Objetos recogidos: " + itemsCollected + "/" + itemsNeeded;
        }
        else
        {
            objectiveText.text = "Objetos recogidos: 2/2. La salida está desbloqueada.";
        }
    }

    public bool HasAllItems()
    {
        return itemsCollected >= itemsNeeded;
    }

    public void WinGame()
    {
        overlayPanel.SetActive(true);
        winText.SetActive(true);
        gameEnded = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LoseGame()
    {
        overlayPanel.SetActive(true);
        loseText.SetActive(true);
        gameEnded = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
    }
}