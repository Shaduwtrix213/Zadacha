namespace No1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          class exampleclass
        {
            public string name;
            private int Age;
            private const double pi = 3.14;
            public exampleclass(string _name, int _age)
            {
                name = _name;
                Age = _age;
            }
            public void Printinfo()
            {
                Console.WriteLine(" Name: " + name + ", Age: " + Age);
            }
            public int CalculateBirthYear()
            {
                return DateTime.Now.Year - Age;
            }
            public double calculateCircumference(int radius)
            {
                return 2 * pi * radius;





            }
          }
        }
    }
}
