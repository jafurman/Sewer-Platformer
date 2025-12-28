using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class slightlyDelaySpawn : MonoBehaviour
{
    public Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(StartRandom());
    }

    public IEnumerator StartRandom()
    {
        anim.enabled = false;
        int delay = Random.Range(0, 3);
        yield return new WaitForSeconds(delay);
        anim.enabled = true;
    }

}
