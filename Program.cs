Console.WriteLine("Calculadora de Edad Exacta\n");
Console.WriteLine("Ingrese su fecha de nacimiento año, mes, dia");
string fechaTexto = Console.ReadLine();
DateTime fechaNacimiento = DateTime.Parse(fechaTexto);
DateTime fechaActual = DateTime.Now;
TimeSpan diferencia = fechaActual - fechaNacimiento;
Console.WriteLine($"\nTienes {diferencia.Days} dias de vidas");

Console.WriteLine("\nEl Corrector de Nombres\n");
Console.WriteLine("Escriba su nombre completo");
string Nombre = Console.ReadLine();
string nombreLimpio = Nombre.Trim().ToUpper();
Console.WriteLine($"\nBienvenido {nombreLimpio}");

Console.WriteLine("\nAnalizador de Correos (Reto)\n");
Console.WriteLine("Escriba su correo:\n");
string correo = Console.ReadLine();
string[] partes = correo.Split('@');
string dominio = partes[1];
Console.WriteLine($"\nEl dominio es {dominio}");