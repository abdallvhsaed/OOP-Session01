namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            #region question 1.1
            //What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            DeliveryAddress Da1= new DeliveryAddress { city = "New York", street = "ramsess" };
            DeliveryAddress Da2 = Da1;
            Da2.city = "new city";
            //Da1 didn't change because DeliveryAddress is a struct and structs are value types
            #endregion
            #region question 1.2
            //the actual value of the class variable will change because classes are reference types
            #endregion 

            #endregion
        }
    }
}
