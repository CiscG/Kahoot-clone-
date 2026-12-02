
using System;
using System.Text;
using System.Threading.Tasks;
using NativeWebSocket;
using UnityEngine;

public class QuizWebSocketClient : MonoBehaviour
{
    [Header("Configuração do servidor")]
    [SerializeField]
    private string serverUrl = "wss://chicoubuntu.tail3291f8.ts.net/";

    private WebSocket socket;
    private Task connectionTask;

    public bool IsConnected =>
        socket != null && socket.State == WebSocketState.Open;

    // ==================================================
    // EVENTOS DE COMUNICAÇÃO
    // ==================================================

    public event Action<string> OnRoomAvailable;
    public event Action<string> OnRoomUnavailable;
    public event Action<string> OnRoomJoined;
    public event Action<string> OnConnectionError;

    public event Action<QuestionPayload> OnQuestionReceived;

    public event Action OnAnswerReceived;

    public event Action<AnswerResultPayload> OnAnswerResult;

    // ==================================================
    // MODELOS DE MENSAGEM
    // ==================================================

    [Serializable]
    private class Request
    {
        public string type;
        public Payload payload;
    }

    [Serializable]
    private class Payload
    {
        public string pin;
        public string name;
    }

    [Serializable]
    private class ServerMessage
    {
        public string type;
        public ServerPayload payload;
    }

    [Serializable]
    private class ServerPayload
    {
        public string message;
        public string pin;
        public string quizTitle;
        public string playerId;
        public string playerName;
    }

    // ==================================================
    // MODELOS DE PERGUNTA
    // ==================================================

    [Serializable]
    public class QuestionEnvelope
    {
        public string type;
        public QuestionPayload payload;
    }

    [Serializable]
    public class QuestionPayload
    {
        public int index;
        public int total;

        public string text;

        public int timeLimit;

        public string questionType;
        public string type;

        public QuestionOptionPayload[] options;

        public string Tipo
        {
            get
            {
                if (!string.IsNullOrEmpty(questionType))
                    return questionType;

                return type;
            }
        }
    }

    [Serializable]
    public class QuestionOptionPayload
    {
        public int id;
        public string text;
    }

    // ==================================================
    // MODELOS DE RESPOSTA
    // ==================================================

    [Serializable]
    private class AnswerRequest
    {
        public string type;
        public AnswerPayload payload;
    }

    [Serializable]
    private class AnswerPayload
    {
        public int optionId;
    }

    [Serializable]
    public class AnswerReceivedEnvelope
    {
        public string type;
        public AnswerReceivedPayload payload;
    }

    [Serializable]
    public class AnswerReceivedPayload
    {
        public string message;
    }

    [Serializable]
    public class AnswerResultEnvelope
    {
        public string type;
        public AnswerResultPayload payload;
    }

    [Serializable]
    public class AnswerResultPayload
    {
        public bool isCorrect;
        public int correctOptionId;
        public int points;
        public int totalScore;
    }

    // ==================================================
    // CONEXÃO
    // ==================================================

    public async Task Connect()
    {
        if (IsConnected)
            return;

        if (connectionTask != null)
        {
            await connectionTask;
            return;
        }

        connectionTask = ConnectInternal();

        try
        {
            await connectionTask;
        }
        finally
        {
            connectionTask = null;
        }
    }

    private async Task ConnectInternal()
    {
        try
        {
            socket = new WebSocket(serverUrl);

            socket.OnOpen += () =>
            {
                Debug.Log("[WEBSOCKET] Conexão estabelecida.");
            };

            socket.OnError += (error) =>
            {
                Debug.LogError("[WEBSOCKET] Erro: " + error);

                OnConnectionError?.Invoke(error);
            };

            socket.OnClose += (code) =>
            {
                Debug.Log(
                    "[WEBSOCKET] Conexão encerrada: " + code
                );
            };

            socket.OnMessage += (bytes) =>
            {
                string message = Encoding.UTF8.GetString(bytes);

                ProcessMessage(message);
            };

            await socket.Connect();
        }
        catch (Exception ex)
        {
            Debug.LogError(
                "[WEBSOCKET] Falha ao conectar: " + ex.Message
            );

            OnConnectionError?.Invoke(ex.Message);
        }
    }

