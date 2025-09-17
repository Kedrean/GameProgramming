using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Speed;
    private CharacterController _cc;
    public int Health;
    public GameObject bullet;
    public Transform muzzle;

    // Start is called before the first frame update
    void Start()
    {
        _cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h,0,v);

        _cc.SimpleMove(dir.normalized*Speed);
 
        if (Health <= 0)
        {
            Destroy(gameObject);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(bullet, muzzle.position, muzzle.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
        }
    }
}
