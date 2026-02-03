using ManagmentSystem.Business.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagmentSystem.Business.Exceptions
{
    public class AlreadyExistException(string message = "Object already exist") : Exception(message), IBaseException
    {
        public int StatusCode { get; set; } = 409;
    }
}
