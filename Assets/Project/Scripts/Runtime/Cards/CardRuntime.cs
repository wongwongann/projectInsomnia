using ProjectInsomnia.Data;

namespace ProjectInsomnia.Runtime
{
    public class CardRuntime
    {
        public CardData Data { get; }

        public bool IsDiscarded { get; private set; }

        public CardRuntime(CardData data)
        {
            Data = data;
            IsDiscarded = false;
        }

        public void MarkDiscarded()
        {
            IsDiscarded = true;
        }

        public void ResetState()
        {
            IsDiscarded = false;
        }
    }
}