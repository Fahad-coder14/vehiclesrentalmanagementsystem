namespace RentalApi.Models;

public class Fleet
{
    private readonly List<Vehicle> _vehicles = new();

    public IReadOnlyList<Vehicle> Vehicles => _vehicles;

    public void Add(Vehicle vehicle) => _vehicles.Add(vehicle);

    public bool Remove(Vehicle vehicle) => _vehicles.Remove(vehicle);

    public Vehicle? FindByRegNo(string regNo) =>
        _vehicles.FirstOrDefault(v => v.RegNo.Equals(regNo, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Vehicle> ActiveVehicles() => _vehicles.Where(v => v.IsActive);
}