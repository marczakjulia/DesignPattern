// In case you need some guidance: https://refactoring.guru/design-patterns/observer

namespace DesignPattern.Observer
{
    //2. Creating the Observer
    //this is already a constrcutor so no need to add a traditional one
    public class ConcreteObserver(string userName) : IObserver
    {
                
        // Your code goes here... make sure to add this features:
        //1. Allow to hold the observer's name (e.g. when user Adam wants to observe the subject)
        public string UserName { get; } = userName;
        //2. Creating the Observer
  
        
        //3. Registering the Observer with the Subject
        public void AddSubscriber(ISubject sub)
        {
            sub.RegisterObserver(this);
        }
        //4. Removing the Observer from the Subject
        public void RemoveSubscriber(ISubject sub)
        {
            sub.RemoveObserver(this);
        }
        
        //5. Observer will get a notification from the Subject using the following Method
        public void Update(string availability)
        {
            Console.WriteLine($"{UserName}: product's status is now {availability}.");
        }
   
        //4. Removing the Observer from the Subject

    }
}
