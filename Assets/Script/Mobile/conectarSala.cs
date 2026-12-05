
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class conectarSala : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject codigoSala;
    public GameObject nomeJogador;
    public GameObject mensagemErro;

    [Header("Campos de entrada")]
    public TMP_InputField campoCodigo;
    public TMP_InputField campoNome;

    [Header("Mensagens")]
    public TMP_Text textoMensagem;

    [Header("Configuração")]
    [SerializeField]
    private string nomeCenaQuiz = "Cena2Android";

    [Header("Validação")]
    [SerializeField] private FormValidator formValidator;

    private GameManager gameManager;

    // --------------------------------------------------
    // INICIALIZAÇÃO
    // --------------------------------------------------

    private void Start()
    {
        // Busca os objetos pelas referências ou tags.
        
        if (codigoSala == null){
            codigoSala = GameObject.FindWithTag("codigoSala");
        }

        if (nomeJogador == null){
            nomeJogador = GameObject.FindWithTag("nomeJogador");
        }

        if (mensagemErro == null){
            mensagemErro = GameObject.FindWithTag("mensagem");
            textoMensagem = mensagemErro.GetComponentInChildren<TMP_Text>();
        }

        if (campoCodigo == null){
            campoCodigo = codigoSala.GetComponentInChildren<TMP_InputField>();
        }

        if (campoNome == null){
            campoNome = nomeJogador.GetComponentInChildren<TMP_InputField>();
        }

        if (textoMensagem == null){
            textoMensagem = mensagemErro.GetComponentInChildren<TMP_Text>();
        }


        // Obtém o GameManager persistente.
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError(
                "GameManager não encontrado."
            );

            return;
        }

        // Inscreve nos eventos.
        gameManager.SalaDisponivel += OnSalaDisponivel;
        gameManager.ErroConexao += MostrarErro;
        gameManager.EntradaConfirmada += OnEntradaConfirmada;
        gameManager.PerguntaRecebida += OnPerguntaRecebida;

        // Estado inicial da interface.
        codigoSala?.SetActive(true);
        nomeJogador?.SetActive(false);
        mensagemErro?.SetActive(false);
    }

    // --------------------------------------------------
    // VERIFICAR CÓDIGO DA SALA
    // --------------------------------------------------

    public void ConectarSala()
    {
        if (campoCodigo == null)
        {
            MostrarErro("Campo de código não configurado.");
            return;
        }

        string pin = campoCodigo.text.Trim();

        if (string.IsNullOrWhiteSpace(pin))
        {
            MostrarErro("Informe o código da sala.");
            return;
        }

        MostrarMensagem("Verificando sala...");

        gameManager.VerificarSala(pin);
    }

    // --------------------------------------------------
    // SALA DISPONÍVEL
    // --------------------------------------------------

    private void OnSalaDisponivel(string quizTitle)
    {
        Debug.Log(
            "Sala encontrada: " + quizTitle
        );

        codigoSala?.SetActive(false);
        nomeJogador?.SetActive(true);
        mensagemErro?.SetActive(false);
    }

    // --------------------------------------------------
    // ENTRAR NA SALA COM O NOME
    // --------------------------------------------------

    public void EntrarNaSala()
    {
        if (formValidator == null)
        {
            MostrarErro("Validador não configurado.");
            return;
        }

        if (!formValidator.Validar(out string erro))
        {
            MostrarErro(erro);
            return;
        }

        string nome = formValidator.Nome;

        if (campoNome == null)
        {
            MostrarErro("Campo de nome não configurado.");
            return;
        }

        campoNome.text = nome;

        MostrarMensagem("Conectando à sala...");

        if (!formValidator.Validar(out erro))
        {
            textoMensagem.text = erro;
            return;
        }

        gameManager.EntrarNaSala(nome);
    }   

    // --------------------------------------------------
    // ENTRADA CONFIRMADA PELO SERVIDOR
    // --------------------------------------------------

    private void OnEntradaConfirmada()
    {
        Debug.Log(
            "Entrada confirmada. Aguardando partida."
        );

        codigoSala?.SetActive(false);
        nomeJogador?.SetActive(false);

        MostrarMensagem(
            "Aguardando o início da partida..."
        );
    }

    // --------------------------------------------------
    // PERGUNTA RECEBIDA
    // --------------------------------------------------

    private void OnPerguntaRecebida(
        QuizWebSocketClient.QuestionPayload question)
    {
        Debug.Log(
            "Partida iniciada. Abrindo tela do quiz."
        );

        // Os dados já foram armazenados no GameManager.
        SceneManager.LoadScene(nomeCenaQuiz);
    }

    // --------------------------------------------------
    // MOSTRAR ERRO
    // --------------------------------------------------

    private void MostrarErro(string mensagem)
    {
        Debug.LogWarning(mensagem);

        if (mensagemErro != null)
            mensagemErro.SetActive(true);

        if (textoMensagem != null)
            textoMensagem.text = mensagem;
    }

    // --------------------------------------------------
    // MOSTRAR MENSAGEM
    // --------------------------------------------------

    private void MostrarMensagem(string mensagem)
    {
        if (mensagemErro != null)
            mensagemErro.SetActive(true);

        if (textoMensagem != null)
            textoMensagem.text = mensagem;
    }

    // --------------------------------------------------
    // VOLTAR PARA O CÓDIGO
    // --------------------------------------------------

    public void VoltarCodigo()
    {
        codigoSala?.SetActive(true);
        nomeJogador?.SetActive(false);
        mensagemErro?.SetActive(false);
    }

    // --------------------------------------------------
    // ENCERRAMENTO
    // --------------------------------------------------

    private void OnDestroy()
    {
        if (gameManager == null)
            return;

        gameManager.SalaDisponivel -= OnSalaDisponivel;
        gameManager.ErroConexao -= MostrarErro;
        gameManager.EntradaConfirmada -= OnEntradaConfirmada;
        gameManager.PerguntaRecebida -= OnPerguntaRecebida;
    }
}
