using IntroEF.Dal;
using IntroEF.Utils;
using static IntroEF.Utils.PrintUtil;

PrintTitle("Introduction to EntityFramework", character: '=');

await using (var db = new OrderManagementContext())
{
    await DatabaseUtil.CreateDatabaseAsync(db, recreate: true);
}

PrintTitle("Inserts Customers", character: '=');
await using (var db = new OrderManagementContext())
{
    await Commands.AddCustomersAsync();
}

PrintTitle("Inserts Orders", character: '=');
await using (var db = new OrderManagementContext())
{
    await Commands.AddOrdersAsync();
}

PrintTitle("List Customers", character: '=');
await using (var db = new OrderManagementContext())
{
    await Commands.ListCustomersAsync();
}