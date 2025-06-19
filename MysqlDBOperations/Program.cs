using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;


namespace MysqlDBOperationsdd
{
    internal class MainOperations
    {
        static MySqlDBOperations.Helper objTwo;
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Database Operations");

            MainOperations objOne = new MainOperations();
            string connectionString = "Server=localhost;Database=studentinfo; Uid= root;pwd=Sushmitha@13";
            objTwo = new MySqlDBOperations.Helper(connectionString);

            do
            {
                Console.WriteLine(" Please select an option to perform:");
                Console.WriteLine("1. List Students data");
                Console.WriteLine("2. Add Student Details");
                Console.WriteLine("3. Update Student Details");
                Console.WriteLine("4. Delete Student Record");
                Console.WriteLine("5. Exit");
                int iOption = Convert.ToInt32(Console.ReadLine());

                switch (iOption)
                {
                    case 1:
                        objOne.ListData();
                        break;
                    case 2:
                        objOne.AddInfo();
                        break;
                    case 3:
                        objOne.UpdateInfo();
                        break;
                    case 4:
                        objOne.DeleteRecord();
                        break;
                    case 5:
                        objTwo.CloseConnection();
                        return;
                }

            } while (true);
        }


        public void ListData()
        {
            var dt = objTwo.ExecuteSelectQuery("SELECT `new_table`.`student Id`,     `new_table`.`First Name`,     `new_table`.`Last Name`,     `new_table`.`Age`,     `new_table`.`Gender`,     `new_table`.`Father Name`,     `new_table`.`Mother Name`,     `new_table`.`Address`,     `new_table`.`State`,     `new_table`.`Country`,     `new_table`.`Pincode`,     `new_table`.`Mobile Number`,     `new_table`.`Blood Group` FROM `studentinfo`.`new_table`; ");

            foreach (DataColumn column in dt.Columns)
            {
                Console.Write($"{column.ColumnName}\t");
            }
            Console.WriteLine();

            foreach (DataRow row in dt.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write($"{item}\t");
                }
                Console.WriteLine();
            }
        }

        public void AddInfo()
        {
            Console.WriteLine("Enter student details:");

            Console.Write("StudentID: ");
            int studentId = Convert.ToInt32(Console.ReadLine());

            Console.Write("FirstName: ");
            string firstName = Console.ReadLine();

            Console.Write("LastName: ");
            string lastName = Console.ReadLine();

            Console.Write("MotherName: ");
            string mothername = Console.ReadLine();

            Console.Write("FatherName: ");
            string fathername = Console.ReadLine();

            Console.Write("Age: ");
            string age = Console.ReadLine();

            Console.Write("Gender: ");
            int gender = Convert.ToInt32(Console.ReadLine());

            Console.Write("Address: ");
            string addresss = Console.ReadLine();

            Console.Write("State: ");
            string state = Console.ReadLine();

            Console.Write("Country: ");
            string country = Console.ReadLine();

            Console.Write("Pincode: ");
            string Pincode = Console.ReadLine();

            Console.Write("MobileNumber: ");
            string Mobilenumber = Console.ReadLine();

            // Corrected SQL Insert Query
            string insertQuery = $"INSERT INTO `new_table` ('studentId', 'FirstName', 'LastName', `Age`, `Gender`, `FatherName`, `MotherName`, `Address`, `State`, `Country`, `Pincode`, `MobileNumber`) VALUES " +
                                                        $"('{studentId}', '{firstName}', '{lastName}' ,{age}, '{gender}',' {mothername}', '{fathername}' , '{addresss}', '{state}', '{country}', '{Pincode}', '{Mobilenumber}')";

            // Execute Insert Command
            int result = objTwo.ExecuteCRUDCommand(insertQuery);

            if (result > 0)
            {
                Console.WriteLine("Student record added successfully!");
            }
            else
            {
                Console.WriteLine("Failed to add student record.");
            }
        }

        public void UpdateInfo()
        {
            Console.WriteLine("Enter update query:");
            string updateQuery = Console.ReadLine();
            int result = objTwo.ExecuteCRUDCommand(updateQuery);

            if (result > 0)
            {
                Console.WriteLine("Record updated successfully!");
            }
            else
            {
                Console.WriteLine("Failed to update record.");
            }
        }

        public void DeleteRecord()
        {
            Console.Write("Enter student ID to delete: ");
            int studentId = Convert.ToInt32(Console.ReadLine());

            string deleteQuery = $"DELETE FROM student info WHERE student id = {studentId}";
            int result = objTwo.ExecuteCRUDCommand(deleteQuery);

            if (result > 0)
            {
                Console.WriteLine("Record deleted successfully!");
            }
            else
            {
                Console.WriteLine("Failed to delete record.");
            }
        }
    }
}