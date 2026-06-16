using MyFirstConsoleApplication.FactoryMethodDesignPattern.Abstract;
using MyFirstConsoleApplication.FactoryMethodDesignPattern.Subclasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.FactoryMethodDesignPattern
{
    public static class Client
    {
        public static void SendNotification()
        {
            NotificationCreator emailCreator = new EmailNotificationCreator();
            emailCreator.Notify("Email message content.");

            //NotificationCreator smsCreator = new SmsNotificationCreator();
            //smsCreator.Notify("SMS message content.");

            //NotificationCreator pushCreator = new PushNotificationCreator();
            //pushCreator.Notify("Push message content.");
        }
    }
}
