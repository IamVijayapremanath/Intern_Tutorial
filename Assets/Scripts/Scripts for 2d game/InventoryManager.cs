using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    public List<string> items = new List<string>();
    public TextMeshProUGUI inventoryText;

    private int cubeCount = 0;
    private int sphereCount = 0;

    void Awake() { instance = this; }

    public void AddItem(string name)
    {
        if (name.Contains("Cube"))
        {
            cubeCount++;
        }
        else if (name.Contains("Sphere"))
        {
            sphereCount++;
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        if (inventoryText != null)
        {
            inventoryText.text = "Inventory:\n" +
                                 "Cubes: " + cubeCount + "\n" +
                                 "Spheres: " + sphereCount;
        }
    }

}