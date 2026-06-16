using MyFirstConsoleApplication.FactoryMethodDesignPattern.Abstract;
using MyFirstConsoleApplication.FactoryMethodDesignPattern.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApplication.FactoryMethodDesignPattern.Subclasses
{
    public class SmsNotificationCreator : NotificationCreator
    {
        public override INotification CreateNotification()
        {
            return new SmsNotification();
        }
    }
}
