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

            #region Q02
            //Sealed Classes and Methods
            // a) What is the purpose of the sealed keyword when applied to a class?
            // It makes the class non-inheritable . It stops the inheritance chain completely.
            // b) What is the difference between a sealed class and a sealed method?
            // Sealed class: prevents any other class from inheriting from it at all.
            // Sealed method: prevents a derived class from overriding a method again
            // after the method itself has already overridden it from its base class.
            // A sealed class stops inheritance completely while a sealed method only
            // stops further overriding of one specific method and the class itself can still be inherited.
            // c) Can a sealed method be overridden? Why?
            // No a sealed method cannot be overridden.
            // Because the "sealed" keyword tells the compiler to stop the
            // override chain at this point so no further derived class is allowed
            // to provide another implementation for this method. 
            #endregion


        }
    }
}
