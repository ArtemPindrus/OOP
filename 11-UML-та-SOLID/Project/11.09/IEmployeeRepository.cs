namespace Project;

public interface IEmployeeRepository {
    void Save(Employee employee);
    IEnumerable<Employee> GetAdd();
    Employee GetById(int id);
}
