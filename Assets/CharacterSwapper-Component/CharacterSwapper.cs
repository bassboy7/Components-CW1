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
        for (int i = 0; i < modelArray.Length; i++)
        {
            modelArray[i].SetActive(false);
        }
        ModelSwitch();
    }

    void ModelSwitch()
    {
        Vector3 position = modelArray[modelNumber].transform.position;
        modelArray[modelNumber].SetActive(false);
        modelNumber = (modelNumber + 1) % modelArray.Length;
        modelArray[modelNumber].SetActive(true);
        modelArray[modelNumber].transform.position = position;
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ModelSwitch();
        }   
    }
}
