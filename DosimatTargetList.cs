using System.Collections.Generic;
using System.ComponentModel;

namespace OTA
{
    public class DosimatTargetList : BindingList<DosimatTarget>
    {
        public DosimatTargetList() : base() { }

        public DosimatTargetList(IList<DosimatTarget> list) : base(list) { }
    }
}
