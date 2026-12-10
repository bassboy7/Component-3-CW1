using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class CharacterSwapper : MonoBehaviour
{
     public GameObject[] modelArray;
    private int modelNumber;

    // Use this for initialization
    void Start () {

        modelNumber = 0;
        ModelSwitch();

    }

    void ModelSwitch()
    {
        for (int x = 0; x < modelArray.Length; x++)
        {
            if (x == modelNumber)
            {
                modelArray[x].SetActive(true);
                modelArray[x].transform.position = modelArray[x].transform.position;
            }
            else
            {
                modelArray[x].SetActive(false);
                modelArray[x].transform.position = modelArray[x].transform.position;
            }
        }
        modelNumber += 1;
        if (modelNumber > modelArray.Length - 1)
        {
            modelNumber = 0;
        }
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Please");
            ModelSwitch();
        }   
    }
}
