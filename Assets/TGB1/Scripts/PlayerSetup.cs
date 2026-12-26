using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    [ContextMenu("Setup TGB1 Player")]
    public void SetupPlayer()
    {
        CharacterController controller =
            GetComponent<CharacterController>();

        if (controller == null)
            controller = gameObject.AddComponent<CharacterController>();

        controller.height = 1.8f;
        controller.radius = 0.35f;
        controller.center = new Vector3(0, 0.9f, 0);

        if (GetComponent<ThirdPersonController>() == null)
            gameObject.AddComponent<ThirdPersonController>();
    }
}
