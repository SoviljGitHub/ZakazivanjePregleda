using KlasePodataka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repozitorijumi
{
    public interface IPregledRepository
    {
        List<PregledKlasa> GetAll();
    }
}
