
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizAdminController : MonoBehaviour
{
    [Header("API")]
    [SerializeField] private QuizApiClient api;

    [Header("Cadastro")]
    [SerializeField] private TMP_InputField campoTitulo;
    [SerializeField] private TMP_InputField campoDescricao;
    [SerializeField] private Button botaoCriar;
    

    [Header("Exclusão")]
    [SerializeField] private TMP_Dropdown listaQuizzes;
    [SerializeField] private Button botaoExcluir;

    [Header("Feedback")]
    [SerializeField] private TMP_Text textoStatus;

    [SerializeField] private GameObject painelAdministrativo;
    [SerializeField] private GameObject painelCodigo;
    private Quiz[] quizzes = new Quiz[0];

    private void Start()
    {
        
        botaoCriar.onClick.AddListener(CriarQuiz);
        botaoExcluir.onClick.AddListener(ExcluirQuiz);
        AtualizarLista();

        painelAdministrativo.SetActive(false);
    }

    private void OnDestroy()
    {
        if (botaoCriar != null)
            botaoCriar.onClick.RemoveListener(CriarQuiz);

        if (botaoExcluir != null)
            botaoExcluir.onClick.RemoveListener(ExcluirQuiz);
    }

    public void AtualizarLista()
    {
        if (api == null)
        {
            Mostrar("Cliente da API não configurado.");
            return;
        }

        Mostrar("Carregando questionários...");

        api.GetQuizzes(resultado =>
        {
            quizzes = resultado ?? new Quiz[0];

            List<string> opcoes = new List<string>();

            foreach (Quiz quiz in quizzes)
                opcoes.Add(quiz.id + " - " + quiz.title);

            if (opcoes.Count == 0)
                opcoes.Add("Nenhum questionário encontrado");

            listaQuizzes.ClearOptions();
            listaQuizzes.AddOptions(opcoes);

            Mostrar("Lista atualizada com sucesso.");

        }, erro =>
        {
            Mostrar("Erro ao carregar: " + erro);
        });
    }

    public void CriarQuiz()
    {
        string titulo = campoTitulo.text.Trim();
        string descricao = campoDescricao.text.Trim();

        if (titulo.Length < 3 || titulo.Length > 80)
        {
            Mostrar("O título deve ter entre 3 e 80 caracteres.");
            return;
        }

        if (descricao.Length < 5 || descricao.Length > 500)
        {
            Mostrar("A descrição deve ter entre 5 e 500 caracteres.");
            return;
        }

        botaoCriar.interactable = false;
        Mostrar("Criando questionário...");

        api.CreateQuiz(titulo, descricao, resultado =>
        {
            botaoCriar.interactable = true;

            Mostrar("Questionário criado com sucesso!");

            campoTitulo.text = "";
            campoDescricao.text = "";

            AtualizarLista();

        }, erro =>
        {
            botaoCriar.interactable = true;
            Mostrar("Erro ao criar: " + erro);
        });
    }

    public void ExcluirQuiz()
    {
        int index = listaQuizzes.value;

        if (index < 0 || index >= quizzes.Length)
        {
            Mostrar("Selecione um questionário válido.");
            return;
        }

        Quiz quiz = quizzes[index];

        botaoExcluir.interactable = false;
        Mostrar("Excluindo questionário...");

        api.DeleteQuiz(quiz.id, () =>
        {
            botaoExcluir.interactable = true;

            Mostrar("Questionário excluído com sucesso.");

            AtualizarLista();

        }, erro =>
        {
            botaoExcluir.interactable = true;
            Mostrar("Erro ao excluir: " + erro);
        });
    }

    private void Mostrar(string mensagem)
    {
        if (textoStatus != null)
            textoStatus.text = mensagem;
    }

    public void AbrirPainelAdministrativo()
    {
        painelCodigo.SetActive(false);
        painelAdministrativo.SetActive(true);
        AtualizarLista();
    }

    public void FecharPainelAdministrativo()
    {
        painelAdministrativo.SetActive(false);
        painelCodigo.SetActive(true);
    }

    

}
