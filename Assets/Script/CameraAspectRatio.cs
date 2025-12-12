using UnityEngine;

public class CameraAspectRatio : MonoBehaviour
{
    // Tỷ lệ mong muốn: 9 chia 16 (cho màn hình dọc)
    public float targetAspect = 9.0f / 16.0f;

    void Start()
    {
        // Tỷ lệ màn hình hiện tại của thiết bị
        float windowAspect = (float)Screen.width / (float)Screen.height;

        // Tỷ lệ cần scale
        float scaleHeight = windowAspect / targetAspect;

        Camera camera = GetComponent<Camera>();

        // Nếu màn hình hiện tại rộng hơn tỷ lệ mong muốn (ví dụ màn hình PC nằm ngang)
        if (scaleHeight < 1.0f)
        {
            Rect rect = camera.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;

            camera.rect = rect;
        }
        else // Nếu màn hình hẹp hơn tỷ lệ mong muốn (ít gặp trên PC, thường gặp trên iPad)
        {
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = camera.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;

            camera.rect = rect;
        }
    }
}