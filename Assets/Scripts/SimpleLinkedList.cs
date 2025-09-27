using Unity.VisualScripting;
using UnityEngine;

public class SimpleLinkedList<T>
{
    public Node<T> Head = null;
    public Node<T> Tail = null;

    public virtual void AddNode(Node<T> node)
    {
        if (Head == null && Tail == null)//-> cuando esta vacia
        {
            Head = node;
            Tail = node;
            return;
        }
        if (Head == Tail) //-> cuando hay dos
        {
            Head.SetNext(node);
            Tail = node;
            return;
        }
        if (Head != Tail)//-> Cuando hay mas de dos
        {
            Tail.SetNext(node);
            Tail = node;
            return;
        }

    }
    public virtual void RemoveHead()
    {
        if (Head == null) return;

        Node<T> temp = Head;
        Head = Head.Next;
        temp.SetNext(null);
    }

    public virtual void Clear()
    {
        Head = null;
    }
    public virtual void ReadAllNodes(Node<T> currentNode)
    {
        Debug.Log(currentNode.Value);

        if (currentNode.Next == null)
            return;


        ReadAllNodes(currentNode.Next);
    }
}


