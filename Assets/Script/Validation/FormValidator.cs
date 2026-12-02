
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class FormValidator : MonoBehaviour
{
    [Header("Campos")]
    [SerializeField] private TMP_InputField campoNome;
    [SerializeField] private TMP_InputField campoIdade;
    [SerializeField] private TMP_InputField campoEmail;
    [SerializeField] private TMP_InputField campoInstituicao;
    [SerializeField] private TMP_InputField campoCodigoSala;

    public bool Validar(out string mensagem)
    {
        string nome = campoNome.text.Trim();
        string idadeTexto = campoIdade.text.Trim();
        string email = campoEmail.text.Trim();
        string instituicao = campoInstituicao.text.Trim();
        string codigo = campoCodigoSala.text.Trim();

        // Obrigatoriedade
        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(idadeTexto) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(instituicao) ||
            string.IsNullOrWhiteSpace(codigo))
        {
            mensagem = "Preencha todos os campos obrigatórios.";
            return false;
        }

        // Nome
        if (nome.Length < 3 || nome.Length > 30)
        {
            mensagem = "O nome deve ter entre 3 e 30 caracteres.";
            return false;
        }

        // Idade
        if (!int.TryParse(idadeTexto, out int idade) ||
            idade < 12 || idade > 100)
        {
            mensagem = "Informe uma idade entre 12 e 100 anos.";
            return false;
        }

        // E-mail
        if (!Regex.IsMatch(
            email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            mensagem = "Informe um endereço de e-mail válido.";
            return false;
        }

        // Instituição
        if (instituicao.Length < 2 ||
            instituicao.Length > 60)
        {
            mensagem = "A instituição deve ter entre 2 e 60 caracteres.";
            return false;
        }

        // PIN: cinco caracteres alfanuméricos.
        if (!Regex.IsMatch(codigo, @"^[A-Za-z0-9]{5}$"))
        {
            mensagem = "O código da sala deve possuir 5 caracteres.";
            return false;
        }

        mensagem = "";
        return true;
    }

    public string Nome => campoNome.text.Trim();
    public string CodigoSala => campoCodigoSala.text.Trim();
}
