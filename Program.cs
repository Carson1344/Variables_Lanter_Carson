namespace Variables_Lanter_Carson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare an integer named "favoriteNumber"
            int favoriteNumber;

            // put both booleans in same line
            bool isJumping = false, isRunning = false;

            // Create a float point variable with a custom name
            float currentSpeed;

            // assign "favoriteNumber" to the favorite number
            favoriteNumber = 68;

            // put the float variable on a value
            currentSpeed = 3.14f;

            // a double that cannot be changed using the 'const' keyword
            const double finalGrade = 98.6;

            // put all variables on their own lines
            Console.WriteLine("My favorite number is: " + favoriteNumber);
            Console.WriteLine("Is the character jumping? " + isJumping);
            Console.WriteLine("Is the character running? " + isRunning);
            Console.WriteLine("Current speed: " + currentSpeed);
            Console.WriteLine("Final grade: " + finalGrade);
        }
    }
}
