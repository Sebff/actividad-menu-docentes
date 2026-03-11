class menu
{
    public static void Main(String[] args)
    {
        Console.WriteLine("===============================================");
        Console.WriteLine("           Bienvenido al menú eres ");
        Console.WriteLine("           ¿alumno(1) o docente(2)?");
        Console.WriteLine("===============================================");
        String menu = Console.ReadLine();
        
        if (menu == "1")
        {
            string pass = "";
            int intentos = 0;

            while (intentos < 3)
            {
                Console.WriteLine("===============================================");
                Console.WriteLine("              Bienvenido Alumno");
                Console.WriteLine("            Ingrese su contraseña");
                Console.WriteLine("===============================================");
                pass = Console.ReadLine();

                if (pass == "123")
                {
                    Console.WriteLine("Accesso correcto"); break;
                }
                else
                {
                    Console.WriteLine("Contraseña incorrecta");
                }
                intentos++;
            }
            if (intentos == 3)
            {
                Console.WriteLine("Cuenta bloequeada");
            }
        }
        else if (menu == "2")
        {
            string pass = "";
            int intentos = 0;

            while (intentos < 3)
            {
                Console.WriteLine("===============================================");
                Console.WriteLine("              Bienvenido Docente");
                Console.WriteLine("            Ingrese su contraseña");
                Console.WriteLine("===============================================");
                pass = Console.ReadLine();
                
                if (pass == "D123")
                {
                    Console.WriteLine("Accesso correcto"); break;
                }
                else
                {
                    Console.WriteLine("Contraseña incorrecta");
                }
                intentos++;
            }
            if (intentos == 3)
            {
                Console.WriteLine("Cuenta bloequeada");
            }

        }

    }
}
