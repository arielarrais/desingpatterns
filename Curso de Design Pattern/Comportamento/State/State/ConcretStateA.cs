using System;

namespace State
{
    public class ConcretStateA : State
    {
        public override void Handle(Context context)
        {
            context.State = new ConcretStateB();
        }
    }
}
