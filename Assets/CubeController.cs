using UnityEngine;

public class CubeController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] cylinders = GameObject.FindGameObjectsWithTag("cylindah")  ;


        for (int i=0; i < cylinders.Length; i++)
        {
        if (i < cylinders.Length /2)
        {
            Renderer re = cylinders[i].GetComponent<Renderer>();
            re.material.color = new Color(1, 0, 0);
        }
        else
        {
            Renderer re = cylinders[i].GetComponent<Renderer>();
            re.material.color = new Color(0, 0, 1);
        }
        }
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
