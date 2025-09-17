using UnityEngine;

public class Status : MonoBehaviour
{
    public int Health;

    // Start is called before the first frame update
    void Start()
    {
        Health = 5;
    }

    // Update is called once per frame
    void Update()
    {
        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
