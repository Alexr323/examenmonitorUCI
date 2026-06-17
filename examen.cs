using System;

class PacienteUCI
{
    private int frecuenciaCardiaca;
    private int presionSistolica;
    private int ciclosNormales;
    private string estado;

    public PacienteUCI()
    {
        frecuenciaCardiaca = 0;
        presionSistolica = 0;
        ciclosNormales = 0;
        estado = "En observación";
    }

    public void ActualizarSignos(int fc, int ps)
    {
        frecuenciaCardiaca = fc;
        presionSistolica = ps;
        EvaluarEstado();
    }

    public void EvaluarEstado()
    {
        if (frecuenciaCardiaca > 120)
        {
            if (presionSistolica < 90)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("¡ALERTA DE SHOCK CARDIOGÉNICO!");
                Console.ResetColor();
                ciclosNormales = 0;
                estado = "Crítico";
            }
            else
            {
                ciclosNormales++;

                if (ciclosNormales >= 4)
                {
                    estado = "Estable";
                }
            }
        }
        else
        {
            if (frecuenciaCardiaca < 50)
            {
                if (presionSistolica > 140)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("¡ALERTA DE BRADICARDIA HIPERTENSIVA!");
                    Console.ResetColor();
                    ciclosNormales = 0;
                    estado = "Crítico";
                }
                else
                {
                    ciclosNormales++;

                    if (ciclosNormales >= 4)
                    {
                        estado = "Estable";
                    }
                }
            }
            else
            {
                ciclosNormales++;

                if (ciclosNormales >= 4)
                {
                    estado = "Estable";
                }
            }
        }

        Console.WriteLine("Estado del paciente: " + estado);
        Console.WriteLine("Ciclos normales consecutivos: " + ciclosNormales);
    }
}

class Program
{
    static void Main()
    {
        PacienteUCI paciente = new PacienteUCI();
        string continuar = "S";

        while (continuar.ToUpper() == "S")
        {
            Console.Write("Ingrese la frecuencia cardiaca: ");
            int fc = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese la presión sistólica: ");
            int ps = Convert.ToInt32(Console.ReadLine());

            paciente.ActualizarSignos(fc, ps);

            Console.Write("¿Desea actualizar nuevamente? (S/N): ");
            continuar = Console.ReadLine();

            Console.WriteLine();
        }
    }
}