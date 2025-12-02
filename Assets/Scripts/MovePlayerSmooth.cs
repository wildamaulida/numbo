using UnityEngine;

public class MovePlayerSmooth : MonoBehaviour
{
    public GamePlay gameplay;
    void Update()
    {
        if (gameplay.isMoving && gameplay.player == transform)
        {
            transform.localPosition = Vector2.Lerp(transform.localPosition, Vector2.zero, 10 * Time.deltaTime);
        }
       
    }
}
