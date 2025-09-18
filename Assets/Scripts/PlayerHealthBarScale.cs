using UnityEngine;

public class PlayerHealthBarScale : MonoBehaviour
{
    public void Scale(float value)
    {
        transform.localScale = new Vector2(value, 1f);
    }
}
