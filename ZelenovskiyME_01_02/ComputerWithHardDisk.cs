using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZelenovskiyME_01_02
{
    public class ComputerWithHardDisk : Computer
    {
        public double HardDiskSize { get; set; }        // Объем винчестера (Гб)

     
        public ComputerWithHardDisk() : base()
        {
            HardDiskSize = 0;
        }

      
        public ComputerWithHardDisk(string processorName, double frequency, double memory, double hardDiskSize)
            : base(processorName, frequency, memory)
        {
            if (hardDiskSize <= 0)
                throw new ArgumentException("Объем винчестера должен быть больше 0");

            HardDiskSize = hardDiskSize;
        }

     
        // Переопределенная функция расчета качества Qp
        public override double CalculateQ()
        {
            double baseQ = base.CalculateQ(); // Базовая формула Q

            if (HardDiskSize > 1500)
            {
                return baseQ - 0.5 - HardDiskSize;
            }
            else
            {
                return baseQ + 0.8 * HardDiskSize;
            }
        }

     
        public  void InputInfo(string processorName, double frequency, double memory, double hardDiskSize) //ввод информации
        {
            base.InputInfo(processorName, frequency, memory);

            if (hardDiskSize <= 0)
                throw new ArgumentException("Объем винчестера должен быть больше 0");

            HardDiskSize = hardDiskSize;
        }

      
       

     
        public override string ToShortString()//переопределенный метод вывода информции
        {
            string type =  "Q+0.8×P";
            return $"{ProcessorName} - {Frequency} МГц, {Memory} Мб, {HardDiskSize} Гб (Qp={CalculateQ():F2} [{type}])";
        }
    }
}
