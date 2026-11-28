using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{

    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Animator raw1;
    [SerializeField] private Animator raw2;
    [SerializeField] private Animator baked1;
    [SerializeField] private Animator baked2;
 

    // Update is called once per frame
    void Update()
    {

        if(inventory.helper == 1 )
        {
            raw1.SetTrigger(name: "Collect");

            inventory.helper = 2;
        }
        if (inventory.helper == 3)
        {
            raw2.SetTrigger(name: "Collect");
            inventory.helper = 4;
        }
        if (inventory.lHelper == 1)
        {
            raw1.SetTrigger(name: "Give");
            baked1.SetTrigger(name: "Collect");

            inventory.lHelper = 2;

            raw1.SetTrigger(name: "Stop");
        }
        if (inventory.lHelper == 3)
        {
            raw2.SetTrigger(name: "Give");
            baked2.SetTrigger(name: "Collect");

            inventory.lHelper = 4;

            raw2.SetTrigger(name: "Stop");
        }
    }
}
