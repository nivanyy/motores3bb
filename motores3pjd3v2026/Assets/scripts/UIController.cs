using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("Tela de Vitória")]
    public GameObject winPanel;
    public TextMeshProUGUI winText;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (GameManager.Instance != null)
        {
            // Atenção: Certifique-se de que o método RegistrarUI no GameManager recebe um "UIController" agora.
            GameManager.Instance.RegistrarUI(this);
        }
    }
}