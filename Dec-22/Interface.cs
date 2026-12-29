class NotificationService
{
    public void Notify()
    {
        EmailNotification email=new EmailNotification();
        email.Send("Welcome");
    }
}