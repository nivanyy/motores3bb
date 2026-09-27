using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;
   
    public void Load()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RequestSceneChange(sceneName);
        }
        else
        {
            Debug.LogError("[SISTEMA_CENAS] A instância do Game Manager não foi localizada.");
        }
    }
}