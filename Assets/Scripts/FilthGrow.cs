using UnityEngine;

public class FilthGrow : MonoBehaviour
{
    void FixedUpdate()
    {
        if (transform.localScale.x < 5)
            transform.localScale += Vector3.one * Time.fixedDeltaTime * 0.5f;
    }
}
