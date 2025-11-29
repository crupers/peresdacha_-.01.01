using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ZelenovskiyME_01_02;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
      
            [TestMethod]
            public void CalculateQ_WithValidData_ReturnsCorrectValue()
            {
               
               var computer = new Computer("Intel Core i7", 3500, 16384);
                double expectedQ = (0.5 * 3500) + 16384;

              
                double actualQ = computer.CalculateQ();

               
                Assert.AreEqual(expectedQ, actualQ, 0.001);
            }
        [TestMethod]
        public void CalculateQ_WithZeroValues_ReturnsZero()
        {   
            var computer = new Computer("Test", 0, 0);

       
            double result = computer.CalculateQ();

          
            Assert.AreEqual(0, result);
        }
       
        [TestMethod]
        public void CalculateQ_HardDiskLessOrEqual1500_ReturnsQPlus08P()
        {
          
            var computer = new ComputerWithHardDisk("Intel", 2000, 4000, 1000);
            double baseQ = (0.5 * 2000) + 4000; 
            double expectedQp = baseQ + 0.8 * 1000; 

          
            double actualQp = computer.CalculateQ();

           
            Assert.AreEqual(expectedQp, actualQp, 0.001);
        }

    }
}
