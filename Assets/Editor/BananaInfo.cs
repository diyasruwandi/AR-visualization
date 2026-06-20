using UnityEngine;

public class BananaInfo : MonoBehaviour
{
    public GameObject infoPanel;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Klik kena: " + hit.transform.name);

                if (hit.transform.gameObject == gameObject)
                {
                    if (infoPanel != null)
                    {
                        infoPanel.SetActive(true);
                    }
                }
            }
        }
    }
}