using UnityEngine;

public class ClickChecker : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            string found = "";
            foreach (Collider2D hit in Physics2D.OverlapPointAll(mouse))
            {
                found += hit.name + " (Z=" + hit.transform.position.z + "), ";
            }

            Debug.Log("Under mouse: " + found);
        }
    }
}