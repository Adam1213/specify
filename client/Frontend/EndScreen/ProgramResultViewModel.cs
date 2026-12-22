using specify_client.data;
using System.Collections.Generic;

namespace specify_client.Frontend.EndScreen
{
    public sealed class ProgramResultViewModel
    {
        public ProgramDoneState? ProgramDoneCurrentState => Cache.ProgramDoneState;
    }
}
