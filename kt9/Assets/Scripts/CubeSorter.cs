using UnityEngine;

public class CubeSorter : MonoBehaviour
{
    [SerializeField] private float spacing = 2.0f;
    [SerializeField] private Vector3 startPosition = Vector3.zero;

    void Start()
    {
        GameObject[] cubes = GameObject.FindGameObjectsWithTag("SortableCube");

        if (cubes.Length == 0)
        {
            Debug.LogWarning("Кубы с тегом 'SortableCube' не найдены!");
            return;
        }
        for (int i = 0; i < cubes.Length - 1; i++)
        {
            for (int j = 0; j < cubes.Length - i - 1; j++)
            {
                float volumeJ = cubes[j].transform.localScale.x * cubes[j].transform.localScale.y * cubes[j].transform.localScale.z;
                float volumeNext = cubes[j + 1].transform.localScale.x * cubes[j + 1].transform.localScale.y * cubes[j + 1].transform.localScale.z;
                if (volumeJ < volumeNext)
                {
                    GameObject temp = cubes[j];
                    cubes[j] = cubes[j + 1];
                    cubes[j + 1] = temp;
                }
            }
        }
        Vector3 currentPos = startPosition;
        for (int i = 0; i < cubes.Length; i++)
        {
            if (i > 0)
            {
                float halfSizePrev = cubes[i - 1].transform.localScale.x / 2f;
                float halfSizeCurrent = cubes[i].transform.localScale.x / 2f;
                currentPos.x += halfSizePrev + halfSizeCurrent + spacing;
            }

            cubes[i].transform.position = currentPos;
        }
    }
}