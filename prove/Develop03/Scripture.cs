using System;
using System.Collections.Generic;

class Scripture
{
    private List<Word> _words;
    private Reference _reference;
    private Random _random;

    public Scripture(string bookName, int chapter, int verse, string text)
    {
        _reference = new Reference(bookName, chapter, verse);
        _words = ConvertToWords(text);
        _random = new Random();
    }

    public Scripture(string bookName, int chapter, int startVerse, int endVerse, string text)
    {
        _reference = new Reference(bookName, chapter, startVerse, endVerse);
        _words = ConvertToWords(text);
        _random = new Random();
    }

    public void ShowScripture()
    {
        Console.WriteLine(_reference.GetReferenceString());

        foreach (Word word in _words)
        {
            word.Display();
        }
    }

    public void HideRandomWords(int numberToHide)
    {
        List<Word> visibleWords = new List<Word>();

        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                visibleWords.Add(word);
            }
        }

        int amountToHide = Math.Min(numberToHide, visibleWords.Count);

        for (int i = 0; i < amountToHide; i++)
        {
            int randomIndex = _random.Next(visibleWords.Count);

            visibleWords[randomIndex].Hide();
            visibleWords.RemoveAt(randomIndex);
        }
    }

    public int GetVisibleWordCount()
    {
        int wordsLeft = 0;

        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                wordsLeft++;
            }
        }

        return wordsLeft;
    }

    public bool AllWordsHidden()
    {
        return GetVisibleWordCount() == 0;
    }

    private List<Word> ConvertToWords(string text)
    {
        List<Word> tempWords = new List<Word>();

        string[] words = text.Split(' ');

        foreach (string word in words)
        {
            Word tempWord = new Word(word);
            tempWords.Add(tempWord);
        }

        return tempWords;
    }
}