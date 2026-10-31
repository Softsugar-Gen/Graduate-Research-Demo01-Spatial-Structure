using UnityEngine;

public class FurnitureClear : MonoBehaviour
{
    GameObject furnitureGroup;
    public void ClearFurniture()
    {
        furnitureGroup = GameObject.Find("FurnitureGroup");
        
            foreach (Transform child in furnitureGroup.transform)
            {
                Destroy(child.gameObject);
            }
        
    }
}
