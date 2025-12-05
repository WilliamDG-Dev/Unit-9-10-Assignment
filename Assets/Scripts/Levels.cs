using UnityEngine;

public class Levels : MonoBehaviour
{
    public GameObject meteoritePrefab;
    private int numberSpawned;

    private void Awake()
    {
        numberSpawned = Random.Range(4, 7);
        for (int i = 0; i < numberSpawned; i++)
        {
            Instantiate(meteoritePrefab, transform);
        }
    }
}
