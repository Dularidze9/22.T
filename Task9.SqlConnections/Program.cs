using Microsoft.Data.SqlClient;
using Task09.SqlConnections;

string connectionString = DbContext.ConnectionString;

try
{
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();

        Console.WriteLine("daconectda!");

        Console.WriteLine("Database: " + conn.Database);
        Console.WriteLine("Server: " + conn.DataSource);
    }
}
catch (Exception ex)
{
    Console.WriteLine("chepe ");
    Console.WriteLine(ex.Message);
}


var db = new DbContext();

while (AskYesNo(" if youu wanna do operation(y/n): "))
{
    Console.WriteLine("\n airchie operacia");
    Console.WriteLine("1 - GetCustomers");
    Console.WriteLine("2 - InsertCustomer");
    Console.WriteLine("3 - UpdateCustomer");
    Console.WriteLine("4 - DeleteCustomer");
    Console.Write("Your choice: ");

    string? choice = Console.ReadLine()?.Trim();

    try
    {
        switch (choice)
        {
            case "1":
            case "GetCustomers":
                {
                    List<Customer> customers = db.GetCustomers();

                    Console.WriteLine($"Found {customers.Count} customer(s).");
                    foreach (Customer customer in customers)
                    {
                        PrintCustomer(customer);
                    }
                    break;
                }

            case "2":
            case "InsertCustomer":
                {
                    Customer customer = ReadCustomer(includeId: false);
                    db.InsertCustomer(customer);
                    Console.WriteLine($"Inserted customer: {customer.Name}");
                    break;
                }

            case "3":
            case "UpdateCustomer":
                {
                    Customer customer = ReadCustomer(includeId: true);
                    int result = db.UpdateCustomer(customer);
                    Console.WriteLine(
                        $"UpdateCustomer finished for ID {customer.Id}. ExecuteNonQuery returned {result}.");
                    break;
                }

            case "4":
            case "DeleteCustomer":
                {
                    short id = ReadId();
                    int result = db.DeleteCustomer(id);
                    Console.WriteLine(
                        $"DeleteCustomer finished for ID {id}. ExecuteNonQuery returned {result}.");
                    break;
                }

            default:
                Console.WriteLine("unda sheiyvano 1,2,3,4");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Operation failed: {ex.Message}");
    }

    Console.WriteLine();
}

Console.WriteLine("aba he magrad!");

static Customer ReadCustomer(bool includeId)
{
    var customer = new Customer();

    if (includeId)
        customer.Id = ReadId();

    customer.Name = ReadRequired("Name: ");
    customer.personalId = ReadRequired("Personal ID: ");
    customer.Phone = ReadRequired("Phone: ");
    customer.mail = ReadRequired("Mail: ");
    customer.Address = ReadRequired("Address: ");

    return customer;
}

static short ReadId()
{
    while (true)
    {
        Console.Write("Customer ID: ");
        if (short.TryParse(Console.ReadLine(), out short id))
            return id;

        Console.WriteLine("Enter a valid short integer ID.");
    }
}

static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine()?.Trim();

        if (!string.IsNullOrEmpty(value))
            return value;

        Console.WriteLine("This value is required.");
    }
}

static bool AskYesNo(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (answer == "y") return true;
        if (answer == "n") return false;

        Console.WriteLine("Enter y or n.");
    }
}

static void PrintCustomer(Customer customer)
{
    Console.WriteLine(
        $"ID: {customer.Id}, Name: {customer.Name}, " +
        $"Personal ID: {customer.personalId}, Phone: {customer.Phone}, " +
        $"Mail: {customer.mail}, Address: {customer.Address}");
}
