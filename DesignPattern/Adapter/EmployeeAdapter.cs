// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        
        public void ProcessCompanySalary(string[,] employeesArray)
        {
            List<Employee> employeesList = new();
            //its a 2d array, so im checking the amount of "rows" and then 
            //going through each rows components (each emp with 4 attributes)
            for(int i = 0; i < employeesArray.GetLength(0); i++)
            {
                int ID = int.Parse(employeesArray[i,0]);
                string Name = employeesArray[i,1];
                string Designation = employeesArray[i,2];
                decimal Salary = decimal.Parse(employeesArray[i,3]);
                employeesList.Add(new Employee(ID, Name, Designation, Salary));
            }
            thirdPartyBillingSystem.ProcessSalary(employeesList);
        }
        
    }
}
