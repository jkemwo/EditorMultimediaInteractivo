using UnityEngine;

public interface IEstadoJuego
{
    void Entrar(StateMachine EditorMultimediaInteractivo);
    void Ejecutar(StateMachine EditorMultimediaInteractivo);
    void Salir(StateMachine EditorMultimediaInteractivo);
}
