using UnityEngine;

public class RepeatingBackground : MonoBehaviour
{
    [SerializeField] private float backgroundSpeed;
    private const float scrollWidth = 8;

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        pos.x -= backgroundSpeed * Time.deltaTime;
        
        if(pos.x < -scrollWidth)
        {
            HandleOffScreen(ref pos);
        }
    transform.position = pos;
    
    }
    protected virtual void HandleOffScreen(ref Vector3 position)
    {
        position.x += scrollWidth * 2;
    }
}
