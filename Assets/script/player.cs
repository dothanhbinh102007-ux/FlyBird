using UnityEngine;
public class player : MonoBehaviour
{
    [SerializeField] //dung de tao bien//
    private float JumpForce = 5f; // float dung de nhan vat nhay//
    private float velocityY = 0f; // Huong duoc keo
    [SerializeField]
    private float gravity = -9.8f; // Trong luc keo xuong
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePhysics();
        Handlejump();
    }
    private void UpdatePhysics()
    {
        velocityY += gravity * Time.deltaTime;
        Vector3 currentPosition = transform.position;
        currentPosition.y += velocityY * Time.deltaTime;
        transform.position = currentPosition;
    }
    private void Handlejump()//quan li viec nhay
    {
        if(Input.GetKeyDown(KeyCode.Space))// kiem tra khi player an space
        {
        velocityY = JumpForce;
        }
    }
}
