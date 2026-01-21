using System;
using ClassLibrary;

Console.WriteLine("Console Testing App for Simmons Bank Library!");

//base Account Test

Account testAcct = new Account();
testAcct.IsActive = true;
Console.WriteLine("Base Account Created");
Console.WriteLine($"Account Number: {testAcct.AccountNumber}");
Console.WriteLine($"Owner: {testAcct.OwnerName}");
Console.WriteLine($"Balance: {testAcct.Balance}");
Console.WriteLine($"Is Active: {testAcct.IsActive}");
Console.WriteLine($"Date Opened: {testAcct.DateOpened}");

//Base Account Deposit Test
testAcct.Deposit(500);
Console.WriteLine($"after depositing $500, Balance {testAcct.Balance}");

//Base Account Withdraw Test
bool withdrawsuccess = testAcct.Withdraw(200);
Console.WriteLine($"Attempt to withdraw $200: {(withdrawsuccess ? "Success" : "Failed")}, New Balance: {testAcct.Balance:C}");
