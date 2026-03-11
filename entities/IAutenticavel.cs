using System;
using System.Collections.Generic;
using System.Text;

namespace POO.entities
{
    internal interface IAutenticavel
    {
        bool Autenticar(string senha);
    }
}
