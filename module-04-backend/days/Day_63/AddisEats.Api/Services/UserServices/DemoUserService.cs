using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    private readonly List<User> _users = new();

    public DemoUserService(IPasswordHasher<User> hasher)
    {
        var customer = new User
        {
            Id = 1,
            FullName = "Almaz Bekele",
            Phone = "0911234567",
            Role = "Customer",
            IsVerified = true
        };

        customer.PasswordHash = hasher.HashPassword(customer, "Addis@123");

        _users.Add(customer);
        var customer2 = new User
        {
            Id = 2,
            FullName = "Abebe Kebede",
            Phone = "0922334455",
            Role = "Customer",
            IsVerified = true
        };

        customer.PasswordHash = hasher.HashPassword(customer2, "Addis@123");

        _users.Add(customer2);
    }

    public User? FindByPhone(string phone)
    {
        return _users.FirstOrDefault(u => u.Phone == phone);
    }
}