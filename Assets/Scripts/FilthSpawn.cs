using UnityEngine;

public class FilthSpawn : MonoBehaviour
{
    private float timer = 0;
    private GameObject filthObj;

    void Start()
    {
        filthObj = transform.GetChild(0).gameObject;
    }

    void Update()
    {
        if (timer < 0) { 
            GameObject go = Instantiate(filthObj, new Vector3(Random.Range(-26, 26), 0, Random.Range(-26, 26)), Quaternion.identity);
            go.SetActive(true);
            timer = Random.Range(2f, 6f);
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }
}
