using System;
using System.Collections.Generic;
using System.Text;

namespace Proposto_Excecao.Entities.Exceptions
{
    internal class DomainExceptions : ApplicationException
    {

        public DomainExceptions(string message) : base(message)
        {

        }
        
    }
}
