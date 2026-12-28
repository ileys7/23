using System.Collections;
using UnityEngine;

public class UI_PetSelect : MonoBehaviour
{
    public VRButton button_pet1;
    public VRButton button_pet2;

    // Use this for initialization
    void Start()
    {
        button_pet1.onDown.AddListener(() =>
        {
            CareOfPet_Training.GetInstance().SelectPet(0);
            gameObject.SetActive(false);
        });

        button_pet2.onDown.AddListener(() =>
        {
            CareOfPet_Training.GetInstance().SelectPet(1);
            gameObject.SetActive(false);
        });
    }
}
