using UnityEngine;

namespace Game
{
    /// <summary>On the menus, the ship shown is the one the player flies (chosen in the Fleet).</summary>
    [RequireComponent(typeof(UiFrameLoop))]
    public class FlownPlanePicture : MonoBehaviour
    {
        [SerializeField] PlaneCatalog catalog;

        void Start()
        {
            PlaneDefinition plane = catalog.Find(Profile.SelectedPlane);
            if (plane.level != null && plane.level.Length > 0) GetComponent<UiFrameLoop>().Play(plane.level);
        }
    }
}
