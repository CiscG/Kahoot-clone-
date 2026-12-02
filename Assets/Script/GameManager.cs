using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField, Tooltip("Pontuação do jogador")] private int pontos = 0;
    [SerializeField, Tooltip("Nome do jogador")] private string nomeJogador;
    [SerializeField, Tooltip("Tempo restante em segundos")] private int timerSegundos = 0;
    [SerializeField, Tooltip("Pergunta atual")] private int perguntaAtual = 0;
    [SerializeField, Tooltip("Total de perguntas")] private int perguntasTotais = 0;
    [SerializeField, Tooltip("Indica se o jogo está em andamento")] private string perguntaAtualString = "";
    [SerializeField, Tooltip("Indica se o jogo está em andamento")] private char respostaCorreta = ' ';

    void Start()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public int PerguntaAtual
    {
        get { return perguntaAtual; }
        set { perguntaAtual = value; }
    }

    public int PerguntasTotais
    {
        get { return perguntasTotais; }
        set { perguntasTotais = value; }
    }

    public int Pontos
    {
        get { return pontos; }
        set { pontos = value; }
    }

    public string NomeJogador
    {
        get { return nomeJogador; }
        set { nomeJogador = value; }
    }

    public int TimerSegundos
    {
        get { return timerSegundos; }
        set { timerSegundos = value; }
    }

    public string PerguntaAtualString
    {
        get { return perguntaAtualString; }
        set { perguntaAtualString = value; }
    }

    public char RespostaCorreta
    {
        get { return respostaCorreta; }
        set { respostaCorreta = value; }
    }

    
}
