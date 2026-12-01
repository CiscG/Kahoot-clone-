using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class conectarSala : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject codigoSala, nomeJogador, mensagemErro;
    void Start()
    {
        codigoSala = GameObject.FindWithTag("codigoSala");
        nomeJogador = GameObject.FindWithTag("nomeJogador");
        mensagemErro = GameObject.FindWithTag("mensagem");

        codigoSala.SetActive(true);
        nomeJogador.SetActive(false);
        mensagemErro.SetActive(false);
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

        SceneManager.LoadScene("Cena2Android", LoadSceneMode.Single);
        codigoSala.SetActive(true);
        nomeJogador.SetActive(false);
        
    }
}
