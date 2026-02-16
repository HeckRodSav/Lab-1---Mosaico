using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChamaAbertura : MonoBehaviour
{
    public void AbrirGame(){
        print("Chamou");
        SceneManager.LoadScene("Abertura");
    }

    public void FecharGame()
    {
        print("Sair");

        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    public void MostrarCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    public void VoltarCreditos()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
