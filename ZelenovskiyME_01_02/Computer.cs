using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZelenovskiyME_01_02
{
    public class Computer
    {
        public string ProcessorName { get; set; }        // Наименование процессора
        public double Frequency { get; set; }           // Тактовая частота процессора (МГц)
        public double Memory { get; set; }              // Объем оперативной памяти (Мб)

      
        public Computer()
        {
            ProcessorName = "Не указан";
            Frequency = 0;
            Memory = 0;
        }

     
        public Computer(string processorName, double frequency, double memory)
        {
            ProcessorName = processorName;
            Frequency = frequency;
            Memory = memory;
        }

       
        public virtual double CalculateQ() // переопределяемая функция калькулятора
        {
            return (0.5 * Frequency) + Memory;
        }

      
        public virtual void InputInfo(string processorName, double frequency, double memory) // переопределяемый метод ввода информации
        {
            ProcessorName = processorName;
            Frequency = frequency;
            Memory = memory;
        }

       

       
        public virtual string ToShortString()//  переопределяемый метод вывода информации
        {
            return $"{ProcessorName} - {Frequency} МГц, {Memory} Мб (Q={CalculateQ():F2})";
        }
    }
}

