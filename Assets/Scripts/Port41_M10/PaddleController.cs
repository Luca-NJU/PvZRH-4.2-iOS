using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 10f;
    public float boundaryX = 4f;

    private bool useMouse = true;

    private void Update()
    {
        if (!M16WorldPointer.CanPlay || TouchSkillRouter.ModalOpen) return;

        Vector3 position = transform.position;
        var board = Board.Instance;
        float minY = board?.SceneLayout?.Bounds.yMin ?? -boundaryX;
        if (M16WorldPointer.TouchCount > 0)
        {
            for (int i = 0; i < M16WorldPointer.TouchCount; i++)
            {
                var touch = M16WorldPointer.GetTouch(i);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled
                    || !M16WorldPointer.CanBeginOnLawn(touch.fingerId, touch.position)
                    || !M16WorldPointer.TryToWorld(Camera.main, touch.position, position.z, out var world))
                    continue;
                position.y = world.y;
                break;
            }
        }
        else if (useMouse)
        {
            if (M16WorldPointer.CanBeginOnLawn(M16WorldPointer.MouseId, Input.mousePosition)
                && M16WorldPointer.TryToWorld(Camera.main, Input.mousePosition, position.z, out var world))
                position.y = world.y;
        }
        else
        {
            position.y += Input.GetAxis("Vertical") * speed * Time.deltaTime;
        }

        position.y = Mathf.Clamp(position.y, minY, 3.5f);
        transform.position = position;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            useMouse = !useMouse;
            InGameText.Instance?.ShowText(useMouse ? "鼠标控制模式" : "键盘控制模式", 3f, -400f);
        }
    }
}
