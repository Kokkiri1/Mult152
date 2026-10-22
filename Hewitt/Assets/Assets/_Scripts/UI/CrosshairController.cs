using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
   public Image crosshair;

   public Color normalColor = Color.white;
   public Color targetColor = Color.red;

   public PlayerTargeting PlayerTargeting;
   public PlayerCameraManager cameraManager;

   void Update()
   {
        UpdateColor();
   }

   void UpdateVisibility()
   {
    bool crosshairShow = cameraManager.currentMode == CameraMode.FirstPerson || cameraManager.currentMode == CameraMode.FocusAim;

    crosshair.gameObject.SetActive(crosshairShow);
   }

   void UpdateColor()
   {
    if (!crosshair.enabled)
    {
        return;
    }

    if (PlayerTargeting.CurrentTarget != null)
    {
        crosshair.color = targetColor;
    }

    else
    {
        crosshair.color =normalColor;
    }
   }
}
