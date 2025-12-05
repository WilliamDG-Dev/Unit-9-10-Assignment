using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteoriteSplit : MonoBehaviour
{
    List<GameObject> clones = new List<GameObject>();
    GameObject currentClone;
    

    void Start()
    {
        clones.Add(GetComponentInChildren<Transform>().gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        foreach(GameObject clone in clones)
        {
            if(clone.GetComponent<Meteorite>().splitStage == 0)
            {

            }
        }
    }

}
