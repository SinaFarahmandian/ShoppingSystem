// See https://aka.ms/new-console-template for more information

using W10_CW1;
using W10_CW1.Exceptions;
using W10_CW1.Logging;
using W10_CW1.Payment;
using W10_CW1.Repository;

ILogger logger = new ConsoleLogger();

IUserRepository userRepo = new UserRepository(logger);
IProductRepository productRepo = new ProductRepository(logger);
IOrderRepository orderRepo = new OrderRepository(logger);

IPasswordPolicy passwordPolicy = new StrongPasswordPolicy();

var userService = new UserService(userRepo, passwordPolicy);
var productService = new ProductService(productRepo);
var orderService = new OrderService(orderRepo);

User currentUser = null;

while (true)
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. SignUp");
    Console.WriteLine("2. SignIn");
    Console.WriteLine("3. Add Product");
    Console.WriteLine("4. Order");
    Console.WriteLine("5. Pay Order");
    Console.WriteLine("6. Order History");
    Console.WriteLine("7. Exit");
    Console.Write("Choose option:");
    char input = Console.ReadKey().KeyChar;
    switch (input)
    {
        case '1':
        
            Console.Write("Username:");
            var userName = Console.ReadLine();
            Console.Write("Password:");
            var passWord = Console.ReadLine();
            Console.WriteLine("Phone Number:");
            var phoneNumber = Console.ReadLine();
            userService.Register(userName, passWord,  phoneNumber);
            Console.WriteLine("Registered!");
        
            break;
        case '2':

            Console.Write("Username:");
            var username = Console.ReadLine();
            Console.Write("Password:");
            var password = Console.ReadLine();
            currentUser = userService.Login(username, password);
            Console.WriteLine(currentUser == null ? "Fail" : "Logged in");

            break;
        case '3':

            Console.Write("Name:");
            var name = Console.ReadLine();
            Console.Write("Price:");
            var price = double.Parse(Console.ReadLine());
            productService.AddProduct(name, price);

            break;
        // case '4':
        //
        //     foreach (var p in productService.All())
        //         Console.WriteLine($"{p.Id} {p.Name} {p.Price}");
        //
        //     break;
        // case '5':
        //
        //     var ids = productService.All().Select(x => x.Id).ToList();
        //     var order = orderService.Create(current.Id, ids);
        //
        //     Payment pay = new CardPayment();
        //     pay.Pay(100);
        //     orderService.MarkPaid(order.Id);
        //
        //     break;
        case '6':

            var userOrders = orderService.UserOrders(currentUser.Id);
            foreach (var userOrder in userOrders )
                Console.WriteLine($"{userOrder.Id} Paid:{userOrder.IsPaid}");

            break;
        case '7':
            break;
    }
}


// while (true)
// {
//     Console.WriteLine("Menu");
//     Console.WriteLine("1. SignUp/SignIn");
//     Console.WriteLine("2. Manage Users");
//     Console.WriteLine("3. Manage Products");
//     Console.WriteLine("4. Order");
//     Console.WriteLine("5. Pay Order");
//     Console.WriteLine("6. Order History");
//     Console.WriteLine("7. Exit");
//
//     Console.Write("Choose option:");
//     char input = Console.ReadKey().KeyChar;
//     switch (input)
//     {
//         case '1':
//             
//             break;
//         case '2':
//             break;
//         case '3':
//             break;
//         case '4':
//             break;
//         case '5':
//             break;
//         case '6':
//             break;
//     }
// }