int a = 10;
int b = a;

b = 20;

Console.WriteLine($"a = {a}");
Console.WriteLine($"b = {b}");

var order1 = new Order { Status = "Pending" };
var order2 = order1;

ChangeNumber(a);

Console.WriteLine($"a after ChangeNumber = {a}");

ChangeOrder(order1);

Console.WriteLine($"order1.Status after ChangeOrder = {order1.Status}");

order2.Status = "Completed";

Console.WriteLine($"order1.Status = {order1.Status}");
Console.WriteLine($"order2.Status = {order2.Status}");



static void ChangeNumber(int number)
{
    number = 100;
}

static void ChangeOrder(Order order)
{
    order.Status = "Cancelled";
}

class Order
{
    public string Status { get; set; } = "";
}