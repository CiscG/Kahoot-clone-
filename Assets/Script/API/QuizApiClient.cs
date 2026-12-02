
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class QuizApiClient : MonoBehaviour
{
    [Header("Configuração da API")]
    [SerializeField]
    private string baseUrl =
        "https://chicoubuntu.tail3291f8.ts.net/api";

    [SerializeField]
    private int timeoutSeconds = 15;

    public bool IsRequesting { get; private set; }

    // =====================================================
    // GET - LISTAR QUESTIONÁRIOS
    // =====================================================

    public void GetQuizzes(
        Action<Quiz[]> onSuccess,
        Action<string> onError)
    {
        StartCoroutine(Request(
            "/quizzes",
            UnityWebRequest.kHttpVerbGET,
            null,
            json =>
            {
                try
                {
                    string wrappedJson = "{\"items\":" + json + "}";

                    QuizListWrapper wrapper =
                        JsonUtility.FromJson<QuizListWrapper>(wrappedJson);

                    onSuccess?.Invoke(wrapper?.items ?? new Quiz[0]);
                }
                catch (Exception ex)
                {
                    onError?.Invoke(
                        "Erro ao interpretar questionários: " + ex.Message
                    );
                }
            },
            onError
        ));
    }

    // =====================================================
    // GET - CONSULTAR QUESTIONÁRIO
    // =====================================================

    public void GetQuiz(
        int id,
        Action<Quiz> onSuccess,
        Action<string> onError)
    {
        StartCoroutine(Request(
            "/quizzes/" + id,
            UnityWebRequest.kHttpVerbGET,
            null,
            json =>
            {
                try
                {
                    Quiz quiz = JsonUtility.FromJson<Quiz>(json);
                    onSuccess?.Invoke(quiz);
                }
                catch (Exception ex)
                {
                    onError?.Invoke(
                        "Erro ao interpretar questionário: " + ex.Message
                    );
                }
            },
            onError
        ));
    }

    // =====================================================
    // POST - CRIAR QUESTIONÁRIO
    // =====================================================

    public void CreateQuiz(
        string title,
        string description,
        Action<Quiz> onSuccess,
        Action<string> onError)
    {
        var data = new CreateQuizRequest
        {
            title = title,
            description = description
        };

        string json = JsonUtility.ToJson(data);

        StartCoroutine(Request(
            "/quizzes",
            UnityWebRequest.kHttpVerbPOST,
            json,
            response =>
            {
                try
                {
                    Quiz quiz = JsonUtility.FromJson<Quiz>(response);
                    onSuccess?.Invoke(quiz);
                }
                catch (Exception ex)
                {
                    onError?.Invoke(
                        "Erro ao interpretar resposta: " + ex.Message
                    );
                }
            },
            onError
        ));
    }

    // =====================================================
    // DELETE - EXCLUIR QUESTIONÁRIO
    // =====================================================

    public void DeleteQuiz(
        int id,
        Action onSuccess,
        Action<string> onError)
    {
        StartCoroutine(Request(
            "/quizzes/" + id,
            UnityWebRequest.kHttpVerbDELETE,
            null,
            response => onSuccess?.Invoke(),
            onError
        ));
    }

    // =====================================================
    // REQUISIÇÃO HTTP CENTRALIZADA
    // =====================================================

    private IEnumerator Request(
        string endpoint,
        string method,
        string body,
        Action<string> onSuccess,
        Action<string> onError)
    {
        if (IsRequesting)
        {
            onError?.Invoke(
                "Aguarde a conclusão da operação atual."
            );

            yield break;
        }

        IsRequesting = true;

        string url = baseUrl.TrimEnd('/') + endpoint;

        using (UnityWebRequest request =
            new UnityWebRequest(url, method))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = timeoutSeconds;

            if (!string.IsNullOrEmpty(body))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(body);

                request.uploadHandler =
                    new UploadHandlerRaw(bodyRaw);

                request.SetRequestHeader(
                    "Content-Type",
                    "application/json"
                );
            }

            request.SetRequestHeader(
                "Accept",
                "application/json"
            );

            Debug.Log("[API] " + method + " " + url);

            yield return request.SendWebRequest();

            IsRequesting = false;

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log(
                    "[API SUCESSO] " +
                    request.responseCode + " | " +
                    request.downloadHandler.text
                );

                onSuccess?.Invoke(
                    request.downloadHandler.text
                );
            }
            else
            {
                string error =
                    "Falha na comunicação com o servidor.";

                if (!string.IsNullOrEmpty(request.downloadHandler.text))
                {
                    try
                    {
                        ApiError apiError =
                            JsonUtility.FromJson<ApiError>(
                                request.downloadHandler.text
                            );

                        if (!string.IsNullOrEmpty(apiError.error))
                            error = apiError.error;
                        else if (!string.IsNullOrEmpty(apiError.message))
                            error = apiError.message;
                    }
                    catch
                    {
                        error = request.downloadHandler.text;
                    }
                }
                else if (!string.IsNullOrEmpty(request.error))
                {
                    error = request.error;
                }

                Debug.LogError(
                    "[API ERRO] " +
                    request.responseCode + " | " + error
                );

                onError?.Invoke(error);
            }
        }

        IsRequesting = false;
    }

    [Serializable]
    private class CreateQuizRequest
    {
        public string title;
        public string description;
    }
}
