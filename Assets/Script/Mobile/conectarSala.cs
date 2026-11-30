using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class conectarSala : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject codigoSala, nomeJogador;
    void Start()
    {
        codigoSala = GameObject.FindWithTag("codigoSala");
        nomeJogador = GameObject.FindWithTag("nomeJogador");
        codigoSala.SetActive(true);
        nomeJogador.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void ConectarSala()
    {
       
        codigoSala.SetActive(false);
        nomeJogador.SetActive(true);
        
    }
    public void TesteVolta()
    {
      
        codigoSala.SetActive(true);
        nomeJogador.SetActive(false);
        
    }
}
