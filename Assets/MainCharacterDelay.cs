using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCharacterDelay : MonoBehaviour
{
    public GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnPlayer());
    }

    IEnumerator SpawnPlayer()
    {
        player.SetActive(false);
        yield return new WaitForSeconds(3f);
        player.SetActive(true);

    }
}
