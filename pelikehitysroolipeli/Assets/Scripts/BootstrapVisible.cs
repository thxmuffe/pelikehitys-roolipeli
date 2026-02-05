using UnityEngine;

public static class BootstrapVisible
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateVisibleMarker()
    {
        if (GameObject.Find("VisibleMarker") != null)
        {
            return;
        }

        var marker = new GameObject("VisibleMarker");
        var renderer = marker.AddComponent<SpriteRenderer>();

        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        var pixels = new Color32[32 * 32];
        var color = new Color32(255, 140, 0, 255);
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        var sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        renderer.sprite = sprite;
        renderer.sortingOrder = 10;

        marker.transform.position = Vector3.zero;

        var camera = Camera.main;
        if (camera != null)
        {
            camera.orthographic = true;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.08f, 0.1f, 1f);
        }
    }
}
