using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wpf_login.Models
{
    public class WindowTitleMessage : ValueChangedMessage<string>
    {
        public WindowTitleMessage(string value) : base(value)
        {
        }
    }
}
