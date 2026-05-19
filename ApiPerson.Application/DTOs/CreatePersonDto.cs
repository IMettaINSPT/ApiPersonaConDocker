using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiPerson.Application.DTOs
{
    public class CreatePersonDto
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public int Age { get; set; }
    }
}
