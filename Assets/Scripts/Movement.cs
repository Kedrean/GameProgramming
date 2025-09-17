using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class Movement : MonoBehaviour
{
    public float Speed;
    private CharacterController _cc;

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
    }
}