    // ==================================================
    // VERIFICAR SALA
    // ==================================================

    public async Task VerificarSala(string pin)
    {
        try
        {
            await Connect();

            await Send("room:check", new Payload
            {
                pin = pin
            });
        }
        catch (Exception ex)
        {
            OnConnectionError?.Invoke(ex.Message);
        }
    }

    // ==================================================
    // ENTRAR NA SALA
    // ==================================================

    public async Task EntrarNaSala(string pin, string nome)
    {
        try
        {
            await Connect();

            await Send("room:join", new Payload
            {
                pin = pin,
                name = nome
            });
        }
        catch (Exception ex)
        {
            OnConnectionError?.Invoke(ex.Message);
        }
    }

    // ==================================================
    // ENVIAR MENSAGENS
    // ==================================================

    private async Task Send(string type, Payload payload)
    {
        if (!IsConnected)
        {
            OnConnectionError?.Invoke(
                "Não existe conexão com o servidor."
            );

            return;
        }

        Request request = new Request
        {
            type = type,
            payload = payload
        };

        string json = JsonUtility.ToJson(request);

        Debug.Log("[WEBSOCKET ENVIADO] " + json);

        await socket.SendText(json);
    }

    // ==================================================
    // ENVIAR RESPOSTA
    // ==================================================

    public async void EnviarResposta(int optionId)
    {
        if (!IsConnected)
        {
            Debug.LogError(
                "[WEBSOCKET] Não foi possível enviar resposta: " +
                "conexão fechada."
            );

            OnConnectionError?.Invoke(
                "Não existe conexão com o servidor."
            );

            return;
        }

        AnswerRequest request = new AnswerRequest
        {
            type = "answer:submit",

            payload = new AnswerPayload
            {
                optionId = optionId
            }
        };

        string json = JsonUtility.ToJson(request);

        try
        {
            Debug.Log(
                "[RESPOSTA] Enviando alternativa ID: " + optionId
            );

            Debug.Log(
                "[WEBSOCKET ENVIADO] " + json
            );

            await socket.SendText(json);

            Debug.Log(
                "[RESPOSTA] Mensagem enviada ao servidor."
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                "[WEBSOCKET] Erro ao enviar resposta: " +
                ex.Message
            );

            OnConnectionError?.Invoke(ex.Message);
        }
    }

    // ==================================================
    // RECEBER MENSAGENS
    // ==================================================

