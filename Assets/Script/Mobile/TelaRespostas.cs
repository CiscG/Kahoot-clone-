using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TelaRespostas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject quiz, vf, nome, pontuacao, timer, pergunta, hudTimer;
    int pontos = 0;
    string nomeJogador;

    int timerSegundos = 0;

    int perguntaAtual = 0;

    int perguntasTotais = 0;

    void Start()
    {
        quiz = GameObject.FindWithTag("Quiz");
        vf = GameObject.FindWithTag("VF");
        nome = GameObject.FindWithTag("Nome");
        pontuacao = GameObject.FindWithTag("Pontos");
        timer = GameObject.FindWithTag("TImer");
        pergunta = GameObject.FindWithTag("Pergunta");
        hudTimer = GameObject.FindWithTag("HudTImer");
    }

    // Update is called once per frame
    void Update()
    {
        quiz.SetActive(false);
        vf.SetActive(true);
        timer.SetActive(false);
        hudTimer.SetActive(false);
    }
}
