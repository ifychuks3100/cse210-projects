using System;


public class MathAssignment : Assignment
{
    private string _textbookSection;

    private string _problem;

    public MathAssignment(string name, string topic, string textbook, string problem):base(name, topic)
    {
        _textbookSection = textbook;
        _problem = problem;
    }

    public string GetHomeworkList()
    {
        return $"{_textbookSection} - {_problem}";
    }
}