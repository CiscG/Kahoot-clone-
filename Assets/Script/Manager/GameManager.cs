
using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Dados do jogador")]
    [SerializeField] private string nomeJogador;
    [SerializeField] private string codigoSala;
    [SerializeField] private string playerId;

    [Header("Questionário selecionado")]
    [SerializeField] private int questionarioSelecionadoId;
    [SerializeField] private string questionarioSelecionadoTitulo;

    [Header("Dados da partida")]
    [SerializeField] private int pontos = 0;
    [SerializeField] private int timerSegundos = 0;
    [SerializeField] private int perguntaAtual = 0;
    [SerializeField] private int perguntasTotais = 0;

    [Header("Dados da pergunta")]
    [SerializeField] private string perguntaAtualString;
    [SerializeField] private char respostaCorreta = ' ';

    private QuizWebSocketClient client;

    // ==================================================
    // DADOS COMPLETOS DA PERGUNTA ATUAL
    // ==================================================

    public QuizWebSocketClient.QuestionPayload PerguntaAtualDados
    {
        get;
        private set;
    }

    // ==================================================
    // EVENTOS
    // ==================================================

    public event Action<string> SalaDisponivel;
    public event Action<string> ErroConexao;
    public event Action EntradaConfirmada;

    public event Action<QuizWebSocketClient.QuestionPayload>
        PerguntaRecebida;

    // ==================================================
    // PROPRIEDADES
    // ==================================================

    public int PerguntaAtual
    {
        get => perguntaAtual;
        set => perguntaAtual = value;
    }

    public int PerguntasTotais
    {
        get => perguntasTotais;
        set => perguntasTotais = value;
    }

    public int Pontos
    {
        get => pontos;
        set => pontos = value;
    }

    public string NomeJogador
    {
        get => nomeJogador;
        set => nomeJogador = value;
    }

    public string CodigoSala
    {
        get => codigoSala;
        set => codigoSala = value;
    }

    public string PlayerId
    {
        get => playerId;
        set => playerId = value;
    }

    public int TimerSegundos
    {
        get => timerSegundos;
        set => timerSegundos = value;
    }

    public string PerguntaAtualString
    {
        get => perguntaAtualString;
        set => perguntaAtualString = value;
    }

    public char RespostaCorreta
    {
        get => respostaCorreta;
        set => respostaCorreta = value;
    }

    // ==================================================
    // QUESTIONÁRIO SELECIONADO
    // ==================================================

    public int QuestionarioSelecionadoId
    {
        get => questionarioSelecionadoId;
        private set => questionarioSelecionadoId = value;
    }

    public string QuestionarioSelecionadoTitulo
    {
        get => questionarioSelecionadoTitulo;
        private set => questionarioSelecionadoTitulo = value;
    }

    public bool TemQuestionarioSelecionado =>
        questionarioSelecionadoId > 0;

    public void SelecionarQuestionario(int id, string titulo)
    {
        if (id <= 0)
        {
            Debug.LogWarning(
                "Não foi possível selecionar: ID inválido."
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(titulo))
        {
            Debug.LogWarning(
                "Não foi possível selecionar: título vazio."
            );

            return;
        }

        questionarioSelecionadoId = id;
        questionarioSelecionadoTitulo = titulo.Trim();

        Debug.Log(
            "Questionário selecionado: " +
            questionarioSelecionadoTitulo +
            " | ID: " + questionarioSelecionadoId
        );
    }

    public void LimparQuestionarioSelecionado()
    {
        questionarioSelecionadoId = 0;
        questionarioSelecionadoTitulo = "";

        Debug.Log("Questionário selecionado foi removido.");
    }

    // ==================================================
    // INICIALIZAÇÃO
    // ==================================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        client = GetComponent<QuizWebSocketClient>();

        if (client == null)
        {
            client = gameObject.AddComponent<QuizWebSocketClient>();
        }

        // Inscrição nos eventos do WebSocket
        client.OnRoomAvailable += HandleRoomAvailable;
        client.OnRoomUnavailable += HandleRoomUnavailable;
        client.OnRoomJoined += HandleRoomJoined;
        client.OnConnectionError += HandleConnectionError;
        client.OnQuestionReceived += HandleQuestionReceived;

        Debug.Log("GameManager inicializado.");
    }

    // ==================================================
    // VERIFICAR SALA
    // ==================================================

    public async void VerificarSala(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
        {
            ErroConexao?.Invoke(
                "Informe o código da sala."
            );

            return;
        }

        codigoSala = pin.Trim();

        await client.VerificarSala(codigoSala);
    }

    // ==================================================
    // ENTRAR NA SALA
    // ==================================================

    public async void EntrarNaSala(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            ErroConexao?.Invoke(
                "Informe seu nome."
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(codigoSala))
        {
            ErroConexao?.Invoke(
                "Nenhuma sala foi selecionada."
            );

            return;
        }

        nomeJogador = nome.Trim();

        await client.EntrarNaSala(
            codigoSala,
            nomeJogador
        );
    }

    // ==================================================
    // RESPOSTA DO SERVIDOR: SALA DISPONÍVEL
    // ==================================================

    private void HandleRoomAvailable(string quizTitle)
    {
        Debug.Log(
            "Sala disponível. Quiz: " + quizTitle
        );

        SalaDisponivel?.Invoke(quizTitle);
    }

    // ==================================================
    // RESPOSTA DO SERVIDOR: SALA INDISPONÍVEL
    // ==================================================

    private void HandleRoomUnavailable(string message)
    {
        Debug.LogWarning(
            "Sala indisponível: " + message
        );

        ErroConexao?.Invoke(message);
    }

    // ==================================================
    // RESPOSTA DO SERVIDOR: JOGADOR ENTROU
    // ==================================================

    private void HandleRoomJoined(string receivedPlayerId)
    {
        playerId = receivedPlayerId;

        Debug.Log(
            "Jogador entrou na sala. ID: " + playerId
        );

        EntradaConfirmada?.Invoke();
    }

    // ==================================================
    // ERROS DE CONEXÃO
    // ==================================================

    private void HandleConnectionError(string message)
    {
        Debug.LogError(
            "Erro de comunicação: " + message
        );

        ErroConexao?.Invoke(message);
    }

    // ==================================================
    // RECEBER PERGUNTA
    // ==================================================

    private void HandleQuestionReceived(
        QuizWebSocketClient.QuestionPayload question)
    {
        if (question == null)
            return;

        // Armazena a pergunta antes da troca de cena.
        PerguntaAtualDados = question;

        perguntaAtual = question.index;
        perguntasTotais = question.total;
        perguntaAtualString = question.text;
        timerSegundos = question.timeLimit;

        Debug.Log(
            "Pergunta " + perguntaAtual +
            "/" + perguntasTotais
        );

        Debug.Log(
            "Enunciado: " + perguntaAtualString
        );

        Debug.Log(
            "Tipo: " + question.Tipo
        );

        PerguntaRecebida?.Invoke(question);
    }

    // ==================================================
    // LIMPAR DADOS DA PERGUNTA
    // ==================================================

    public void LimparPerguntaAtual()
    {
        PerguntaAtualDados = null;

        perguntaAtualString = "";
        timerSegundos = 0;
        respostaCorreta = ' ';
    }

    // ==================================================
    // REINICIAR DADOS DA PARTIDA
    // ==================================================

    public void LimparDadosPartida()
    {
        pontos = 0;
        timerSegundos = 0;
        perguntaAtual = 0;
        perguntasTotais = 0;

        perguntaAtualString = "";
        respostaCorreta = ' ';

        PerguntaAtualDados = null;

        playerId = "";

        Debug.Log("Dados da partida reiniciados.");
    }

    // ==================================================
    // ENCERRAMENTO
    // ==================================================

    private void OnDestroy()
    {
        if (client != null)
        {
            client.OnRoomAvailable -= HandleRoomAvailable;
            client.OnRoomUnavailable -= HandleRoomUnavailable;
            client.OnRoomJoined -= HandleRoomJoined;
            client.OnConnectionError -= HandleConnectionError;
            client.OnQuestionReceived -= HandleQuestionReceived;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
