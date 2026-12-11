using UnityEngine;


public class EstadoCrear : IEstadoJuego
{
    [SerializeField]

    GameObject prefabReference;
    GameObject cama;

    void Start()
    {
        cama = CrearCama(Vector3.zero);

    }
   GameObject CrearCama(Vector3 position)
    {
        GameObject camaTemp = Instantiate(prefabReference, position, Quaternion.identity);
        LeanTween.scale(camaTemp, Vector3.zero, 0.0f);
        LeanTween.scale(camaTemp, Vector3.one, 0.25f).setEaseInElastic();

        return camaTemp;
    }
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        cama.SetActive(false);
        if (Physics.Raycast(ray, out hit))
        {
           cama.transform.position = hit.point + Vector3.up * 0.5f;
            if (Input.GetMouseButtonDown(0))
            {
                CrearCama(cama.transform.position);
            }
        }
        
        cama.SetActive(true);
    }

}