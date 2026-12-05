
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class FormValidator : MonoBehaviour
{
    [Header("Campos do formulário")]
    [SerializeField] private TMP_InputField campoNome = GameObject.FindWithTag("InputNome").GetComponentInChildren<TMP_InputField>();
    [SerializeField] private TMP_InputField campoIdade = GameObject.FindWithTag("InputIdade").GetComponentInChildren<TMP_InputField>();
    [SerializeField] private TMP_InputField campoEmail = GameObject.FindWithTag("InputEmail").GetComponentInChildren<TMP_InputField>();
    [SerializeField] private TMP_InputField campoInstituicao = GameObject.FindWithTag("InputInsti").GetComponentInChildren<TMP_InputField>();
    [SerializeField] private TMP_InputField campoCodigoSala = GameObject.FindWithTag("InputCodigo").GetComponentInChildren<TMP_InputField>();

    public string Nome => campoNome.text.Trim();
    public string CodigoSala => campoCodigoSala.text.Trim();

    public bool Validar(out string mensagem)
    {
        if (campoNome == null || campoIdade == null ||
            campoEmail == null || campoInstituicao == null ||
            campoCodigoSala == null)
        {
            mensagem = "Configure todos os campos no Inspector.";
            return false;
        }

        string nome = Nome;
        string idadeTexto = campoIdade.text.Trim();
        string email = campoEmail.text.Trim();
        string instituicao = campoInstituicao.text.Trim();
        string codigo = CodigoSala;

        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(idadeTexto) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(instituicao) ||
            string.IsNullOrWhiteSpace(codigo))
        {
            mensagem = "Preencha todos os campos obrigatórios.";
            return false;
        }

        if (nome.Length < 3 || nome.Length > 30)
        {
            mensagem = "Nome: informe entre 3 e 30 caracteres.";
            return false;
        }

        if (!int.TryParse(idadeTexto, out int idade) ||
            idade < 12 || idade > 100)
        {
            mensagem = "Idade: informe um valor entre 12 e 100.";
            return false;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            mensagem = "Informe um e-mail válido.";
            return false;
        }

        if (instituicao.Length < 2 || instituicao.Length > 60)
        {
            mensagem = "Instituição: informe entre 2 e 60 caracteres.";
            return false;
        }

        if (!Regex.IsMatch(codigo, @"^[A-Za-z0-9]{5}$"))
        {
            mensagem = "O código deve possuir 5 caracteres alfanuméricos.";
            return false;
        }

        mensagem = "";
        return true;
    }
}
