
using System;

[Serializable]
public class Quiz
{
    public int id;
    public string title;
    public string description;
    public string created_at;
    public int question_count;

    public Question[] questions;
}

[Serializable]
public class Question
{
    public int id;
    public int quiz_id;
    public string text;
    public int time_limit;
    public string question_type;

    public QuizOption[] options;
}

[Serializable]
public class QuizOption
{
    public int id;
    public int question_id;
    public string text;
    public int is_correct;
}

// JsonUtility não interpreta diretamente arrays JSON.
// Esta classe permite desserializar a lista de questionários.
[Serializable]
public class QuizListWrapper
{
    public Quiz[] items;
}

[Serializable]
public class ApiError
{
    public string error;
    public string message;
}
