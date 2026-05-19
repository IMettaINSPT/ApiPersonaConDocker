using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiPerson.Application.DTOs
{
    public class PersonDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;// Podrías hasta combinar campos si quisieras
        public  int Age { get; set; }
    }
}
