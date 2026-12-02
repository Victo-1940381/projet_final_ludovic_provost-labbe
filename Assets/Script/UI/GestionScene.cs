using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionScene : MonoBehaviour
{
    public void ChangerScene(string nomScene)
    {
        SceneManager.LoadScene(nomScene);
    }
}
