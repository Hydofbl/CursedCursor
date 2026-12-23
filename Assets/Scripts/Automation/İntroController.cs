using UnityEngine;

// Existing scene references this component. The desktop now tells the story directly.
public class İntroController : MonoBehaviour
{
    [SerializeField] private GameObject introObj;

    private void Start()
    {
        if (introObj) introObj.SetActive(false);
    }
}
