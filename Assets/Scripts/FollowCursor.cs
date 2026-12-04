using UnityEngine;

public class FollowCursor : MonoBehaviour
{
    public Transform iconTrans;
    private bool ispressed;

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePos = Input.mousePosition;

        // Convert the screen coordinates to world coordinates
        Vector2 cursorWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

        // Set the position of the GameObject to follow the cursor
        Move(new Vector2(cursorWorldPos.x, cursorWorldPos.y));

        if (Input.GetMouseButtonDown(0))
        {
            ispressed = true;
            RotateIcon(ispressed);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            ispressed = false;
            RotateIcon(ispressed);
        }
    }

    private void Move(Vector2 pos)
    {
        transform.position = pos;
    }

    private void RotateIcon(bool status)
    {
        if (status)
        {
            iconTrans.rotation = Quaternion.Euler(0, 0, 25);
        }
        else
        {
            iconTrans.rotation = Quaternion.Euler(0, 0, 0);

        }
    }
}
