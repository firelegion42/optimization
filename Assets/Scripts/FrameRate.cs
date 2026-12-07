using TMPro;
using UnityEngine;

public class FrameRate : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    private void Update()
    {
        float fps = 1f / Time.deltaTime;

        text.text = (int)fps + " FPS";
    }


}
