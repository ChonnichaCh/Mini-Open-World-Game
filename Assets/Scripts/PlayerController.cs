using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public GameObject pickUp;
    public TextMeshProUGUI openInventory;

    private int countItem;
    private int allItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countItem = 0;
        allItem = GameObject.FindGameObjectsWithTag("Item").Length;
        pickUp.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            pickUp.SetActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            if (Keyboard.current.eKey.isPressed)
            {
                //other.gameObject.SetActive(false);
                countItem++;
                Destroy(other.gameObject);
                pickUp.SetActive(false);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        pickUp.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            StartCoroutine(ShowInventory());
        }
    }

    private IEnumerator ShowInventory()
    {
        openInventory.text = "Item : " + countItem + " / " + allItem;
        yield return new WaitForSeconds(1.5f);
        openInventory.text = "[F] Open Inventory";
    }
}
