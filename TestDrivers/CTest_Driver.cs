using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ClassLibrary;

namespace TestDrivers
{
    class CTest_Driver
    {
        SquareMatrix matrixTesting;
        StreamWriter log;
        string filename = "logFile.dat";

        public CTest_Driver()
        {
            log = new StreamWriter(filename, true);
            run();
        }

        public void run()
        {
            log.WriteLine("////////////////////// Лог начат: " + DateTime.Now + "//////////////////////");
            MatrixTest1();
            MatrixTest2();
            MatrixTest3();
            MatrixTest4();
            MatrixTest5();
            log.WriteLine("////////////////////// Лог окончен: " + DateTime.Now + "//////////////////////");
            log.Close();
        }

        private void MatrixTest1()
        {
            matrixTesting = new SquareMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

            double result = matrixTesting.CalculateDiagonalProductOrSum();

            log.WriteLine(DateTime.Now + ": Метод: " + System.Reflection.MethodInfo.GetCurrentMethod() + ": Результат: " + result);
        }

        private void MatrixTest2()
        {
            matrixTesting = new SquareMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

            double result = matrixTesting.CalculateDiagonalProductOrSum(0);

            log.WriteLine(DateTime.Now + ": Метод: " + System.Reflection.MethodInfo.GetCurrentMethod() + ": Результат: " + result);
        }

        private void MatrixTest3()
        {
            matrixTesting = new SquareMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

            double result = matrixTesting.CalculateDiagonalProductOrSum(-1);

            log.WriteLine(DateTime.Now + ": Метод: " + System.Reflection.MethodInfo.GetCurrentMethod() + ": Результат: " + result);
        }

        private void MatrixTest4()
        {
            matrixTesting = new SquareMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

            double result = matrixTesting.CalculateDiagonalProductOrSum(1);

            log.WriteLine(DateTime.Now + ": Метод: " + System.Reflection.MethodInfo.GetCurrentMethod() + ": Результат: " + result);
        }

        private void MatrixTest5()
        {
            matrixTesting = new SquareMatrix(new double[,] { { 1, 2, 3 }, { 1, 2, 3 }, { 1, 2, 3 } });

            double result = matrixTesting.CalculateDiagonalProductOrSum(0, -1);

            log.WriteLine(DateTime.Now + ": Метод: " + System.Reflection.MethodInfo.GetCurrentMethod() + ": Результат: " + result);
        }
    }
}
