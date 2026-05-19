using ApiPersona.Application.Interfaces;
using ApiPersona.Domain;
using ApiPersona.Domain.Entities;
using ApiPersona.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiPersona.Infrastructure.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly AppDBContext _context;

        // Inyectamos tu contexto real de Base de Datos
        public PersonRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Person>> GetAllAsync()
        {
            return await _context.Persons.ToListAsync();
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            return await _context.Persons.FindAsync(id);
        }

        public async Task AddAsync(Person person)
        {
             _context.Persons.Add(person);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Person person)
        {
            _context.Persons.Update(person);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Person person)
        {
            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();
        }
    }
}