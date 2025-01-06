using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manager.EmailStrategy
{
    public interface IEmailStrategy
    {
        void SendEmail(string to, string subject, string body);
    }
}
