using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject instantiatedObject;
    public KeyCode shootButton;
    public float speed = 3f;

    // Update is called once per frame
    void Update()
    {
        //
        transform.position += speed * Time.deltaTime * Vector2.right;

        //if (Input.GetKeyDown(shootButton))
        //{
        //    Instantiate(instantiatedObject, transform.position,
        //                instantiatedObject.transform.rotation);
        //}
    }
}
