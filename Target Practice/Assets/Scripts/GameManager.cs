using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ////calc min & max X bounds using camera
        ////vals represent botton L and R of screen
        //Vector3 leftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        //Vector3 rightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0));

        ////gets the upper bounds of the camera
        //Vector3 topBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0));

        ////assigns min and max X to the respective x values derived from the camera
        //minX = leftBound.x;
        //maxX = rightBound.x;

        ////assign our Y spawn point
        //spawnY = topBound.y
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawnTarget()
    {

    }
}
