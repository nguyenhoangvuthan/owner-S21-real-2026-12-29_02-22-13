namespace SevenKeys
{
    public interface IInteractable
    {
        bool Available { get; }
        string Prompt { get; }
        float HoldSeconds { get; }
        void Use();
    }
}
