using System;

namespace State
{
    public class ConcretStateB : State
    {
        public override void Handle(Context context)
        {
            context.State = new ConcretStateA();
        }
    }
}
