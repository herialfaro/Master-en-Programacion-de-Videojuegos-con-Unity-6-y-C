using UnityEngine;
using UnityEngine.SceneManagement;

public class FloorLimit : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
