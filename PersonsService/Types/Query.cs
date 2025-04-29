using HotChocolate.Fusion.SourceSchema.Types;

namespace PersonsService.Types;

[QueryType]
public static class Query
{
    [Lookup]
    [Internal]
    public static List<Person> GetPersonsById(
        [Is("personId")] List<int> personIds) {
        var people = new List<Person>();
        foreach (int personId in personIds)
        {
            people.Add(new Person
            {
                PersonId = personId,
                Name = $"Jon Skeet {personId} "
            });
        }

        return people;
    }
    
    [Lookup]
    [Internal]
    public static List<Employee> GetEmployeesByEmployerIdsAndEmployeeIds(
        [Is("employerId")] List<int> employerIds, 
        [Is("employeeId")] List<int> employeeIds) {
        var employees = new List<Employee>();
        for (int i = 0; i < employeeIds.Count; i++) {
            var employeeId = employeeIds[i];
            var employerId = employerIds[i];
            employees.Add(new Employee
            {
                Person = new Person
                {
                    PersonId = employeeId,
                    Name = $"Jon Skeet {employeeId} "
                },
                EmployeeId = employeeId,
                EmployerId = employerId,
                Email = $"jskeet{employeeId}@business.com"
            });

        }
        return employees;
    }
}
