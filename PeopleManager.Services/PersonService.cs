using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using PeopleManager.Dto.Extensions;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using PeopleManager.Model;
using PeopleManager.Repository;
using PeopleManager.Services.Extensions;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Services
{
    public class PersonService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public async Task<IList<PersonResult>> Find()
        {
            var people = await dbContext.People
                .AsNoTracking()
                .ProjectToResults()
                .ToListAsync();

            return people;
        }

        //Get (één)
        public async Task<PersonResult?> Get(int id)
        {
            var person = await dbContext.People
                .AsNoTracking()
                .ProjectToResults()
                .FirstOrDefaultAsync(p => p.Id == id);

            return person;
        }


        //Create
        public async Task<ServiceResult<PersonResult>> Create(PersonRequest request)
        {
            var person = new Person
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Age = request.Age,
                FunctionId = request.FunctionId,
                CreatedDate = DateTime.UtcNow
            };

            dbContext.People.Add(person);
            await dbContext.SaveChangesAsync();
            var personResult = await Get(person.Id);

            return new ServiceResult<PersonResult>
            {
                Data = personResult
            };
        }

        //Update
        public async Task<ServiceResult<PersonResult>> Update(int id, PersonRequest request)
        {
            var serviceResult = request.Validate();

            if (!serviceResult.IsSuccess)
            {
                return serviceResult;
            }
            
            var existingPerson = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);
            if (existingPerson == null)
            {
                return serviceResult.NotFound(nameof(Person));
            }

            existingPerson.FirstName = request.FirstName;
            existingPerson.LastName = request.LastName;
            existingPerson.Email = request.Email;
            existingPerson.FunctionId = request.FunctionId;

            existingPerson.UpdatedDate = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            var personResult = await Get(existingPerson.Id);

            return new ServiceResult<PersonResult>
            {
                Data = personResult
            };
        }

        //Delete
        public async Task<ServiceResult> Delete(int id)
        {
            var person = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
            {
                return new ServiceResult().NotFound(nameof(Person)); 
            }

            dbContext.People.Remove(person);
            await dbContext.SaveChangesAsync();

            return new ServiceResult();

        }
    }
}
