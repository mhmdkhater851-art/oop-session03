namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Overloading, Overriding, and Binding
            // a) What is the difference between Method Overloading and Method Overriding?
            // Method Overloading ==> Allows a class to have multiple methods with the same name but different parameters
            //  Method Overloading type of static polymorphism - Resolved at compilation time by compiler
            // Method Overriding ==> Allows a derived class to provide a specific implementation of a method that is already defined in its base class
            // Method Overriding type of Daynamic polymorphism - Resolved at runtime time 

            //b) What is the difference between Static Binding and Dynamic Binding?
            // Static Binding ==> Resolved at compilation time by compiler - Faster - The decision depends on Reference type - occurs with :Method overloading,hiding
            // Dynamic Binding ==> Resolved at runtime - slightly slower - The decision depends on the actual object - occurs with : Method Overriding
            #endregion
        }
    }
}
