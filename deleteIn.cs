using UnityEngine;

public class deleteIn : MonoBehaviour
{
    public float deleteInSeconds = 1.5f;

    void OnEnable()
    {
        Destroy(gameObject, deleteInSeconds);
    }
}