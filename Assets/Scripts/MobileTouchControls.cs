using UnityEngine;

public class MobileTouchControls : MonoBehaviour
{
    [Header("Sensibilidade da Câmera Mobile")]
    public float cameraSensitivity = 0.2f;

    private int rightTouchIndex = -1;
    private Vector2 touchStartPos;
    public Vector2 LookDelta { get; private set; }

    void Update()
    {
        LookDelta = Vector2.zero;

        // Itera sobre todos os toques na tela do celular
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            // Se o toque for no lado DIREITO da tela (usado para olhar/mirar)
            if (touch.position.x > Screen.width / 2)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    rightTouchIndex = touch.fingerId;
                    touchStartPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Moved && touch.fingerId == rightTouchIndex)
                {
                    LookDelta = touch.deltaPosition * cameraSensitivity;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (touch.fingerId == rightTouchIndex)
                    {
                        rightTouchIndex = -1;
                    }
                }
            }
        }
    }
}
