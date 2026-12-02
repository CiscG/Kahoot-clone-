
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TelaRespostas : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject quiz;
    [SerializeField] private GameObject vf;

    [Header("Resultado da resposta")]
    [SerializeField] private GameObject painelAcerto;
    [SerializeField] private GameObject painelErro;

    [Header("Informações do jogador")]
    [SerializeField] private GameObject nome;
    [SerializeField] private GameObject pontuacao;
    [SerializeField] private GameObject timer;
    [SerializeField] private GameObject pergunta;
    [SerializeField] private GameObject hudTimer;

    [Header("Botões - Múltipla escolha")]
    [SerializeField] private Button botaoA;
    [SerializeField] private Button botaoB;
    [SerializeField] private Button botaoC;
    [SerializeField] private Button botaoD;

    [Header("Botões - Verdadeiro ou Falso")]
    [SerializeField] private Button botaoVerdadeiro;
    [SerializeField] private Button botaoFalso;

    private GameManager gameManager;
    private QuizWebSocketClient webSocketClient;

    private TMP_Text textoNome;
    private TMP_Text textoPontuacao;
    private TMP_Text textoTimer;
    private TMP_Text textoContadorPergunta;

    private Button[] botoesAlternativas;
    private Button[] todosBotoes;

    private float tempoRestante;
    private bool respostaEnviada;
    private bool resultadoRecebido;

    private QuizWebSocketClient.QuestionPayload perguntaAtual;

    public event Action<int> RespostaSelecionada;

    // =========================================================
    // INICIALIZAÇÃO
    // =========================================================

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        webSocketClient = gameManager.GetComponent<QuizWebSocketClient>();

        if (webSocketClient == null)
        {
            Debug.LogError("QuizWebSocketClient não encontrado!");
            return;
        }

        BuscarReferencias();

        // Recebimento de novas perguntas.
        gameManager.PerguntaRecebida += OnPerguntaRecebida;

        // Recebimento do resultado da resposta.
        webSocketClient.OnAnswerResult += OnResultadoRecebido;

        EsconderResultado();

        perguntaAtual = gameManager.PerguntaAtualDados;

        if (perguntaAtual != null)
        {
            ConfigurarNovaPergunta(perguntaAtual);
        }
        else
        {
            Debug.LogWarning(
                "Aguardando recebimento da primeira pergunta..."
            );
        }

        AtualizarInformacoesJogador();
    }   

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.PerguntaRecebida -= OnPerguntaRecebida;
        }

        if (webSocketClient != null)
        {
            webSocketClient.OnAnswerResult -= OnResultadoRecebido;
        }
    }

    // =========================================================
    // REFERÊNCIAS
    // =========================================================

    private void BuscarReferencias()
    {
        if (quiz == null){
            quiz = GameObject.FindWithTag("Quiz");
        }

        if (vf == null){
            vf = GameObject.FindWithTag("VF");
        }

        if (nome == null){
            nome = GameObject.FindWithTag("Nome");
        }

        if (pontuacao == null){
            pontuacao = GameObject.FindWithTag("Pontos");
        }

        if (timer == null){
            timer = GameObject.FindWithTag("TImer");
        }

        if (pergunta == null){
            pergunta = GameObject.FindWithTag("Pergunta");
        }

        if (hudTimer == null){
            hudTimer = GameObject.FindWithTag("HudTImer");
        }

        if (botaoA == null){
            botaoA = GameObject.FindWithTag("A")?.GetComponent<Button>();
        }

        if (botaoB == null){
            botaoB = GameObject.FindWithTag("B")?.GetComponent<Button>();
        }

        if (botaoC == null){
            botaoC = GameObject.FindWithTag("C")?.GetComponent<Button>();
        }

        if (botaoD == null)
            botaoD = GameObject.FindWithTag("D")?.GetComponent<Button>();

        if (botaoVerdadeiro == null){
            botaoVerdadeiro =
                GameObject.FindWithTag("V")?.GetComponent<Button>();
        }

        if (botaoFalso == null){
            botaoFalso =
                GameObject.FindWithTag("F")?.GetComponent<Button>();
        }

        if(painelAcerto == null){
            painelAcerto = GameObject.FindWithTag("Acerto");
        }
        if(painelErro == null){
            painelErro = GameObject.FindWithTag("Erro");
        }

        textoNome = ObterTexto(nome);
        textoPontuacao = ObterTexto(pontuacao);
        textoTimer = ObterTexto(timer);
        textoContadorPergunta = ObterTexto(pergunta);

        botoesAlternativas = new Button[]
        {
            botaoA,
            botaoB,
            botaoC,
            botaoD
        };

        todosBotoes = new Button[]
        {
            botaoA,
            botaoB,
            botaoC,
            botaoD,
            botaoVerdadeiro,
            botaoFalso
        };

        VerificarBotoes();
    }

    private void VerificarBotoes()
    {
        for (int i = 0; i < todosBotoes.Length; i++)
        {
            if (todosBotoes[i] == null)
            {
                Debug.LogWarning(
                    $"Botão na posição {i} não encontrado. " +
                    "Verifique o Inspector."
                );
            }
            else
            {
                Debug.Log(
                    $"[BOTÃO CONFIGURADO] {todosBotoes[i].name} | " +
                    $"Instância: {todosBotoes[i].GetEntityId()}"
                );
            }
        }
    }

    // =========================================================
    // RECEBIMENTO DE PERGUNTAS
    // =========================================================

    private void OnPerguntaRecebida(
        QuizWebSocketClient.QuestionPayload novaPergunta)
    {
        if (novaPergunta == null)
        {
            Debug.LogError("Pergunta recebida está vazia!");
            return;
        }

        ConfigurarNovaPergunta(novaPergunta);
    }

    private void ConfigurarNovaPergunta(
        QuizWebSocketClient.QuestionPayload novaPergunta)
    {
        perguntaAtual = novaPergunta;

        respostaEnviada = false;
        resultadoRecebido = false;

        if (hudTimer != null){
            hudTimer.SetActive(true);
            timer.SetActive(true);
        }

        EsconderResultado();

        ConfigurarInterface();
        AtualizarContadorPergunta();
        ConfigurarTimer();
        AtualizarInformacoesJogador();

        Debug.Log(
            $"[NOVA PERGUNTA] {perguntaAtual.index + 1}/" +
            $"{perguntaAtual.total}"
        );
    }

    // =========================================================
    // INTERFACE
    // =========================================================

    private void ConfigurarInterface()
    {
        string tipo = perguntaAtual.Tipo?.ToLower().Trim();

        bool verdadeiroOuFalso =
            tipo == "true_false" ||
            tipo == "true-false" ||
            tipo == "verdadeiro_falso";

        if (quiz != null)
            quiz.SetActive(!verdadeiroOuFalso);

        if (vf != null)
            vf.SetActive(verdadeiroOuFalso);

        if (timer != null)
            timer.SetActive(true);

        if (hudTimer != null)
            hudTimer.SetActive(true);

        if (verdadeiroOuFalso)
            ConfigurarVerdadeiroFalso();
        else
            ConfigurarMultiplaEscolha();
    }

    // =========================================================
    // MÚLTIPLA ESCOLHA
    // =========================================================

    private void ConfigurarMultiplaEscolha()
    {
        if (perguntaAtual.options == null ||
            perguntaAtual.options.Length == 0)
        {
            Debug.LogError("A pergunta não possui alternativas!");
            return;
        }

        if (perguntaAtual.options.Length > botoesAlternativas.Length)
        {
            Debug.LogError(
                "A pergunta possui mais alternativas do que botões!"
            );
            return;
        }

        for (int i = 0; i < botoesAlternativas.Length; i++)
        {
            Button botao = botoesAlternativas[i];

            if (botao == null)
                continue;

            bool possuiAlternativa =
                i < perguntaAtual.options.Length;

            botao.gameObject.SetActive(possuiAlternativa);
            botao.interactable = possuiAlternativa;

            botao.onClick.RemoveAllListeners();

            if (!possuiAlternativa)
                continue;

            int idResposta = perguntaAtual.options[i].id;
            string textoResposta = perguntaAtual.options[i].text;

            Debug.Log(
                $"[ASSOCIAÇÃO] Botão {(char)('A' + i)} | " +
                $"Objeto: {botao.name} | " +
                $"ID: {idResposta} | Texto: {textoResposta}"
            );

            // Captura o ID desta alternativa.
            int idCapturado = idResposta;

            botao.onClick.AddListener(
                () => SelecionarResposta(idCapturado)
            );
        }
    }

    // =========================================================
    // VERDADEIRO OU FALSO
    // =========================================================

    private void ConfigurarVerdadeiroFalso()
    {
        if (perguntaAtual.options == null ||
            perguntaAtual.options.Length < 2)
        {
            Debug.LogError(
                "A pergunta V/F precisa possuir duas alternativas!"
            );
            return;
        }

        ConfigurarBotaoVerdadeiroFalso(
            botaoVerdadeiro,
            perguntaAtual.options[0].id
        );

        ConfigurarBotaoVerdadeiroFalso(
            botaoFalso,
            perguntaAtual.options[1].id
        );
    }

    private void ConfigurarBotaoVerdadeiroFalso(
        Button botao,
        int idResposta)
    {
        if (botao == null)
            return;

        botao.gameObject.SetActive(true);
        botao.interactable = true;
        botao.onClick.RemoveAllListeners();

        int idCapturado = idResposta;

        botao.onClick.AddListener(
            () => SelecionarResposta(idCapturado)
        );
    }

    // =========================================================
    // SELEÇÃO DE RESPOSTA
    // =========================================================

    private void SelecionarResposta(int idResposta)
    {
        if (respostaEnviada)
        {
            Debug.LogWarning(
                "Resposta ignorada: o jogador já respondeu."
            );

            return;
        }

        if (tempoRestante <= 0)
        {
            Debug.LogWarning(
                "Tempo esgotado. Resposta ignorada."
            );

            return;
        }

        respostaEnviada = true;

        Debug.Log(
            $"[RESPOSTA SELECIONADA] ID: {idResposta}"
        );

        // Bloqueia novas seleções.
        BloquearBotoes();
        if (hudTimer != null){
            hudTimer.SetActive(false);
            timer.SetActive(false);
        }
        // Dispara o evento local.
        RespostaSelecionada?.Invoke(idResposta);

        // Envia a resposta para o backend.
        if (webSocketClient != null)
        {
            webSocketClient.EnviarResposta(idResposta);
        }
        else
        {
            Debug.LogError(
                "[RESPOSTA] WebSocketClient não encontrado."
            );
        }
    }

    // =========================================================
    // BLOQUEIO DOS BOTÕES
    // =========================================================

    private void BloquearBotoes()
    {
        Debug.Log("[BLOQUEIO] Desativando todos os botões.");

        foreach (Button botao in todosBotoes)
        {
            if (botao == null)
                continue;

            botao.interactable = false;

            Debug.Log(
                $"[BLOQUEIO] {botao.name} | " +
                $"Interactable: {botao.interactable}"
            );
        }
    }

    // =========================================================
    // RESULTADO DA RESPOSTA
    // =========================================================

    private void EsconderResultado()
    {
        if (painelAcerto != null)
            painelAcerto.SetActive(false);

        if (painelErro != null)
            painelErro.SetActive(false);
    }

    // Este método deve ser chamado quando o BACKEND
    // confirmar se a resposta está correta ou incorreta.

    private void OnResultadoRecebido(
    QuizWebSocketClient.AnswerResultPayload resultado)
    {
        if (resultado == null)
        {
            Debug.LogError(
                "[RESULTADO] Resultado recebido está vazio."
            );

            return;
        }

        Debug.Log(
            "[TELA RESPOSTAS] Resultado recebido do backend."
        );

        Debug.Log(
            "Acertou: " + resultado.isCorrect
        );

        Debug.Log(
            "Pontos: " + resultado.points
        );

        Debug.Log(
            "Pontuação total: " + resultado.totalScore
        );

        MostrarResultado(
            resultado.isCorrect,
            resultado.totalScore
        );
    }
    public void MostrarResultado(bool acertou, int novaPontuacao)
    {
        if (resultadoRecebido)
            return;

        resultadoRecebido = true;

        respostaEnviada = true;

        BloquearBotoes();

        // Atualiza os dados persistentes do jogador.
        if (gameManager != null)
        {
            gameManager.Pontos = novaPontuacao;
        }

        // Exibe o painel correspondente.
        if (painelAcerto != null)
            painelAcerto.SetActive(acertou);

        if (painelErro != null)
            painelErro.SetActive(!acertou);

        // Atualiza o texto da pontuação.
        AtualizarPontuacao(novaPontuacao);

        Debug.Log(
            $"[RESULTADO] {(acertou ? "ACERTOU" : "ERROU")} | " +
            $"Pontuação: {novaPontuacao}"
        );
    }

    // =========================================================
    // INFORMAÇÕES DO JOGADOR
    // =========================================================

    private void AtualizarInformacoesJogador()
    {
        if (gameManager == null)
            return;

        if (textoNome != null)
            textoNome.text = gameManager.NomeJogador;

        if (textoPontuacao != null)
            textoPontuacao.text = gameManager.Pontos.ToString();
    }

    public void AtualizarPontuacao(int novaPontuacao)
    {
        if (textoPontuacao != null)
            textoPontuacao.text = novaPontuacao.ToString();
    }

    // =========================================================
    // CONTADOR DE PERGUNTAS
    // =========================================================

    private void AtualizarContadorPergunta()
    {
       if (textoContadorPergunta == null)
           return;

       int numeroPergunta = perguntaAtual.index;

       textoContadorPergunta.text =
           numeroPergunta + " de " + perguntaAtual.total;
    }

    // =========================================================
    // TIMER
    // =========================================================

    private void ConfigurarTimer()
    {
        tempoRestante = perguntaAtual.timeLimit;
        AtualizarTimer();
    }

    private void Update()
    {
        // Não existe pergunta ou o resultado já foi recebido.
        if (perguntaAtual == null || resultadoRecebido){
            return;
        }
        // O timer continua mesmo depois que o jogador responde.
        if (tempoRestante > 0){
            tempoRestante -= Time.deltaTime;

            if (tempoRestante <= 0){
                tempoRestante = 0;

                // Impede novas respostas.
                respostaEnviada = true;

                AtualizarTimer();
                BloquearBotoes();

                Debug.Log("[TIMER] Tempo esgotado.");
            }
            else{
                AtualizarTimer();
            }
        }
    }

    private void AtualizarTimer()
    {
        if (textoTimer == null)
            return;

        int segundos = Mathf.CeilToInt(tempoRestante);

        textoTimer.text = "0:" + segundos.ToString("00");
    }

    // =========================================================
    // AUXILIAR
    // =========================================================

    private TMP_Text ObterTexto(GameObject objeto)
    {
        if (objeto == null)
            return null;

        return objeto.GetComponent<TMP_Text>();
    }
}
