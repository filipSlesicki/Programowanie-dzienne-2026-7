using System.Collections.Generic;
using UnityEngine;

public class Loops : MonoBehaviour
{
    public GameObject spawnObject;
    public GameObject spawnObject2;
    public int countX;
    public int countY;
    public float size = 1.5f;
    public List<GameObject> spawnList;
    public Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int sum = 0;

        for (int i = 1; i <= 10; i++)
        {
            sum += i;
        }
        Debug.Log("sum " + sum);

        for (int i = 0; i < countX; i++)
        {
            for (int j = 0; j < countY; j++)
            {
                GameObject objectToSpawn;
                if ((i + j) % 2 != 0)
                {
                    objectToSpawn = spawnObject;
                }
                else
                {
                    objectToSpawn = spawnObject2;
                }

                spawnList.Add(Instantiate(objectToSpawn, new Vector3(i, j, 0) * size, Quaternion.identity));
            }
        }

        for (int i = 0; i < spawnList.Count; i++)
        {
            Debug.Log(spawnList[i].transform.position, spawnList[i]);
        }

    }

    // Update is called once per frame
    void Update()
    {
        // Find closest object in list
        float smallestDistance = float.MaxValue;
        GameObject closestObject = null;
        for (int i = 0; i < spawnList.Count; i++)
        {
            float distance = Vector3.Distance(player.position, spawnList[i].transform.position);
            if (distance < smallestDistance)
            {
                //Ten jest najbli¿szy
                smallestDistance = distance;
                closestObject = spawnList[i];
            }
        }
        Debug.Log("Closest object is " + closestObject, closestObject);
        Vector3 directionToTarget = closestObject.transform.position - player.position;
        Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, directionToTarget);
        //player.rotation = Quaternion.Slerp(player.rotation, targetRotation, 3*Time.deltaTime);

        float smallestAngle = 360;
        foreach (GameObject spawned in spawnList)
        {
            Vector3 dir = (spawned.transform.position - player.position).normalized;
            float angle = Vector3.Angle(player.up, directionToTarget);
            if(angle < smallestAngle)
            {
                smallestAngle = angle;
                closestObject = spawned;
            }
        }
        Debug.Log("Most alligned with player aim is " + closestObject.name, closestObject);
    }
}
