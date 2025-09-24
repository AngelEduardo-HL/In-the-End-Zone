using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ExitButton : MonoBehaviour
{

    void Start()
    {
        // Asignar un listener al botón para reproducir el sonido y salir
        Button btn = GetComponent<Button>();
    }

    void SalirJuego()
    {
        // Cerrar la aplicación
        Application.Quit();

        // Esto es para salir del modo de juego en el Editor de Unity
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
