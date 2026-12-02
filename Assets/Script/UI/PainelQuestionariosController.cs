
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

    private Quiz[] todosQuestionarios;
    private readonly List<Quiz> questionariosFiltrados =
        new List<Quiz>();

    private Quiz questionarioAtual;
    private bool carregando;

    private void Start()
    {
        if(painelQuestionarios ==null){
            painelQuestionarios = GameObject.FindWithTag("Questionarios");
        }

        if(painelCodigoSala == null){
            painelCodigoSala = GameObject.FindWithTag("codigoSala");
        }
        
        painelQuestionarios.SetActive(false);

        botaoBuscarQuestionarios.onClick.AddListener(
            AbrirPainel
        );

        botaoAtualizar.onClick.AddListener(
            CarregarQuestionarios
        );

        botaoSelecionar.onClick.AddListener(
            ConfirmarSelecao
        );

        campoBusca.onValueChanged.AddListener(
            FiltrarQuestionarios
        );

        listaQuestionarios.onValueChanged.AddListener(
            SelecionarItem
        );

        textoTitulo.text = "Nenhum questionário selecionado";
        textoDescricao.text = "Escolha um questionário na lista.";

        AtualizarBotaoSelecionar();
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

        if (campoBusca != null)
            campoBusca.onValueChanged.RemoveListener(
                FiltrarQuestionarios
            );

        if (listaQuestionarios != null)
            listaQuestionarios.onValueChanged.RemoveListener(
                SelecionarItem
            );
    }

    // =====================================================
    // ABRIR PAINEL
    // =====================================================

    public void AbrirPainel()
    {
        painelCodigoSala.SetActive(false);
        painelQuestionarios.SetActive(true);

        CarregarQuestionarios();
    }

    // =====================================================
    // CARREGAR QUESTIONÁRIOS - GET
    // =====================================================

    public void CarregarQuestionarios()
    {
        if (carregando)
            return;

        carregando = true;

        botaoAtualizar.interactable = false;
        botaoSelecionar.interactable = false;

        textoTitulo.text = "Carregando questionários...";
        textoDescricao.text = "";

        apiClient.GetQuizzes(
            resultado =>
            {
                todosQuestionarios = resultado;

                carregando = false;
                botaoAtualizar.interactable = true;

                FiltrarQuestionarios(campoBusca.text);

                if (resultado.Length == 0)
                {
                    textoTitulo.text = "Nenhum questionário encontrado.";
                    textoDescricao.text =
                        "Verifique se existem questionários cadastrados.";
                }
            },
            erro =>
            {
                carregando = false;

                botaoAtualizar.interactable = true;

                textoTitulo.text = "Erro ao carregar questionários";
                textoDescricao.text = erro;

                AtualizarBotaoSelecionar();
            }
        );
    }

    // =====================================================
    // FILTRAR QUESTIONÁRIOS
    // =====================================================

    private void FiltrarQuestionarios(string filtro)
    {
        if (todosQuestionarios == null)
            return;

        questionariosFiltrados.Clear();

        string pesquisa = filtro.Trim().ToLowerInvariant();

        foreach (Quiz quiz in todosQuestionarios)
        {
            if (quiz == null)
                continue;

            string titulo = quiz.title ?? "";

            if (titulo.ToLowerInvariant().Contains(pesquisa))
                questionariosFiltrados.Add(quiz);
        }

        listaQuestionarios.ClearOptions();

        List<string> opcoes = new List<string>();

        foreach (Quiz quiz in questionariosFiltrados)
        {
            opcoes.Add(quiz.title);
        }

        if (opcoes.Count == 0)
        {
            opcoes.Add("Nenhum resultado encontrado");
        }

        listaQuestionarios.AddOptions(opcoes);

        questionarioAtual = null;

        textoTitulo.text = "Selecione um questionário";
        textoDescricao.text = questionariosFiltrados.Count +
            " resultado(s) encontrado(s).";

        AtualizarBotaoSelecionar();
    }

    // =====================================================
    // SELECIONAR ITEM DO DROPDOWN
    // =====================================================

    private void SelecionarItem(int index)
    {
        if (index < 0 ||
            index >= questionariosFiltrados.Count)
        {
            questionarioAtual = null;
            AtualizarBotaoSelecionar();
            return;
        }

        questionarioAtual = questionariosFiltrados[index];

        textoTitulo.text = questionarioAtual.title;

        textoDescricao.text =
            questionarioAtual.description ?? "Sem descrição.";

        AtualizarBotaoSelecionar();
    }

    // =====================================================
    // CONFIRMAR ESCOLHA
    // =====================================================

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

    // =====================================================
    // BOTÃO SELECIONAR
    // =====================================================

    private void AtualizarBotaoSelecionar()
    {
        if (botaoSelecionar != null)
        {
            botaoSelecionar.interactable =
                questionarioAtual != null && !carregando;
        }
    }
}
