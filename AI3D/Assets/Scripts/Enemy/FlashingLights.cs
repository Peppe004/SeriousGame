using UnityEngine;
using System.Collections;
public class FlashingLights : MonoBehaviour
{
    [SerializeField] private GameObject light1;
    [SerializeField] private GameObject light2;
    [SerializeField] private float flashInterval = 0.5f;


    private void Start()
    {
        StartCoroutine(FlashLights());
    }

    void Update()
    {
        transform.Rotate(Vector3.left * Time.deltaTime * 50f);
    }
    
    private IEnumerator FlashLights()
    {
        yield return new WaitForSeconds(flashInterval);

        light1.SetActive(false);
        light2.SetActive(true);

        yield return new WaitForSeconds(flashInterval);

        light1.SetActive(true);
        light2.SetActive(false);
        StartCoroutine(FlashLights());

    }
}
