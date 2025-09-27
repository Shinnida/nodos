using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectorCircular : MonoBehaviour
{
    [Header("UI")]
    public Text displayText;
    public Button nextButton;
    public Button prevButton;

    private SimpleLinkedList<string> characters;
    private Node<string> current;

    void Start()
    {
        characters = new SimpleLinkedList<string>();

        var a = new Node<string>("Guerrero");
        var b = new Node<string>("Mago");
        var c = new Node<string>("Arquero");

        characters.AddNode(a);
        characters.AddNode(b);
        characters.AddNode(c);

        characters.Tail.SetNext(characters.Head);
        characters.Head.Prev = characters.Tail;

        current = characters.Head;

        nextButton.onClick.AddListener(Next);
        prevButton.onClick.AddListener(Prev);

        UpdateUI();
    }

    void Next()
    {
        current = current.Next;
        UpdateUI();
    }

    void Prev()
    {
        current = current.Prev;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (displayText != null && current != null)
            displayText.text = "Personaje: " + current.Value;
    }
}
