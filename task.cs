using System;

namespace PracticeGit
{
    // This class has HIGH COHESION because the methods 
    // interact directly with the 'Name' property.
    class Greeter
    {
        // Property
        public string Name { get; set; }

        // Method 1: Uses the 'Name' property
        public void SetUser(string newName)
        {
            Name = newName;
        }

        // Method 2: Also uses the 'Name' property
        public void SayHello()
        {
            Console.WriteLine("Hello, " + Name + "! Welcome to GitHub.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Greeter myGreeter = new Greeter();
            
            myGreeter.SetUser("Developer");
            myGreeter.SayHello();

            // This follows the Law of Demeter because we are talking 
            // directly to our 'myGreeter' object, not reaching through 
            // it into other sub-objects.
        }
    }


    class Programs
    {
        static void Main(string[] args)
        {
            Greeter myGreeter = new Greeter();
            
            myGreeter.SetUser("Developer");
            myGreeter.SayHello();

            // This follows the Law of Demeter because we are talking 
            // directly to our 'myGreeter' object, not reaching through 
            // it into other sub-objects.
        }
    }

     class Programsss
    {
        static void Main(string[] args)
        {
            Greeter myGreeter = new Greeter();
            
            myGreeter.SetUser("Developer");
            myGreeter.SayHello();

            // This follows the Law of Demeter because we are talking 
            // directly to our 'myGreeter' object, not reaching through 
            // it into other sub-objects.
        }
    }
}
