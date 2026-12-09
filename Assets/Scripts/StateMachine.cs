using UnityEngine;
using TMPro;
//Este es el cerebro de la máquina de estados/juego.
public class StateMachine : MonoBehaviour
{
    [SerializeField]
    //Opciones que tiene el juego 
    public GameObject crear, mover, rotar, eliminar;
    public GameObject MenuCrear;
    public GameObject MenuDeacciones;

    //Estado actual 
    IEstadoJuego estadoActualJuego;
    void Start()
    {
         MenuDeacciones.SetActive(true);
    }

    public void Crear()
    {
        MenuCrear.SetActive(true);
        MenuDeacciones.SetActive(false);
    }
   
}
