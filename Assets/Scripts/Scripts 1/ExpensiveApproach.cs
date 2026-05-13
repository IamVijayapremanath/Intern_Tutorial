using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpensiveApproach : MonoBehaviour
{
    private object type1CountText;
    private InventoryManager _inventory;

    private void Start()
    {
        _inventory = FindObjectOfType<InventoryManager>();
        if (_inventory == null) {
            Debug.Log("No inventory found");
        }
    }

    //private void Update()
    //{
    //    var type1Count = _inventory.GetCount("Tile1");
    //    //type1CountText.text = type1Count.ToString();
    //}




    /*private void Update()
    {
        var inventory = FindObjectOfType<InventoryManager>();

        if (inventory != null) {
            Debug.Log("No inventory found");
        }

        var type1Count = inventory.GetCount("Tile1");
        type1CountText.text = type1Count.ToString();
    }
*/

}
