using ApiPerson.Application.DTOs;
using ApiPersona.Application.DTOs;
using ApiPersona.Application.Interfaces;
using ApiPersona.Domain;
using ApiPersona.Domain.Entities;

namespace ApiPersona.Application.Services
{
    public class PersonService
    {
        private readonly IPersonRepository _personRepository;

        public PersonService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        // 1. Devolvemos una lista de DTOs con el nombre combinado
        public async Task<IEnumerable<PersonDto>> GetQueriesAsync()
        {
            var persons = await _personRepository.GetAllAsync();

            // Transformamos cada Person en un PersonDto usando LINQ
            return persons.Select(p => new PersonDto
            {
                Id = p.Id,
                FullName = $"{p.Name} {p.LastName}", // ¡Acá hacemos la magia!
                Age = p.Age
            });
        }

        // 2. Devolvemos un solo DTO o null
        public async Task<PersonDto?> GetPersonByIdAsync(int id)
        {
            var person = await _personRepository.GetByIdAsync(id);
            if (person == null) return null;

            return new PersonDto
            {
                Id = person.Id,
                FullName = $"{person.Name} {person.LastName}",
                Age = person.Age
            };
        }

        // 3. Recibimos un CreatePersonDto (sin ID) y lo convertimos en Entidad para la DB
        public async Task CreatePersonAsync(CreatePersonDto dto)
        {
            var person = new Person { Name = dto.Name, LastName = dto.LastName, Age = dto.Age };
            await _personRepository.AddAsync(person);
        }

        public async Task<bool> UpdatePersonAsync(UpdatePersonDto dto)
        {
            // 1. Buscamos si la persona realmente existe en la DB antes de intentar cambiarla
            var existingPerson = await _personRepository.GetByIdAsync(dto.Id);
            if (existingPerson == null) return false; // Si no existe, avisamos con un false

            // 2. Mapeamos los datos del DTO a la entidad de Dominio que recuperamos de la DB
            existingPerson.Name = dto.Name;
            existingPerson.LastName = dto.LastName;
            existingPerson.Age = dto.Age;

            // 3. Mandamos a actualizar la entidad mapeada
            await _personRepository.UpdateAsync(existingPerson);
            return true;
        }

        public async Task<bool> DeletePersonAsync(int id)
        {
            var person = await _personRepository.GetByIdAsync(id);
            if (person == null) return false;

            await _personRepository.DeleteAsync(person);
            return true;
        }
    }
}