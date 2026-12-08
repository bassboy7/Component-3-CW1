using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwap : MonoBehaviour
{
    public GameObject[] characters;
    [SerializeField] private InputActionReference Swap;

    bool canSwap = true;


    int currentActive = 0;

    private void OnSwap(InputValue val)
    {
        canSwap = val.isPressed;
        Debug.Log("Button PRess");
    }


    public void OnSwap()
    {
        if (Swap.action.WasPressedThisFrame())
        {
            Debug.Log("Can Swap");
            if (currentActive == characters.Length - 1) currentActive = 0;
            else currentActive++;
            for (int i = 0; i < characters.Length; i++)
            {

                if (i == currentActive)
                {

                    characters[i].SetActive(true);
                    if (currentActive == 0)
                    {
                        characters[i].transform.position = characters[characters.Length - 1].transform.position;
                    }
                    else
                    {
                        characters[i].transform.position = characters[i - 1].transform.position;
                    }

                }

                else characters[i].SetActive(false);


            }
        }
    }
}
