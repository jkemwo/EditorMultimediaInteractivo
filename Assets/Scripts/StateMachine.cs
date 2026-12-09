using UnityEngine;
using TMPro;
//Este es el cerebro de la maquina de estados/juego.
public class StateMachine : MonoBehaviour
{
    [SerializeField]
    //Opciones que tiene el juego 
    public GameObject crear, mover, rotar, eliminar;
    public GameObject menuCrear;
    public GameObject menuDeAcciones;
    

    //Estado actual 
    IEstadoJuego estadoActualJuego;
    void Start()
    {
         menuDeAcciones.SetActive(true);
    }

    public void Crear()
    {
        menuCrear.SetActive(true);
        menuDeAcciones.SetActive(false);
    }

    public void CerrarMenuCrear()
    {
        menuCrear.SetActive(false);
        menuDeAcciones.SetActive(true);
    }
   public void CambiarEstado(IEstadoJuego nuevoEstado){

        if (estadoActualJuego != null)
        {
            estadoActualJuego.Salir(this);
        }

        estadoActualJuego = nuevoEstado;
        estadoActualJuego.Entrar(this);
    }

    void Update()
    {
        if (estadoActualJuego != null)
        {
            estadoActualJuego.Ejecutar(this);
        }
    }

}