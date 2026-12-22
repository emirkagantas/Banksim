using System;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using BankSim.NotificationService;
using BankSim.Application.DTOs;

namespace BankSim.NotificationService
{
    
    public class Program
    {
        public static void Main()
        {
            var smtpUser = Environment.GetEnvironmentVariable("BANKSIM_SMTP_USER");
            var smtpPassword = Environment.GetEnvironmentVariable("BANKSIM_SMTP_PASSWORD");
            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
            {
                Console.WriteLine("BANKSIM_SMTP_USER ve BANKSIM_SMTP_PASSWORD ortam değişkenlerini tanımlayın.");
                return;
            }

            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: "transaction.mail",
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            Console.WriteLine("[🔔] NotificationService dinlemede...");

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var message = JsonSerializer.Deserialize<EmailMessageDto>(json);

                Console.WriteLine($"[📩] Mail gönderiliyor: {message?.To}");

              
                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential(smtpUser, smtpPassword),
                    EnableSsl = true
                };

                var mail = new MailMessage(smtpUser, message!.To)
                {
                    Subject = message.Subject,
                    Body = message.Body
                };

                smtp.Send(mail);
                Console.WriteLine("[✅] Mail gönderildi.");
            };

            channel.BasicConsume(queue: "transaction.mail",
                                 autoAck: true,
                                 consumer: consumer);

            Console.WriteLine("Çıkmak için Enter'a basın...");
            Console.ReadLine();
        }
    }
}
