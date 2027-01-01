using UnityEngine;

public class obstacle : RepeatingBackground
{
    protected override void HandleOffScreen(ref Vector3 position)
    {
        Destroy(gameObject);
    }
}
