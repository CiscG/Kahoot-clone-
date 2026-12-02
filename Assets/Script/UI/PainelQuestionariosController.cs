
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PainelQuestionariosController : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject painelQuestionarios;
    [SerializeField] private GameObject painelCodigoSala;

    [Header("API")]
    [SerializeField] private QuizApiClient apiClient;

    [Header("Componentes")]
    [SerializeField] private TMP_InputField campoBusca;
    [SerializeField] private TMP_Dropdown listaQuestionarios;
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoDescricao;

    [Header("Botões")]
    [SerializeField] private Button botaoBuscarQuestionarios;
    [SerializeField] private Button botaoAtualizar;
    [SerializeField] private Button botaoSelecionar;
    [SerializeField] private Button botaoVoltar;

    private Quiz[] todosQuestionarios;

    private readonly List<Quiz> questionariosFiltrados =
        new List<Quiz>();

    private Quiz questionarioAtual;

    private bool carregando;

    private void Start()
    {
        if(painelQuestionarios == null)
        {
            painelQuestionarios = GameObject.FindWithTag("Questionarios");
        }
        if (painelCodigoSala == null)
        {
            painelCodigoSala = GameObject.FindWithTag("codigoSala");
        }
        if (apiClient == null)
        {
            apiClient = FindAnyObjectByType<QuizApiClient>();
        }
        if (campoBusca == null)
        {
            campoBusca = GameObject.FindWithTag("InputBusca").GetComponent<TMP_InputField>();
        }

        if (listaQuestionarios == null)
        {
            listaQuestionarios = GameObject.FindWithTag("DropBusca").GetComponent<TMP_Dropdown>();
        }

        if (textoTitulo == null)
        {
            textoTitulo = GameObject.FindWithTag("TituloQuest").GetComponent<TMP_Text>();
        }

        if (textoDescricao == null)
        {
            textoDescricao = GameObject.FindWithTag("DescQuest").GetComponent<TMP_Text>();
        }

        if (botaoBuscarQuestionarios == null)
        {
            botaoBuscarQuestionarios = GameObject.FindWithTag("BttnTelaQuest").GetComponent<Button>();
        }

        if (botaoAtualizar == null)
        {
            botaoAtualizar = GameObject.FindWithTag("BttnAtt").GetComponent<Button>();
        }

        if (botaoSelecionar == null)
        {
            botaoSelecionar = GameObject.FindWithTag("BttnEscolha").GetComponent<Button>();
        }

        if (botaoVoltar == null)
        {
            botaoVoltar = GameObject.FindWithTag("BttnVoltarCodigo").GetComponent<Button>();
        }


        // Verifica referências essenciais
        if (!ValidarReferencias())
            return;

        painelQuestionarios.SetActive(false);

        // Eventos dos botões
        botaoBuscarQuestionarios.onClick.AddListener(
            AbrirPainel
        );

        botaoAtualizar.onClick.AddListener(
            CarregarQuestionarios
        );

        botaoSelecionar.onClick.AddListener(
            ConfirmarSelecao
        );

        botaoVoltar.onClick.AddListener(
            VoltarParaConexao
        );

        // Eventos dos campos
        campoBusca.onValueChanged.AddListener(
            FiltrarQuestionarios
        );

        listaQuestionarios.onValueChanged.AddListener(
            SelecionarItem
        );

        textoTitulo.text =
            "Nenhum questionário selecionado";

        textoDescricao.text =
            "Escolha um questionário na lista.";

        AtualizarBotaoSelecionar();
    }

    private bool ValidarReferencias()
    {
        if (painelQuestionarios == null ||
            painelCodigoSala == null ||
            apiClient == null ||
            campoBusca == null ||
            listaQuestionarios == null ||
            textoTitulo == null ||
            textoDescricao == null ||
            botaoBuscarQuestionarios == null ||
            botaoAtualizar == null ||
            botaoSelecionar == null ||
            botaoVoltar == null)
        {
            Debug.LogError(
                "PainelQuestionariosController: " +
                "Existem referências não atribuídas no Inspector."
            );

            return false;
        }

        return true;
    }

    private void OnDestroy()
    {
        if (botaoBuscarQuestionarios != null)
            botaoBuscarQuestionarios.onClick.RemoveListener(
                AbrirPainel
            );

        if (botaoAtualizar != null)
            botaoAtualizar.onClick.RemoveListener(
                CarregarQuestionarios
            );

        if (botaoSelecionar != null)
            botaoSelecionar.onClick.RemoveListener(
                ConfirmarSelecao
            );

        if (botaoVoltar != null)
            botaoVoltar.onClick.RemoveListener(
                VoltarParaConexao
            );

        if (campoBusca != null)
            campoBusca.onValueChanged.RemoveListener(
                FiltrarQuestionarios
            );

        if (listaQuestionarios != null)
            listaQuestionarios.onValueChanged.RemoveListener(
                SelecionarItem
            );
    }

    // Abre o painel de questionários
    public void AbrirPainel()
    {
        painelCodigoSala.SetActive(false);
        painelQuestionarios.SetActive(true);

        CarregarQuestionarios();
    }

    // Volta para a tela de código da sala
    public void VoltarParaConexao()
    {
        painelQuestionarios.SetActive(false);
        painelCodigoSala.SetActive(true);
    }

    // Busca os questionários na API
    public void CarregarQuestionarios()
    {
        if (carregando)
            return;

        if (apiClient == null)
        {
            textoTitulo.text = "Erro";
            textoDescricao.text =
                "Cliente da API não encontrado.";

            return;
        }

        carregando = true;

        botaoAtualizar.interactable = false;
        botaoSelecionar.interactable = false;

        textoTitulo.text =
            "Carregando questionários...";

        textoDescricao.text = "";

        apiClient.GetQuizzes(
            resultado =>
            {
                todosQuestionarios =
                    resultado ?? new Quiz[0];

                carregando = false;

                botaoAtualizar.interactable = true;

                FiltrarQuestionarios(campoBusca.text);

                if (todosQuestionarios.Length == 0)
                {
                    textoTitulo.text =
                        "Nenhum questionário encontrado.";

                    textoDescricao.text =
                        "Verifique se existem questionários cadastrados.";
                }
            },
            erro =>
            {
                carregando = false;

                botaoAtualizar.interactable = true;

                todosQuestionarios = new Quiz[0];

                questionariosFiltrados.Clear();

                listaQuestionarios.ClearOptions();

                questionarioAtual = null;

                textoTitulo.text =
                    "Erro ao carregar questionários";

                textoDescricao.text = erro;

                AtualizarBotaoSelecionar();
            }
        );
    }

    // Filtra os questionários pelo título
    private void FiltrarQuestionarios(string filtro)
    {
        if (todosQuestionarios == null)
            return;

        questionariosFiltrados.Clear();

        string pesquisa =
            (filtro ?? "").Trim().ToLowerInvariant();

        foreach (Quiz quiz in todosQuestionarios)
        {
            if (quiz == null)
                continue;

            string titulo = quiz.title ?? "";

            if (titulo.ToLowerInvariant().Contains(pesquisa))
            {
                questionariosFiltrados.Add(quiz);
            }
        }

        listaQuestionarios.ClearOptions();

        List<string> opcoes = new List<string>();

        foreach (Quiz quiz in questionariosFiltrados)
        {
            opcoes.Add(
                string.IsNullOrWhiteSpace(quiz.title)
                    ? "(Sem título)"
                    : quiz.title
            );
        }

        if (opcoes.Count == 0)
        {
            opcoes.Add("Nenhum resultado encontrado");
        }

        listaQuestionarios.AddOptions(opcoes);

        listaQuestionarios.SetValueWithoutNotify(0);

        questionarioAtual = null;

        textoTitulo.text =
            "Selecione um questionário";

        textoDescricao.text =
            questionariosFiltrados.Count +
            " resultado(s) encontrado(s).";

        AtualizarBotaoSelecionar();
    }

    // Atualiza os detalhes do questionário escolhido
    private void SelecionarItem(int index)
    {
        if (index < 0 ||
            index >= questionariosFiltrados.Count)
        {
            questionarioAtual = null;

            AtualizarBotaoSelecionar();

            return;
        }

        questionarioAtual =
            questionariosFiltrados[index];

        textoTitulo.text =
            string.IsNullOrWhiteSpace(questionarioAtual.title)
                ? "(Sem título)"
                : questionarioAtual.title;

        textoDescricao.text =
            string.IsNullOrWhiteSpace(questionarioAtual.description)
                ? "Sem descrição."
                : questionarioAtual.description;

        AtualizarBotaoSelecionar();
    }

    // Confirma a seleção do questionário
    private void ConfirmarSelecao()
    {
        if (questionarioAtual == null)
            return;

        if (GameManager.Instance == null)
        {
            textoTitulo.text = "Erro";

            textoDescricao.text =
                "GameManager não encontrado.";

            return;
        }

        GameManager.Instance.SelecionarQuestionario(
            questionarioAtual.id,
            questionarioAtual.title
        );

        Debug.Log(
            "Questionário escolhido: " +
            questionarioAtual.title
        );

        painelQuestionarios.SetActive(false);
        painelCodigoSala.SetActive(true);
    }

    // Habilita ou desabilita o botão de seleção
    private void AtualizarBotaoSelecionar()
    {
        if (botaoSelecionar != null)
        {
            botaoSelecionar.interactable =
                questionarioAtual != null && !carregando;
        }
    }
}
