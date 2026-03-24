using UnityEngine;

public class WireSpawner : MonoBehaviour
{
    public GameObject straightPrefab;
    public GameObject lPrefab;

    public Transform straightSpawnPoint;
    public Transform lSpawnPoint;

    public GridSystem grid; 

    public void SpawnStraight()
    {
        GameObject obj = Instantiate(straightPrefab, straightSpawnPoint.position, Quaternion.identity);

        SetupWire(obj, true);
    }

    public void SpawnL()
    {
        GameObject obj = Instantiate(lPrefab, lSpawnPoint.position, Quaternion.identity);

        SetupWire(obj, false);
    }

    void SetupWire(GameObject obj, bool isStraight)
    {
        WireDrag drag = obj.GetComponent<WireDrag>();

        drag.grid = grid;
        drag.spawner = this;
        drag.isStraight = isStraight;
        drag.isFromSpawner = true;

        Module module = obj.GetComponent<Module>();
        module.Initialize(); 
    }
}