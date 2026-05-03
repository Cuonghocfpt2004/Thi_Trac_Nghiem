using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<AppUser>>();

        await dbContext.Database.EnsureCreatedAsync();

        var now = DateTime.Now;
        var usersByUsername = await EnsureUsersAsync(dbContext, passwordHasher, now);
        var customersByCode = await EnsureCustomersAsync(dbContext, now);
        await EnsureMeterReadingsAsync(dbContext, usersByUsername, customersByCode, now);
        await EnsureBillsAsync(dbContext, now);
    }

    private static async Task<Dictionary<string, AppUser>> EnsureUsersAsync(
        ApplicationDbContext dbContext,
        IPasswordHasher<AppUser> passwordHasher,
        DateTime now)
    {
        var existingUsers = await dbContext.Users
            .ToDictionaryAsync(x => x.Username, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in GetUserSeeds())
        {
            if (existingUsers.TryGetValue(seed.Username, out var existingUser))
            {
                existingUser.EmployeeCode = seed.EmployeeCode;
                existingUser.FullName = seed.FullName;
                existingUser.Email = seed.Email;
                existingUser.Department = seed.Department;
                existingUser.PhoneNumber = seed.PhoneNumber;
                existingUser.Role = seed.Role;
                existingUser.IsActive = true;
                continue;
            }

            var user = new AppUser
            {
                EmployeeCode = seed.EmployeeCode,
                Username = seed.Username,
                FullName = seed.FullName,
                Email = seed.Email,
                Department = seed.Department,
                PhoneNumber = seed.PhoneNumber,
                Role = seed.Role,
                IsActive = true,
                CreatedAt = now,
            };
            user.PasswordHash = passwordHasher.HashPassword(user, seed.Password);
            dbContext.Users.Add(user);
            existingUsers[user.Username] = user;
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Users
            .ToDictionaryAsync(x => x.Username, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<Dictionary<string, Customer>> EnsureCustomersAsync(
        ApplicationDbContext dbContext,
        DateTime now)
    {
        var existingCustomers = await dbContext.Customers
            .ToDictionaryAsync(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in GetCustomerSeeds())
        {
            if (existingCustomers.TryGetValue(seed.CustomerCode, out var existingCustomer))
            {
                existingCustomer.FullName = seed.FullName;
                existingCustomer.Address = seed.Address;
                existingCustomer.PhoneNumber = seed.PhoneNumber;
                existingCustomer.MeterSerial = seed.MeterSerial;
                existingCustomer.UnitPrice = seed.UnitPrice;
                existingCustomer.Note = seed.Note;
                existingCustomer.IsActive = true;
                continue;
            }

            existingCustomers[seed.CustomerCode] = new Customer
            {
                CustomerCode = seed.CustomerCode,
                FullName = seed.FullName,
                Address = seed.Address,
                PhoneNumber = seed.PhoneNumber,
                MeterSerial = seed.MeterSerial,
                UnitPrice = seed.UnitPrice,
                Note = seed.Note,
                IsActive = true,
                CreatedAt = now,
            };

            dbContext.Customers.Add(existingCustomers[seed.CustomerCode]);
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Customers
            .ToDictionaryAsync(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task EnsureMeterReadingsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<string, AppUser> usersByUsername,
        IReadOnlyDictionary<string, Customer> customersByCode,
        DateTime now)
    {
        var existingKeys = new HashSet<string>(
            await dbContext.MeterReadings
                .Select(x => $"{x.CustomerId}|{x.BillingMonth:yyyy-MM}")
                .ToListAsync(),
            StringComparer.Ordinal);

        var staffUsernames = new[] { "nhanvien1", "nhanvien2", "nhanvien3" };
        var months = new[]
        {
            new DateTime(now.Year, now.Month, 1).AddMonths(-2),
            new DateTime(now.Year, now.Month, 1).AddMonths(-1),
            new DateTime(now.Year, now.Month, 1),
        };

        var customerSeeds = GetCustomerSeeds();
        for (var customerIndex = 0; customerIndex < customerSeeds.Count; customerIndex++)
        {
            var customerSeed = customerSeeds[customerIndex];
            var customer = customersByCode[customerSeed.CustomerCode];
            var previousIndex = 150 + customerIndex * 27;

            for (var monthIndex = 0; monthIndex < months.Length; monthIndex++)
            {
                var billingMonth = months[monthIndex];
                var key = $"{customer.Id}|{billingMonth:yyyy-MM}";
                var consumption = 10 + ((customerIndex + 3) * (monthIndex + 2) % 19);
                var currentIndex = previousIndex + consumption;

                if (!existingKeys.Contains(key))
                {
                    dbContext.MeterReadings.Add(new MeterReading
                    {
                        CustomerId = customer.Id,
                        BillingMonth = billingMonth,
                        PreviousIndex = previousIndex,
                        CurrentIndex = currentIndex,
                        Consumption = consumption,
                        UnitPrice = customer.UnitPrice,
                        TotalAmount = consumption * customer.UnitPrice,
                        RecordedAt = billingMonth.AddDays(25),
                        RecordedByUserId = usersByUsername[staffUsernames[(customerIndex + monthIndex) % staffUsernames.Length]].Id,
                        Note = monthIndex == months.Length - 1 ? "Du lieu mau thang hien tai." : null,
                    });
                    existingKeys.Add(key);
                }

                previousIndex = currentIndex;
            }
        }

        await dbContext.SaveChangesAsync();
    }

    private static async Task EnsureBillsAsync(ApplicationDbContext dbContext, DateTime now)
    {
        var existingByReadingId = await dbContext.WaterBills
            .ToDictionaryAsync(x => x.MeterReadingId);

        var readings = await dbContext.MeterReadings
            .Include(x => x.Customer)
            .ToListAsync();

        foreach (var reading in readings)
        {
            var billCode = $"HD-{reading.BillingMonth:yyyyMM}-{reading.Customer?.CustomerCode}";
            var dueDate = new DateTime(reading.BillingMonth.Year, reading.BillingMonth.Month, 1)
                .AddMonths(1)
                .AddDays(9);
            var isPaid = reading.BillingMonth < new DateTime(now.Year, now.Month, 1);
            DateTime? paidAt = isPaid ? dueDate.AddDays(-2) : null;

            if (existingByReadingId.TryGetValue(reading.Id, out var existingBill))
            {
                existingBill.CustomerId = reading.CustomerId;
                existingBill.BillingMonth = reading.BillingMonth;
                existingBill.BillCode = billCode;
                existingBill.Amount = reading.TotalAmount;
                existingBill.DueDate = dueDate;
                existingBill.IsPaid = isPaid;
                existingBill.PaidAt = paidAt;
                continue;
            }

            dbContext.WaterBills.Add(new WaterBill
            {
                CustomerId = reading.CustomerId,
                MeterReadingId = reading.Id,
                BillingMonth = reading.BillingMonth,
                BillCode = billCode,
                Amount = reading.TotalAmount,
                DueDate = dueDate,
                IsPaid = isPaid,
                PaidAt = paidAt,
                CreatedAt = reading.RecordedAt,
            });
        }

        await dbContext.SaveChangesAsync();
    }

    private static IReadOnlyList<UserSeed> GetUserSeeds() =>
    [
        new("NV001", "admin", "Quan tri he thong", "admin@nuocsach.local", RoleNames.Admin, "Phong dieu hanh", "0901000001", "Admin@123"),
        new("NV101", "nhanvien1", "Nguyen Thi Hoa", "staff1@nuocsach.local", RoleNames.Staff, "Phong ghi so", "0901000002", "Staff@123"),
        new("NV102", "nhanvien2", "Tran Van Nam", "staff2@nuocsach.local", RoleNames.Staff, "Phong thu phi", "0901000003", "Staff@123"),
        new("NV103", "nhanvien3", "Le Minh Chau", "staff3@nuocsach.local", RoleNames.Staff, "Phong cham soc khach hang", "0901000004", "Staff@123"),
    ];

    private static IReadOnlyList<CustomerSeed> GetCustomerSeeds() =>
    [
        new("KH001", "Hoang Van Son", "12 Nguyen Trai, Hai Ba Trung", "0912000001", "DN-0001", 7200m, "Ho gia dinh khu trung tam"),
        new("KH002", "Pham Thi Lan", "45 Minh Khai, Hai Ba Trung", "0912000002", "DN-0002", 7200m, "Ho gia dinh"),
        new("KH003", "Tran Quoc Bao", "88 Giai Phong, Hoang Mai", "0912000003", "DN-0003", 7500m, "Nha cho thue"),
        new("KH004", "Le Thi Huong", "06 Kim Nguu, Hai Ba Trung", "0912000004", "DN-0004", 7200m, "Ho gia dinh"),
        new("KH005", "Nguyen Van Kien", "21 Linh Nam, Hoang Mai", "0912000005", "DN-0005", 7800m, "Cua hang tap hoa"),
        new("KH006", "Do Thi Thom", "99 Truong Dinh, Hai Ba Trung", "0912000006", "DN-0006", 7200m, "Ho gia dinh"),
        new("KH007", "Bui Van Cuong", "17 Dai La, Hai Ba Trung", "0912000007", "DN-0007", 7600m, "Quan an"),
        new("KH008", "Vu Thi Mai", "53 Tam Trinh, Hoang Mai", "0912000008", "DN-0008", 7200m, "Ho gia dinh"),
        new("KH009", "Dang Quang Huy", "32 Bach Mai, Hai Ba Trung", "0912000009", "DN-0009", 8000m, "Van phong nho"),
        new("KH010", "Ngo Thu Trang", "10 Vinh Tuy, Hai Ba Trung", "0912000010", "DN-0010", 7200m, "Ho gia dinh"),
        new("KH011", "Ta Duc Long", "77 Mai Dong, Hoang Mai", "0912000011", "DN-0011", 7400m, "Ho gia dinh"),
        new("KH012", "Cao Thi Xuan", "14 Nguyen Khoai, Hai Ba Trung", "0912000012", "DN-0012", 7200m, "Ho gia dinh"),
    ];

    private sealed record UserSeed(
        string EmployeeCode,
        string Username,
        string FullName,
        string Email,
        string Role,
        string Department,
        string PhoneNumber,
        string Password);

    private sealed record CustomerSeed(
        string CustomerCode,
        string FullName,
        string Address,
        string PhoneNumber,
        string MeterSerial,
        decimal UnitPrice,
        string Note);
}