    private void ProcessMessage(string json)
    {
        Debug.Log(
            "[WEBSOCKET JSON RECEBIDO]\n" + json
        );

        try
        {
            ServerMessage message =
                JsonUtility.FromJson<ServerMessage>(json);

            if (message == null || string.IsNullOrEmpty(message.type))
            {
                Debug.LogError(
                    "[WEBSOCKET] Mensagem inválida."
                );

                return;
            }

            Debug.Log(
                "[WEBSOCKET TYPE] " + message.type
            );

            switch (message.type)
            {
                // --------------------------------------
                // SALA DISPONÍVEL
                // --------------------------------------

                case "room:available":

                    OnRoomAvailable?.Invoke(
                        message.payload?.quizTitle ?? ""
                    );

                    break;

                // --------------------------------------
                // SALA INDISPONÍVEL
                // --------------------------------------

                case "room:unavailable":

                    OnRoomUnavailable?.Invoke(
                        message.payload?.message ??
                        "Sala indisponível."
                    );

                    break;

                // --------------------------------------
                // ENTRADA CONFIRMADA
                // --------------------------------------

                case "room:joined":

                    OnRoomJoined?.Invoke(
                        message.payload?.playerId ?? ""
                    );

                    break;

                // --------------------------------------
                // NOVA PERGUNTA
                // --------------------------------------

                case "question:show":

                    ProcessQuestionMessage(json);

                    break;

                // --------------------------------------
                // RESPOSTA RECEBIDA
                // --------------------------------------

                case "answer:received":

                    ProcessAnswerReceived(json);

                    break;

                // --------------------------------------
                // RESULTADO DA RESPOSTA
                // --------------------------------------

                case "answer:result":

                    ProcessAnswerResult(json);

                    break;

                // --------------------------------------
                // ERRO DO SERVIDOR
                // --------------------------------------

                case "error":

                    string errorMessage =
                        message.payload?.message ??
                        "Ocorreu um erro na comunicação.";

                    Debug.LogError(
                        "[WEBSOCKET ERRO] " + errorMessage
                    );

                    OnConnectionError?.Invoke(errorMessage);

                    break;

                // --------------------------------------
                // MENSAGEM NÃO RECONHECIDA
                // --------------------------------------

                default:

                    Debug.LogWarning(
                        "[WEBSOCKET] Mensagem não reconhecida: " +
                        message.type
                    );

                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError(
                "[WEBSOCKET] Erro ao processar mensagem: " +
                ex.Message +
                "\nJSON: " + json
            );
        }
    }

    // ==================================================
    // PROCESSAR PERGUNTA
    // ==================================================

    private void ProcessQuestionMessage(string json)
    {
        QuestionEnvelope question =
            JsonUtility.FromJson<QuestionEnvelope>(json);

        if (question == null || question.payload == null)
        {
            Debug.LogError(
                "[QUESTION] Não foi possível interpretar a pergunta."
            );

            return;
        }

        QuestionPayload payload = question.payload;

        Debug.Log(
            "[QUESTION SHOW] " + payload.text
        );

        Debug.Log(
            "[QUESTION] Índice: " + payload.index +
            " | Total: " + payload.total +
            " | Tipo: " + payload.Tipo +
            " | Tempo: " + payload.timeLimit
        );

        if (payload.options != null)
        {
            foreach (QuestionOptionPayload option in payload.options)
            {
                Debug.Log(
                    "[ALTERNATIVA] ID: " + option.id +
                    " | Texto: " + option.text
                );
            }
        }

        OnQuestionReceived?.Invoke(payload);
    }

    // ==================================================
    // PROCESSAR CONFIRMAÇÃO DE RESPOSTA
    // ==================================================

    private void ProcessAnswerReceived(string json)
    {
        AnswerReceivedEnvelope response =
            JsonUtility.FromJson<AnswerReceivedEnvelope>(json);

        string confirmation =
            response?.payload?.message ?? "Resposta recebida.";

        Debug.Log(
            "[ANSWER RECEIVED] " + confirmation
        );

        OnAnswerReceived?.Invoke();
    }

    // ==================================================
    // PROCESSAR RESULTADO
    // ==================================================

    private void ProcessAnswerResult(string json)
    {
        AnswerResultEnvelope result =
            JsonUtility.FromJson<AnswerResultEnvelope>(json);

        if (result == null || result.payload == null)
        {
            Debug.LogError(
                "[ANSWER RESULT] Resultado inválido."
            );

            return;
        }

        AnswerResultPayload payload = result.payload;

        Debug.Log(
            "[RESULTADO RECEBIDO]\n" +
            "Acertou: " + payload.isCorrect +
            "\nAlternativa correta: " + payload.correctOptionId +
            "\nPontos obtidos: " + payload.points +
            "\nPontuação total: " + payload.totalScore
        );

        OnAnswerResult?.Invoke(payload);
    }

    // ==================================================
    // ATUALIZAÇÃO DA FILA DE MENSAGENS
    // ==================================================

#if !UNITY_WEBGL || UNITY_EDITOR

    private void Update()
    {
        socket?.DispatchMessageQueue();
    }

#endif

    // ==================================================
    // ENCERRAMENTO
    // ==================================================

    private async void OnDestroy()
    {
        if (socket != null)
        {
            try
            {
                await socket.Close();
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    "[WEBSOCKET] Erro ao encerrar conexão: " +
                    ex.Message
                );
            }
        }
    }
}
