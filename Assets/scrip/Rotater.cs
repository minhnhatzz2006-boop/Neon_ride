using UnityEngine;

public class Rotater : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    Destroy(gameObject);
    //}
    //void SpawnGems()
    //{
    //    for (int i = 0; i < numberOfGems; i++)
    //    {
    //        float x = Random.Range(-9f, 9f);
    //        float z = Random.Range(-9f, 9f);

    //        Vector3 spawnPosition = new Vector3(x, 0.5f, z);

    //        Instantiate(
    //            pickUpPrefab,
    //            spawnPosition,
    //            Quaternion.identity
    //        );
    //    }
    //}
}