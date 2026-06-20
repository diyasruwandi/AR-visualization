using UnityEngine;

public class KlikPisang : MonoBehaviour
{
    public GameObject panel;

    private void OnMouseDown()
    {
        panel.SetActive(true);
    }
}