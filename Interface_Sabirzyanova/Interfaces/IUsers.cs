using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interface_Sabirzyanova.Models;

namespace Interface_Sabirzyanova.Interfaces
{
    public interface IUsers
    {
        void All(out List<Users> Users);
    }
}
