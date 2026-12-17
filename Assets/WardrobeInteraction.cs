using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class WardrobeInteraction : MonoBehaviour
{
    public BakeryPlayer player;
    public TMP_Text instructionText;
    public float interactionDistance = 0.7f;

    void Update()
    {
        if (player == null || !player.canMove || player.wearingUniform) return;

        bool nearby = Mathf.Abs(player.transform.position.x - transform.position.x) <= interactionDistance;

        if (instructionText != null)
        {
            instructionText.text = nearby
                ? "Press E to change into your baking uniform."
                : "Walk to the wardrobe to change into your uniform.";
        }

        bool pressedE = false;
#if ENABLE_INPUT_SYSTEM
        pressedE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        pressedE = Input.GetKeyDown(KeyCode.E);
#endif

        if (nearby && pressedE)
        {
            player.ChangeOutfit(true);
            if (instructionText != null)
                instructionText.text = "Walk to the door to go to the bakery.";
        }
    }
}
