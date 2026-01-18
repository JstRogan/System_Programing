using EmailClient.Core;

Console.WriteLine("=== Email Service Client ===\n");

Console.Write("Sender Address: ");
string from = Console.ReadLine();

Console.Write("Recipient Address: ");
string to = Console.ReadLine();

Console.Write("Body Content: ");
string content = Console.ReadLine();

var email = new EmailMessage(from, to, "Test Notification", content);
var service = new EmailSender();

// Note: EmailSender has hardcoded credentials, user might want to change them but I'll leave them as is for now or maybe add a comment.
service.Send(email);
Console.WriteLine("Operation Complete.");
